using UnityEngine;

// Een kaars die je aan en uit klikt (puzzel van De Bewoner).
public class Candle: Toggleable
{
    [Tooltip("Het vlammetje met het lampje; gaat aan en uit.")]
    [SerializeField] private GameObject flame;

    protected override void Start()
    {
        base.Start();
        flame.SetActive(isOn);
    }

    public override void Set(bool state)
    {
        base.Set(state);
        flame.SetActive(state);
    }
}
