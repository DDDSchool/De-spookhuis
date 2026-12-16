using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Rommelaar heeft zijn vaas laten slingeren (type "brengen"). Zoek de vaas en zet hem terug op zijn plek:
// een kleedje met een doorzichtige vaas erop. Dat is een XR Socket Interactor (pathway les 1.4).
public class PuzzelRommelaar: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject vasePrefab;
    [Tooltip("Het kleedje met de socket waar de vaas op hoort.")]
    [SerializeField] private GameObject vaseSpotPrefab;

    private XRGrabInteractable vase;

    public override void OnCreate(RoomManager room)
    {
        GameObject newVase = room.SpawnInStorage(vasePrefab);
        Transform spot = room.TakeHighestSpot(); // liefst op een meubel, niet op de vloer
        if (!newVase || !spot) return;
        vase = newVase.GetComponent<XRGrabInteractable>();

        GameObject vaseSpot = Instantiate(vaseSpotPrefab, spot.position, spot.rotation, room.roomFolder.transform);
        // (true): de kamer staat bij de start nog uit, en zonder true vindt Unity niets in een uitgezette kamer.
        XRSocketInteractor socket = vaseSpot.GetComponentInChildren<XRSocketInteractor>(true);

        // Alleen deze vaas past erin. Zonder filter pakt de socket ook je zaklamp of een beer.
        socket.hoverFilters.Add(new XRHoverFilterDelegate((_, item) => ReferenceEquals(item, vase)));
        socket.selectFilters.Add(new XRSelectFilterDelegate((_, item) => ReferenceEquals(item, vase)));
        socket.selectEntered.AddListener(OnVasePlaced);
    }

    void OnVasePlaced(SelectEnterEventArgs args)
    {
        if (GameManager.gameOver) return;
        Solve(); // een tweede keer neerzetten telt niet nog eens (zie Solve)
    }
}
