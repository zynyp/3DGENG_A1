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

    private Image imageBar;
    private Image imageOutline;

    private float scaleFull;

    private float timeAppearSecs;

    private void Start()
    {
        imageBar     = tBar.GetComponent<Image>();
        imageOutline =      GetComponent<Image>();

        scaleFull = tBar.localScale.x;
        
        timeAppearSecs = -Mathf.Infinity;
        
        imageBar    .color = imageBar    .color.WithA(0.0f);
        imageOutline.color = imageOutline.color.WithA(0.0f);
    }

    private void Update()
    {
        float tHealth = interactableDamagable.Health / interactableDamagable.HealthMax;

        tBar.localScale = tBar.localScale.WithX(Mathf.Lerp(tBar.localScale.x, Mathf.Max(scaleFull * tHealth, 0.0f), transBar * Time.deltaTime));

        {
            float t = Time.time - timeAppearSecs;

            float opacity =
                t < timeReturnAppear && tHealth > 0.0f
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
}
