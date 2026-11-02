using System;
using UnityEngine;

using Random = UnityEngine.Random;

public class ControllerWeapon : MonoBehaviour
{
    [NonSerialized] public DataWeapon? data;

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
        data = null;
        timeStartShoot = 0.0f;
    }

    private void Update()
    {
        if (data == null) return;

        if ((Time.time - timeStartShoot) > data.cooldownSecsShoot && input.Player.Shoot.WasPressedThisFrame())
        {
            timeStartShoot = Time.time;

            GameObject bullet = Instantiate(data.pfBullet);

            Vector2 posScreenTarget = Random.insideUnitCircle * Mathf.Tan(data.rangeAngShoot * Mathf.Deg2Rad);

            Vector3 directionLocal = new Vector3(posScreenTarget.x, posScreenTarget.y, 1.0f).normalized;
            bullet.transform.forward = Quaternion.LookRotation(camera.transform.forward) * directionLocal;

            bullet.transform.position = camera.transform.position + bullet.transform.forward * data.distStartShoot;

            if (bullet.TryGetComponent<WeaponBullet>(out var w)) w.speed = data.speedShoot;

            bullet.SetActive(true);
        }
    }
}
