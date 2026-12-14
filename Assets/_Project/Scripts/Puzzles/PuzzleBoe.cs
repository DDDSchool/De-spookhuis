using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PuzzleBoe: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject teddybearPrehabs;
    private RoomManager room;
    private bool gotTeddybear = false;

    public override void OnCreate(RoomManager room)
    {
        print("creating");
        base.OnCreate(room);
        this.room = room;

        Transform spot = GameManager.GetRandomValueOutOfList<Transform>(room.StorageSpawnable);
        room.StorageSpawnable.Remove(spot);

        if (spot == null) {Debug.LogError("no storage left"); return;}
        GameObject teddybear = Instantiate(teddybearPrehabs, spot.position, spot.rotation, spot.parent);
        room.teddybears.Add(teddybear.GetComponent<XRGrabInteractable>());
        ReturnToStart returnToStart = teddybear.GetComponent<ReturnToStart>();
        returnToStart.home = spot;
    }

    #region Give Zone
    // De beer telt alleen als de speler hem vasthoudt in het spook ("geven").
    // Zo telt een beer die toevallig al in de zone ligt (bijvoorbeeld in een la vlak onder het spook) niet.
    // Stay én Enter: pak je de beer pas op als hij al in de zone is, dan komt er geen nieuwe Enter.
    void OnTriggerEnter(Collider other) => TryGive(other);
    void OnTriggerStay(Collider other) => TryGive(other);

    void TryGive(Collider other)
    {
        // Eén beer per spook, ook als je er twee tegelijk in houdt. Na game-over vang je niets meer.
        if (gotTeddybear || !room || GameManager.gameOver) return;

        XRGrabInteractable teddybear = FindHeldTeddybear(other.transform);
        if (!teddybear) return;
        gotTeddybear = true;

        // Uit de lijst: een gegeven beer telt niet nog eens bij het andere spook.
        room.teddybears.Remove(teddybear);
        Destroy(teddybear.gameObject);

        // De geef-zone is klaar; zo telt een tweede aanraking niet nog eens.
        GetComponent<Collider>().enabled = false;
        Solve();
    }

    // Elke beer uit deze kamer telt, niet alleen de beer van dit spook: staan er twee beer-spoken,
    // dan zie je niet welke beer bij wie hoort. Elk spook brengt één beer mee, dus er blijft er altijd een over.
    XRGrabInteractable FindHeldTeddybear(Transform touched)
    {
        foreach (XRGrabInteractable teddybear in room.teddybears)
        {
            if (teddybear && teddybear.isSelected && touched.IsChildOf(teddybear.transform)) return teddybear;
        }
        return null;
    }
    #endregion
}
