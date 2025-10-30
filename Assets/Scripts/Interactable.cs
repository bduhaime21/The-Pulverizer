using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    // Message displayed when looking at an interactable
    public string PromptMessage;

    // Function called from the player
    public void BaseInteract()
    {
        Interact();
    }

    protected virtual void Interact()
    {
        // NO CODE
        // Template function to be overridden by the subclasses
    }
}
