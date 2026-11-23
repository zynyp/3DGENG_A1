using System;
using UnityEngine;

public class Staminabar : MonoBehaviour
{
    [SerializeField] private Transform tBar;
    [SerializeField] private float transBar;

    [NonSerialized] public float amtStamina;
    [NonSerialized] public float amtStaminaMax;

    private Vector3 scaleFirst;

    private void Start()
    {
        scaleFirst = tBar.localScale;
    }

    private void Update()
    {
        float tStamina = Mathf.Approximately(amtStaminaMax, 0.0f) ? 0.0f : (float)amtStamina / (float)amtStaminaMax;
        tBar.localScale = tBar.localScale.WithY(Mathf.Lerp(tBar.localScale.y, Mathf.Max(scaleFirst.y * tStamina, 0.0f), transBar * Time.deltaTime));
    }
}
