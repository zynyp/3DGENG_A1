using UnityEngine;

public class InteractionDisappear : MonoBehaviour
{
    [SerializeField] private float transDisappear;
    [SerializeField] private float   amtDisappear;

    [SerializeField] private float timeSecsRemain;

    private Vector3 startScale;
    private float     amtScale;

    private float timeStartSecsDisappear;

    private void Start()
    {
        startScale = transform.localScale;
          amtScale = 1.0f;

        timeStartSecsDisappear = -Mathf.Infinity;
    }

    private void Update()
    {
        if (timeStartSecsDisappear < 0.0f || Time.time - timeStartSecsDisappear < 0.0f) return;

        amtScale = Mathf.Lerp(amtScale, 0.0f, transDisappear * Time.deltaTime);
        transform.localScale = startScale * amtScale;

        if (amtScale < amtDisappear) Destroy(gameObject);
    }

    public void Disappear()
    {
        timeStartSecsDisappear = Time.time + timeSecsRemain;
    }
}
