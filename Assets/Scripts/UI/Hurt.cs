using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Hurt : MonoBehaviour
{
    [SerializeField] private float timeFadeSecs;
    
    private Material material;

    private float alphaStart;
    private float  timeStartSecs;

    private static readonly int idTintOuter = Shader.PropertyToID("_TintOuter");

    private void Start()
    {
        Image image = GetComponent<Image>();

        // create copy manually since Images do not provide them
        material = Instantiate(image.material);
        image.material = material;

        alphaStart = material.GetColor(idTintOuter).a;

        timeStartSecs = Time.time;

        Destroy(gameObject, timeFadeSecs);
    }

    private void Update()
    {
        material.SetColor(idTintOuter, material.GetColor(idTintOuter).WithA((1.0f - (Time.time - timeStartSecs) / timeFadeSecs) * alphaStart));
    }
}
