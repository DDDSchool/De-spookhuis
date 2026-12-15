using UnityEngine;

// Na elke vangst: kort "Gevangen!" voor je, een geluid en een trilling in beide handen
// (kaarten "Gevangen!"-bericht en vang-feedback). Het spook zelf maakt een zuiggeluid (BasicGhostPuzzleKit).
public class CatchFeedback : MonoBehaviour
{
    [Tooltip("Klein paneel met 'Gevangen!'; verschijnt even voor je hoofd.")]
    [SerializeField] GameObject message;
    [Tooltip("Speelt het vanggeluid (2D, in de Sfx-groep van de mixer).")]
    [SerializeField] AudioSource audioSource;
    [Tooltip("De HapticsManager op de speler.")]
    [SerializeField] HapticsManager haptics;

    GameSettings settings;
    float hideAt;

    void Start()
    {
        settings = GameManager.config.settings;
        message.SetActive(false);
        GameManager.onGhostCaught += OnGhostCaught;
    }

    void OnDestroy()
    {
        GameManager.onGhostCaught -= OnGhostCaught;
    }

    void OnGhostCaught()
    {
        PanelPlacement.InFrontOfHead(message.transform);
        message.SetActive(true);
        Vfx.Play(GameManager.config.catchVfx, message.transform.position);
        hideAt = Time.time + settings.catchMessageSeconds;

        AudioClip clip = GameManager.config.catchSound;
        if (audioSource && clip) audioSource.PlayOneShot(clip);
        if (haptics) haptics.Pulse(HapticsManager.Hand.Both, settings.catchHapticStrength, settings.catchHapticSeconds);
    }

    void Update()
    {
        if (message.activeSelf && Time.time >= hideAt) message.SetActive(false);
    }
}
