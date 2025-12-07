using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera playerCam;
    private InputManager inputManager;

    [SerializeField]
    private float distance = 1.5f;

    [SerializeField]
    private LayerMask interactableMask;
    private PlayerUI playerUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCam = GetComponent<PlayerLook>().playerCam;
        inputManager = GetComponent<InputManager>();
        playerUI = GetComponent<PlayerUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerUI != null)
        {
            playerUI.UpdateText(string.Empty);
        }

        // Create a ray at the center of the camera, going outwards
        Ray ray = new(playerCam.transform.position, playerCam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, distance, interactableMask))
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable Interactable = hitInfo.collider.GetComponent<Interactable>();
                playerUI.UpdateText(Interactable.promptMessage);

                if (inputManager.player.Interact.triggered)
                {
                    Interactable.BaseInteract();
                }
            }
        }
    }
}
