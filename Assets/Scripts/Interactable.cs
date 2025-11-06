using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    // Add or remove InteractionEvent component to this gameobject
    public bool useEvents;

    // Message displayed when looking at an interactable
    public string promptMessage;

    // Function called from the player
    public void BaseInteract()
    {
        if (useEvents)
        {
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        }
        Interact();
    }

    protected virtual void Interact()
    {
        // NO CODE
        // Template function to be overridden by the subclasses
    }
}
