using DG.Tweening;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Laken zit onder een laken (type "weghalen"). Pak het laken en trek het van hem af.
// Laat je te vroeg los, dan ligt het laken weer over hem heen; de puzzel kan dus niet mislukken.
public class PuzzelLaken: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject sheetPrefab;

    private XRGrabInteractable sheet;
    private Vector3 restPosition;
    private Quaternion restRotation;
    private bool pulledOff = false;

    const float vanishSeconds = 1f; // zo lang doet het laken erover om te verdwijnen na het loslaten

    // Laken zit vast onder zijn laken: hij zweeft niet rond (het laken onthoudt zijn plek in de wereld).
    public override bool CanWander => false;

    public override void OnCreate(RoomManager room)
    {
        restPosition = transform.position;
        restRotation = transform.rotation;

        // Als kind van het spook: zo houdt het laken de bundel van de zaklamp niet tegen (Flashlight.InBeam).
        sheet = Instantiate(sheetPrefab, restPosition, restRotation).GetComponent<XRGrabInteractable>();
        sheet.transform.SetParent(transform, true);
        sheet.retainTransformParent = false; // terugleggen doen we zelf, in OnReleased
        sheet.selectExited.AddListener(OnReleased);
    }

    protected override void Update()
    {
        base.Update();
        if (pulledOff || !sheet || !sheet.isSelected || GameManager.gameOver) return;

        float needed = GameManager.config.settings.sheetPullDistance;
        if ((sheet.transform.position - restPosition).sqrMagnitude < needed * needed) return;

        pulledOff = true;
        Solve();
    }

    // Het spook is weg voordat je het laken loslaat: dan ruimt het laken zichzelf op bij het loslaten.
    void OnDestroy()
    {
        if (!sheet) return;
        sheet.selectExited.RemoveListener(OnReleased);
        if (!pulledOff || !sheet.isSelected) return;
        GameObject stillHeld = sheet.gameObject;
        sheet.selectExited.AddListener(_ => Vanish(stillHeld));
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (args.isCanceled) return; // de kamer of de scene gaat uit
        if (pulledOff) { Vanish(sheet.gameObject); return; }

        sheet.transform.SetParent(transform, true);
        sheet.transform.SetPositionAndRotation(restPosition, restRotation);
    }

    static void Vanish(GameObject sheetObject)
    {
        if (!sheetObject) return;
        sheetObject.GetComponent<XRGrabInteractable>().enabled = false; // niet nog een keer te pakken
        sheetObject.transform.DOScale(Vector3.zero, vanishSeconds)
            .SetLink(sheetObject)
            .OnComplete(() => Destroy(sheetObject));
    }
}
