using UnityEngine;

public class ObjectCrate : MonoBehaviour
{
    [SerializeField] private GameObject visualFXDestroy;
    [SerializeField] private DataSound   audioFXDestroy;

    public void Explode()
    {
        GameObject visualFX = Instantiate(visualFXDestroy, transform.position, Quaternion.LookRotation(transform.up));
        visualFX.SetActive(true);

        audioFXDestroy.Play(transform.position);

        Destroy(this.gameObject);
    }
}
