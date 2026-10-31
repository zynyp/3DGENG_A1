using UnityEngine;

public class ObjectTarget : MonoBehaviour
{
    [SerializeField] private float transFall;
    public bool DoFall { get; set; }

    private void Start()
    {
        DoFall = false;
    }

    private void Update()
    {
        if (DoFall) Fall();
    }

    private void Fall()
    {
        float rotation = Mathf.Repeat(transform.localEulerAngles.x, 360.0f);
        if (rotation > 180.0f) rotation -= 360.0f;
        
        transform.localRotation = Quaternion.AngleAxis(Mathf.LerpAngle(rotation, Mathf.Abs(rotation) < 90.0f ? 0.0f : 180.0f, transFall * Time.deltaTime), Vector3.right);
    }
}
