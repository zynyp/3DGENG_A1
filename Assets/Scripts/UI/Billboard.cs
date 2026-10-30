using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private float transRotation;
    private new Camera camera;

    private void Awake()
    {
        camera = GetComponentInParent<Canvas>().worldCamera;
    }

    private void Update()
    {
        Quaternion rotationPrev = transform.rotation;

        transform.LookAt(camera.transform.position);
        transform.rotation = Quaternion.Slerp(rotationPrev, transform.rotation, transRotation * Time.deltaTime);
    }
}
