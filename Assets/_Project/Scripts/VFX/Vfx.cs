using DG.Tweening;
using UnityEngine;

// Losse effecten afspelen. De prefabs staan in GameManagerConfig (kopje VFX), dus je vervangt een placeholder op één plek.
// Elke prefab ruimt zichzelf op als hij klaar is (Particle System > Stop Action = Destroy).
public static class Vfx
{
    public static GameObject Play(GameObject prefab, Vector3 position)
    {
        if (!prefab) return null; // nog geen effect ingevuld: het spel werkt gewoon door
        return Object.Instantiate(prefab, position, prefab.transform.rotation);
    }

    // V02 Zuig-effect: het spook vliegt naar "target" (de opening van de spookval), wordt kleiner en verdwijnt.
    // Zonder target (testscenes zonder val) vliegt het naar de borst van de speler.
    // Het doel beweegt mee, ook als je de val of jezelf ondertussen beweegt.
    public static void SuckInto(Transform ghost, Transform target)
    {
        GameSettings settings = GameManager.config.settings;
        Camera head = Camera.main;
        if (!target && !head) { Object.Destroy(ghost.gameObject); return; }

        Vector3 startPosition = ghost.position;
        Vector3 startScale = ghost.localScale;

        GameObject trail = Play(GameManager.config.suctionVfx, startPosition);

        DOVirtual.Float(0f, 1f, settings.suctionSeconds, t =>
        {
            Vector3 end;
            if (target) end = target.position;
            else if (head) end = head.transform.position + Vector3.down * settings.torsoBelowHead; // de borst: recht onder je hoofd
            else return;
            ghost.position = Vector3.Lerp(startPosition, end, t);
            ghost.localScale = startScale * (1f - t);
            if (trail) trail.transform.position = ghost.position;
        })
        .SetEase(Ease.InQuad) // begint langzaam en versnelt, zoals bij zuigen
        .SetLink(ghost.gameObject)
        .OnComplete(() =>
        {
            // Het spoor stopt met nieuwe deeltjes; de laatste verdwijnen vanzelf.
            ParticleSystem particles = trail ? trail.GetComponentInChildren<ParticleSystem>() : null;
            if (particles) particles.Stop();
            else if (trail) Object.Destroy(trail); // geen deeltjes: dan stopt het spoor nooit vanzelf
            Object.Destroy(ghost.gameObject);
        });
    }
}
