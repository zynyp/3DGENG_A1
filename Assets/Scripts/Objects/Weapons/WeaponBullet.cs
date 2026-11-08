using System;
using System.Collections;

using UnityEngine;

using Random = UnityEngine.Random;

public class WeaponBullet : MonoBehaviour
{
    [SerializeField] private float durationMaxSecsLifetime;

    [SerializeField] private float distStartCheck;
    [SerializeField] private float distHitPopout;

    [SerializeField] private GameObject pfHole;

    [NonSerialized] public float speed;

    [NonSerialized] public float damageMin;
    [NonSerialized] public float damageMax;

    [NonSerialized] public float amtPushHit;

    private void Start()
    {
        bool willHit = Physics.Raycast(transform.position + transform.forward * distStartCheck, transform.forward, out RaycastHit hit);

        float lifetimeSecs = willHit ? hit.distance / speed : durationMaxSecsLifetime;

        if (willHit) 
        {
            StartCoroutine(CreateHoleAndDestroy(hit.transform, hit.point, hit.normal, lifetimeSecs));

            if (hit.transform.TryGetComponent<Rigidbody>(out var b)) b.AddForceAtPosition(transform.forward * amtPushHit, hit.point, ForceMode.Impulse);
            if (hit.transform.TryGetComponent<InteractionHit>(out var h)) h.ForceHit();
        }
        else Destroy(gameObject, lifetimeSecs);
    }

    private IEnumerator CreateHoleAndDestroy(Transform target, Vector3 pos, Vector3 direction, float delaySecs)
    {
        yield return new WaitForSeconds(delaySecs);
        
        GameObject hole = Instantiate(pfHole);
        hole.transform.SetPositionAndRotation(pos + direction * distHitPopout, Quaternion.FromToRotation(Vector3.up, direction) * Quaternion.AngleAxis(Random.Range(0.0f, 360.0f), Vector3.up));

        hole.transform.SetParent(target, true);

        hole.SetActive(true);

        Destroy(gameObject);
    }
}
