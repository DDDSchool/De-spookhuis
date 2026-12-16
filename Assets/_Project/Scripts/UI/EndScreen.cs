using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Paneel aan het einde van een ronde: "Gevangen!" of "Te bang!", met de knoppen Opnieuw en Hoofdmenu.
// GameManager maakt het aan (prefab in GameManagerConfig > End Screen) en roept Show aan.
// Het paneel verschijnt één keer recht voor je hoofd; het volgt je niet (geen gedwongen beweging).
public class EndScreen : MonoBehaviour
{
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text message;
    [SerializeField] Button retryButton;
    [Tooltip("Naar het startmenu. Naast 'Opnieuw' kan de speler zo ook terug naar het hoofdmenu.")]
    [SerializeField] Button menuButton;

    [Header("Teksten")]
    [SerializeField] string winTitle = "Gevangen!";
    [SerializeField, TextArea] string winMessage = "Je hebt alle spoken gevangen. Het huis is weer een beetje minder eng.";
    [SerializeField] string loseTitle = "Te bang!";
    [SerializeField, TextArea] string loseMessage = "Het spook won deze keer. Probeer het nog eens: zoek de beer en geef hem aan het spook.";

    void Awake()
    {
        retryButton.onClick.AddListener(GameManager.Restart);
        if (menuButton) menuButton.onClick.AddListener(GameManager.RestartToMainMenu);
    }

    public void Show(bool won)
    {
        title.text = won ? winTitle : loseTitle;
        // Met de score eronder, zoals "4 van 6 spoken gevangen" (kaart Eindscherm 4/4 en 2/4).
        message.text = (won ? winMessage : loseMessage)
            + "\n\n<b>" + GameManager.totaleGhostCaught + " van " + GameManager.TotalGhosts() + "</b> spoken gevangen";
        PanelPlacement.InFrontOfHead(transform);
    }
}
