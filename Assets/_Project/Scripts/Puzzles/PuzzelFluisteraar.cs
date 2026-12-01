using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PuzzelFluisteraar: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject radioPrehabs;

    private GameObject radio;

    public override void OnCreate(RoomManager room)
    {
        Transform spot = GameManager.GetRandomValueOutOfList<Transform>(room.allSpawnableLocation);
        room.StorageSpawnable.Remove(spot);

        if (spot == null) {Debug.LogError("no spot left"); return;}
        radio = Instantiate(radioPrehabs, spot.position, spot.rotation, spot.parent);
        XRSimpleInteractable simpleInteractable = radio.GetComponent<XRSimpleInteractable>();
        simpleInteractable.selectEntered.AddListener(OnRadioTurnOn);
    }

    public void OnRadioTurnOn(SelectEnterEventArgs args)
    {
        Solve();
    }
}
