using UnityEngine;

public class ObjectTarget : MonoBehaviour
{
    [SerializeField] private float transDesaturate;
    [SerializeField] private float transFall      ;

    [SerializeField] private Transform tFace;

    [SerializeField] private DataSound audioFXHit;

    public bool DoDesaturate { get; set; }
    public bool DoFall       { get; set; }

    private Material material;

    private static readonly int id_Saturation = Shader.PropertyToID("_Saturation");

    private void Awake()
    {
        material = tFace.GetComponent<MeshRenderer>().material;
    }

    private void Start()
    {
        DoDesaturate = false;
        DoFall       = false;
    }

    private void Update()
    {
        if (DoDesaturate) Desaturate();
        if (DoFall      )       Fall();
    }

    private void Desaturate()
    {
        material.SetFloat(id_Saturation, Mathf.Lerp(material.GetFloat(id_Saturation), 0.0f, transDesaturate * Time.deltaTime));
    }

    private void Fall()
    {
        float rotation = Mathf.Repeat(transform.localEulerAngles.x, 360.0f);
        if (rotation > 180.0f) rotation -= 360.0f;
        
        transform.localRotation = Quaternion.AngleAxis(Mathf.LerpAngle(rotation, Mathf.Abs(rotation) < 90.0f ? 0.0f : 180.0f, transFall * Time.deltaTime), Vector3.right);
    }

    public void PlayHit()
    {
        audioFXHit.Play(transform.position);
    }
}
