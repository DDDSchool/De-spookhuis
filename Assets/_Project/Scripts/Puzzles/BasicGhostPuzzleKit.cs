using UnityEngine;

[DisallowMultipleComponent] //disable multipuzzel in one
public class BasicGhostPuzzleKit : MonoBehaviour
{
    //could do that the currenttick when u see a ghost go down by 5 second so the time is not fullyreseted

    [SerializeField] private AudioSource audioSource;
    private bool alrSolved = false; //debounce
    private float currentHintTick = 0;
    private bool foundGhost = false;

    const float softVolume = 0.8f;
    const float timeBetweenHint = 60;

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

        // Gevangen: helemaal zichtbaar, ook zonder UV-licht, zodat je het spook naar je toe ziet vliegen.
        if (TryGetComponent(out GhostReveal reveal)) reveal.ShowFully();

        // Zuiggeluid bij het spook zelf (ruimtelijk), als het een geluidsbron heeft.
        AudioClip suction = GameManager.config.suctionSound;
        if (audioSource && suction) audioSource.PlayOneShot(suction);

        // Het spook wordt in de speler gezogen en daarna opgeruimd.
        Vfx.SuckIntoPlayer(transform);

        GameManager.CaughtGhost();
    }

    public virtual void PlayHint(bool isHard = false)
    {
        if (!audioSource || audioSource.isPlaying) return; // geen geluidsbron op dit spook (bijv. Fluisteraar): geen hint, geen fout
        float volume = isHard? 1 : softVolume;
        audioSource.volume = volume;
        audioSource.Play();

        //set the value's
        currentHintTick = 0;
        foundGhost = true;
    }
}
