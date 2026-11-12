using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private float transRotation;
    [SerializeField] private bool fixPosition;

    private new Camera camera;

    private Vector3 posStart;

    private void Awake()
    {
        camera = GetComponentInParent<Canvas>().worldCamera;
    }

    private void Start()
    {
        posStart = transform.position - transform.parent.position;
    }

    private void Update()
    {
        Quaternion rotationPrev = transform.rotation;

        transform.LookAt(camera.transform.position);
        transform.rotation = Quaternion.Slerp(rotationPrev, transform.rotation, transRotation * Time.deltaTime);

        if (fixPosition) transform.position = transform.parent.position + posStart;
    }
}
