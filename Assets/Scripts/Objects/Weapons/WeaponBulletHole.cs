using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class WeaponBulletHole : MonoBehaviour
{
    [SerializeField] private Texture2D[] textures;

    [SerializeField] private float timeFadeSecs;
    [SerializeField] private float timeDestroySecs;

    private Material material;

    private float timeCreationSecs;

    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material;
    }

    private void Start()
    {
        timeCreationSecs = Time.time;
        Destroy(gameObject, timeDestroySecs);

        material.mainTexture = textures[Random.Range(0, textures.Length)];
    }

    private void Update()
    {
        float durationLifetimeSecs = Time.time - timeCreationSecs;
        if (durationLifetimeSecs > timeFadeSecs) material.color = material.color.WithA(1.0f - (durationLifetimeSecs - timeFadeSecs) / (timeDestroySecs - timeFadeSecs));
    }
}
