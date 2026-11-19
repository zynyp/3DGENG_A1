using UnityEngine;

public class ObjectCrate : MonoBehaviour
{
    [SerializeField] private GameObject visualFXDestroy;
    [SerializeField] private DataSound   audioFXDestroy;

    public void Explode()
    {
        Instantiate(visualFXDestroy, transform.position, Quaternion.LookRotation(transform.up));
        visualFXDestroy.SetActive(true);

        audioFXDestroy.Play(transform.position);

        Destroy(this.gameObject);
    }
}
