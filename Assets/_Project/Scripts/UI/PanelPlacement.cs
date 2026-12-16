using UnityEngine;

// Zet een paneel (eindscherm, pauzemenu) één keer recht voor het hoofd van de speler.
// Het volgt het hoofd daarna niet: geen gedwongen beweging, want dat maakt misselijk.
public static class PanelPlacement
{
    public static void InFrontOfHead(Transform panel)
    {
        Camera cam = Camera.main;
        if (!cam) return;

        // Alleen horizontaal vooruit, zodat het paneel rechtop staat, ook als je naar de grond kijkt.
        Vector3 forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.001f) forward = cam.transform.up; // recht omhoog of omlaag gekeken
        forward.Normalize();

        // Staat er een muur of kast in de weg, dan het paneel vóór die muur zetten; anders zie je het niet
        // en kun je de knoppen niet indrukken.
        GameSettings settings = GameManager.config.settings;
        float distance = settings.endPanelDistance;
        if (Physics.Raycast(cam.transform.position, forward, out RaycastHit hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            distance = Mathf.Max(hit.distance - settings.endPanelWallGap, settings.endPanelMinDistance);

        panel.position = cam.transform.position + forward * distance;
        panel.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}
