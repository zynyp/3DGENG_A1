using UnityEngine;

public class WeaponObject : MonoBehaviour
{
    public DataWeapon data;
    public int nBullets;

    private void Start()
    {
        nBullets = data.nBulletsMax;
    }
}
