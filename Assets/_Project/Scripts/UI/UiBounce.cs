using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

// Speelse knop: wijs je hem aan met de straal, dan veert hij een beetje groter; druk je, dan wordt hij even kleiner.
// De Button op hetzelfde object doet het echte werk (onClick); dit script is alleen het gevoel.
// De klikzone is iets groter dan de knop (raycastPadding, gezet door de UI-stijl), zodat hij de klik
// niet kwijtraakt als de knop krimpt. Werkt ook in het pauzemenu (echte tijd). Getallen in GameSettings (kopje UI).
public class UiBounce : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    GameSettings settings;
    Vector3 rest;   // de gewone maat van de knop
    Tween tween;
    int hovers;     // hoeveel stralen de knop nu aanwijzen (je hebt er twee: links en rechts)

    void Awake()
    {
        settings = GameManager.config.settings;
        rest = transform.localScale;
    }

    // Gaat het paneel dicht terwijl je de knop aanwees, dan staat hij de volgende keer weer gewoon.
    void OnDisable()
    {
        tween?.Kill();
        transform.localScale = rest;
        hovers = 0;
    }

    public void OnPointerEnter(PointerEventData eventData) { hovers++; ScaleTo(settings.uiHoverScale); }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovers = Mathf.Max(0, hovers - 1);
        ScaleTo(hovers > 0 ? settings.uiHoverScale : 1f);
    }

    public void OnPointerDown(PointerEventData eventData) => ScaleTo(settings.uiPressScale);
    public void OnPointerUp(PointerEventData eventData) => ScaleTo(hovers > 0 ? settings.uiHoverScale : 1f);

    void ScaleTo(float factor)
    {
        tween?.Kill();
        tween = transform.DOScale(rest * factor, settings.uiBounceSeconds)
            .SetEase(Ease.OutBack) // schiet een klein beetje door en veert terug
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
