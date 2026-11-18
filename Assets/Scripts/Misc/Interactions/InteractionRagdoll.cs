using UnityEngine;

public class InteractionRagdoll : MonoBehaviour
{
    public void BecomeRagdoll()
    {
        if (transform.TryGetComponent<Rigidbody>(out var b)) b.useGravity = true;
        else gameObject.AddComponent<Rigidbody>();
        
        if (transform.TryGetComponent<CharacterController>(out var c)) c.enabled = false;
        if (transform.TryGetComponent<ControllerMovement>(out var m)) m.enabled = false;
    }
}
