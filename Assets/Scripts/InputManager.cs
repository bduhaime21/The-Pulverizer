using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputSystem_Actions playerInput;
    private InputSystem_Actions.PlayerActions player;
    private PlayerMovement playerMovement;
    private PlayerLook playerLook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = new InputSystem_Actions();
        player = playerInput.Player;
        playerMovement = GetComponent<PlayerMovement>();
        player.Jump.performed += ctx => playerMovement.Jump();
        playerLook = GetComponent<PlayerLook>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Tell PlayerMovement.cs to move using the values from the movement action
        playerMovement.ProcessMove(player.Move.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        // Tell PlayerMovement.cs to move using the values from the movement action
        playerLook.ProcessLook(player.Look.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        player.Enable();
    }

    private void OnDisable()
    {
        player.Disable();
    }
}
