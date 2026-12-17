using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Startmenu (Spelen, Comfort-instellingen, Hoogte vaststellen, Stoppen) en pauzemenu (Hervatten, Instellingen, Naar hoofdmenu).
// Alle panelen hangen in de wereld en bedien je met de controller-ray.
// - Het startmenu hangt vast in de gang, voor het startpunt.
// - Het pauzemenu open je met de menuknop of de Y-knop van de linker controller (in de editor: Escape);
//   het verschijnt één keer voor je hoofd en zet de tijd stil.
// - Instellingen haalt Viktors comfortpaneel naar de plek van het menu, met een knop Terug eronder.
public class GameMenu : MonoBehaviour
{
    [Header("Panelen")]
    [SerializeField] GameObject startPanel;
    [SerializeField] GameObject pausePanel;
    [Tooltip("Het comfortpaneel in de scene (ComfortPanel).")]
    [SerializeField] GameObject comfortPanel;
    [Tooltip("Kleine knop 'Terug' die onder het comfortpaneel verschijnt.")]
    [SerializeField] GameObject backPanel;

    [Header("Knoppen startmenu")]
    [SerializeField] Button playButton;
    [SerializeField] Button startSettingsButton;
    [SerializeField] Button quitButton;

    [Header("Knoppen pauzemenu")]
    [SerializeField] Button resumeButton;
    [SerializeField] Button pauseSettingsButton;
    [SerializeField] Button mainMenuButton;

    [Header("Terug")]
    [SerializeField] Button backButton;

    [Header("Hoogte vaststellen")]
    [Tooltip("Leeg laten: dan maakt het menu zelf een knop, als kopie van 'Comfort-instellingen', boven 'Stoppen'.")]
    [SerializeField] Button heightButton;
    [Tooltip("De ComfortSettings op de speler. Leeg = zelf opzoeken.")]
    [SerializeField] ComfortSettings comfort;
    [SerializeField] string heightLabel = "Hoogte vaststellen";
    [SerializeField] string heightDoneLabel = "Hoogte staat goed!";

    InputAction menuButton;
    TMP_Text heightButtonText;
    Tween heightLabelReset;
    bool paused;
    GameObject panelBeforeSettings;
    Vector3 comfortHomePosition;
    Quaternion comfortHomeRotation;

    void Awake()
    {
        playButton.onClick.AddListener(Play);
        startSettingsButton.onClick.AddListener(() => OpenSettings(startPanel));
        quitButton.onClick.AddListener(Quit);
        resumeButton.onClick.AddListener(Resume);
        pauseSettingsButton.onClick.AddListener(() => OpenSettings(pausePanel));
        mainMenuButton.onClick.AddListener(GameManager.RestartToMainMenu);
        backButton.onClick.AddListener(CloseSettings);

        // Al in Awake (vóór de Start van de deuren): zolang het startmenu openstaat, blijven de deuren dicht.
        GameManager.inStartMenu = GameManager.showStartMenu;

        if (!comfort) comfort = FindAnyObjectByType<ComfortSettings>(); // één keer, bij het laden
        if (!heightButton) heightButton = MakeHeightButton();
        heightButtonText = heightButton.GetComponentInChildren<TMP_Text>(true);
        heightButtonText.text = heightLabel;
        heightButton.onClick.AddListener(SetHeight);

        // Menuknop op de linker controller (op de Quest de knop met de drie streepjes), Escape voor in de editor.
        // Op PC-VR via SteamVR opent die menuknop het Steam-menu en krijgt het spel hem niet,
        // daarom ook de Y-knop (de bovenste knop van de linker controller; nergens anders in gebruik).
        menuButton = new InputAction("Pauze", InputActionType.Button);
        menuButton.AddBinding("<XRController>{LeftHand}/{MenuButton}");
        menuButton.AddBinding("<XRController>{LeftHand}/{SecondaryButton}");
        menuButton.AddBinding("<Keyboard>/escape");

        if (comfortPanel)
        {
            comfortHomePosition = comfortPanel.transform.position;
            comfortHomeRotation = comfortPanel.transform.rotation;
        }
    }

    void OnEnable()
    {
        menuButton.performed += OnMenuButton;
        menuButton.Enable();
    }

    void OnDisable()
    {
        menuButton.performed -= OnMenuButton;
        menuButton.Disable();
        if (paused) Time.timeScale = 1f; // nooit stil blijven staan als dit object verdwijnt
    }

