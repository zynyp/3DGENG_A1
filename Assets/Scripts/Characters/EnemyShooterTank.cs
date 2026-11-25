using UnityEngine;

[RequireComponent(typeof(ControllerMovement))]
[RequireComponent(typeof(InteractionDamagable))]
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

    [SerializeField] private float amtDampingRotate;

    [SerializeField] private float speedMulRetreat;

    [SerializeField] private Vector3  offsetCheckJump;
    [SerializeField] private float   distMaxCheckJump;
    [SerializeField] private float distStartCheckJump;

    [SerializeField] private DataWeapon     weaponShoot;
    [SerializeField] private LayerMask layerBulletShoot;

    private      StateMovement movement;
    private ControllerMovement controllerMovement;

    private InteractionDamagable interactionDamagable;

    private float timeShoot;

    private void Awake()
    {
        controllerMovement = GetComponent<ControllerMovement>();
        interactionDamagable = GetComponent<InteractionDamagable>();
    }

    private void Start()
    {
        if (interactionDamagable.Health <= 0.0f)
        {
            enabled = false;
            return;
        }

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

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(diffToTarget), amtDampingRotate * Time.deltaTime);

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
