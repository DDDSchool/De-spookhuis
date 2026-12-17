using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// De zaklamp: pak hem en druk op de trekker om hem aan of uit te zetten (activation events, pathway les 2.2).
// Het licht is paars (UV): een spook in de bundel wordt langzaam zichtbaar (GhostReveal).
// Bundelhoek en bereik komen uit GameSettings.
[RequireComponent(typeof(XRGrabInteractable))]
public class Flashlight : MonoBehaviour
{
    [SerializeField] GameSettings settings;
    [SerializeField] Light beam;
    [SerializeField] bool startOn;
    [Tooltip("V01 en V08: de zichtbare kegel en het stof. Gaat samen met het licht aan en uit.")]
    [SerializeField] GameObject beamVfx;
    [Tooltip("De kegel (mesh van 1 m lang met straal 1); krijgt de maat van de echte bundel.")]
    [SerializeField] Transform beamCone;

    XRGrabInteractable grab;

    public bool IsOn { get; private set; }

    // De zaklamp in de scene. De deuren kijken of je hem bij je hebt.
    public static Flashlight Main { get; private set; }

    // In je hand of in de houder aan je riem: dan gaat hij mee naar de volgende kamer.
    // Ligt hij nog op de tafel in de gang, dan niet (de gang gaat uit als je weggaat).
    public bool WithPlayer => grab.isSelected;

    void Awake()
    {
        Main = this;
        grab = GetComponent<XRGrabInteractable>();
        beam.spotAngle = settings.beamAngle;
        beam.range = settings.beamRange;
        if (beamCone)
        {
            float radius = Mathf.Tan(settings.beamAngle / 2f * Mathf.Deg2Rad) * settings.beamRange;
            beamCone.localScale = new Vector3(radius, radius, settings.beamRange);
        }
        SetOn(startOn);
    }

    void Update()
    {
        if (!IsOn) return;

        // Alle spoken langs (ze melden zich zelf aan in GhostReveal); meestal is dat er maar één.
        for (int i = 0; i < GhostReveal.All.Count; i++)
        {
            GhostReveal ghost = GhostReveal.All[i];
            if (InBeam(ghost)) ghost.Light();
        }
    }

    // Viktors bundel-check: binnen de hoek en het bereik, en niets (muur, kast) ertussen.
    bool InBeam(GhostReveal ghost)
    {
        Vector3 toGhost = ghost.Center - beam.transform.position;
        float angle = Vector3.Angle(beam.transform.forward, toGhost);
        float distance = toGhost.magnitude;

        bool inBeam = (angle < settings.beamAngle / 2) && (distance < settings.beamRange);
        if (!inBeam) return false;

        // De straal raakt eerst de vangzone (een trigger) van het spook; daarom triggers meenemen.
        if (!Physics.Raycast(beam.transform.position, toGhost, out RaycastHit hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            return true; // niets geraakt: vrij zicht
        return hit.transform.IsChildOf(ghost.transform);
    }

    // "activated" gaat af als je de trekker indrukt terwijl je de zaklamp vasthoudt.
    void OnEnable()
    {
        grab.activated.AddListener(OnTrigger);
        grab.selectEntered.AddListener(OnSelected);
    }

    void OnDisable()
    {
        grab.activated.RemoveListener(OnTrigger);
        grab.selectEntered.RemoveListener(OnSelected);
    }

    void OnDestroy()
    {
        if (Main == this) Main = null;
    }

    void OnTrigger(ActivateEventArgs args) => SetOn(!IsOn);

    // Gaat de zaklamp in de houder aan je riem (een socket), dan gaat hij uit.
    // Anders schijnt hij de hele tijd vanaf je heup, en dat kost ook werk op de Quest.
    // Pak je hem voor het eerst, dan mogen de deuren in de gang open: die horen dat via GameManager.
    // (Loslaten melden we niet: dan gaat hij meteen terug in de houder, en anders zouden de deuren elke keer klikken.)
    void OnSelected(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRSocketInteractor) SetOn(false);
        GameManager.DoorsMayChange();
    }

    public void SetOn(bool on)
    {
        IsOn = on;
        beam.enabled = on;
        if (beamVfx) beamVfx.SetActive(on);
    }
}
