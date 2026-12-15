using DG.Tweening;
using UnityEngine;

public class LightSwitch: Toggleable
{
    //if all room start dark change that it not change to the real one since this is all the same
    [Tooltip("Het knopje dat omklapt: het 'Switch'-deel van het model, met zijn pivot op het scharnier.")]
    [SerializeField] private Transform switcher;
    [Tooltip("Om welke eigen (lokale) as het knopje kantelt. Rechts = de horizontale as van de schakelaar.")]
    [SerializeField] private Vector3 hingeAxis = Vector3.right;
    [Tooltip("Hoeveel graden het knopje vanaf zijn stand in het model kantelt naar aan (en de andere kant op naar uit).")]
    [SerializeField] private float switchAngle = 20f;

    //configs
    const float switchdur = .2f;

    // De stand van het knopje zoals het in het model staat; aan en uit kantelen daar omheen.
    Quaternion restRotation;

    protected override void Start()
    {
        base.Start();
        if (switcher) restRotation = switcher.localRotation;
        Set(GameManager.currentRoom.lightState); //reset it so if it is diff it go out or on
    }

    public override void Set(bool state)
    {
        base.Set(state);

        // Lokaal draaien, rond het eigen scharnier. Een vaste wereldhoek zou het knopje scheef zetten
        // zodra de schakelaar op een andere muur hangt.
        if (switcher)
        {
            Quaternion target = restRotation * Quaternion.AngleAxis(state ? -switchAngle : switchAngle, hingeAxis);
            switcher.DOLocalRotateQuaternion(target, switchdur);
        }

        // Alleen bij echt aanzetten, niet als Start de stand herhaalt.
        bool justTurnedOn = state && !GameManager.currentRoom.lightState;
        GameManager.currentRoom.lightState = state;
        foreach (Light light in GameManager.currentRoom.allLamp)
        {
            light.enabled = state;
            if (justTurnedOn) Vfx.Play(GameManager.config.lampOnVfx, light.transform.position);
        }
    }
}
