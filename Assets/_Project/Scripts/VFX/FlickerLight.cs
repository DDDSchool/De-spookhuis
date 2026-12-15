using UnityEngine;

// V09: een lamp die zacht en onregelmatig flikkert. Alleen de felheid verandert; aan en uit blijft van LightSwitch.
// Bewust langzaam en nooit helemaal uit: snel knipperen is naar in VR en gevaarlijk bij lichtgevoelige epilepsie.
[RequireComponent(typeof(Light))]
public class FlickerLight : MonoBehaviour
{
    Light lamp;
    GameSettings settings;
    float normalIntensity;
    float offset; // elke lamp een eigen ritme

    void Start()
    {
        lamp = GetComponent<Light>();
        settings = GameManager.config.settings;
        normalIntensity = lamp.intensity;
        offset = Random.value * 100f;
    }

    void Update()
    {
        if (!lamp.enabled) return;
        float noise = Mathf.Clamp01(Mathf.PerlinNoise(Time.time * settings.flickerSpeed, offset));
        lamp.intensity = normalIntensity * (1f - settings.flickerAmount * noise);
    }
}
