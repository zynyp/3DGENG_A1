using UnityEngine;
using UnityEngine.Events;

public class InteractionHit : MonoBehaviour
{
    [SerializeField] private float thresholdHit;
    [SerializeField] private UnityEvent   onHit;

    [SerializeField] private LayerMask maskLayerFilter; 

    [SerializeField] private bool allowMultipleHits;

    private bool hasBeenHit;

    private void Start()
    {
        hasBeenHit = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if ((maskLayerFilter.value & (1 << collision.gameObject.layer)) == 0) return;

        ContactPoint contact = collision.GetContact(0);

        if (collision.transform.GetComponent<WeaponBullet>() == null) return;

        if (Vector3.Dot(-contact.normal, transform.up) >= thresholdHit && (allowMultipleHits || !hasBeenHit))
        {
            onHit.Invoke();
            hasBeenHit = true;
        }
    }

    public void ForceHit()
    {
        if (!allowMultipleHits && hasBeenHit) return;

        onHit.Invoke();
        hasBeenHit = true;
    }
}
