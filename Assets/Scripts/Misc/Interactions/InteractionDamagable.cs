using UnityEngine;
using UnityEngine.Events;

public class InteractionDamagable : MonoBehaviour
{
    [SerializeField] private MeshRenderer rendererBlush;

    [SerializeField] private Color colorBlush;
    [SerializeField] private Color   colorDie;

    [SerializeField] private float timeMaxShade;
    [SerializeField] private float   transShade;

    [SerializeField] private float healthMax;

    [SerializeField] private UnityEvent onDamage;
    [SerializeField] private UnityEvent onDead;

    private Material material;

    private float shade;

    public float Health { get; private set; }
    public float HealthMax { get; private set; }

    private float timeStartDamage;

    private void Start()
    {
        if (rendererBlush != null)
        {
            material = rendererBlush.material;
            material.color = colorBlush.WithA(0.0f);

            shade = 0.0f;
        }

        HealthMax = healthMax;
        Health = HealthMax;

        timeStartDamage = -Mathf.Infinity;
    }

    private void Update()
    {
        if (rendererBlush == null) return;

        float tShade = Time.time - timeStartDamage;
        shade = tShade < timeMaxShade || Health <= 0.0f ? Mathf.Clamp01(tShade / timeMaxShade) : Mathf.Lerp(shade, 0.0f, transShade * Time.deltaTime);

        Color color = Health > 0.0f ? colorBlush : colorDie;
        material.color = color.WithA(color.a * shade);
    }

    public void Damage(float damage)
    {
        if (Health <= 0.0f) return;

        Health -= damage;

        if (Health > 0.0f) onDamage.Invoke();
        else               onDead  .Invoke();

        timeStartDamage = Time.time;
    }
}
