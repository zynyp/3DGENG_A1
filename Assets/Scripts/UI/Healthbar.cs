using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Healthbar : MonoBehaviour
{
    [SerializeField] private InteractionDamagable interactableDamagable;

    [SerializeField] private Transform tBar;
    [SerializeField] private float transBar;

    [SerializeField] private float      transAppear;
    [SerializeField] private float timeOpaqueAppear;
    [SerializeField] private float timeReturnAppear;

    [SerializeField] private float transShrink;

    private Image imageBar;
    private Image imageOutline;

    private Vector3 scaleFirst;

    private float timeAppearSecs;
    private float timeShrinkSecs;

    private void Start()
    {
        imageBar     = tBar.GetComponent<Image>();
        imageOutline =      GetComponent<Image>();

        scaleFirst = tBar.localScale;
        
        timeAppearSecs = -Mathf.Infinity;
        timeShrinkSecs = -Mathf.Infinity;
        
        imageBar    .color = imageBar    .color.WithA(0.0f);
        imageOutline.color = imageOutline.color.WithA(0.0f);
    }

    private void Update()
    {
        float tHealth = Mathf.Approximately(interactableDamagable.HealthMax, 0.0f) ? 0.0f : interactableDamagable.Health / interactableDamagable.HealthMax;

        tBar.localScale = tBar.localScale.WithX(Mathf.Lerp(tBar.localScale.x, Mathf.Max(scaleFirst.x * tHealth, 0.0f), transBar * Time.deltaTime));
        if (timeShrinkSecs >= 0.0f) transform.localScale = transform.localScale.WithY(Mathf.Lerp(transform.localScale.y, 0.0f, transShrink * Time.deltaTime));

        {
            float t = Time.time - timeAppearSecs;

            float opacity =
                t < timeReturnAppear
                    ? Mathf.Clamp01(t / timeOpaqueAppear)
                    : Mathf.Lerp(imageBar.color.a, 0.0f, transAppear * Time.deltaTime);

            imageBar    .color = imageBar    .color.WithA(opacity);
            imageOutline.color = imageOutline.color.WithA(opacity);
        }
    }

    public void Appear()
    {
        if (Time.time - timeAppearSecs > timeReturnAppear) timeAppearSecs = Time.time;
    }

    public void Shrink()
    {
        timeShrinkSecs = Time.time;
    }
}
