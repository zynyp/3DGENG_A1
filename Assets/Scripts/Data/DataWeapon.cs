using UnityEngine;

[CreateAssetMenu(fileName = "DataWeapon", menuName = "Data/Weapon")]
public class DataWeapon : ScriptableObject
{
    public new string name;

    public float        speedShoot;
    public float     rangeAngShoot;
    public float    distStartShoot;
    public float cooldownSecsShoot;

    public float    amtPushHit;
    public float amtDampingHit;

    public Vector3 posFocus;
    public float transFocus;

    public float        amtRecoil;
    public float    dampingRecoil;
    public float      shakeRecoil;
    public float  timeShakeRecoil;
    public Vector3   torqueRecoil;
    public float      transRecoil;
    public float timeReturnRecoil;

    public float     altitudePickup;
    public float      azimuthPickup;
    public float cooldownSecsPickup;
    public Vector3   rotationPickup;

    public GameObject   pfBullet;
    public float     scaleBullet;
    public float damageMinBullet;
    public float damageMaxBullet;
    public bool       hideBulletHole;

    public int nBulletsMax;

    public int nBulletsMinAmmo;
    public int nBulletsMaxAmmo;

    public DataSound audioFXShoot;
    public DataSound audioFXImpact;

    public Sprite icon;
}
