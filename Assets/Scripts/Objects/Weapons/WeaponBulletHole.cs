using System;
using UnityEngine;

using Random = UnityEngine.Random;

[RequireComponent(typeof(MeshRenderer))]
public class WeaponBulletHole : MonoBehaviour
{
    public enum ImpactType
    { 
        Default,

        Enemy,

        Wood,
        Metal
    }

    [SerializeField] private Texture2D[] textures;

    [SerializeField] private float timeFadeSecs;
    [SerializeField] private float timeDestroySecs;

    [SerializeField] private GameObject visualFXImpactDefault;

    [SerializeField] private GameObject visualFXImpactEnemy;

    [SerializeField] private GameObject visualFXImpactWood;
    [SerializeField] private GameObject visualFXImpactMetal;

    [SerializeField] private DataSound audioFXImpactDefault;
                                        
    [SerializeField] private DataSound audioFXImpactEnemy;
                                        
    [SerializeField] private DataSound audioFXImpactWood;
    [SerializeField] private DataSound audioFXImpactMetal;

    [NonSerialized] public DataSound audioFXImpactBullet;

    [NonSerialized] public ImpactType impactType;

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

        GameObject visualFXImpact = impactType switch
        {
            ImpactType.Default => visualFXImpactDefault,

            ImpactType.Enemy => visualFXImpactEnemy,

            ImpactType.Wood  => visualFXImpactWood,
            ImpactType.Metal => visualFXImpactMetal,

            _ => visualFXImpactDefault
        };

        GameObject visualFX = Instantiate(visualFXImpact, transform.position, Quaternion.LookRotation(transform.up), transform.parent);
        visualFX.SetActive(true);

        DataSound audioFXImpact = impactType switch
        {
            ImpactType.Default => audioFXImpactDefault,

            ImpactType.Enemy => audioFXImpactEnemy,

            ImpactType.Wood  => audioFXImpactWood,
            ImpactType.Metal => audioFXImpactMetal,

            _ => audioFXImpactDefault
        };

        if (audioFXImpact != null) audioFXImpact.Play(transform.position);

        audioFXImpactBullet.Play(transform.position);
    }

    private void Update()
    {
        float durationLifetimeSecs = Time.time - timeCreationSecs;
        if (durationLifetimeSecs > timeFadeSecs) material.color = material.color.WithA(1.0f - (durationLifetimeSecs - timeFadeSecs) / (timeDestroySecs - timeFadeSecs));
    }

    public static ImpactType Transform2ImpactType(Transform transform)
    {
        return
            transform.tag switch
            {
                "Enemy" => ImpactType.Enemy,

                "Wood"  => ImpactType.Wood,
                "Metal" => ImpactType.Metal,

                _ => ImpactType.Default
            };
    }
}
