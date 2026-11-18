using System;
using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(ControllerInput))]
public class InteractionCameraShake : MonoBehaviour
{
    [NonSerialized] public float timeShakeRecoil;
    [NonSerialized] public float     shakeRecoil;

    private ControllerInput controllerInput;

    private float timeStartShake;

    private void Awake()
    {
        controllerInput = GetComponent<ControllerInput>();    
    }

    private void Start()
    {
        timeStartShake = 0.0f;
    }

    private void Update()
    {
        float tShoot = Time.time - timeStartShake;
        controllerInput.cameraOffset = 0.0f <= tShoot && tShoot < timeShakeRecoil ? Random.insideUnitCircle * shakeRecoil : Vector3.zero;
    }

    public void Shake()
    {
        timeStartShake = Time.time;
    }
}
