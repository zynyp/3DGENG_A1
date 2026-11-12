using System;
using UnityEngine;

using Random = UnityEngine.Random;

public class ObjectAmmo : MonoBehaviour
{
    [SerializeField] private int nBulletsMin;
    [SerializeField] private int nBulletsMax;

    [NonSerialized] public int nBullets;

    private void Start()
    {
        nBullets = Random.Range(nBulletsMin, nBulletsMax);
    }
}
