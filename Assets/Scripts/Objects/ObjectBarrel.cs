using System.Collections.Generic;
using UnityEngine;

public class ObjectBarrel : MonoBehaviour
{
    [SerializeField] private float  radiusExplode;
    [SerializeField] private float timeMinExplode;
    [SerializeField] private float timeMaxExplode;

    [SerializeField] private float damageMin;
    [SerializeField] private float damageMax;

    [SerializeField] private float    amtPushHit;
    [SerializeField] private float amtDampingHit;

    [SerializeField] private float timeShakeRecoil;
    [SerializeField] private float     shakeRecoil;

    [SerializeField] private Vector3      offsetFlare;
    [SerializeField] private GameObject visualFXFlare;
    [SerializeField] private DataSound   audioFXFlare;

    [SerializeField] private GameObject visualFXDestroy;
    [SerializeField] private DataSound   audioFXDestroy;

    private bool hasNotFlared;

    private float timeExplodeSecs;

    private void Start()
    {
        hasNotFlared = false;
        timeExplodeSecs = -1.0f;
    }

    private void Update()
    {
        if (timeExplodeSecs >= 0.0f && Time.time > timeExplodeSecs) Explode();
    }

    public void Flare()
    {
        if (hasNotFlared) return;
        hasNotFlared = false;

        timeExplodeSecs = Time.time + Random.Range(timeMinExplode, timeMaxExplode);

        GameObject visualFX = Instantiate(visualFXFlare, transform.position + transform.rotation * offsetFlare, Quaternion.LookRotation(transform.forward));
        visualFX.transform.SetParent(transform, true);
        visualFX.SetActive(true);

        audioFXFlare.Play(transform.position, transform, nLoops: 0);
    }

    public void Explode()
    {
        Dictionary<Transform, Vector3> targetsAndDiffs = new();

        Collider[] colliders = Physics.OverlapSphere(transform.position, radiusExplode);
        foreach (Collider collider in colliders)
        {
            Transform tTarget = collider.transform;

            Vector3 diffToTarget =
                (
                     collider is     BoxCollider ||
                     collider is  SphereCollider ||
                     collider is CapsuleCollider || 
                    (collider is    MeshCollider && (collider as MeshCollider).convex)
                        ? collider.ClosestPoint(transform.position)
                        : tTarget.position
                ) - transform.position;

            if (targetsAndDiffs.TryGetValue(tTarget, out Vector3 diffToTargetPrev))
            {
                float distToTarget     = diffToTarget    .magnitude;
                float distToTargetPrev = diffToTargetPrev.magnitude;

                if (distToTarget < distToTargetPrev) targetsAndDiffs[tTarget] = diffToTarget;

                break;
            }
            else targetsAndDiffs.Add(tTarget, diffToTarget);
        }

        foreach (var (target, diffToTarget) in targetsAndDiffs)
        {
            if (target.TryGetComponent<InteractionHit>(out var h)) h.ForceHit();

            float distToTarget = diffToTarget.magnitude;
            float amtIntensity = 1.0f - distToTarget / radiusExplode;

            Vector3 amtImpulse = amtIntensity * amtPushHit * diffToTarget.normalized;

            if (target.TryGetComponent<ControllerMovement>(out var m)) m.ApplyImpulse(amtImpulse, amtDampingHit);
            if (target.TryGetComponent<Rigidbody>(out var b))
            {
                Vector3 posImpulse = transform.position + diffToTarget;
                b.AddForceAtPosition(amtImpulse, posImpulse, ForceMode.Impulse);
            }

            if (target.TryGetComponent<InteractionCameraShake>(out var c))
            {
                c.    shakeRecoil =     shakeRecoil * amtIntensity;
                c.timeShakeRecoil = timeShakeRecoil * amtIntensity;

                c.Shake();
            }

            foreach (InteractionDamagable d in target.GetComponentsInChildren<InteractionDamagable>()) d.Damage(Random.Range(damageMin, damageMax) * amtIntensity);
        }

        GameObject visualFX = Instantiate(visualFXDestroy, transform.position, Quaternion.LookRotation(transform.up));
        visualFX.SetActive(true);

        audioFXDestroy.Play(transform.position);

        Destroy(this.gameObject);
    }
}
