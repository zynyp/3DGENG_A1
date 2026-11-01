using UnityEngine;

public class ControllerWeapon : MonoBehaviour
{
    [SerializeField] private float        speedShoot;
    [SerializeField] private float     rangeAngShoot;
    [SerializeField] private float    distStartShoot;
    [SerializeField] private float cooldownSecsShoot;
    
    [SerializeField] private GameObject pfBullet;

    private InputMain input;
    private new Camera camera;

    private float timeStartShoot;

    private void Awake()
    {
        input = new(); // must be assigned here since OnEnable() runs before Start()
        camera = GetComponentInChildren<Camera>();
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
        timeStartShoot = 0.0f;
    }

    private void Update()
    {
        if ((Time.time - timeStartShoot) > cooldownSecsShoot && input.Player.Shoot.WasPressedThisFrame())
        {
            timeStartShoot = Time.time;

            GameObject bullet = Instantiate(pfBullet);

            Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(rangeAngShoot * Mathf.Deg2Rad);

            Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
            bullet.transform.forward = Quaternion.LookRotation(camera.transform.forward) * directionLocal;

            bullet.transform.position = camera.transform.position + bullet.transform.forward * distStartShoot;

            if (bullet.TryGetComponent<WeaponBullet>(out var w)) w.speed = speedShoot;

            bullet.SetActive(true);
        }
    }
}
