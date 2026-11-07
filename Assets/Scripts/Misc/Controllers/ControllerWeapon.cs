using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(ControllerMovement))]
[RequireComponent(typeof(ControllerInput   ))]
public class ControllerWeapon : MonoBehaviour
{
    private struct WeaponInfo
    {
        public DataWeapon data;
        public Transform transform;

        public Transform tParentPrev;
        public int         layerPrev;
    }

    [SerializeField] private Transform tHand;
    [SerializeField] private LayerMask layerAlwaysOnTop;

    [SerializeField] private Transform tCrosshair;
    [SerializeField] private Transform tCrosshairCross;

    [SerializeField] private float      amtDrop;
    [SerializeField] private Vector3 offsetDrop;

    private ControllerMovement controllerMovement;
    private ControllerInput    controllerInput;

    private WeaponInfo?[] weapons;
    private int iWeapon;

    private WeaponInfo? WeaponCurr { get { return weapons[iWeapon]; } }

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

        weapons = new WeaponInfo?[3];
        iWeapon = 0;

        posHandNormal = tHand.localPosition;

        timeStartShoot = 0.0f;
        rotationRecoil = 0.0f;
    }

    private void Update()
    {
        Shoot();
        Focus();
        Recoil();

        Hit();
        Reload();

        Switch();
    }

    private void Shoot()
    {
        if (WeaponCurr == null) return;

        DataWeapon weapon = WeaponCurr.Value.data;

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
        if (WeaponCurr == null) return;

        DataWeapon weapon = WeaponCurr.Value.data;

        bool isCrouching = controllerInput.stateMovement == ControllerInput.StateMovement.Crouch;

        tHand.localPosition = Vector3.Lerp(tHand.localPosition, isCrouching ? weapon.posFocus : posHandNormal, weapon.transFocus * Time.deltaTime);

        tCrosshair     .gameObject.SetActive(!isCrouching);
        tCrosshairCross.gameObject.SetActive( isCrouching);
    }

    private void Recoil()
    {
        if (WeaponCurr == null) return;

        DataWeapon weapon = WeaponCurr.Value.data;
        Transform tWeapon = WeaponCurr.Value.transform;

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

    private void Hit()
    {
        if (
            WeaponCurr == null ||
            controllerInput.stateMovement == ControllerInput.StateMovement.Crouch
        ) return;

        Debug.Log("Hitting...");
    }

    private void Reload()
    {
        if (WeaponCurr == null) return;

        Debug.Log("Reloading...");
    }

    private void Switch()
    {
        if (input.Player.SwitchPrev.WasPressedThisFrame()) iWeapon = iWeapon >                  0 ? iWeapon - 1 : weapons.Length - 1;
        if (input.Player.SwitchNext.WasPressedThisFrame()) iWeapon = iWeapon < weapons.Length - 1 ? iWeapon + 1 :                  0;

        if (input.Player.Inventory1.WasPressedThisFrame()) iWeapon = 0;
        if (input.Player.Inventory2.WasPressedThisFrame()) iWeapon = 1;
        if (input.Player.Inventory3.WasPressedThisFrame()) iWeapon = 2;

        for (int i = 0; i < weapons.Length; i++)
        {
            WeaponInfo? info = weapons[i];
            if (info != null) info.Value.transform.gameObject.SetActive(i == iWeapon);
        }
    }

    public void Pickup(WeaponObject weapon)
    {
        int iSelected = iWeapon;

        for (int i = 0; i < weapons.Length; i++, iSelected = iSelected < weapons.Length - 1 ? iSelected + 1 : 0)
            if (weapons[iSelected] == null) break;

        WeaponInfo info = new()
        {
            data = weapon.data,
            transform = weapon.transform,

            tParentPrev = weapon.transform.parent,
              layerPrev = weapon.gameObject.layer
        };

        DataWeapon data = info.data;
        Transform tWeapon = info.transform;

        tWeapon.SetParent(tHand);

        static void RecursivelySetLayer(Transform transform, int layer)
        {
            transform.gameObject.layer = layer;
            foreach (Transform tChild in transform) RecursivelySetLayer(tChild, layer);
        }

        RecursivelySetLayer(tWeapon, Mathf.RoundToInt(Mathf.Log(layerAlwaysOnTop.value, 2.0f)));

        tWeapon.SetLocalPositionAndRotation(
            Vector3.zero,

            Quaternion.AngleAxis(data. azimuthPickup, Vector3.up   ) *
            Quaternion.AngleAxis(data.altitudePickup, Vector3.right)
        );

        if (tWeapon.TryGetComponent<Rigidbody>(out var b))
        {
            b.useGravity = false;

            b.linearVelocity = Vector3.zero;
            b.angularVelocity = Vector3.zero;
        }

        Collider[] colliders = tWeapon.GetComponents<Collider>();
        foreach (Collider collider in colliders) collider.enabled = false;

        weapons[iSelected] = info;
    }

    public void Drop()
    {
        if (WeaponCurr == null) return;

        Transform tWeapon = WeaponCurr.Value.transform;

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

        RecursivelySetLayer(tWeapon, WeaponCurr.Value.layerPrev);
        tWeapon.SetParent(WeaponCurr.Value.tParentPrev, true);

        weapons[iWeapon] = null;

        controllerInput.statePeer = ControllerInput.StatePeer.None;
    }
}
