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

    // De keuzes van de speler blijven bewaard als de scene opnieuw laadt ("Opnieuw" of "Naar hoofdmenu").
    // Static: die waarden horen bij het spel, niet bij deze ene scene. Pas na de eerste keuze telt dit.
    static bool remembered;
    static bool savedSmoothMove, savedSnapTurn, savedVignette, savedSeated;
    static float savedVolume;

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
        if (Seated) SetSeated(true);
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
    }

    void LateUpdate()
    {
        // De XR Origin zet de camerahoogte opnieuw als je recentert (Meta-knop ingedrukt houden).
        // Zittend zetten we daarom elke frame de juiste hoogte terug; dat kost bijna niets.
        if (Seated) ApplyHeight();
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

        float target = baseHeight + (Seated ? settings.seatedExtraHeight : 0f);
        Transform cameraOffset = xrOrigin.CameraFloorOffsetObject.transform;
        Vector3 position = cameraOffset.localPosition;
        if (Mathf.Approximately(position.y, target)) return;
        position.y = target;
        cameraOffset.localPosition = position;
    }
}
