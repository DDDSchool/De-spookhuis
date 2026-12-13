using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PuzzelFluisteraar: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject radioPrehabs;

    private GameObject radio;

    public override void OnCreate(RoomManager room)
    {
        // Een eigen spookplek voor de radio, en die plek uit de lijst halen,
        // zodat het volgende spook niet bovenop de radio komt.
        Transform spot = GameManager.GetRandomValueOutOfList<Transform>(room.allSpawnableLocation);
        if (spot == null) {Debug.LogError("no spot left"); return;}
        room.allSpawnableLocation.Remove(spot);

        // In de kamermap, zodat de radio mee uitgaat als je de kamer verlaat.
        radio = Instantiate(radioPrehabs, spot.position, spot.rotation, room.roomFolder.transform);
        XRSimpleInteractable simpleInteractable = radio.GetComponent<XRSimpleInteractable>();
        simpleInteractable.selectEntered.AddListener(OnRadioTurnOn);
    }

    public void OnRadioTurnOn(SelectEnterEventArgs args)
    {
        Solve();
    }
}
