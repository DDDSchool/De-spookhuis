using TMPro;
using UnityEngine;

// De stijl van alle UI op één plek: kleuren, vormen en lettertypes (Data/UiStyle.asset).
// Speels en rond (dikke randen, glimmende pilknoppen, een lint achter de titel), in onze eigen spookkleuren.
// Pas je hier iets aan, kies dan in Unity het menu "Spookhuis > UI-stijl toepassen": dan krijgen alle panelen de nieuwe stijl.
[CreateAssetMenu(fileName = "UiStyle", menuName = "Spookhuis/UI-stijl")]
public class UiStyle : ScriptableObject
{
    [Header("Vormen (witte plaatjes die we inkleuren)")]
    [Tooltip("Pil: helemaal ronde uiteinden. Voor knoppen, het lint en balken.")]
    public Sprite pill;
    [Tooltip("Vlak met grote ronde hoeken. Voor panelen.")]
    public Sprite panel;
    [Tooltip("Glans: wit bovenin, naar onder doorzichtig. Ligt over knoppen en het lint.")]
    public Sprite gloss;
    [Tooltip("Wit vinkje voor de schakelaars (het vinkje van Unity zelf is grijs en wordt dan te donker).")]
    public Sprite check;
    [Tooltip("Alleen een rand (ring) met ronde hoeken. Voor het doorzichtige hologram: een Outline zou het ondoorzichtig maken.")]
    public Sprite ring;

    [Header("Lettertypes")]
    public TMP_FontAsset titleFont;      // Cinzel Black
    public Material titleMaterial;       // met dikke donkere rand en schaduw
    public TMP_FontAsset buttonFont;     // Nunito Black
    public Material buttonMaterial;      // met dikke donkere rand en schaduw
    public TMP_FontAsset bodyFont;       // Nunito (SemiBold)

    [Header("Paneel")]
    [Tooltip("Houd dit helemaal ondoorzichtig (alpha 1): anders schijnt de lichte rand erdoor als een rechthoek.")]
    public Color panelFill = new(0.141f, 0.090f, 0.200f, 1f);      // middernachtpaars
    public Color panelRim = new(0.949f, 0.902f, 0.800f, 1f);       // bot-wit
    [Tooltip("Dikte van de rand van een paneel, in canvas-eenheden.")]
    public float panelRimWidth = 12f;
    [Tooltip("Straal van de hoeken van een paneel, in canvas-eenheden.")]
    public float panelCornerRadius = 56f;

    [Header("Lint achter de titel")]
    public Color ribbonFill = new(0.941f, 0.541f, 0.141f, 1f);     // pompoen-oranje
    public Color ribbonRim = new(0.353f, 0.141f, 0.063f, 1f);

    [Header("Knoppen")]
    [Tooltip("Hoofdknoppen: Spelen, Hervatten, Opnieuw.")]
    public Color primaryFill = new(0.941f, 0.541f, 0.141f, 1f);
    public Color primaryRim = new(0.420f, 0.165f, 0.047f, 1f);
    [Tooltip("Instellingen.")]
    public Color settingsFill = new(0.247f, 0.776f, 0.627f, 1f);   // spook-mint
    public Color settingsRim = new(0.082f, 0.369f, 0.298f, 1f);
    [Tooltip("Weggaan: Stoppen, Naar hoofdmenu, Terug.")]
    public Color leaveFill = new(0.541f, 0.388f, 0.788f, 1f);      // spookpaars
    public Color leaveRim = new(0.231f, 0.141f, 0.388f, 1f);
    [Tooltip("Dikte van de rand van een knop, in canvas-eenheden.")]
    public float buttonRimWidth = 8f;
    [Tooltip("Grootste lettergrootte op een knop. Alle knoppen in een menu krijgen zo dezelfde maat; te lange woorden worden kleiner.")]
    public float buttonTextSize = 48f;
    [Tooltip("Hoeveel groter de klikzone van een knop is dan de knop zelf (deel van de maat), zodat het veren de klik niet kwijtraakt.")]
    [Range(0f, 0.2f)] public float buttonHitPadding = 0.07f;
    [Range(0f, 1f)] public float glossAlpha = 0.35f;

    [Header("Tekst")]
    public Color titleText = new(1f, 0.965f, 0.878f, 1f);
    public Color buttonText = Color.white;
    public Color bodyText = new(0.949f, 0.902f, 0.800f, 1f);
    public Color hintText = new(0.949f, 0.902f, 0.800f, 0.65f);

    [Header("Schakelaars en schuif (comfort-paneel)")]
    public Color toggleBox = new(0.090f, 0.055f, 0.133f, 1f);
    public Color toggleCheck = new(0.247f, 0.776f, 0.627f, 1f);
    public Color sliderFill = new(0.247f, 0.776f, 0.627f, 1f);

    [Header("Hologram (horloge)")]
    public Color hologramFill = new(0.2f, 0.75f, 1f, 0.18f);
    public Color hologramRim = new(0.45f, 0.95f, 1f, 0.8f);

    [Header("Angstmeter (op de zaklamp)")]
    public Color meterTrack = new(0.090f, 0.055f, 0.133f, 1f);
}
