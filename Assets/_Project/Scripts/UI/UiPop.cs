using DG.Tweening;
using UnityEngine;

// Een paneel "popt" open: elke keer dat het aan gaat, begint het iets kleiner en veert het naar zijn eigen maat.
// Kort en klein, dus geen last voor je maag (het paneel beweegt, niet je beeld).
// Werkt ook in het pauzemenu (echte tijd). Getallen in GameSettings (kopje UI).
public class UiPop : MonoBehaviour
{
    GameSettings settings;
    Vector3 rest; // de gewone maat van het paneel

    void Awake()
    {
        settings = GameManager.config.settings;
        rest = transform.localScale;
    }

    void OnEnable()
    {
        transform.DOKill();
        transform.localScale = rest * settings.uiPopFromScale;
        transform.DOScale(rest, settings.uiPopSeconds)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    void OnDisable()
    {
        transform.DOKill();
        transform.localScale = rest;
    }
}
