using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent] //disable multipuzzel in one
public class BasicGhostPuzzleKit : MonoBehaviour
{
    //could do that the currenttick when u see a ghost go down by 5 second so the time is not fullyreseted

    // Spoken waarvan de puzzel klaar is en die nu op de spookval wachten. De val (GhostTrap) loopt deze lijst langs.
    public static readonly List<BasicGhostPuzzleKit> Lured = new();

    [SerializeField] private AudioSource audioSource;
    private bool alrSolved = false; //debounce
    private bool caught = false;    // al in de val (of naar de speler) gezogen
    private float currentHintTick = 0;
    private bool foundGhost = false;

    const float softVolume = 0.8f;
    const float timeBetweenHint = 60;

    // Puzzel opgelost, maar nog niet gevangen: het spook wacht op de spookval.
    public bool IsLured => alrSolved && !caught;

    // Puzzel opgelost (het spook wacht op de val, of is al gevangen).
    public bool IsSolved => alrSolved;

    // Mag dit spook rondzweven tussen spookplekken (GhostWander)? Een spook dat aan zijn plek vastzit, zegt nee.
    public virtual bool CanWander => true;

    // Waar de val op moet richten: het spook-plaatje (dat zweeft boven zijn plek), anders het spook zelf.
    public Vector3 AimPoint => reveal ? reveal.Center : transform.position;
    private GhostReveal reveal; // pas bij Solve opgezocht (één keer, niet elke frame)

    // Staat de kamer even uit (je bent ergens anders), dan telt het spook niet mee voor de val.
    void OnEnable() { if (IsLured && !Lured.Contains(this)) Lured.Add(this); }
    void OnDisable() => Lured.Remove(this);

    protected virtual void Update()
    {
        if (!foundGhost) return;
        currentHintTick += Time.deltaTime;
        if (currentHintTick >= timeBetweenHint) PlayHint(true);
    }

    public virtual void OnCreate(RoomManager room)
    {

    }

    protected virtual void Solve()
    {
        if (alrSolved) return;
        alrSolved = true;
        print($"solved {this} puzzle");

        // Het spook komt tevoorschijn: helemaal zichtbaar, ook zonder UV-licht.
        if (TryGetComponent(out reveal)) reveal.ShowFully();

        // Is er een spookval, dan wacht het spook tot je de val erop richt (GhostTrap).
        // De gedachtebel laat dan de spookval zien: "vang me!".
        if (GhostTrap.Active)
        {
            if (reveal) reveal.ShowBubbleIcon(GameManager.config.trapBubbleIcon);
            Lured.Add(this);
            GhostTrap.Active.GhostLured();
            return;
        }

        // Zonder val (bijvoorbeeld in een testscene) wordt het meteen gevangen, zoals eerst. De bel gaat weg.
        if (reveal) reveal.HideBubble();
        Capture(null);
    }

    // Vangen: zuiggeluid, het spook vliegt naar "into" (de opening van de val) en telt mee.
    // Zonder "into" vliegt het naar de borst van de speler.
    public void Capture(Transform into)
    {
        if (caught) return;
        caught = true;
        Lured.Remove(this);

        // Gevangen: niet meer trillen als je dichtbij bent (het spook vliegt nu naar je toe) en niet meer zweven.
        if (TryGetComponent(out NearbyHaptics nearby)) nearby.enabled = false;
        if (TryGetComponent(out GhostWander wander)) wander.enabled = false;

        // Zuiggeluid bij het spook zelf (ruimtelijk), als het een geluidsbron heeft.
        AudioClip suction = GameManager.config.suctionSound;
        if (audioSource && suction) audioSource.PlayOneShot(suction);

        // Het spook wordt in de val (of de speler) gezogen en daarna opgeruimd.
        Vfx.SuckInto(transform, into);

        GameManager.CaughtGhost();
    }

    public virtual void PlayHint(bool isHard = false)
    {
        if (!audioSource || audioSource.isPlaying) return; // geen geluidsbron op dit spook: geen hint, geen fout
        float volume = isHard? 1 : softVolume;
        audioSource.volume = volume;
        audioSource.Play();

        //set the value's
        currentHintTick = 0;
        foundGhost = true;
    }
}
