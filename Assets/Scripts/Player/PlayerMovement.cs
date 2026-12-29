using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Static References")]
    public Animator targetAnimator;

    [Header("Dynamic References")]
    public GameManager gameManager;

    [Header("Movement")]
    public float groundSpeed = 5f;
    public float gravityForce = 16f;
    public float jumpHeight = 1f;

    [Header("Environment")]
    public float killHeight = -50f;

    [Header("Animation")]
    [SerializeField]
    private float blendSmoothSpeed = 8f;

    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private CharacterController playerController;

    private float currentMoveX;
    private float currentMoveY;

    private Vector3 velocity;

    private bool isDead;
    private bool isGrounded;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
        groundSpeed = 5f;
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
        if (targetAnimator != null)
        {
            targetAnimator.SetFloat("MoveX", currentMoveX);
            targetAnimator.SetFloat("MoveY", currentMoveY);
        }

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
        Vector3 moveDirection = Vector3.zero;

        // Get raw movement input
        moveDirection.x = input.x;
        moveDirection.z = input.y;

        // Clamp movement so that going diagonal is not faster than other directions
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // Apply movement to player controller
        playerController.Move(groundSpeed * Time.deltaTime * transform.TransformDirection(moveDirection));
        velocity.y -= gravityForce * Time.deltaTime;

        // Smoothly interpolate toward input values
        currentMoveX = Mathf.MoveTowards(currentMoveX, moveDirection.x, Time.deltaTime * blendSmoothSpeed);
        currentMoveY = Mathf.MoveTowards(currentMoveY, moveDirection.z, Time.deltaTime * blendSmoothSpeed);

        // Gravity
        if (isGrounded && velocity.y < 0)
        {
            // small negative so the controller sticks to the ground
            velocity.y = -2f;
        }

        // Apply vertical velocity
        playerController.Move(velocity * Time.deltaTime);
    }

    // On jump input apply
    public void Jump()
    {
        // Check if grounded
        if (isGrounded)
        {
            // Apply jump force with the downward velocity
            velocity.y = Mathf.Sqrt(jumpHeight * 3.0f * gravityForce);
            Debug.Log("Jump");
        }
    }
}