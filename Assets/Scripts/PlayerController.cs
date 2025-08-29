using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public CharacterController playerController;
    public GameManager GameManager;
    public Transform groundCheck;
    public LayerMask groundMask;

    [Header("General")]
    public float groundCheckRadius = 2f;

    [Header("Movement")]
    public float groundSpeed = 10f;
    public float jumpForce = 9f;
    public float gravityDownForce = -10f;

    [Header("Environment")]
    public float killHeight = -50f;

    // Other
    float inputHorizontal;
    float inputVertical;
    Vector3 velocity;

    // Public
    bool isDead;
    bool isGrounded;

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);

        // check for Y kill
        if (!isDead && transform.position.y < killHeight)
        {
            Debug.Log("Player Died to falling");
            isDead = true;
        }

        // Store new values for the axis inputs
        inputHorizontal = Input.GetAxis("Horizontal");
        inputVertical = Input.GetAxis("Vertical");

        if (Input.GetKeyDown("escape"))
        {
            GameManager.Pause();
        }

        HandleCharacterMovement();
    }

    void HandleCharacterMovement()
    {
        Vector3 move = transform.right * inputHorizontal + transform.forward * inputVertical;

        playerController.Move(groundSpeed * Time.deltaTime * move);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravityDownForce);
        }

        velocity.y += gravityDownForce * Time.deltaTime;
       
        playerController.Move(velocity * Time.deltaTime);
    }
}