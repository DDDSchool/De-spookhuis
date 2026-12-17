using System;
using UnityEngine;

// De radio van de Fluisteraar. Hij staat bij de start aan: er speelt zachtjes muziek en er zweven muzieknoten af.
// Aan en uit gaat via Toggleable (de XR Simple Interactable roept Trigger aan als je hem aanklikt).
// PuzzelFluisteraar luistert naar Changed: zet je de radio uit, dan durft de Fluisteraar weer te fluisteren.
public class Radio : Toggleable
{
    [SerializeField] private AudioSource radioSfx;

    [Tooltip("Muzieknoten (deeltjes) die van de radio af zweven zolang hij aan staat.")]
    [SerializeField] private ParticleSystem notes;

    [Tooltip("Leeg laten: dan pakt hij de GameSettings van de GameManager (voor het volume van de muziek).")]
    [SerializeField] private GameSettings settings;

    // true = de radio ging aan, false = hij ging uit. Alleen als hij echt verandert.
    public event Action<bool> Changed;

    void Awake()
    {
        if (!settings && GameManager.config) settings = GameManager.config.settings;
    }

    // Een kamer gaat uit als je weggaat, en dan stopt Unity het geluid. Komt de kamer weer aan, dan zetten we
    // muziek en noten terug zoals de radio staat.
    void OnEnable() => Apply();

    public override void Set(bool state)
    {
        bool changed = state != isOn;
        base.Set(state);
        Apply();
        if (changed) Changed?.Invoke(state);
    }

    void Apply()
    {
        if (!isActiveAndEnabled) return; // uitgeschakeld: OnEnable doet het later

        if (radioSfx)
        {
            if (settings) radioSfx.volume = settings.radioMusicVolume;
            if (isOn && !radioSfx.isPlaying) radioSfx.Play();
            else if (!isOn) radioSfx.Stop();
        }

        if (notes)
        {
            // Uitzetten laat de noten die al zweven rustig verdwijnen, in plaats van ze in één keer weg te halen.
            if (isOn && !notes.isEmitting) notes.Play();
            else if (!isOn) notes.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