    void Start()
    {
        pausePanel.SetActive(false);
        backPanel.SetActive(false);
        startPanel.SetActive(GameManager.showStartMenu);
    }

    #region Startmenu
    void Play()
    {
        startPanel.SetActive(false);
        GameManager.inStartMenu = false; // nu pas mogen de deuren open (als je de zaklamp bij je hebt)
        GameManager.DoorsMayChange();
    }

    void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    // Sta of zit zoals je wilt spelen, kijk recht vooruit en druk: je ogen komen op een gewone staande hoogte.
    void SetHeight()
    {
        if (!comfort) return;
        comfort.CalibrateHeight();

        // Even laten zien dat het gelukt is, daarna weer de gewone tekst (echte tijd: werkt ook in pauze).
        heightButtonText.text = heightDoneLabel;
        heightLabelReset?.Kill();
        heightLabelReset = DOVirtual.DelayedCall(GameManager.config.settings.uiConfirmSeconds,
            () => heightButtonText.text = heightLabel, true).SetLink(gameObject);
    }

    // Geen eigen knop in het prefab? Dan een kopie van "Comfort-instellingen" (zelfde stijl en kleur) op de plek van
    // "Stoppen", en "Stoppen" schuift één plek omlaag. Zo past de knop in het menu zonder het prefab aan te passen.
    Button MakeHeightButton()
    {
        const float fourButtonSpacing = 0.9f; // vier knoppen: iets dichter op elkaar, zodat ze in het paneel passen

        Button copy = Instantiate(startSettingsButton, startSettingsButton.transform.parent);
        copy.name = "Hoogte vaststellen";
        RectTransform playRect = (RectTransform)playButton.transform;
        RectTransform settingsRect = (RectTransform)startSettingsButton.transform;
        RectTransform quitRect = (RectTransform)quitButton.transform;
        RectTransform copyRect = (RectTransform)copy.transform;

        Vector2 first = playRect.anchoredPosition;
        Vector2 step = (settingsRect.anchoredPosition - first) * fourButtonSpacing; // afstand tussen twee knoppen
        settingsRect.anchoredPosition = first + step;
        copyRect.anchoredPosition = first + step * 2f;
        quitRect.anchoredPosition = first + step * 3f;
        copy.transform.SetSiblingIndex(quitButton.transform.GetSiblingIndex());
        return copy;
    }
    #endregion

    #region Pauzemenu
    void OnMenuButton(InputAction.CallbackContext context)
    {
        // Niet tijdens het startmenu (ook niet als je daar in de comfort-instellingen zit), het eindpaneel of een kamerwissel.
        if (GameManager.inStartMenu || GameManager.gameOver || GameManager.switching) return;
        if (paused) Resume();
        else Pause();
    }

    void Pause()
    {
        paused = true;
        Time.timeScale = 0f; // angstmeter, hints en spoken staan stil
        PanelPlacement.InFrontOfHead(pausePanel.transform);
        pausePanel.SetActive(true);
    }

    void Resume()
    {
        if (backPanel.activeSelf) CloseSettings();
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }
    #endregion

    #region Instellingen
    // Het comfortpaneel komt op de plek van het menu waar je vandaan kwam; rechts ernaast de knop Terug.
    // (Ernaast en niet eronder: het comfortpaneel is hoog, eronder zou je moeten bukken.)
    void OpenSettings(GameObject fromPanel)
    {
        if (!comfortPanel) return;
        panelBeforeSettings = fromPanel;
        Transform from = fromPanel.transform;
        comfortPanel.transform.SetPositionAndRotation(from.position, from.rotation);
        comfortPanel.SetActive(true);

        RectTransform comfortRect = (RectTransform)comfortPanel.transform;
        float halfWidth = comfortRect.rect.width * comfortRect.lossyScale.x * 0.5f;
        RectTransform backRect = (RectTransform)backPanel.transform;
        float backHalfWidth = backRect.rect.width * backRect.lossyScale.x * 0.5f;
        backPanel.transform.SetPositionAndRotation(from.position + from.right * (halfWidth + backHalfWidth + 0.05f), from.rotation);
        backPanel.SetActive(true);
        fromPanel.SetActive(false);
    }

    void CloseSettings()
    {
        comfortPanel.transform.SetPositionAndRotation(comfortHomePosition, comfortHomeRotation);
        backPanel.SetActive(false);
        if (panelBeforeSettings) panelBeforeSettings.SetActive(true);
    }
    #endregion
}
