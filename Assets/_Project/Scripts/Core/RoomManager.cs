using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RoomManager : MonoBehaviour
{
    public Transform spawn; //where the player going to spawn when switchen to this room
    [Tooltip("where the roomFolder is of that room *in scene")] public GameObject roomFolder;
    [SerializeField] private Transform spawnable;
    public List<Transform> StorageSpawnable; //mabye need a way to reset or reloading scene
    [Tooltip("every lamp that can be toggle by lightswitch")]
    public List<Light> allLamp = new();

    [Space(10)]
    public RoomTypes roomType;
    [SerializeField] [Tooltip("if this is where u start")] private bool startingRoom = false;
    [Tooltip("Hoeveel spoken deze kamer krijgt (alleen voor woonkamer, keuken en zolder). 0 = geen.")]
    [Min(0)] public int ghostCount = 2; //changable for prototype
    [Tooltip("Dicht: de deur naar deze kamer blijft op slot (rood). Voor het prototype, waar alleen de woonkamer open is.")]
    public bool closed = false;
    [Tooltip("De deur naar deze kamer gaat pas open als deze kamers leeg zijn (alle spoken gevangen). Zo is de zolder de laatste kamer.")]
    public List<RoomManager> unlockAfter = new();
    
    [HideInInspector] public List<Transform> allSpawnableLocation;
    [HideInInspector] public int ghostCaught = 0;
    // Alle beren in deze kamer. Ze zien er hetzelfde uit, dus elk beer-spook hier neemt elke beer aan (PuzzleBoe).
    public readonly List<XRGrabInteractable> teddybears = new();
    [HideInInspector] public bool lightState = false;
    private List<Transform> spawnableSpots;

    //configs
    const float spawnableVisualeHeight = .6f;
    const float spawnableVisualeForward = .2f;
    const float maxReachHeight = 1f; // kaars en vaas staan liefst niet hoger dan dit (meter)

    void Awake()
    {
        //connect to manager event
        if (GameManager.spawnableGhostRoom.Contains(roomType))
        {
            GameManager.initRoomGenaration += GenarateRoom;
            GameManager.rooms[roomType] = this;
        }

        if (!startingRoom) {Load(false); return;}
        GameManager.currentRoom = this;
    }

    void OnDestroy()
    {
        GameManager.initRoomGenaration -= GenarateRoom;
    }

    public void GenarateRoom()
    {
        allSpawnableLocation = new();
        if (spawnable)
        {
            foreach (Transform child in spawnable)
            {
                if (IsClosestRoomTo(child.position)) allSpawnableLocation.Add(child);
            }
        }

        //spawn in ghost
        foreach (GhostType ghostType in GameManager.ghostInRooms[roomType])
        {
            print($"spawning {ghostType} in {roomType}");
            #if UNITY_EDITOR
                if (!GameManager.ghostModels.ContainsKey(ghostType)) {Debug.LogError($"there is no {ghostType.ToString()} in settings"); continue;}
            #endif
            GameObject newGhost = Instantiate(GameManager.ghostModels[ghostType], transform);

            // Op een eigen plek, zodat twee spoken niet op elkaar staan.
            Transform spot = null;
            if (allSpawnableLocation.Count > 0)
            {
                spot = GameManager.GetRandomValueOutOfList<Transform>(allSpawnableLocation);
                allSpawnableLocation.Remove(spot);
                newGhost.transform.position = spot.position;
            }

            // Elk spook laat je horlogehand trillen als je dichtbij bent (US-27),
            // en zweeft af en toe naar een andere vrije plek in deze kamer.
            if (!newGhost.GetComponent<NearbyHaptics>()) newGhost.AddComponent<NearbyHaptics>();
            GhostWander wander = newGhost.GetComponent<GhostWander>();
            if (!wander) wander = newGhost.AddComponent<GhostWander>();
            wander.Init(this, spot);
            
            BasicGhostPuzzleKit ghostScript = newGhost.GetComponent<BasicGhostPuzzleKit>();
            ghostScript.OnCreate(this);

            // Dan onder de kamermap, zodat het spook mee uitgaat als je de kamer verlaat.
            newGhost.transform.SetParent(roomFolder.transform, true);
        }
    }

    // Een plek hoort bij deze kamer als geen andere spookkamer dichterbij ligt.
    bool IsClosestRoomTo(Vector3 point)
    {
        float myDistance = Vector3.Distance(transform.position, point);
        foreach (RoomManager other in GameManager.rooms.Values)
        {
            if (other != this && Vector3.Distance(other.transform.position, point) < myDistance) return false;
        }
        return true;
    }

    // Legt een puzzelvoorwerp op een vrije opbergplek (lade, kastje, krat). Gooi je het weg, dan komt het daar terug.
    public GameObject SpawnInStorage(GameObject prefab)
    {
        Transform spot = GameManager.GetRandomValueOutOfList<Transform>(StorageSpawnable);
        if (spot == null) {Debug.LogError($"no storage left in {roomType}"); return null;}
        StorageSpawnable.Remove(spot);

        GameObject item = Instantiate(prefab, spot.position, spot.rotation, spot.parent);
        item.GetComponent<ReturnToStart>().home = spot;
        return item;
    }

    // De hoogste vrije spookplek waar je ook zittend bij kunt (dus liefst op een meubel), en die plek uit de lijst,
    // zodat het volgende spook er niet bovenop komt.
    public Transform TakeHighestSpot()
    {
        Transform highest = null;
        foreach (Transform spot in allSpawnableLocation)
        {
            if (spot.position.y > maxReachHeight) continue;
            if (!highest || spot.position.y > highest.position.y) highest = spot;
        }
        // Alleen nog een hoge plek over? Dan die: liever hoog dan een puzzel die niet op te lossen is.
        if (!highest && allSpawnableLocation.Count > 0) highest = allSpawnableLocation[0];
        if (!highest) {Debug.LogError($"no spot left in {roomType}"); return null;}
        allSpawnableLocation.Remove(highest);
        return highest;
    }

    // Leeg = alle spoken die deze kamer kreeg zijn gevangen (een kamer zonder spoken is meteen leeg).
    public bool IsCleared()
    {
        if (!GameManager.ghostInRooms.TryGetValue(roomType, out List<GhostType> ghosts)) return true;
        return ghostCaught >= ghosts.Count;
    }

    // Mag je deze kamer al in? Pas als alle kamers uit unlockAfter leeg zijn.
    public bool CanEnter()
    {
        foreach (RoomManager room in unlockAfter)
        {
            if (room && !room.IsCleared()) return false;
        }
        return true;
    }

    public void Load(bool state)
    {
        roomFolder.SetActive(state);
    }

    #region Visual
    void OnDrawGizmos()
    {
        StartingRoomVisuale();
        Spawnable();
    }

    void StartingRoomVisuale()
    {
        if (!startingRoom) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(5, 5, 5)); //soon room size
        Gizmos.color = Color.clear;
    }

    void Spawnable()
    {
        if (!spawnable) return;

        Gizmos.color = Color.lightYellow;
        foreach (Transform child in spawnable)
        {
            Gizmos.DrawLine(child.position, child.position + child.up * spawnableVisualeHeight);
            Gizmos.DrawLine(child.position, child.position + child.forward * spawnableVisualeForward);
        }
        
        if (StorageSpawnable.Count == 0) {Gizmos.color = Color.clear; return;}
        foreach (Transform child in StorageSpawnable)
        {
            Gizmos.DrawLine(child.position, child.position + child.up * spawnableVisualeHeight);
            Gizmos.DrawLine(child.position, child.position + child.forward * spawnableVisualeForward);
        }
        Gizmos.color = Color.clear;
    }
    #endregion
}
