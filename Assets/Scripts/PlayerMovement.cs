using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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
    // Private
    private float CurrentMoveX;
    private float CurrentMoveY;
    private float RawTargetX;
    private float RawTargetY;
    private Vector3 Velocity;

    [Header("Environment")]
    public float KillHeight = -50f;

    [Header("Animation")]
    [SerializeField]private float BlendSmoothSpeed = 8f;
    
    // Private
    private bool IsDead;
    private bool IsGrounded;
    private float GroundCheckRadius = 2f;

    // Update is called once per frame
    void Update()
    {
        IsGrounded = Physics.CheckSphere(GroundCheck.position, GroundCheckRadius, GroundMask);

        // check for Y kill
        if (!IsDead && transform.position.y < KillHeight)
        {
            Debug.Log("Player Died to falling");
            IsDead = true;
        }

        // Get raw movement input 
        RawTargetX = Input.GetAxis("Horizontal");
        RawTargetY = Input.GetAxis("Vertical");

        // Smoothly interpolate toward input values
        CurrentMoveX = Mathf.MoveTowards(CurrentMoveX, RawTargetX, Time.deltaTime * BlendSmoothSpeed);
        CurrentMoveY = Mathf.MoveTowards(CurrentMoveY, RawTargetY, Time.deltaTime * BlendSmoothSpeed);

        // Send to animator
        TargetAnimator.SetFloat("MoveX", CurrentMoveX);
        TargetAnimator.SetFloat("MoveY", CurrentMoveY);

        if (RawTargetX != 0 || RawTargetY != 0)
        {
            CurrentGroundSpeed = NormalGroundSpeed - 1;

            if (RawTargetY >= -0)
            {
                CurrentGroundSpeed = NormalGroundSpeed;
            }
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
        // Get movement direction for player
        Vector3 CurrentMovement = (transform.right * RawTargetX) + (transform.forward * RawTargetY);

        // Clamp movement so that going diagonal is not faster than other directions
        CurrentMovement = Vector3.ClampMagnitude(CurrentMovement, 1f);

        // Apply movement to player controller
        PlayerController.Move(CurrentGroundSpeed * Time.deltaTime * CurrentMovement);

        // Gravity
        if (IsGrounded && Velocity.y < 0)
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