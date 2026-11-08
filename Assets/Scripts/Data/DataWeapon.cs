using UnityEngine;

[CreateAssetMenu(fileName = "DataWeapon", menuName = "Data/Weapon")]
public class DataWeapon : ScriptableObject
{
    public float        speedShoot;
    public float     rangeAngShoot;
    public float    distStartShoot;
    public float cooldownSecsShoot;

    public float amtPushHit;

    public Vector3 posFocus;
    public float transFocus;

    public float        amtRecoil;
    public float    dampingRecoil;
    public float      shakeRecoil;
    public float  timeShakeRecoil;
    public Vector3   torqueRecoil; // 24.4, 8.4, 42.4
    public float      transRecoil;
    public float timeReturnRecoil;

    public float altitudePickup;
    public float  azimuthPickup;

    public GameObject   pfBullet;
    public float     scaleBullet;
    public float damageMinBullet;
    public float damageMaxBullet;
}
