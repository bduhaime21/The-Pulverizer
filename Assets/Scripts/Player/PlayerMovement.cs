using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public Animator targetAnimator;

    [Header("Movement")]
    public float currentGroundSpeed;
    public float normalGroundSpeed;
    public float gravityForce = -10f;
    public float jumpHeight = 5f;
    // Private
    private CharacterController playerController;
    private float currentMoveX;
    private float currentMoveY;
    private Vector3 velocity;

    [Header("Environment")]
    public float killHeight = -50f;

    [Header("Animation")]
    [SerializeField]private float blendSmoothSpeed = 8f;
    
    // Private
    private bool isDead;
    private bool isGrounded;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = playerController.isGrounded;

        // check for Y kill
        if (!isDead && transform.position.y < killHeight)
        {
            Debug.Log("Player Died to falling");
            isDead = true;
        }

        // Send to animator
        targetAnimator.SetFloat("MoveX", currentMoveX);
        targetAnimator.SetFloat("MoveY", currentMoveY);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameManager != null)
            {
                gameManager.Pause();
            }
        }
    }

    // Receive inputs from InputManager.cs and apply to controller
    public void ProcessMove(Vector2 input)
    {
        // Store movement direction for player
        Vector3 MovementDirection = Vector3.zero;

        // Get raw movement input
        MovementDirection.x = input.x;
        MovementDirection.z = input.y;

        // Clamp movement so that going diagonal is not faster than other directions
        MovementDirection = Vector3.ClampMagnitude(MovementDirection, 1f);

        // Apply movement to player controller
        playerController.Move(currentGroundSpeed * Time.deltaTime * MovementDirection);
        velocity.y -= gravityForce * Time.deltaTime;

        // Smoothly interpolate toward input values
        currentMoveX = Mathf.MoveTowards(currentMoveX, MovementDirection.x, Time.deltaTime * blendSmoothSpeed);
        currentMoveY = Mathf.MoveTowards(currentMoveY, MovementDirection.z, Time.deltaTime * blendSmoothSpeed);

        // Gravity
        if (isGrounded && velocity.y < 0)
        {
            // small negative so the controller sticks to the ground
            velocity.y = -2f;
        }

        // Apply vertical velocity
        playerController.Move(velocity * Time.deltaTime);

        // If movement is not zero then set speed to the fixed ground speed. If not set it to normal
        if (MovementDirection.x != 0 || MovementDirection.z != 0)
        {
            currentGroundSpeed = normalGroundSpeed - 1;

            if (MovementDirection.z >= -0)
            {
                currentGroundSpeed = normalGroundSpeed;
            }
        }
    }

    // On jump input apply
    public void Jump()
    {
        // Check if grounded
        if (isGrounded)
        {
            // Apply jump force with the downward velocity
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravityForce);
            Debug.Log("JUMP");
        }
    }
}