using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

// Zet de comfort-keuzes op de speler: teleport of vloeiend lopen, snap turn, vignet, zittend spelen en volume.
// De startwaarden komen uit GameSettings; het comfort-menu roept de Set-functies aan.
// In de XR Origin van het pathway is de linker stick voor lopen (of teleport)
// en de rechter stick voor draaien (snap of vloeiend) en teleport.
public class ComfortSettings : MonoBehaviour
{
    [SerializeField] GameSettings settings;
    [SerializeField] ControllerInputActionManager leftController;
    [SerializeField] ControllerInputActionManager rightController;
    [SerializeField] ContinuousMoveProvider moveProvider;
    [SerializeField] SnapTurnProvider snapTurnProvider;
    [Tooltip("De Mesh Renderer van de TunnelingVignette onder de camera.")]
    [SerializeField] Renderer vignette;
    [Tooltip("De XR Origin van de speler (nodig voor zittend spelen).")]
    [SerializeField] XROrigin xrOrigin;

    public bool SmoothMove { get; private set; }
    public bool VignetteOn { get; private set; }
    public bool Seated { get; private set; }
    public float Volume { get; private set; }
    public bool SnapTurn { get; private set; }
    // Extra hoogte (meter) uit "Hoogte vaststellen". Kan ook negatief zijn (een lange speler gaat dan wat omlaag).
    public float HeightOffset { get; private set; }

    // Vangnet voor een verkeerde vloerhoogte (zie CheckImpossibleHeight).
    float wrongHeightTime; // hoe lang je hoofd al op een onmogelijke hoogte zit
    bool netGaveUp;        // het vangnet kreeg het niet goed (grens in GameSettings): niet elke seconde opnieuw proberen

    // De keuzes van de speler blijven bewaard als de scene opnieuw laadt ("Opnieuw" of "Naar hoofdmenu").
    // Static: die waarden horen bij het spel, niet bij deze ene scene. Pas na de eerste keuze telt dit.
    static bool remembered;
    static bool savedSmoothMove, savedSnapTurn, savedVignette, savedSeated;
    static float savedVolume, savedHeightOffset;

    void Awake()
    {
        // Eerst alleen de keuzes onthouden, zodat het menu ze in Start al kan lezen.
        if (remembered)
        {
            SmoothMove = savedSmoothMove;
            SnapTurn = savedSnapTurn;
            VignetteOn = savedVignette;
            Seated = savedSeated;
            Volume = savedVolume;
            HeightOffset = savedHeightOffset;
        }
        else
        {
            SmoothMove = settings.smoothMoveAtStart;
            SnapTurn = settings.snapTurnAtStart;
            VignetteOn = settings.vignetteAtStart;
            Volume = Mathf.Min(settings.startVolume, settings.volumeCap);
        }
    }

    void Start()
    {
        moveProvider.moveSpeed = settings.moveSpeed;
        snapTurnProvider.turnAmount = settings.snapTurnDegrees;
        SetSmoothMove(SmoothMove);
        SetSnapTurn(SnapTurn);
        SetVignette(VignetteOn);
        SetVolume(Volume);
        ApplyHeight(); // zittend en/of een vastgestelde hoogte van de vorige keer
    }

    // Na elke Set: de keuze bewaren voor de volgende keer dat de scene laadt.
    void Remember()
    {
        remembered = true;
        savedSmoothMove = SmoothMove;
        savedSnapTurn = SnapTurn;
        savedVignette = VignetteOn;
        savedSeated = Seated;
        savedVolume = Volume;
        savedHeightOffset = HeightOffset;
    }

    void LateUpdate()
    {
        CheckImpossibleHeight();

        // De XR Origin zet de camerahoogte opnieuw als je recentert (Meta-knop ingedrukt houden).
        // Zittend of met een vastgestelde hoogte zetten we daarom elke frame de juiste hoogte terug; dat kost bijna niets.
        if (Seated || HeightOffset != 0f) ApplyHeight();
    }

