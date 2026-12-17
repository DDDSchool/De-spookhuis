using System.Collections.Generic;
using UnityEngine;

// Een spook is onzichtbaar tot je er met de paarse UV-zaklamp op schijnt.
// Zolang de bundel het raakt, wordt het langzaam zichtbaar; daarna vervaagt het weer langzaam.
// De gedachtebel (welk voorwerp het wil) komt en gaat mee.
// Staat er geen zaklamp in de scene (bijvoorbeeld een testscene), dan is het spook gewoon zichtbaar.
public class GhostReveal : MonoBehaviour
{
    // Alle spoken die nu aan staan. De zaklamp loopt deze lijst langs:
    // spoken worden pas bij de start gemaakt, dus je kunt ze niet vooraf in de zaklamp slepen.
    public static readonly List<GhostReveal> All = new();

    [SerializeField] Renderer card;      // het spook-plaatje
    [SerializeField] CanvasGroup bubble; // de gedachtebel
    [Tooltip("Het plaatje in de gedachtebel (wat het spook wil). Na de puzzel wordt dit de spookval.")]
    [SerializeField] UnityEngine.UI.Image bubblePicture;

    public float Visibility { get; private set; } // 0 = verborgen, 1 = helemaal zichtbaar
    public Vector3 Center => card.transform.position;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    GameSettings settings;
    MaterialPropertyBlock block;
    Color baseColor;
    BasicGhostPuzzleKit basicGhost;
    bool litThisFrame;
    bool needsLight = true;
    bool gaveHintAlready = false;
    bool appeared = false;  // V04: al een wolkje gehad bij het verschijnen?
    bool bubbleHidden = false; // puzzel opgelost: gedachtebel blijft weg
    float litAmount;        // V11: 0 = geen licht, 1 = vol in de bundel
    Vector3 cardRest;

    const float minVisibleToMakeHint = .5f;
    const float reactionSpeed = 4f; // hoe snel de reactie op de bundel opkomt en wegzakt

    void Awake()
    {
        settings = GameManager.config.settings;
        block = new MaterialPropertyBlock();
        baseColor = card.sharedMaterial.GetColor(BaseColorId);
        basicGhost = GetComponent<BasicGhostPuzzleKit>();
        cardRest = card.transform.localPosition;

        // Eén keer zoeken (niet elke frame). Ook zaklampen in een kamer die nu uit staat tellen mee.
        needsLight = FindAnyObjectByType<Flashlight>(FindObjectsInactive.Include) != null;
        Visibility = needsLight ? 0f : 1f;
        Apply();
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    // De zaklamp roept dit aan in elke frame dat het spook in de bundel staat.
    public void Light() => litThisFrame = true;

    // Puzzel opgelost: helemaal zichtbaar, zodat je het spook ziet wachten en de val erop kunt richten.
    // De reactie op de bundel (tint en trillen) gaat uit: het spook hoeft niet meer op de lamp te reageren.
    public void ShowFully()
    {
        needsLight = false;
        Visibility = 1f;
        litAmount = 0f;
        card.transform.localPosition = cardRest;
        Apply();
    }

    // Puzzel opgelost: het spook wil niets meer, dus de gedachtebel gaat weg.
    public void HideBubble()
    {
        bubbleHidden = true;
        if (bubble) bubble.alpha = 0f;
    }

    // Puzzel opgelost en het spook wacht op de val: de gedachtebel laat nu de spookval zien ("vang me!").
    // Andere dingen in de bel (zoals het getal van Giechel) gaan weg. Geen plaatje? Dan gaat de bel gewoon weg.
    public void ShowBubbleIcon(Sprite icon)
    {
        if (!icon || !bubblePicture || !bubble) { HideBubble(); return; }
        bubblePicture.sprite = icon;
        bubblePicture.gameObject.SetActive(true);
        ((RectTransform)bubblePicture.transform).anchoredPosition = Vector2.zero; // midden in de wolk (bij Giechel stond het opzij)
        foreach (TMPro.TMP_Text text in bubble.GetComponentsInChildren<TMPro.TMP_Text>(true)) text.gameObject.SetActive(false);
        bubbleHidden = false;
        Apply();
    }

    // LateUpdate: na de Update van de zaklamp, zodat Light() van deze frame al binnen is.
    void LateUpdate()
    {
        // Spoken zetten de vlag alleen AAN; de FearMeter leest hem en zet hem weer uit.
        // (Als elk spook hem ook uitzette, besliste bij 2 spoken het laatste spook.)
        if (!needsLight) return;
        if (Visibility != 0) GameManager.sawGhostThisFrame = true;

        //check or it can give a hint?
        if (!gaveHintAlready && Visibility >= minVisibleToMakeHint)
        {
            gaveHintAlready = true;
            basicGhost.PlayHint();
        }
        else if (gaveHintAlready && Visibility < minVisibleToMakeHint) gaveHintAlready = false;

        float speed = litThisFrame ? 1f / settings.ghostRevealSeconds : -1f / settings.ghostFadeSeconds;
        float nextLit = Mathf.MoveTowards(litAmount, litThisFrame ? 1f : 0f, reactionSpeed * Time.deltaTime);
        litThisFrame = false;

        // V11: in de bundel trilt het spook een beetje heen en weer.
        if (nextLit > 0f || litAmount > 0f)
        {
            float shake = Mathf.Sin(Time.time * settings.ghostShakeSpeed) * settings.ghostShakeSize * nextLit;
            card.transform.localPosition = cardRest + Vector3.right * shake;
        }

        float next = Mathf.Clamp01(Visibility + speed * Time.deltaTime);
        if (next == Visibility && nextLit == litAmount) return; // niets veranderd: niets te doen
        Visibility = next;
        litAmount = nextLit;
        Apply();
        PuffIfNeeded();
    }

    // V04: een wolkje als het spook half zichtbaar wordt, en nog een als het weer helemaal weg is.
    void PuffIfNeeded()
    {
        bool appearsNow = !appeared && Visibility >= minVisibleToMakeHint;
        bool goneNow = appeared && Visibility <= 0f;
        if (!appearsNow && !goneNow) return;
        appeared = appearsNow;
        Vfx.Play(GameManager.config.ghostPuffVfx, Center);
    }

    void Apply()
    {
        Color color = Color.Lerp(baseColor, baseColor * settings.ghostLitColor, litAmount);
        color.a = Mathf.Lerp(settings.ghostHiddenAlpha, baseColor.a, Visibility);

        card.GetPropertyBlock(block);
        block.SetColor(BaseColorId, color);
        card.SetPropertyBlock(block);
        card.enabled = color.a > 0.001f; // helemaal weg: niet tekenen (scheelt werk op de Quest)

        if (bubble) bubble.alpha = bubbleHidden ? 0f : Visibility;
    }
}
