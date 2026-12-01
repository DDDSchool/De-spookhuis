using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class LightSwitch: Toggleable
{
    //if all room start dark change that it not change to the real one since this is all the same
    [SerializeField] private Transform switcher;

    //configs
    const float switchAngle = 44;
    const float switchdur = .2f;

    protected override void Start()
    {
        base.Start();
        Set(GameManager.currentRoom.lightState); //reset it so if it is diff it go out or on
    }

    public override void Set(bool state)
    {
        base.Set(state);
        
        Vector3 target = new Vector3(0, 0, switchAngle + (state? 0: 90));
        switcher.DORotate(target, switchdur);

        GameManager.currentRoom.lightState = state;
        foreach (Light light in GameManager.currentRoom.allLamp)
        {
            light.enabled = state;
        }
    }
}
