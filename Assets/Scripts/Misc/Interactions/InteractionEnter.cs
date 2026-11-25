using UnityEngine;
using UnityEngine.Events;

public class InteractionEnter : MonoBehaviour
{
    [SerializeField] private UnityEvent onEnter;
    [SerializeField] private Transform[] tTargets;

    [SerializeField] private bool allowMultipleEntries;

    private bool hasEntered;

    private void Start()
    {
        hasEntered = false;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (!allowMultipleEntries && hasEntered) return;

        bool isTarget = false;
        foreach (Transform tTarget in tTargets)
            if (tTarget == collider.transform)
            {
                isTarget = true;
                break;
            }

        if (!isTarget) return;

        onEnter.Invoke();
        hasEntered = true;
    }
}
