using System.Collections;
using UnityEngine;

public class WeaponBullet : MonoBehaviour
{
    [SerializeField] private float durationMaxSecsLifetime;
    [SerializeField] private float distStartCheck;

    [SerializeField] private GameObject pfHole;

    public float speed;

    private void Start()
    {
        float lifetimeSecs = durationMaxSecsLifetime;

        if (Physics.Raycast(transform.position + transform.forward * distStartCheck, transform.forward, out RaycastHit hit))
        {
            lifetimeSecs = hit.distance / speed;
            StartCoroutine(CreateHole(hit.point, hit.normal, lifetimeSecs));
        }

        Destroy(gameObject, lifetimeSecs);
    }

    private IEnumerator CreateHole(Vector3 pos, Vector3 direction, float delaySecs)
    {
        yield return new WaitForSeconds(delaySecs);

        GameObject hole = Instantiate(pfHole);

        hole.transform.position = pos;
        hole.transform.forward = direction;

        hole.SetActive(true);
    }
}
