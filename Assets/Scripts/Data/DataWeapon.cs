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

    public GameObject pfBullet;
}
