using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public CharacterController PlayerController;
    public GameManager GameManager;
    public Transform GroundCheck;
    public LayerMask GroundMask;
    public Animator TargetAnimator;

    [Header("General")]
    public float GroundCheckRadius = 2f;

    [Header("Movement")]
    public float GroundSpeed;
    public float GravityDownForce = 10f;

    [Header("Environment")]
    public float KillHeight = -50f;

    // Other
    float InputHorizontal;
    float InputVertical;
    Vector3 Velocity;

    // Public
    bool isDead;
    bool isGrounded;

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(GroundCheck.position, GroundCheckRadius, GroundMask);

        // check for Y kill
        if (!isDead && transform.position.y < KillHeight)
        {
            Debug.Log("Player Died to falling");
            isDead = true;
        }

        // Store new values for the axis inputs
        InputHorizontal = Input.GetAxis("Horizontal");
        InputVertical = Input.GetAxis("Vertical");

        TargetAnimator.SetFloat("moveX", InputHorizontal);
        TargetAnimator.SetFloat("moveY", InputVertical);

        if (InputHorizontal != 0 || InputVertical != 0)
        {
            TargetAnimator.SetBool("Idle", true);
        } else
        {
            TargetAnimator.SetBool("Idle", false);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameManager != null)
            {
                GameManager.Pause();
            }
        }

        HandleCharacterMovement();
    }

    void HandleCharacterMovement()
    {
        Vector3 move = (transform.right * InputHorizontal) + (transform.forward * InputVertical);

        PlayerController.Move(GroundSpeed * Time.deltaTime * move);

        // Gravity
        if (isGrounded && Velocity.y < 0)
        {
            // small negative so the controller sticks to the ground
            Velocity.y = -2f;
        }
        else
        {
            // apply gravity (negative!)
            Velocity.y -= GravityDownForce * Time.deltaTime;
        }

        // Apply vertical velocity
        PlayerController.Move(Velocity * Time.deltaTime);
    }
}