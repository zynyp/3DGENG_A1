using System;
using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(InteractionDamagable))]
public class EnemyLaserSphere : MonoBehaviour
{
    [Serializable]
    private struct Target
    {
        public Vector3 pos;
        public float timeSecs;
    }

    [SerializeField] private Transform tTargetShoot;
    
    [SerializeField] private Target[] targets;

    [SerializeField] private float amtDampingRotate;

    [SerializeField] private DataWeapon     weaponShoot;
    [SerializeField] private LayerMask layerBulletShoot;

    private InteractionDamagable interactionDamagable;

    private Vector3? posBeginning;
    private float timeSecsStart;

    private float timeShoot;

    private void Awake()
    {
        interactionDamagable = GetComponent<InteractionDamagable>();
    }

    private void Start()
    {
        if (interactionDamagable.Health <= 0.0f)
        {
            enabled = false;
            return;
        }

        posBeginning = null;
        timeSecsStart = Time.time;

        timeShoot = Time.time;
    }

    private void Update()
    {
        float tDiff = Time.time - timeSecsStart;

        if (tDiff > targets[^1].timeSecs)
        {
            timeSecsStart = Time.time;
            tDiff = 0.0f;
        }

        bool hasTargets = targets.Length > 0;

        Target targetStart = hasTargets ? targets[^1] : new(){ pos = Vector3.zero, timeSecs = 0.0f };
        Target targetEnd   = hasTargets ? targets[^1] : new(){ pos = Vector3.zero, timeSecs = 0.0f };

        for (int i = 0; i < targets.Length; i++)
        {
            Target target = targets[i];

            if (tDiff < target.timeSecs)
            {
                bool isBeginning = i <= 0;

                if (isBeginning)
                {
                    if (posBeginning == null) posBeginning = transform.position;
                }
                else posBeginning = null;

                targetStart = isBeginning ? new Target{ pos = posBeginning.Value, timeSecs = 0.0f } : targets[i - 1];
                targetEnd   = target;

                break;
            }
        }

        transform.SetPositionAndRotation(
            Vector3.Lerp(targetStart.pos, targetEnd.pos, (tDiff - targetStart.timeSecs) / Mathf.Max(targetEnd.timeSecs - targetStart.timeSecs, 0.0001f)),
            Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(tTargetShoot.position - transform.position), amtDampingRotate * Time.deltaTime)
        );

        if (Time.time - timeShoot < weaponShoot.cooldownSecsShoot) return;
        timeShoot = Time.time;

        weaponShoot.audioFXShoot.Play(transform.position, transform);

        GameObject bullet = Instantiate(weaponShoot.pfBullet);

        Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(weaponShoot.rangeAngShoot * Mathf.Deg2Rad);

        Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
        bullet.transform.forward = Quaternion.LookRotation(transform.forward) * directionLocal;

        bullet.transform.position = transform.position + bullet.transform.forward * weaponShoot.distStartShoot;
        bullet.transform.localScale = weaponShoot.scaleBullet * Vector3.one;

        bullet.transform.RecursivelySetLayer(Mathf.RoundToInt(Mathf.Log(layerBulletShoot.value, 2.0f)));

        if (bullet.TryGetComponent<WeaponBullet>(out var b))
        {
            b.speed = weaponShoot.speedShoot;

            b.damageMin = weaponShoot.damageMinBullet;
            b.damageMax = weaponShoot.damageMaxBullet;

            b.amtPushHit = weaponShoot.amtPushHit;
            b.amtDampingHit = weaponShoot.amtDampingHit;
            
            b.    shakeRecoil = weaponShoot.    shakeRecoil;
            b.timeShakeRecoil = weaponShoot.timeShakeRecoil;

            b.hideBulletHole = weaponShoot.hideBulletHole;

            b.audioFXImpact = weaponShoot.audioFXImpact;
        }

        bullet.SetActive(true);
    }
}
