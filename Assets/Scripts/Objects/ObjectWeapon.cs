using System;
using UnityEngine;

public class ObjectWeapon : MonoBehaviour
{
    public DataWeapon data;
    [NonSerialized] public int nBullets;

    private void Start()
    {
        nBullets = data.nBulletsMax;
    }
}
