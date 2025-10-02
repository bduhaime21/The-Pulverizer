using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public GameManager GameManager;
    public Animator TargetAnimator;

    [Header("General")]
    public LayerMask GroundMask;
    public Transform GroundCheck;

    [Header("Movement")]
    public CharacterController PlayerController;
    public float CurrentGroundSpeed;
    public float NormalGroundSpeed;
    public float GravityForce = 10f;

    [Header("Environment")]
    public float KillHeight = -50f;

    // Other
    float InputHorizontal;
    float InputVertical;
    Vector3 Velocity;

    // Private
    private bool isDead;
    private bool isGrounded;
    private float GroundCheckRadius = 2f;
    private bool IsAiming;
    private float TargetWeight;
    private float CurrentWeight;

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
            CurrentGroundSpeed = NormalGroundSpeed - 1;

            if (InputVertical >= -0)
            {
                CurrentGroundSpeed = NormalGroundSpeed;
            }
        }

        /*
        if (IsAiming = Input.GetButton("Aim"))
        {
            TargetWeight = 1f;
            CurrentWeight = TargetAnimator.GetFloat("aimWeight");
            TargetAnimator.SetFloat("aimWeight", TargetWeight);
        }
        else
        {
            TargetAnimator.SetFloat("aimWeight", 0f);
        }
        */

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

        PlayerController.Move(CurrentGroundSpeed * Time.deltaTime * move);

        // Gravity
        if (isGrounded && Velocity.y < 0)
        {
            // small negative so the controller sticks to the ground
            Velocity.y = -2f;
        }
        else
        {
            // apply gravity (negative!)
            Velocity.y -= GravityForce * Time.deltaTime;
        }

        // Apply vertical velocity
        PlayerController.Move(Velocity * Time.deltaTime);
    }
}