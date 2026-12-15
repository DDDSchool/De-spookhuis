using UnityEngine;
using UnityEngine.UI;

// V07: de meter klopt en licht geel op als je bijna game-over bent. Kijkt alleen naar de schuif, dus FearMeter hoeft dit niet te weten.
public class FearMeterPulse : MonoBehaviour
{
    [SerializeField] Slider slider;

    GameSettings settings;
    Graphic fill;
    Color normalColor;
    Vector3 normalScale;
    bool pulsing;

    void Start()
    {
        settings = GameManager.config.settings;
        fill = slider.fillRect.GetComponent<Graphic>();
        normalColor = fill.color;
        normalScale = slider.transform.localScale;
    }

    void Update()
    {
        bool danger = slider.value >= settings.fearPulseFrom;
        if (!danger)
        {
            if (pulsing) Show(normalColor, 1f); // één keer terug naar normaal
            pulsing = false;
            return;
        }

        pulsing = true;
        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * settings.fearPulsesPerSecond * 2f * Mathf.PI);
        Show(Color.Lerp(normalColor, settings.fearPulseColor, wave), 1f + settings.fearPulseSize * wave);
    }

    void Show(Color color, float size)
    {
        fill.color = color;
        slider.transform.localScale = normalScale * size;
    }
}
