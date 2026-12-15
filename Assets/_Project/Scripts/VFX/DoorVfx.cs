using UnityEngine;

// V06: een groene gloed die rustig pulseert zolang de deur open kan, en een burst op het moment dat hij van slot gaat.
// V05 (deeltjes die het zwart in gezogen worden) zit in dezelfde prefab en heeft geen code nodig.
public class DoorVfx : MonoBehaviour
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] Renderer glow;
    [SerializeField] ParticleSystem unlockBurst;

    MaterialPropertyBlock block;
    Color glowColor;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        glowColor = glow.sharedMaterial.GetColor(BaseColorId);
        glow.enabled = false;
    }

    public void SetUnlocked(bool unlocked) => glow.enabled = unlocked;
    public void PlayUnlock() => unlockBurst.Play();

    void Update()
    {
        if (!glow.enabled) return;

        GameSettings settings = GameManager.config.settings;
        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * settings.doorPulsesPerSecond * 2f * Mathf.PI);
        Color color = glowColor;
        color.a *= Mathf.Lerp(settings.doorGlowMin, 1f, wave);
        block.SetColor(BaseColorId, color);
        glow.SetPropertyBlock(block);
    }
}
