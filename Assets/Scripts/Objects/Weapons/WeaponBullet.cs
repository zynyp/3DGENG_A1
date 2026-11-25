using System;
using System.Collections;

using UnityEngine;

using Random = UnityEngine.Random;

public class WeaponBullet : MonoBehaviour
{
    [SerializeField] private float durationMaxSecsLifetime;

    [SerializeField] private float distStartCheck;
    [SerializeField] private float distMaxCheck;
    [SerializeField] private float distHitPopout;

    [SerializeField] private GameObject pfHole;

    [SerializeField] private LayerMask layerRaycast;

    [NonSerialized] public float speed;

    [NonSerialized] public float damageMin;
    [NonSerialized] public float damageMax;

    [NonSerialized] public float    amtPushHit;
    [NonSerialized] public float amtDampingHit;

    [NonSerialized] public float timeShakeRecoil;
    [NonSerialized] public float shakeRecoil;

    [NonSerialized] public DataSound audioFXImpact;

    [NonSerialized] public bool hideBulletHole;

    private void Start()
    {
        bool willHit = Physics.Raycast(transform.position + transform.forward * distStartCheck, transform.forward, out RaycastHit hit, distMaxCheck, layerRaycast);

        float lifetimeSecs = willHit ? hit.distance / speed : durationMaxSecsLifetime;

        if (willHit) StartCoroutine(HitObject(hit.transform, hit.point, hit.normal, lifetimeSecs));
        else Destroy(gameObject, lifetimeSecs);
    }

    private void Update()
    {
        transform.position += speed * Time.deltaTime * transform.forward;
    }

    private IEnumerator HitObject(Transform target, Vector3 pos, Vector3 direction, float delaySecs)
    {
        yield return new WaitForSeconds(delaySecs);

        if (target.TryGetComponent<InteractionHit>(out var h)) h.ForceHit();
        foreach (InteractionDamagable d in target.GetComponentsInChildren<InteractionDamagable>()) d.Damage(Random.Range(damageMin, damageMax));

        if (target.TryGetComponent<Rigidbody>(out var b)) b.AddForceAtPosition(transform.forward * amtPushHit, pos, ForceMode.Impulse);
        if (target.TryGetComponent<ControllerMovement>(out var m)) m.ApplyImpulse(transform.forward * amtPushHit, amtDampingHit);

        if (target.TryGetComponent<InteractionCameraShake>(out var c))
        {
            c.    shakeRecoil =     shakeRecoil;
            c.timeShakeRecoil = timeShakeRecoil;

            c.Shake();
        }

        if (hideBulletHole)
        {
            Destroy(gameObject);
            yield break;
        }

        GameObject hole = Instantiate(pfHole);
        hole.transform.SetPositionAndRotation(pos + direction * distHitPopout, Quaternion.FromToRotation(Vector3.up, direction) * Quaternion.AngleAxis(Random.Range(0.0f, 360.0f), Vector3.up));

        if (
            !Mathf.Approximately(transform.localScale.x, 0.0f) ||
            !Mathf.Approximately(transform.localScale.y, 0.0f) ||
            !Mathf.Approximately(transform.localScale.z, 0.0f)
        ) hole.transform.localScale += transform.localScale.WithY(0.0f);

        hole.transform.SetParent(target, true);

        if (hole.TryGetComponent<WeaponBulletHole>(out var wb))
        {
            wb.audioFXImpactBullet = audioFXImpact;
            wb.impactType = WeaponBulletHole.Transform2ImpactType(target);
        }

        hole.SetActive(true);
        Destroy(gameObject);
    }
}
