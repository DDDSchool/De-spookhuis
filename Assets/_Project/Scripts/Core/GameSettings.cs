using UnityEngine;

// Alle instelbare getallen van de game staan op één plek: Data/GameSettings.asset.
// Ontwerpers passen ze daar aan zonder code; na playtests stellen we ze bij.
// Elk systeem krijgt hier zijn eigen kopje. Scripts lezen hun waarde hier, nooit een los getal in de code.
// "Voorlopig" = nog niet afgesproken met het team; stel bij na playtests (kaart D04).
[CreateAssetMenu(fileName = "GameSettings", menuName = "Spookhuis/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Header("Beweging en comfort")]
    [Tooltip("Uit = teleport (de standaard, want dat voorkomt misselijkheid). Aan = vloeiend lopen met de linker stick.")]
    public bool smoothMoveAtStart = false;

    [Tooltip("Aan = draaien in stappen met de rechter stick (de standaard, want dat voorkomt misselijkheid). Uit = vloeiend draaien.")]
    public bool snapTurnAtStart = true;

    [Tooltip("Vignet bij vloeiend lopen: de randen van het beeld worden donker zolang je loopt.")]
    public bool vignetteAtStart = true;

    [Tooltip("Loopsnelheid bij vloeiend lopen, in meter per seconde. Startwaarde = standaard van de XR Interaction Toolkit.")]
    [Range(0.5f, 4f)] public float moveSpeed = 2.5f;

    [Tooltip("Hoeveel graden je draait per snap turn. Startwaarde = standaard van de XR Interaction Toolkit.")]
    [Range(15f, 90f)] public float snapTurnDegrees = 45f;

    [Tooltip("Zittend spelen: hoeveel meter de camera hoger komt, zodat je even hoog kijkt als staand. Voorlopig.")]
    [Range(0f, 0.8f)] public float seatedExtraHeight = 0.4f;

    [Tooltip("'Hoogte vaststellen' zet je ogen op deze hoogte boven de vloer (meter). 1,6 = een gemiddelde staande volwassene.")]
    [Range(1.2f, 1.9f)] public float standingEyeHeight = 1.6f;

    [Tooltip("Hoeveel 'Hoogte vaststellen' je hoogstens omlaag mag zetten (meter, negatief). Even ver als omhoog, " +
             "zodat ook een Quest waarvan de vloer veel te laag staat goed komt.")]
    [Range(-3f, 0f)] public float heightOffsetMin = -2.5f;

    [Tooltip("Hoeveel 'Hoogte vaststellen' je hoogstens omhoog mag zetten (meter). Genoeg voor zittend spelen, een kind, of een Quest waarvan de vloer flink verkeerd staat.")]
    [Range(0f, 3f)] public float heightOffsetMax = 2.5f;

    [Tooltip("Vangnet: zakken je ogen onder deze hoogte boven de vloer (meter), dan stelt het spel de hoogte zelf vast. " +
             "0 = onder de vloer: dat kan alleen als de vloer van de Quest verkeerd staat. Niet hoger zetten: wie bukt of onder een bed kijkt, komt ook laag.")]
    [Range(-0.5f, 0.3f)] public float minEyeHeight = 0f;

    [Tooltip("Vangnet: komen je ogen boven deze hoogte (meter), dan stelt het spel de hoogte ook zelf vast. Hoger dan een lange speler die zittend speelt.")]
    [Range(2.2f, 4f)] public float maxEyeHeight = 2.6f;

    [Tooltip("Vangnet: grijpt het in en sta je al zoveel meter onder het startpunt van je kamer (deels door de vloer gezakt), dan zet het spel je terug op het startpunt. Sta je nog op de vloer, dan blijf je waar je bent.")]
    [Range(0.1f, 2f)] public float sunkResetDepth = 0.3f;

    [Tooltip("Zo lang (seconden) moet de hoogte onmogelijk blijven voordat het vangnet ingrijpt. Niet 0: bij het opstarten geeft de bril een paar frames een rare hoogte.")]
    [Range(0.2f, 5f)] public float wrongHeightSeconds = 1f;

    [Tooltip("Vangnet: zak je zoveel meter onder het startpunt van je kamer (door de vloer gevallen), dan zet het spel je terug op het startpunt.")]
    [Range(1f, 50f)] public float fallResetDepth = 5f;

    [Tooltip("Hoe lang (seconden) een knop even 'Klaar!' laat zien, bijvoorbeeld na Hoogte vaststellen.")]
    [Range(0.5f, 4f)] public float uiConfirmSeconds = 1.5f;

    [Header("Geluid")]
    [Tooltip("Volumeplafond (0 tot 1): het volume komt nooit hoger, ook niet als de speler de schuif helemaal opendraait. Voorlopig.")]
    [Range(0.1f, 1f)] public float volumeCap = 0.8f;

    [Tooltip("Volume bij de start (0 tot 1). Wordt nooit hoger dan het plafond.")]
    [Range(0f, 1f)] public float startVolume = 0.7f;

    [Header("Voorwerpen")]
    [Tooltip("Na hoeveel seconden een losgelaten voorwerp terug op zijn plek ligt (een paar seconden, zodat een puzzel nooit mislukt). Voorlopig.")]
    [Range(1f, 15f)] public float returnDelay = 5f;

    [Tooltip("Vanaf hoeveel meter van zijn plek een voorwerp als 'weg' telt en de terug-timer begint. Voorlopig.")]
    [Range(0.01f, 0.5f)] public float returnMovedDistance = 0.1f;

    [Header("Zaklamp")]
    [Tooltip("Breedte van de lichtbundel in graden. Startwaarde 25.")]
    [Range(5f, 60f)] public float beamAngle = 25f;

    [Tooltip("Hoe ver de lichtbundel reikt, in meter. Voorlopig.")]
    [Range(1f, 20f)] public float beamRange = 6f;

    [Header("Spook zichtbaar maken (UV-zaklamp)")]
    [Tooltip("Hoeveel seconden je met de UV-zaklamp op een spook moet schijnen tot het helemaal zichtbaar is. Voorlopig.")]
    [Range(0.2f, 10f)] public float ghostRevealSeconds = 2f;

    [Tooltip("Hoeveel seconden een spook nodig heeft om weer te verdwijnen als er geen UV-licht meer op valt. Voorlopig.")]
    [Range(0.2f, 20f)] public float ghostFadeSeconds = 4f;

    [Tooltip("Hoe zichtbaar een spook is zonder UV-licht (0 = onzichtbaar, 1 = helemaal). Iets boven 0 geeft een vage glinstering als hint.")]
    [Range(0f, 1f)] public float ghostHiddenAlpha = 0f;

    [Header("Angstmeter")]
    [Tooltip("Bij deze waarde is de meter vol: game-over.")]
    [Range(10f, 500f)] public float fearMax = 100f;

    [Tooltip("Hoeveel de angst per seconde stijgt zolang er in je kamer nog een spook los is. Bij 2 en max 100 heb je 50 seconden. Voorlopig.")]
    [Range(0f, 20f)] public float fearPerSecond = 2f;

    [Tooltip("Hoeveel de angst zakt als je een spook vangt. Voorlopig.")]
    [Range(0f, 100f)] public float fearPerCatch = 15f;

    [Header("Vangen (feedback)")]
    [Tooltip("Hoe lang het bericht 'Gevangen!' blijft staan na een vangst, in seconden.")]
    [Range(0.5f, 4f)] public float catchMessageSeconds = 1.5f;

    [Tooltip("Hoe sterk beide controllers trillen bij een vangst (0 tot 1).")]
    [Range(0f, 1f)] public float catchHapticStrength = 0.6f;

    [Tooltip("Hoe lang beide controllers trillen bij een vangst, in seconden.")]
    [Range(0.05f, 1f)] public float catchHapticSeconds = 0.3f;

    [Header("Spoken zweven")]
    [Tooltip("Zweven spoken af en toe naar een andere vrije spookplek in hun kamer? Alleen als je ze niet ziet en de puzzel nog niet klaar is.")]
    public bool ghostsWander = true;

    [Tooltip("Minstens zoveel seconden blijft een spook op een plek zitten.")]
    [Range(5f, 120f)] public float ghostWanderMinSeconds = 25f;

    [Tooltip("Hoogstens zoveel seconden blijft een spook op een plek zitten.")]
    [Range(5f, 180f)] public float ghostWanderMaxSeconds = 45f;

    [Tooltip("Hoe snel een spook naar zijn nieuwe plek zweeft, in meter per seconde. Langzaam = spookachtig, niet eng.")]
    [Range(0.05f, 2f)] public float ghostWanderSpeed = 0.3f;

    [Header("Riem")]
    [Tooltip("Hoeveel meter de riem onder je ogen hangt (als je recht vooruit kijkt). Werkt ook zittend, omdat de camera dan mee omhoog gaat. Voorlopig.")]
    [Range(0.3f, 1f)] public float beltBelowHead = 0.65f;

    [Tooltip("Hoeveel meter de riem achter je ogen hangt (als je recht vooruit kijkt; je ogen zitten voor je nek). Voorlopig.")]
    [Range(0f, 0.3f)] public float beltBackOffset = 0.1f;

    [Tooltip("Waar je nek zit, gezien vanaf je ogen: zoveel meter lager. Je hoofd draait om je nek, dus als je omlaag kijkt, " +
             "blijft de riem op zijn plek in plaats van mee naar voren te schuiven.")]
    [Range(0f, 0.2f)] public float neckBelowEyes = 0.1f;

    [Tooltip("Waar je nek zit, gezien vanaf je ogen: zoveel meter naar achteren.")]
    [Range(0f, 0.2f)] public float neckBehindEyes = 0.08f;

    [Tooltip("Pas als je hoofd verder dan dit (graden) opzij kijkt, draait de riem mee. Zo blijven de houders stil als je even opzij kijkt.")]
    [Range(0f, 90f)] public float beltYawDeadZone = 40f;

    [Tooltip("Hoe snel de riem met je mee draait, in graden per seconde.")]
    [Range(30f, 720f)] public float beltYawFollowSpeed = 180f;

    [Header("Spookval")]
    [Tooltip("Hoe nauwkeurig je de val op het spook moet richten: de hoek (graden) tussen de opening en het spook.")]
    [Range(5f, 60f)] public float trapAimAngle = 30f;

    [Tooltip("Tot hoeveel meter van het spook de val werkt.")]
    [Range(0.5f, 6f)] public float trapRange = 3f;

    [Tooltip("Hoeveel meter vóór het spook de 'staat er iets tussen'-check stopt. Zo blokkeert een kast of muur vlak achter het spook-plaatje niet.")]
    [Range(0f, 1f)] public float trapSightMargin = 0.3f;

    [Tooltip("Hoe lang (seconden) je de val op het spook moet houden voordat het erin gezogen wordt.")]
    [Range(0f, 3f)] public float trapAimSeconds = 0.5f;

    [Tooltip("Hoe ver het deksel opengaat als een spook klaar is om gevangen te worden (graden). Zo zie je dat de val wil.")]
    [Range(0f, 90f)] public float trapLidReadyAngle = 25f;

    [Tooltip("Hoe ver het deksel opengaat tijdens het richten en zuigen (graden).")]
    [Range(30f, 150f)] public float trapLidOpenAngle = 100f;

    [Tooltip("Hoe lang het deksel erover doet om open of dicht te gaan (seconden).")]
    [Range(0.05f, 1f)] public float trapLidSeconds = 0.25f;

    [Tooltip("Hoe hard de controllers trillen als een spook op de val gaat wachten (beide handen) en als je het goed richt (de hand met de val). 0 tot 1.")]
    [Range(0f, 1f)] public float trapHapticStrength = 0.25f;

    [Tooltip("Hoe lang dat trillen duurt, in seconden.")]
    [Range(0.05f, 1f)] public float trapHapticSeconds = 0.2f;

    [Header("Horloge")]
    [Tooltip("Hoe lang (seconden) het hologram boven het horloge blijft staan na een tik. Tik nog eens om het eerder weg te halen.")]
    [Range(2f, 20f)] public float watchHologramSeconds = 6f;

    [Tooltip("Hoe snel het hologram verschijnt en verdwijnt (seconden).")]
    [Range(0.05f, 0.6f)] public float watchHologramFadeSeconds = 0.2f;

    [Tooltip("Hoeveel meter het hologram boven het scherm van het horloge zweeft (recht omhoog, hoe je je pols ook draait).")]
    [Range(0.03f, 0.3f)] public float watchHologramHeight = 0.1f;

    [Header("UI (gevoel van knoppen en panelen)")]
    [Tooltip("Hoeveel groter een knop wordt als je hem aanwijst (1 = niet).")]
    [Range(1f, 1.2f)] public float uiHoverScale = 1.06f;

    [Tooltip("Hoeveel kleiner een knop even wordt als je erop drukt (1 = niet).")]
    [Range(0.8f, 1f)] public float uiPressScale = 0.94f;

    [Tooltip("Hoe snel een knop veert, in seconden.")]
    [Range(0.05f, 0.5f)] public float uiBounceSeconds = 0.15f;

    [Tooltip("Met welke maat een paneel begint als het opengaat (1 = geen pop).")]
    [Range(0.5f, 1f)] public float uiPopFromScale = 0.85f;

    [Tooltip("Hoe lang het openpoppen van een paneel duurt, in seconden.")]
    [Range(0.05f, 0.6f)] public float uiPopSeconds = 0.25f;

    [Header("Einde (gewonnen of game-over)")]
    [Tooltip("Hoeveel seconden na de laatste vangst het 'Gevangen!'-paneel verschijnt, zodat je het spook nog ziet wegvliegen.")]
    [Range(0f, 6f)] public float winPanelDelay = 2f;

    [Tooltip("Hoe ver het eindpaneel voor je hoofd verschijnt, in meter.")]
    [Range(0.8f, 3f)] public float endPanelDistance = 1.5f;

    [Tooltip("Staat er een muur dichterbij, dan komt het paneel zoveel meter vóór die muur.")]
    [Range(0.02f, 0.5f)] public float endPanelWallGap = 0.1f;

    [Tooltip("Dichterbij dan dit komt het paneel nooit, ook niet als je met je neus tegen een muur staat.")]
    [Range(0.3f, 1f)] public float endPanelMinDistance = 0.5f;

    [Header("Trillen (haptiek)")]
    [Tooltip("Binnen deze afstand in meter trilt de linker controller als er een spook dichtbij is. Voorlopig.")]
    [Range(0.5f, 10f)] public float nearbyRadius = 3f;

    [Tooltip("Hoe sterk de controller trilt als het spook er vlak naast is (0 tot 1). Voorlopig.")]
    [Range(0f, 1f)] public float nearbyMaxStrength = 0.5f;

    [Tooltip("Om de hoeveel seconden een nieuwe tril-puls komt.")]
    [Range(0.05f, 1f)] public float nearbyPulseInterval = 0.25f;

    [Header("Puzzels")]
    [Tooltip("Laken: hoeveel meter je het laken van het spook af moet trekken.")]
    [Range(0.2f, 1.5f)] public float sheetPullDistance = 0.5f;

    [Tooltip("Fluisteraar: hoe hard de muziek van de radio speelt (0 tot 1). Zachtjes: het is achtergrond, en het volumeplafond komt er nog bovenop.")]
    [Range(0f, 1f)] public float radioMusicVolume = 0.3f;

    [Header("VFX (placeholders)")]
    [Tooltip("Zuig-effect: hoeveel seconden een gevangen spook in de spookval vliegt (zonder val, zoals in testscenes: naar je borst). " +
             "Zo lang kan de val ook geen tweede spook vangen. Korter dan winPanelDelay, anders komt het eindpaneel te vroeg.")]
    [Range(0.3f, 3f)] public float suctionSeconds = 1.2f;

    [Tooltip("Zuig-effect zonder spookval: hoeveel meter je borst onder je hoofd zit.")]
    [Range(0.2f, 0.8f)] public float torsoBelowHead = 0.45f;

    [Tooltip("Tint van een spook zolang de zaklamp erop schijnt, bovenop zijn eigen kleur.")]
    public Color ghostLitColor = new(1f, 0.55f, 0.7f);

    [Tooltip("Hoeveel een spook heen en weer trilt in de bundel (in de schaal van het spook).")]
    [Range(0f, 0.2f)] public float ghostShakeSize = 0.05f;

    [Tooltip("Hoe snel een spook trilt in de bundel.")]
    [Range(1f, 60f)] public float ghostShakeSpeed = 25f;

    [Tooltip("Vanaf welk deel van de angstmeter hij rood klopt (0.75 = driekwart vol).")]
    [Range(0f, 1f)] public float fearPulseFrom = 0.75f;

    [Tooltip("Hoe vaak de angstmeter per seconde klopt. Onder de 3 blijven (lichtgevoelige epilepsie).")]
    [Range(0.2f, 2.5f)] public float fearPulsesPerSecond = 1.5f;

    [Tooltip("Hoeveel groter de angstmeter wordt bij elke klop (0.15 = 15%).")]
    [Range(0f, 0.5f)] public float fearPulseSize = 0.15f;

    [Tooltip("Kleur van de klop. De meter zelf is al rood, dus een lichte kleur valt op.")]
    public Color fearPulseColor = new(1f, 0.9f, 0.3f);

    [Tooltip("Hoe vaak de groene gloed van een open deur per seconde pulseert.")]
    [Range(0.1f, 2.5f)] public float doorPulsesPerSecond = 0.6f;

    [Tooltip("Hoe zwak de gloed van een open deur wordt tussen twee pulsen (0 = weg, 1 = geen puls).")]
    [Range(0f, 1f)] public float doorGlowMin = 0.3f;

    [Tooltip("Flikkerlicht: hoeveel een lamp hooguit zwakker wordt (0.35 = 35%).")]
    [Range(0f, 0.6f)] public float flickerAmount = 0.35f;

    [Tooltip("Flikkerlicht: hoe snel. Laag houden, snel knipperen is naar in VR.")]
    [Range(0.2f, 3f)] public float flickerSpeed = 1.5f;

    [Header("Testscene: trektouw (station 2.1)")]
    [Tooltip("Hoe ver je het handvat omlaag kunt trekken, in meter.")]
    [Range(0.1f, 1.5f)] public float pullMaxDistance = 0.6f;

    [Tooltip("Hoe sterk de controller trilt als het touw helemaal uitgetrokken is (0 tot 1).")]
    [Range(0f, 1f)] public float pullMaxStrength = 1f;

    [Tooltip("Om de hoeveel seconden een nieuwe tril-puls komt terwijl je trekt.")]
    [Range(0.05f, 0.5f)] public float pullPulseInterval = 0.1f;

    [Tooltip("Hoe snel het handvat terugveert als je loslaat, in meter per seconde.")]
    [Range(0.2f, 5f)] public float pullReturnSpeed = 1.5f;
}
