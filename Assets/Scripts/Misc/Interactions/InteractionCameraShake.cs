using System;
using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(ControllerInput))]
public class InteractionCameraShake : MonoBehaviour
{
    [NonSerialized] public float timeShakeRecoil;
    [NonSerialized] public float     shakeRecoil;

    private ControllerInput controllerInput;

    private void Awake()
    {
        controllerInput = GetComponent<ControllerInput>();    
    }

    public void Shake()
    {
        controllerInput.AddCameraOffset(shakeRecoil, timeShakeRecoil);
    }
}
