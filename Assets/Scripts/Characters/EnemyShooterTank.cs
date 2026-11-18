using UnityEngine;

[RequireComponent(typeof(ControllerMovement))]
public class EnemyShooterTank : MonoBehaviour
{
    private enum StateMovement
    {
        Idle,

        Chase,
        Retreat
    }

    [SerializeField] private Transform          tTarget;
    [SerializeField] private float   distMinChaseTarget;
    [SerializeField] private float   distMaxChaseTarget;
    [SerializeField] private float distMinRetreatTarget;
    [SerializeField] private float distMaxRetreatTarget;

    [SerializeField] private float speedMulRetreat;

    [SerializeField] private Vector3  offsetCheckJump;
    [SerializeField] private float   distMaxCheckJump;
    [SerializeField] private float distStartCheckJump;

    [SerializeField] private DataWeapon     weaponShoot;
    [SerializeField] private LayerMask layerBulletShoot;

    private      StateMovement movement;
    private ControllerMovement controllerMovement;

    private float timeShoot;

    private void Awake()
    {
        controllerMovement = GetComponent<ControllerMovement>();
    }

    private void Start()
    {
        movement = StateMovement.Idle;
        timeShoot = Time.time;
    }

    private void Update()
    {
        Vector3 diffToTarget = (tTarget.position - transform.position).WithY(0.0f);

        float   distToTarget = diffToTarget.magnitude;
        Vector3  dirToTarget = diffToTarget.normalized;

        switch (movement)
        {
            case StateMovement.Idle:
            {
                if (distToTarget >   distMaxChaseTarget) movement = StateMovement.Chase;
                if (distToTarget < distMinRetreatTarget) movement = StateMovement.Retreat;
                    
                break;
            }
                
            case StateMovement.Chase:
            {
                if (distToTarget < distMinChaseTarget) movement = StateMovement.Idle;
                break;
            }
                
            case StateMovement.Retreat:
            {
                if (distToTarget > distMaxRetreatTarget) movement = StateMovement.Idle;
                break;
            }
        }

        controllerMovement.movement = movement switch
        { 
            StateMovement.Idle => Vector3.zero,

            StateMovement.Chase   =>  dirToTarget,
            StateMovement.Retreat => -dirToTarget,

            _ => Vector3.zero
        };

        controllerMovement.speedMul = movement switch
        { 
            StateMovement.Idle => 0.0f,

            StateMovement.Chase   => 1.0f,
            StateMovement.Retreat => speedMulRetreat,

            _ => 0.0f
        };

        controllerMovement.DoJump = Physics.Raycast(transform.position + transform.rotation * offsetCheckJump + transform.forward * distStartCheckJump, transform.forward, distMaxCheckJump);

        transform.rotation = Quaternion.LookRotation(diffToTarget);

        if (Time.time - timeShoot < weaponShoot.cooldownSecsShoot) return;
        timeShoot = Time.time;

        weaponShoot.audioFXShoot.Play(transform.position, transform);

        controllerMovement.ApplyImpulse(weaponShoot.amtRecoil * -transform.forward, weaponShoot.dampingRecoil);

        GameObject bullet = Instantiate(weaponShoot.pfBullet);

        Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(weaponShoot.rangeAngShoot * Mathf.Deg2Rad);

        Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
        bullet.transform.forward = Quaternion.LookRotation(transform.forward) * directionLocal;

        bullet.transform.position = transform.position + bullet.transform.forward * weaponShoot.distStartShoot;
        bullet.transform.localScale = weaponShoot.scaleBullet * Vector3.one;

        bullet.transform.RecursivelySetLayer(Mathf.RoundToInt(Mathf.Log(layerBulletShoot.value, 2.0f)));

        if (bullet.TryGetComponent<WeaponBullet>(out var w))
        {
            w.speed = weaponShoot.speedShoot;

            w.damageMin = weaponShoot.damageMinBullet;
            w.damageMax = weaponShoot.damageMaxBullet;

            w.amtPushHit = weaponShoot.amtPushHit;
            w.amtDampingHit = weaponShoot.amtDampingHit;

            w.    shakeRecoil = weaponShoot.    shakeRecoil;
            w.timeShakeRecoil = weaponShoot.timeShakeRecoil;

            w.hideBulletHole = weaponShoot.hideBulletHole;

            w.audioFXImpact = weaponShoot.audioFXImpact;
        }

        bullet.SetActive(true);
    }
}
