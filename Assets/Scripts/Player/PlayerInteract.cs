using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera playerCam;
    private InputManager inputManager;

    [SerializeField]
    private float distance = 3f;

    [SerializeField]
    private LayerMask layerMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCam = GetComponent<PlayerLook>().playerCam;
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // Create a ray at the center of the camera, going outwards
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        RaycastHit HitInfo;

        if (Physics.Raycast(ray, out HitInfo, distance, layerMask))
        {
            if (HitInfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable Interactable = HitInfo.collider.GetComponent<Interactable>();
                Debug.Log(HitInfo.collider.GetComponent<Interactable>().PromptMessage);
                if (inputManager.player.Interact.triggered)
                {
                    Interactable.BaseInteract();
                }
            }
        }
    }
}
