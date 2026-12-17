using DG.Tweening;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// De spookval. Is de puzzel van een spook opgelost, dan wacht het spook op de val (BasicGhostPuzzleKit.Lured)
// en gaat het deksel een klein stukje open: zo zie je dat de val "wil".
// Pak de val van je riem en richt de opening op het spook. Houd hem even goed gericht:
// het deksel gaat open en het spook wordt erin gezogen. Pas dan is het gevangen.
// Hoek, afstand en tijden staan in GameSettings (kopje Spookval).
[RequireComponent(typeof(XRGrabInteractable))]
public class GhostTrap : MonoBehaviour
{
    // De val in de scene. Een spook kijkt of hij er is: zonder val (testscenes) wordt het meteen gevangen.
    public static GhostTrap Active { get; private set; }

    [Tooltip("Het deksel, met zijn pivot op het scharnier.")]
    [SerializeField] Transform lid;
    [Tooltip("Om welke as (lokaal, van het deksel) het deksel opendraait.")]
    [SerializeField] Vector3 hingeAxis = Vector3.left;
    [Tooltip("Midden van de opening. Zijn groene pijl (+Y) wijst naar buiten: daarmee richt je, en het spook vliegt hierheen.")]
    [SerializeField] Transform mouth;

    GameSettings settings;
    XRGrabInteractable grab;
    HapticsManager haptics;
    Quaternion lidRest;
    Tween lidTween;
    float lidAngle = -1f; // welke hoek het deksel nu krijgt (-1 = nog niets gezet)
    float aimTimer;       // hoe lang je al goed richt
    bool aiming;          // je richt nu goed (dan één tikje trillen, niet elke frame)
    bool catching;        // er wordt nu een spook in gezogen

    void Awake()
    {
        settings = GameManager.config.settings;
        grab = GetComponent<XRGrabInteractable>();
        lidRest = lid.localRotation;
    }

    void OnEnable() => Active = this;
    void OnDisable() { if (Active == this) Active = null; }

    void Start()
    {
        // Eén keer zoeken, niet elke frame.
        haptics = FindAnyObjectByType<HapticsManager>();
    }

    // Een spook wacht nu op de val: kort trillen in beide handen, zodat je weet dat je iets moet doen.
    public void GhostLured()
    {
        if (haptics) haptics.Pulse(HapticsManager.Hand.Both, settings.trapHapticStrength, settings.trapHapticSeconds);
    }

    void Update()
    {
        // Pauzemenu open (Time.timeScale 0): de val doet niets, net als de spoken en de angstmeter.
        if (catching || Time.timeScale == 0f) return;

        // Spel voorbij, of geen spook dat wacht: deksel dicht.
        if (GameManager.gameOver || BasicGhostPuzzleKit.Lured.Count == 0)
        {
            StopAiming();
            SetLid(0f);
            return;
        }

        // Wel een spook, maar je richt niet (of de val hangt aan je riem): deksel op een kier.
        BasicGhostPuzzleKit target = HeldInHand(out HapticsManager.Hand hand) ? BestAimed() : null;
        if (!target)
        {
            StopAiming();
            SetLid(settings.trapLidReadyAngle);
            return;
        }

        // Goed gericht: deksel open, één tikje in de hand, en na even richten zuigen.
        if (!aiming)
        {
            aiming = true;
            if (haptics) haptics.Pulse(hand, settings.trapHapticStrength, settings.trapHapticSeconds);
        }
        SetLid(settings.trapLidOpenAngle);
        aimTimer += Time.deltaTime;
        if (aimTimer >= settings.trapAimSeconds) Catch(target);
    }

    void StopAiming()
    {
        aiming = false;
        aimTimer = 0f;
    }

    // Alleen richten als je de val echt in je hand hebt, niet als hij aan je riem hangt.
    bool HeldInHand(out HapticsManager.Hand hand)
    {
        hand = HapticsManager.Hand.Both;
        if (!grab.isSelected) return false;
        IXRSelectInteractor holder = grab.firstInteractorSelecting;
        if (holder is XRSocketInteractor) return false;
        hand = holder.handedness == InteractorHandedness.Left ? HapticsManager.Hand.Left : HapticsManager.Hand.Right;
        return true;
    }

    // Het wachtende spook dat het best in de opening staat: binnen de hoek en het bereik, en niets ertussen.
    BasicGhostPuzzleKit BestAimed()
    {
        BasicGhostPuzzleKit best = null;
        float bestAngle = settings.trapAimAngle;
        Vector3 from = mouth.position;

        for (int i = 0; i < BasicGhostPuzzleKit.Lured.Count; i++)
        {
            BasicGhostPuzzleKit ghost = BasicGhostPuzzleKit.Lured[i];
            Vector3 toGhost = ghost.AimPoint - from;
            float distance = toGhost.magnitude;
            if (distance > settings.trapRange) continue;

            float angle = Vector3.Angle(mouth.up, toGhost);
            if (angle >= bestAngle) continue;
            if (Blocked(from, toGhost, distance)) continue;

            best = ghost;
            bestAngle = angle;
        }
        return best;
    }

    // Staat er een muur of kast tussen de val en het spook? Dan werkt het niet.
    // - Triggers tellen niet mee: dat zijn onzichtbare zones (de geefzone van een spook, de houders aan je riem).
    //   Die zone van Boe gaat uit als je de beer geeft; de zone van een ander spook mag Boe niet blokkeren.
    // - Het laatste stukje vóór het spook telt niet mee: een kast of muur vlak achter het plaatje blokkeert dan niet.
    // - De straal begint in de opening, binnen de eigen collider van de val: die raakt hij dus niet.
    //   (De val zit op de laag Default, anders kan je hand hem niet pakken: de Near-Far Interactor zoekt alleen op Default.)
    bool Blocked(Vector3 from, Vector3 toGhost, float distance)
    {
        float checkDistance = distance - settings.trapSightMargin;
        if (checkDistance <= 0f) return false; // je staat er vlak bij: niets ertussen
        return Physics.Raycast(from, toGhost, checkDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    void Catch(BasicGhostPuzzleKit ghost)
    {
        catching = true;
        StopAiming();
        SetLid(settings.trapLidOpenAngle);
        ghost.Capture(mouth);

        // Na het zuigen beslist Update weer: deksel dicht, of op een kier als er nog een spook wacht.
        // "false" = in speltijd, net als het zuigen zelf: zet je het spel op pauze, dan wacht dit ook.
        DOVirtual.DelayedCall(settings.suctionSeconds, () => catching = false, false).SetLink(gameObject);
    }

    // Deksel naar een hoek draaien. Alleen een nieuwe tween als de hoek echt verandert (niet elke frame).
    void SetLid(float angle)
    {
        if (Mathf.Approximately(angle, lidAngle)) return;
        lidAngle = angle;
        lidTween?.Kill();
        lidTween = lid.DOLocalRotateQuaternion(lidRest * Quaternion.AngleAxis(angle, hingeAxis), settings.trapLidSeconds)
            .SetLink(gameObject);
    }
}
