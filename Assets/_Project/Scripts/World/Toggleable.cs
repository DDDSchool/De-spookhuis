using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

// Iets dat aan of uit kan: een radio, een lampje, een groep lichten.
// Roep Toggle() aan vanuit een knop, een ray-klik of een activation event (pathway les 2.2 en 2.3).
// Andere scripts, bijvoorbeeld een puzzel, kunnen luisteren naar onChanged.
public class Toggleable : InteractableTrigger
{
    [Tooltip("Wat aan en uit gaat, bijvoorbeeld het geluid van de radio of het peertje van een lamp.")]
    [SerializeField] protected bool isOn;
    //public UnityEvent<bool> onChanged; // true = aan

    public bool IsOn => isOn;

    public override void Trigger(SelectEnterEventArgs args)
    {
        Toggle();
    }

    #region Toggle Logic
    public void Toggle() => Set(!isOn);

    public virtual void Set(bool state)
    {
        isOn = state;
    }
    #endregion
}
