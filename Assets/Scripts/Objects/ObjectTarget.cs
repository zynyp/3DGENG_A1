using UnityEngine;
using UnityEngine.Events;

public class ObjectTarget : MonoBehaviour
{
    [SerializeField] private      float thresholdHit;
    [SerializeField] private UnityEvent        onHit;

    [SerializeField] private float transFall;

    private bool doFall;

    private void Start()
    {
        doFall = false;
    }

    private void Update()
    {
        if (doFall) Fall();
    }

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        if (Vector3.Dot(-contact.normal, transform.up) >= thresholdHit) onHit.Invoke();
    }

    private void Fall()
    {
        float rotation = Mathf.Repeat(transform.localEulerAngles.x, 360.0f);
        if (rotation > 180.0f) rotation -= 360.0f;
        
        transform.localRotation = Quaternion.AngleAxis(Mathf.LerpAngle(rotation, Mathf.Abs(rotation) < 90.0f ? 0.0f : 180.0f, transFall * Time.deltaTime), Vector3.right);
    }

    public void EnableFall()
    {
        doFall = true;
    }
}
