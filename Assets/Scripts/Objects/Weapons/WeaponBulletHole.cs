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

    [SerializeField] private GameObject visualFXImpactSparks;

    [SerializeField] private GameObject visualFXImpactDefault;

    [SerializeField] private GameObject visualFXImpactEnemy;
    [SerializeField] private GameObject visualFXImpactEnemyDrop;

    [SerializeField] private GameObject visualFXImpactWood;
    [SerializeField] private GameObject visualFXImpactMetal;

    [NonSerialized] public DataSound audioFXImpact;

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

        switch (impactType)
        {
            case ImpactType.Default:
            {
                Instantiate(visualFXImpactDefault, transform.position, Quaternion.LookRotation(transform.up));
                Instantiate(visualFXImpactSparks, transform.position, Quaternion.LookRotation(transform.up));

                break;
            }
                
            case ImpactType.Enemy:
            {
                Instantiate(visualFXImpactEnemy, transform.position, Quaternion.LookRotation(transform.up));
                Instantiate(visualFXImpactEnemyDrop, transform.position, Quaternion.LookRotation(transform.up));

                break;
            }
                
            case ImpactType.Wood:
            {
                Instantiate(visualFXImpactWood, transform.position, Quaternion.LookRotation(transform.up));
                break;
            }
                
            case ImpactType.Metal:
            {
                Instantiate(visualFXImpactMetal, transform.position, Quaternion.LookRotation(transform.up));
                break;
            }
        }

        audioFXImpact.Play(transform.position);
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

                "Wood" => ImpactType.Wood,
                "Metal" => ImpactType.Metal,

                _ => ImpactType.Default
            };
    }
}
