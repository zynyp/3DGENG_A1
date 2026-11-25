using UnityEngine;

public class ObjectGoal : MonoBehaviour
{
    [SerializeField] private GameObject visualFXFire;
    [SerializeField] private DataSound   audioFXFire;
    [SerializeField] private Vector3      offsetFire;

    public void MakeFire()
    {
        GameObject visualFX = Instantiate(visualFXFire, transform.position + transform.rotation * offsetFire, Quaternion.LookRotation(transform.forward));
        visualFX.transform.SetParent(transform, true);
        visualFX.SetActive(true);

        audioFXFire.Play(transform.position, transform, nLoops: 0);
    }
}
