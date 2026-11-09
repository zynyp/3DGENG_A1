using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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

    [SerializeField] private float yOffsetSwitchHand;

    [SerializeField] private float      amtDrop;
    [SerializeField] private Vector3 offsetDrop;

    [SerializeField] private Hotbar hotbar;
    [SerializeField] private Image ringCooldown;

    private ControllerMovement controllerMovement;
    private ControllerInput    controllerInput;

    private WeaponInfo?[] weapons;
    private int iWeapon;

    private WeaponInfo? WeaponCurr { get { return weapons[iWeapon]; } }

    private InputMain input;
    private new Camera camera;

    private Vector3   posHandNormal;
    private float yOffsetHand;

    private bool timeFromShooting;

    private float timeStartShoot;
    private Vector3 rotationRecoil;

    private Material materialRingCooldown;
    private float angleEndNormal;

    private static readonly int idAngleEnd = Shader.PropertyToID("_AngleEnd");
    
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
        yOffsetHand = 0.0f;

        timeFromShooting = false;

        timeStartShoot = 0.0f;
        rotationRecoil = Vector3.zero;

        materialRingCooldown = ringCooldown.material;
        angleEndNormal = materialRingCooldown.GetFloat(idAngleEnd);
    }

    private void Update()
    {
        Shoot();
        Focus();
        Recoil();

        Hit();
        Reload();

        Switch();

        materialRingCooldown.SetFloat(idAngleEnd,
            WeaponCurr == null
                ? 0.0f
                : (
                    timeFromShooting
                        ? 1.0f - (Time.time - timeStartShoot) / WeaponCurr.Value.data.cooldownSecsShoot
                        : (timeStartShoot - Time.time) / WeaponCurr.Value.data.cooldownSecsPickup
                ) * angleEndNormal
        );
    }

    private void Shoot()
    {
        if (WeaponCurr == null) return;

        DataWeapon weapon = WeaponCurr.Value.data;

        if (Time.time - timeStartShoot > (timeFromShooting ? weapon.cooldownSecsShoot : 0.0f) && input.Player.Shoot.IsPressed())
        {
            timeStartShoot = Time.time;
            timeFromShooting = true;

            controllerMovement.ApplyImpulse(weapon.amtRecoil * -transform.forward, weapon.dampingRecoil);

            GameObject bullet = Instantiate(weapon.pfBullet);

            Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(weapon.rangeAngShoot * Mathf.Deg2Rad);

            Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
            bullet.transform.forward = Quaternion.LookRotation(camera.transform.forward) * directionLocal;

            bullet.transform.position = camera.transform.position + bullet.transform.forward * weapon.distStartShoot;
            bullet.transform.localScale = weapon.scaleBullet * Vector3.one;

            if (bullet.TryGetComponent<WeaponBullet>(out var w))
            {
                w.speed = weapon.speedShoot;

                w.damageMin = weapon.damageMinBullet;
                w.damageMax = weapon.damageMaxBullet;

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

        yOffsetHand = Mathf.Clamp01((timeStartShoot - Time.time) / weapon.cooldownSecsPickup) * yOffsetSwitchHand;
        tHand.localPosition = Vector3.Lerp(tHand.localPosition - yOffsetHand * Vector3.up, isCrouching ? weapon.posFocus : posHandNormal, weapon.transFocus * Time.deltaTime) + yOffsetHand * Vector3.up;

        tCrosshair     .gameObject.SetActive(!isCrouching);
        tCrosshairCross.gameObject.SetActive( isCrouching);
    }

    private void Recoil()
    {
        if (WeaponCurr == null) return;

        DataWeapon weapon = WeaponCurr.Value.data;
        Transform tWeapon = WeaponCurr.Value.transform;

        float tShoot = Time.time - timeStartShoot;

        rotationRecoil =
            timeFromShooting && 0.0f <= tShoot && tShoot < weapon.timeReturnRecoil
                ? weapon.torqueRecoil * Mathf.Clamp01(tShoot / weapon.timeReturnRecoil) :
            tShoot < 0.0f
                ? weapon.rotationPickup * Mathf.Clamp01(-tShoot / weapon.cooldownSecsPickup)
                : Vector3.Lerp(rotationRecoil, Vector3.zero, weapon.transRecoil * Time.deltaTime);

        tWeapon.localRotation =
            Quaternion.AngleAxis(rotationRecoil.y + weapon. azimuthPickup, Vector3.up     ) *
            Quaternion.AngleAxis(rotationRecoil.x + weapon.altitudePickup, Vector3.right  ) *
            Quaternion.AngleAxis(rotationRecoil.z                        , Vector3.forward);

        controllerInput.cameraOffset = timeFromShooting && 0.0f <= tShoot && tShoot < weapon.timeShakeRecoil ? Random.insideUnitCircle * weapon.shakeRecoil : Vector3.zero;
    }

    private void Hit()
    {
        if (
            WeaponCurr == null ||
            controllerInput.stateMovement == ControllerInput.StateMovement.Crouch
        ) return;

        if (input.Player.Hit.WasPressedThisFrame()) Debug.Log("Hitting...");
    }

    private void Reload()
    {
        if (WeaponCurr == null) return;

        if (input.Player.Reload.WasPressedThisFrame()) Debug.Log("Reloading...");
    }

    private void Switch()
    {
        int iSelected = iWeapon;

        float yScroll = input.Player.SwitchScroll.ReadValue<float>();

        if (input.Player.SwitchPrev.WasPressedThisFrame() || (!Mathf.Approximately(yScroll, 0.0f) && yScroll > 0.0f)) iSelected = iWeapon >                  0 ? iWeapon - 1 : weapons.Length - 1;
        if (input.Player.SwitchNext.WasPressedThisFrame() || (!Mathf.Approximately(yScroll, 0.0f) && yScroll < 0.0f)) iSelected = iWeapon < weapons.Length - 1 ? iWeapon + 1 :                  0;

        if (input.Player.Inventory1.WasPressedThisFrame()) iSelected = 0;
        if (input.Player.Inventory2.WasPressedThisFrame()) iSelected = 1;
        if (input.Player.Inventory3.WasPressedThisFrame()) iSelected = 2;

        if (iSelected != iWeapon)
        {
            iWeapon = iSelected;

            hotbar.SetSelection(iWeapon);

            if (WeaponCurr != null)
            {
                timeStartShoot = Time.time + WeaponCurr.Value.data.cooldownSecsPickup;
                timeFromShooting = false;
            }
        }

        foreach (WeaponInfo? info in weapons)
            if (info != null) info.Value.transform.gameObject.SetActive(false);

        if (WeaponCurr != null) WeaponCurr.Value.transform.gameObject.SetActive(true);
    }

    public void Pickup(WeaponObject weapon)
    {
        int iSelected = iWeapon;

        // checks inventory slot availiability

        {
            int i = 0;
            for (; i < weapons.Length; i++, iSelected = iSelected < weapons.Length - 1 ? iSelected + 1 : 0)
                if (weapons[iSelected] == null) break;
            
            if (i == weapons.Length) return; // if all the inventory slots are taken, do not pick up the weapon.
        }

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

        iWeapon = iSelected;

        hotbar.SetSelection(iWeapon);
        hotbar.SetIcon     (iWeapon, data.icon);

        if (WeaponCurr != null)
        {
            timeStartShoot = Time.time + WeaponCurr.Value.data.cooldownSecsPickup;
            timeFromShooting = false;
        }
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
        
        hotbar.SetIcon(iWeapon, null);

        weapons[iWeapon] = null;
    }
}
