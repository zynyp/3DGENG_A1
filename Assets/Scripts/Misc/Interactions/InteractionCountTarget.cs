using UnityEngine;
using UnityEngine.Events;

public class InteractionCountTarget : MonoBehaviour
{
    [SerializeField] private InteractionCountHandle[] handles;
    [SerializeField] private UnityEvent onComplete;

    public int HandlesInitCount { get; private set; }
    public int HandlesLeftCount { get; private set; }

    private void Start()
    {
        foreach (InteractionCountHandle handle in handles) handle.target = this;

        HandlesInitCount = handles.Length;
        HandlesLeftCount = HandlesInitCount;
    }

    public void Interact()
    {
        if (HandlesLeftCount <= 0) return;
        HandlesLeftCount--;

        if (HandlesLeftCount <= 0) onComplete.Invoke();
    }
}
