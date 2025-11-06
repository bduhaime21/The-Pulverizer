using UnityEngine;

public class MetalBarrel : Interactable
{
    protected override void Interact()
    {
        Debug.Log("Interacted with: " + gameObject.name);
    }
}
