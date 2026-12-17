using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class Player : MonoBehaviour
{
    TeleportationProvider teleport;

    void Awake()
    {
        GameManager.player = this; //to get plr easier
        teleport = GetComponentInChildren<TeleportationProvider>(true);
    }

    // Vangnet: zak je ooit door de vloer (bijvoorbeeld als de vloer van je Quest verkeerd staat),
    // dan zet het spel je terug op het startpunt van de kamer waar je bent. Diepte in GameSettings.
    void Update()
    {
        RoomManager room = GameManager.currentRoom;
        if (!room || !room.spawn || GameManager.switching) return;
        if (transform.position.y < room.spawn.position.y - GameManager.config.settings.fallResetDepth) TeleportTo(room.spawn);
    }

    // Zet de speler op een spawnpunt, kijkend in de richting van dat punt.
    // Via de TeleportationProvider klopt het ook als je niet in het midden van je speelruimte staat
    // (alleen transform.position zetten verschuift je met je eigen plek in de speelruimte).
    public void TeleportTo(Transform spot)
    {
        if (teleport)
        {
            teleport.QueueTeleportRequest(new TeleportRequest
            {
                destinationPosition = spot.position,
                destinationRotation = spot.rotation,
                matchOrientation = MatchOrientation.TargetUpAndForward,
                requestTime = Time.time,
            });
            return;
        }

        transform.position = spot.position;
    }
}
