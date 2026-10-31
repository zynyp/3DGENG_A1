using System;
using UnityEngine;

public class InteractionCountHandle : MonoBehaviour
{
    [NonSerialized] public InteractionCountTarget target;
    private bool hasInteracted;

    private void Start()
    {
        hasInteracted = false;
    }

    public void Interact()
    {
        if (hasInteracted) return;
        hasInteracted = true;

        target.Interact();
    }
}
