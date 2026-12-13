using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RoomDoorInteractable: InteractableTrigger
{
    [SerializeField] private RoomManager roomTarget;

    // Op slot als je huidige kamer nog spoken heeft, of als de kamer erachter dicht is (prototype).
    // Na het einde (gewonnen of game-over) werken de deuren niet meer, dus ook rood.
    // Geen huidige kamer (net tijdens het herladen van de scene): ook op slot, zonder foutmelding.
    // En op slot zolang de kamer erachter nog moet wachten op andere kamers (bijvoorbeeld de zolder als laatste).
    private bool isLocked => GameManager.gameOver || GameManager.currentRoom == null || !GameManager.AllGhostInRoomAreCatch()
        || (roomTarget && (roomTarget.closed || !roomTarget.CanEnter()));

    private bool wasLocked; // om te horen wanneer de deur van slot gaat

    protected override void Start()
    {
        base.Start();
        wasLocked = isLocked;
        // Na elke vangst: rand opnieuw kleuren, en een klik als de deur net van slot ging.
        GameManager.onGhostCaught += OnGhostCaught;
    }

    void OnDestroy()
    {
        GameManager.onGhostCaught -= OnGhostCaught;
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

    void OnGhostCaught()
    {
        // Wordt een kamer vrij terwijl je naar de deur wijst, dan moet de rand meteen wit worden.
        if (outline && outline.enabled) OutLine(true);

        bool locked = isLocked;
        AudioClip unlock = GameManager.config.doorUnlockSound;
        if (wasLocked && !locked && unlock) AudioSource.PlayClipAtPoint(unlock, transform.position);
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