    // Vangnet: zitten je ogen onder de vloer of veel te hoog, dan staat de vloer van de Quest verkeerd.
    // Onder de vloer krijgt het lichaam van de speler een negatieve lengte en zakt het door de vloer.
    // Bukken of onder een bed kijken telt niet: de grens ligt bij de vloer zelf (GameSettings: minEyeHeight).
    // Blijft het een tijdje zo (niet de eerste frames, als de bril nog opstart), dan stellen we de hoogte zelf vast.
    // Alleen tijdens het spelen: niet in de pauze, niet tijdens het wisselen van kamer en niet na het einde.
    void CheckImpossibleHeight()
    {
        Transform head = xrOrigin.Camera.transform;
        float eyesNow = head.position.y - xrOrigin.Origin.transform.position.y;
        bool tracking = head.localPosition != Vector3.zero; // nog precies 0: de bril geeft nog geen positie door
        bool playing = Time.timeScale > 0f && !GameManager.switching && !GameManager.gameOver;
        bool wrong = eyesNow < settings.minEyeHeight || eyesNow > settings.maxEyeHeight;
        wrongHeightTime = tracking && playing && wrong && !netGaveUp ? wrongHeightTime + Time.unscaledDeltaTime : 0f;
        if (wrongHeightTime < settings.wrongHeightSeconds) return;

        wrongHeightTime = 0f;
        float offsetBefore = HeightOffset;
        CalibrateHeight();
        float eyesAfter = eyesNow + (HeightOffset - offsetBefore);
        if (eyesAfter < settings.minEyeHeight || eyesAfter > settings.maxEyeHeight)
        {
            netGaveUp = true; // buiten de grenzen van heightOffsetMin/Max: "Hoogte vaststellen" probeert het weer
            return;
        }

        // Ben je al door de vloer gezakt, dan terug naar het startpunt van de kamer. Sta je nog op de vloer, dan niet:
        // dan blijf je gewoon staan waar je was.
        RoomManager room = GameManager.currentRoom;
        if (GameManager.player && room && room.spawn && transform.position.y < room.spawn.position.y - settings.sunkResetDepth)
            GameManager.player.TeleportTo(room.spawn);
    }

    // "Hoogte vaststellen": sta of zit zoals je wilt spelen en kijk recht vooruit, en druk op de knop.
    // Je ogen komen dan op een gewone staande hoogte (GameSettings: standingEyeHeight),
    // of je nu lang of klein bent, zit, of de vloer van je Quest niet helemaal klopt.
    public void CalibrateHeight()
    {
        netGaveUp = false; // een nieuwe poging: het vangnet mag weer
        float eyesNow = xrOrigin.Camera.transform.position.y - xrOrigin.Origin.transform.position.y;
        float wanted = HeightOffset + (settings.standingEyeHeight - eyesNow);
        HeightOffset = Mathf.Clamp(wanted, settings.heightOffsetMin, settings.heightOffsetMax);
        ApplyHeight();
        Remember();
    }

    public void SetSmoothMove(bool on)
    {
        SmoothMove = on;
        leftController.smoothMotionEnabled = on; // aan = linker stick loopt, uit = linker stick teleporteert
        Remember();
    }

    public void SetSnapTurn(bool on)
    {
        SnapTurn = on;
        rightController.smoothTurnEnabled = !on; // snap turn aan = vloeiend draaien uit (en andersom)
        Remember();
    }

    public void SetVignette(bool on)
    {
        // Alleen het beeld aan of uit: de vignet-controller blijft draaien, zodat hij blijft bijhouden of je loopt.
        VignetteOn = on;
        vignette.enabled = on;
        Remember();
    }

    public void SetSeated(bool seated)
    {
        Seated = seated;
        ApplyHeight();
        Remember();
    }

    public void SetVolume(float volume)
    {
        Volume = Mathf.Min(volume, settings.volumeCap); // nooit boven het volumeplafond
        AudioListener.volume = Volume;
        Remember();
    }

    void ApplyHeight()
    {
        // Zelfde regel als de XR Origin: op de vloer (de Quest) is de basis 0, anders de standaard camerahoogte
        // (ook in de editor zonder bril). Zittend komt daar een stukje bij, zodat je even hoog kijkt als staand.
        bool onFloor = xrOrigin.CurrentTrackingOriginMode == TrackingOriginModeFlags.Floor;
        float baseHeight = onFloor ? 0f : xrOrigin.CameraYOffset;

        float target = baseHeight + (Seated ? settings.seatedExtraHeight : 0f) + HeightOffset;
        Transform cameraOffset = xrOrigin.CameraFloorOffsetObject.transform;
        Vector3 position = cameraOffset.localPosition;
        if (Mathf.Approximately(position.y, target)) return;
        position.y = target;
        cameraOffset.localPosition = position;
    }
}
