using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Het horloge om je linkerpols. Op het schermpje zie je hoeveel spoken je hebt (bijvoorbeeld 4/6).
// Tik erop met je rechterhand (Poke Interactor + XR Poke Filter, zoals een knop in het pathway):
// dan verschijnt er een klein hologram met een spook-icoon per spook (vol = gevangen),
// "x / y gevangen" en de kamer waar je nu bent. Tik nog eens, of wacht even, en het gaat weer weg.
// Alleen de "Horloge Poke" op de rechtercontroller zit op de interaction layer "Horloge", dus je linkerhand tikt niet
// per ongeluk. Die poke zit niet in de Interaction Group van de hand: zo kun je ook tikken als je de zaklamp vasthoudt.
// Het horloge werkt ook in het pauzemenu (daarom echte tijd: Time.unscaledTime).
public class Watch : MonoBehaviour
{
    const float closedScale = 0.8f; // dicht is het hologram iets kleiner; bij openen groeit het naar 1

    [Tooltip("Het scherm (XR Simple Interactable + XR Poke Filter). Zijn pivot ligt net onder het scherm: " +
             "de Poke Filter meet vanaf de pivot hoe ver je drukt, dus 1 cm indrukken is genoeg.")]
    [SerializeField] XRSimpleInteractable button;
    [Tooltip("Tekstje op het scherm van het horloge.")]
    [SerializeField] TMP_Text faceText;
    [Tooltip("Het hologram: een world-space canvas boven het scherm.")]
    [SerializeField] CanvasGroup hologram;
    [Tooltip("Eén icoon per spook, van links naar rechts.")]
    [SerializeField] Image[] ghostIcons;
    [SerializeField] TMP_Text countText;
    [SerializeField] TMP_Text roomText;
    [SerializeField] Color caughtColor = new(0.75f, 0.97f, 1f, 1f);
    [SerializeField] Color notCaughtColor = new(0.75f, 0.97f, 1f, 0.2f);

    GameSettings settings;
    Transform head;
    Vector3 hologramScale;
    Tween fade;
    float hideAt;
    bool open;

    // Wat er nu op het horloge staat; alleen bijwerken als er iets verandert (geen tekst per frame).
    int shownCaught = -1;
    int shownTotal = -1;
    RoomManager shownRoom;

    void Awake()
    {
        settings = GameManager.config.settings;
        // Het hologram houdt zijn eigen maat, ook als het horloge zelf kleiner of groter gezet is.
        hologramScale = hologram.transform.localScale / transform.lossyScale.x;
        hologram.transform.localScale = hologramScale * closedScale;
        hologram.alpha = 0f;
        hologram.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        button.selectEntered.AddListener(OnTapped);

        // Je eigen lichaam (de Character Controller van de speler) mag niet tegen je horloge botsen.
        // In OnEnable: de controller (en dus het horloge) kan uit en weer aan gaan.
        CharacterController body = GetComponentInParent<CharacterController>();
        if (body)
            foreach (Collider screen in button.colliders) Physics.IgnoreCollision(screen, body);
    }

    void OnDisable() => button.selectEntered.RemoveListener(OnTapped);

    void Start()
    {
        Camera cam = Camera.main; // één keer zoeken, niet elke frame
        if (cam) head = cam.transform;
    }

    void Update()
    {
        // De spoken worden pas na het laden verdeeld; daarom kijken we gewoon of er iets veranderd is.
        int caught = GameManager.totaleGhostCaught;
        int total = GameManager.TotalGhosts();
        RoomManager room = GameManager.currentRoom;
        if (caught != shownCaught || total != shownTotal || room != shownRoom) Refresh(caught, total, room);

        if (open && Time.unscaledTime >= hideAt) Hide();
    }

    // Het hologram zweeft recht boven het scherm en draait naar je toe, zodat je het altijd recht leest.
    void LateUpdate()
    {
        if (!open || !head) return;
        Transform panel = hologram.transform;
        panel.position = faceText.transform.position + Vector3.up * settings.watchHologramHeight;
        panel.rotation = Quaternion.LookRotation(panel.position - head.position, Vector3.up);
    }

    void OnTapped(SelectEnterEventArgs args)
    {
        if (open) Hide();
        else Show();
    }

    void Refresh(int caught, int total, RoomManager room)
    {
        shownCaught = caught;
        shownTotal = total;
        shownRoom = room;

        faceText.text = caught + "/" + total;
        countText.text = caught + " / " + total + " gevangen";
        roomText.text = room ? room.name : "";
        for (int i = 0; i < ghostIcons.Length; i++)
        {
            ghostIcons[i].gameObject.SetActive(i < total);
            ghostIcons[i].color = i < caught ? caughtColor : notCaughtColor;
        }
    }

    void Show()
    {
        open = true;
        hideAt = Time.unscaledTime + settings.watchHologramSeconds;
        hologram.gameObject.SetActive(true);
        FadeTo(1f, 1f);
    }

    void Hide()
    {
        open = false;
        FadeTo(0f, closedScale).OnComplete(() => hologram.gameObject.SetActive(false));
    }

    // Zacht in- en uitfaden en een beetje groeien of krimpen; geen flikkeren (comfort).
    Tween FadeTo(float alpha, float scale)
    {
        fade?.Kill();
        float seconds = settings.watchHologramFadeSeconds;
        fade = DOTween.Sequence()
            .Join(DOTween.To(() => hologram.alpha, a => hologram.alpha = a, alpha, seconds))
            .Join(hologram.transform.DOScale(hologramScale * scale, seconds))
            .SetUpdate(true) // echte tijd: werkt ook als het spel op pauze staat
            .SetLink(gameObject);
        return fade;
    }
}
