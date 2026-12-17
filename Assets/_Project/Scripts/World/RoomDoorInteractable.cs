using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RoomDoorInteractable: InteractableTrigger
{
    [SerializeField] private RoomManager roomTarget;

    // Op slot als je huidige kamer nog spoken heeft, of als de kamer erachter dicht is (prototype).
    // Na het einde (gewonnen of game-over) werken de deuren niet meer, dus ook rood.
    // Geen huidige kamer (net tijdens het herladen van de scene): ook op slot, zonder foutmelding.
    // En op slot zolang de kamer erachter nog moet wachten op andere kamers (bijvoorbeeld de zolder als laatste).
    // Ook op slot zolang het startmenu openstaat (nog niet op Spelen gedrukt), en zolang je de zaklamp niet bij je hebt:
    // zonder zaklamp kun je in een kamer geen spook vinden, en de gang (waar hij op tafel ligt) gaat uit als je weggaat.
    private bool isLocked => GameManager.gameOver || GameManager.currentRoom == null || !GameManager.AllGhostInRoomAreCatch()
        || GameManager.inStartMenu || (Flashlight.Main && !Flashlight.Main.WithPlayer)
        || (roomTarget && (roomTarget.closed || !roomTarget.CanEnter()));

    private bool wasLocked; // om te horen wanneer de deur van slot gaat
    private DoorVfx vfx;

    protected override void Start()
    {
        base.Start();
        wasLocked = isLocked;
        // Pas hier maken, niet in de prefab: anders tekent Outline ook een rand om de deeltjes.
        if (GameManager.config.doorVfx) vfx = Instantiate(GameManager.config.doorVfx, transform);
        if (vfx) vfx.SetUnlocked(!wasLocked);
        // Na elke vangst, na Spelen en als je de zaklamp pakt: rand opnieuw kleuren, en een klik als de deur net van slot ging.
        GameManager.onGhostCaught += Refresh;
        GameManager.onDoorsMayChange += Refresh;
    }

    // Je komt (weer) in deze kamer: de deur kan ondertussen van slot zijn gegaan.
    void OnEnable()
    {
        if (vfx) vfx.SetUnlocked(!isLocked);
    }

    void OnDestroy()
    {
        GameManager.onGhostCaught -= Refresh;
        GameManager.onDoorsMayChange -= Refresh;
    }

    public override void Trigger(SelectEnterEventArgs args)
    {
        if (isLocked) return;

        // Deurgeluid bij je hoofd: je gaat meteen naar de andere kamer, dus niet bij de deur zelf.
        AudioClip open = GameManager.config.doorOpenSound;
        if (open && Camera.main) AudioSource.PlayClipAtPoint(open, Camera.main.transform.position);

        GameManager.SwitchRoom(roomTarget);
    }

    protected override void OutLine(bool state)
    {
        outline.OutlineColor = isLocked? Color.red : Color.white;

        base.OutLine(state);
    }

    void Refresh()
    {
        // Wordt een kamer vrij terwijl je naar de deur wijst, dan moet de rand meteen wit worden.
        if (outline && outline.enabled) OutLine(true);

        bool locked = isLocked;
        AudioClip unlock = GameManager.config.doorUnlockSound;
        if (wasLocked && !locked && unlock) AudioSource.PlayClipAtPoint(unlock, transform.position);
        if (vfx)
        {
            vfx.SetUnlocked(!locked);
            if (wasLocked && !locked) vfx.PlayUnlock();
        }
        wasLocked = locked;
    }

    #region visual
    void OnDrawGizmos()
    {
        if (!roomTarget || !roomTarget.spawn) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, roomTarget.spawn.position);
        Gizmos.color = Color.clear;
    }
    #endregion
}
