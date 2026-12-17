using UnityEngine;

// Laat de linker controller (je horlogehand) trillen als de speler dichtbij dit object is:
// zachtjes aan de rand, harder naarmate je dichterbij komt (US-27). Zit op elk spook.
// Afstand en sterkte staan in GameSettings. De HapticsManager kiest het sterkste verzoek (het dichtste spook).
public class NearbyHaptics : MonoBehaviour
{
    [SerializeField] GameSettings settings;
    [SerializeField] HapticsManager haptics;
    [Tooltip("De Main Camera van de speler (het hoofd).")]
    [SerializeField] Transform playerHead;

    // Spoken worden pas tijdens het spel gemaakt (RoomManager zet dit script erop).
    // Dan zijn de velden leeg: we zoeken ze één keer op, niet elke frame.
    void Start()
    {
        if (!settings) settings = GameManager.config.settings;
        if (!haptics) haptics = FindAnyObjectByType<HapticsManager>();
        if (!playerHead && Camera.main) playerHead = Camera.main.transform;
    }

    void Update()
    {
        if (!haptics || !playerHead) return;

        float distance = Vector3.Distance(playerHead.position, transform.position);
        if (distance > settings.nearbyRadius) return;

        float closeness = 1f - distance / settings.nearbyRadius; // 0 aan de rand, 1 er vlak naast
        haptics.RequestNearby(closeness * settings.nearbyMaxStrength);
    }
}
