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

    // V02 Zuig-effect: het spook vliegt naar de borst van de speler, wordt kleiner en verdwijnt.
    // Het doel beweegt mee, zodat het ook klopt als je ondertussen loopt.
    public static void SuckIntoPlayer(Transform ghost)
    {
        GameSettings settings = GameManager.config.settings;
        Camera head = Camera.main;
        if (!head) { Object.Destroy(ghost.gameObject); return; }

        Vector3 startPosition = ghost.position;
        Vector3 startScale = ghost.localScale;

        GameObject trail = Play(GameManager.config.suctionVfx, startPosition);

        DOVirtual.Float(0f, 1f, settings.suctionSeconds, t =>
        {
            if (!head) return;
            // De borst zit een stukje recht onder je hoofd, ook als je omlaag kijkt.
            Vector3 torso = head.transform.position + Vector3.down * settings.torsoBelowHead;
            ghost.position = Vector3.Lerp(startPosition, torso, t);
            ghost.localScale = startScale * (1f - t);
            if (trail) trail.transform.position = ghost.position;
        })
        .SetEase(Ease.InQuad) // begint langzaam en versnelt, zoals bij zuigen
        .SetLink(ghost.gameObject)
        .OnComplete(() =>
        {
            // Het spoor stopt met nieuwe deeltjes; de laatste verdwijnen vanzelf.
            if (trail) trail.GetComponent<ParticleSystem>().Stop();
            Object.Destroy(ghost.gameObject);
        });
    }
}
