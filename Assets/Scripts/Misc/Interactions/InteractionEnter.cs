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

    private void OnCollisionEnter(Collision collision)
    {
        if (!allowMultipleEntries && hasEntered) return;

        bool isTarget = false;
        foreach (Transform tTarget in tTargets)
            if (tTarget == collision.transform)
            {
                isTarget = true;
                break;
            }

        if (!isTarget) return;

        onEnter.Invoke();
        hasEntered = true;
    }
}
