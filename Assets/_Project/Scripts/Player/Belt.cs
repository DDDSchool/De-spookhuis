using UnityEngine;

// De riem met de houders voor de zaklamp (rechts) en de spookval (links).
// Hij hangt altijd om je middel: onder je nek. Loop je rond in je speelruimte of ga je zitten,
// dan gaat de riem mee. Hij draait pas mee als je je echt omdraait, niet als je even opzij kijkt:
// zo vind je de zaklamp en de val altijd op dezelfde plek terug.
// De riem hangt aan de speler (XR Origin). Draai of teleporteer je met de stick, dan draait de hele speler,
// en de riem dus meteen mee. Alleen het echt omdraaien van je hoofd gaat via de "dode zone".
// De getallen staan in GameSettings (kopje Riem).
public class Belt : MonoBehaviour
{
    const float settledAngle = 1f;   // graden: dichtbij genoeg, de riem stopt met draaien
    const float minFlatLength = 0.1f; // kijk je bijna recht omhoog of omlaag, dan is "vooruit" niet te bepalen

    GameSettings settings;
    Transform head;
    Transform rig;  // de speler (XR Origin): draait mee bij snap turn en teleport
    float yaw;      // welke kant de riem op wijst, ten opzichte van de speler (graden om de verticale as)
    bool turning;   // de riem draait nu achter je hoofd aan

    void Start()
    {
        settings = GameManager.config.settings;
        rig = transform.parent;
        Camera cam = Camera.main; // één keer zoeken, niet elke frame
        if (cam) head = cam.transform;
        if (head) yaw = HeadYaw(0f);
    }

    // LateUpdate: na het bijwerken van de hoofdpositie, zodat de riem deze frame al goed staat.
    void LateUpdate()
    {
        if (!head || !rig) return;

        float headYaw = HeadYaw(yaw);
        if (Mathf.Abs(Mathf.DeltaAngle(yaw, headYaw)) > settings.beltYawDeadZone) turning = true;
        if (turning)
        {
            yaw = Mathf.MoveTowardsAngle(yaw, headYaw, settings.beltYawFollowSpeed * Time.deltaTime);
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, headYaw)) < settledAngle) turning = false;
        }
        Quaternion rotation = rig.rotation * Quaternion.Euler(0f, yaw, 0f);

        // Je hoofd draait om je nek. Hang de riem aan je nek, dan schuift hij niet mee als je omlaag kijkt.
        Vector3 neck = head.position + head.rotation * new Vector3(0f, -settings.neckBelowEyes, -settings.neckBehindEyes);
        Vector3 position = neck
            + Vector3.down * (settings.beltBelowHead - settings.neckBelowEyes)
            - rotation * Vector3.forward * (settings.beltBackOffset - settings.neckBehindEyes);
        transform.SetPositionAndRotation(position, rotation);
    }

    // Welke kant je hoofd op kijkt, alleen horizontaal en ten opzichte van de speler.
    // Kijk je (bijna) recht omhoog of omlaag, dan houden we de oude richting: dan is vooruit niet te zien.
    float HeadYaw(float fallback)
    {
        Vector3 forward = rig.InverseTransformDirection(head.forward);
        forward.y = 0f;
        if (forward.magnitude < minFlatLength) return fallback;
        return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
    }
}
