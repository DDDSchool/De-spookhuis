using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Startmenu (Spelen, Comfort-instellingen, Stoppen) en pauzemenu (Hervatten, Instellingen, Naar hoofdmenu),
// zoals in GAME_DESIGN §8. Alle panelen hangen in de wereld en bedien je met de controller-ray.
// - Het startmenu hangt vast in de gang, voor het startpunt.
// - Het pauzemenu open je met de menuknop van de linker controller (in de editor: Escape);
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

    InputAction menuButton;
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

        // Menuknop op de linker controller (op de Quest de knop met de drie streepjes), Escape voor in de editor.
        menuButton = new InputAction("Pauze", InputActionType.Button);
        menuButton.AddBinding("<XRController>{LeftHand}/{MenuButton}");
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
    }

    void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    #endregion

    #region Pauzemenu
    void OnMenuButton(InputAction.CallbackContext context)
    {
        // Niet tijdens het startmenu, het eindpaneel of een kamerwissel.
        if (startPanel.activeSelf || GameManager.gameOver || GameManager.switching) return;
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
