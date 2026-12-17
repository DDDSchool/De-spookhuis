using DG.Tweening;
using UnityEngine;

// Een spook blijft niet stil zitten: af en toe zweeft het langzaam naar een andere vrije spookplek in zijn kamer.
// Zo blijft zoeken spannend: waar je het net hoorde, zit het straks misschien niet meer.
// Het spook verhuist alleen als je het niet ziet (onzichtbaar, niet in de bundel) en zolang de puzzel nog niet is
// opgelost. Zie je het tijdens het zweven, dan kun je het gewoon volgen. Geen schrik: het gaat langzaam.
// RoomManager zet dit script op elk spook en vertelt welke plek het heeft. Getallen in GameSettings (kopje Spoken zweven).
public class GhostWander : MonoBehaviour
{
    RoomManager room;
    Transform spot;               // de plek waar dit spook nu zit (of naartoe zweeft)
    BasicGhostPuzzleKit puzzle;
    GhostReveal reveal;
    GameSettings settings;
    Tween move;
    float nextMoveAt;

    public void Init(RoomManager room, Transform spot)
    {
        this.room = room;
        this.spot = spot;
    }

    void Start()
    {
        settings = GameManager.config.settings;
        puzzle = GetComponent<BasicGhostPuzzleKit>();
        reveal = GetComponent<GhostReveal>();
        PlanNextMove();
    }

    void Update()
    {
        bool moving = move != null && move.IsActive();

        // Puzzel opgelost terwijl het zweeft: blijf staan, het spook wacht nu op de val.
        if (moving && puzzle && puzzle.IsSolved) { move.Kill(); return; }
        if (moving || Time.time < nextMoveAt) return;

        if (CanMoveNow()) MoveToFreeSpot();
        else PlanNextMove(); // nu niet: straks nog eens proberen
    }

    bool CanMoveNow()
    {
        if (!settings.ghostsWander || !room || !spot || !puzzle) return false;
        if (!puzzle.CanWander || puzzle.IsSolved) return false;
        if (reveal && reveal.Visibility > 0f) return false; // je ziet het (een beetje): blijf zitten
        return room.allSpawnableLocation.Count > 0;         // er is nog een vrije plek
    }

    void MoveToFreeSpot()
    {
        // Ruilen: de nieuwe plek is nu bezet, de oude komt vrij voor een ander spook.
        Transform target = GameManager.GetRandomValueOutOfList(room.allSpawnableLocation);
        room.allSpawnableLocation.Remove(target);
        room.allSpawnableLocation.Add(spot);
        spot = target;

        float seconds = Vector3.Distance(transform.position, target.position) / settings.ghostWanderSpeed;
        move = transform.DOMove(target.position, seconds)
            .SetEase(Ease.InOutSine) // rustig vertrekken en rustig aankomen
            .SetLink(gameObject, LinkBehaviour.PauseOnDisablePlayOnEnable) // kamer uit = spook staat stil
            .OnComplete(PlanNextMove);
    }

    void PlanNextMove()
    {
        nextMoveAt = Time.time + Random.Range(settings.ghostWanderMinSeconds, settings.ghostWanderMaxSeconds);
    }
}
