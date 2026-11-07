using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(ControllerMovement))]
[RequireComponent(typeof(ControllerInput   ))]
public class ControllerWeapon : MonoBehaviour
{
    [SerializeField] private Transform tHand;
    [SerializeField] private LayerMask layerAlwaysOnTop;

    [SerializeField] private Transform tCrosshair;
    [SerializeField] private Transform tCrosshairCross;

    [SerializeField] private float      amtDrop;
    [SerializeField] private Vector3 offsetDrop;

    private ControllerMovement controllerMovement;
    private ControllerInput    controllerInput;

    private DataWeapon? weapon;
    private Transform? tWeapon;

    private Transform? tWeaponParentPrev;
    private int          weaponLayerPrev;

    private InputMain input;
    private new Camera camera;

    private Vector3 posHandNormal;

    private float timeStartShoot;
    private float rotationRecoil;
    
    private void Awake()
    {
        input = new(); // must be assigned here since OnEnable() runs before Start()
        camera = GetComponentInChildren<Camera>();

        controllerMovement = GetComponent<ControllerMovement>();
        controllerInput    = GetComponent<ControllerInput   >();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Start()
    {
        tCrosshairCross.gameObject.SetActive(false);

        weapon = null;
        tWeapon = null;

        tWeaponParentPrev = null;
        weaponLayerPrev = -1;

        posHandNormal = tHand.localPosition;

        timeStartShoot = 0.0f;
        rotationRecoil = 0.0f;
    }

    private void Update()
    {
        Shoot();
        Focus();
        Recoil();
    }

    private void Shoot()
    {
        if (weapon == null) return;

        if (Time.time - timeStartShoot > weapon.cooldownSecsShoot && input.Player.Shoot.IsPressed())
        {
            timeStartShoot = Time.time;

            controllerMovement.ApplyImpulse(weapon.amtRecoil * -transform.forward, weapon.dampingRecoil);

            GameObject bullet = Instantiate(weapon.pfBullet);

            Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(weapon.rangeAngShoot * Mathf.Deg2Rad);

            Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
            bullet.transform.forward = Quaternion.LookRotation(camera.transform.forward) * directionLocal;

            bullet.transform.position = camera.transform.position + bullet.transform.forward * weapon.distStartShoot;

            if (bullet.TryGetComponent<WeaponBullet>(out var w))
            {
                w.speed = weapon.speedShoot;
                w.amtPushHit = weapon.amtPushHit;
            }
         
            bullet.SetActive(true);
        }
    }

    private void Focus()
    {
        if (weapon == null) return;

        bool isCrouching = controllerInput.stateMovement == ControllerInput.StateMovement.Crouch;

        tHand.localPosition = Vector3.Lerp(tHand.localPosition, isCrouching ? weapon.posFocus : posHandNormal, weapon.transFocus * Time.deltaTime);

        tCrosshair     .gameObject.SetActive(!isCrouching);
        tCrosshairCross.gameObject.SetActive( isCrouching);
    }

    private void Recoil()
    {
        if (weapon == null) return;

        rotationRecoil =
            Time.time - timeStartShoot < weapon.timeReturnRecoil
                ? weapon.torqueRecoil * (Time.time - timeStartShoot) / weapon.timeReturnRecoil
                : Mathf.Lerp(rotationRecoil, 0.0f, weapon.transRecoil * Time.deltaTime);

        tWeapon.localRotation =
            Quaternion.AngleAxis(weapon.azimuthPickup, Vector3.up) *
            Quaternion.AngleAxis(weapon.altitudePickup, Vector3.right) *
            Quaternion.AngleAxis(rotationRecoil, Vector3.forward);

        controllerInput.cameraOffset = Time.time - timeStartShoot < weapon.timeShakeRecoil ? Random.insideUnitCircle * weapon.shakeRecoil : Vector3.zero;
    }

    public void Pickup(WeaponObject weapon)
    {
        this.weapon = weapon.data;
        tWeapon = weapon.transform;

        tWeaponParentPrev = tWeapon.parent;
        tWeapon.SetParent(tHand);

        static void RecursivelySetLayer(Transform transform, int layer)
        {
            transform.gameObject.layer = layer;
            foreach (Transform tChild in transform) RecursivelySetLayer(tChild, layer);
        }

        weaponLayerPrev = tWeapon.gameObject.layer;
        RecursivelySetLayer(tWeapon, Mathf.RoundToInt(Mathf.Log(layerAlwaysOnTop.value, 2.0f)));

        tWeapon.SetLocalPositionAndRotation(
            Vector3.zero,

            Quaternion.AngleAxis(this.weapon. azimuthPickup, Vector3.up   ) *
            Quaternion.AngleAxis(this.weapon.altitudePickup, Vector3.right)
        );

        if (tWeapon.TryGetComponent<Rigidbody>(out var b))
        {
            b.useGravity = false;

            b.linearVelocity = Vector3.zero;
            b.angularVelocity = Vector3.zero;
        }

        Collider[] colliders = tWeapon.GetComponents<Collider>();
        foreach (Collider collider in colliders) collider.enabled = false;
    }

    public void Drop()
    {
        if (tWeapon == null) return;

        Collider[] colliders = tWeapon.GetComponents<Collider>();
        foreach (Collider collider in colliders) collider.enabled = true;

        if (tWeapon.TryGetComponent<Rigidbody>(out var b))
        {
            b.useGravity = true;
            b.AddForce(amtDrop * camera.transform.forward, ForceMode.Impulse);
        }

        tWeapon.localPosition += offsetDrop;

        static void RecursivelySetLayer(Transform transform, int layer)
        {
            transform.gameObject.layer = layer;
            foreach (Transform tChild in transform) RecursivelySetLayer(tChild, layer);
        }

        RecursivelySetLayer(tWeapon, weaponLayerPrev);
        weaponLayerPrev = -1;

        tWeapon.SetParent(tWeaponParentPrev, true);
        tWeaponParentPrev = null;

        tWeapon = null;
        weapon = null;

        controllerInput.statePeer = ControllerInput.StatePeer.None;
    }
}
