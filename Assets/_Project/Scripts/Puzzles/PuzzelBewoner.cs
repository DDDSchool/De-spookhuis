using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// De Bewoner wil twee dingen, in welke volgorde je maar wilt:
// 1. zijn familiefoto terug (houd hem in het spook, net als de beer bij Boe);
// 2. de kaars aan (aanklikken, net als de radio bij Fluisteraar).
public class PuzzelBewoner: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject photoPrefab;
    [SerializeField] private GameObject candlePrefab;

    [Header("Gedachtebel")]
    [SerializeField] private Image bubbleImage;
    [SerializeField] private Sprite photoIcon;
    [SerializeField] private Sprite candleIcon;

    private XRGrabInteractable photo;
    private Candle candle;
    private bool gotPhoto = false;
    private bool done = false;

    public override void OnCreate(RoomManager room)
    {
        GameObject newPhoto = room.SpawnInStorage(photoPrefab);
        Transform spot = room.TakeHighestSpot();
        if (!newPhoto || !spot) return;

        photo = newPhoto.GetComponent<XRGrabInteractable>();
        candle = Instantiate(candlePrefab, spot.position, spot.rotation, room.roomFolder.transform).GetComponent<Candle>();
        bubbleImage.sprite = photoIcon;
    }

    protected override void Update()
    {
        base.Update();
        if (done || !gotPhoto || !candle.IsOn || GameManager.gameOver) return;
        done = true;
        Solve();
    }

    // Stay én Enter, om dezelfde reden als bij PuzzleBoe: je kunt de foto ook pas in de zone oppakken.
    void OnTriggerEnter(Collider other) => TryGive(other);
    void OnTriggerStay(Collider other) => TryGive(other);

    void TryGive(Collider other)
    {
        if (gotPhoto || !photo || !photo.isSelected || GameManager.gameOver) return;
        if (!other.transform.IsChildOf(photo.transform)) return;

        gotPhoto = true;
        Destroy(photo.gameObject);
        bubbleImage.sprite = candleIcon; // de foto is er: nu alleen de kaars nog
    }
}
