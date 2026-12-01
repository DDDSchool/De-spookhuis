using System;
using UnityEngine;

public class Radio: Toggleable
{
    [SerializeField] private AudioSource radioSfx;

    public override void Set(bool state)
    {
        base.Set(state);
        
        if (state) radioSfx.Play();
        else radioSfx.Stop();
    }
}
