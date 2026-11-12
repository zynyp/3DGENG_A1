using System;

using UnityEngine;
using TMPro;

public class Ammobar : MonoBehaviour
{
    [SerializeField] private Transform tBar;
    [SerializeField] private float transBar;

    [SerializeField] private TextMeshProUGUI text;

    [NonSerialized] public int nBullets;
    [NonSerialized] public int nBulletsMax;

    private Vector3 scaleFirst;

    private void Start()
    {
        scaleFirst = tBar.localScale;
    }

    private void Update()
    {
        float tBullets = Mathf.Approximately(nBulletsMax, 0.0f) ? 0.0f : (float)nBullets / (float)nBulletsMax;

        tBar.localScale = tBar.localScale.WithY(Mathf.Lerp(tBar.localScale.y, Mathf.Max(scaleFirst.y * tBullets, 0.0f), transBar * Time.deltaTime));
        text.SetText("{0}\n{1}", nBullets, nBulletsMax);
    }
}
