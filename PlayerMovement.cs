using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 4f;
    public float gravity = -9.81f;
    public float groundCheckDistance = 0.2f; // Manual ground check
    public float coyoteTime = 0.15f; // Grace period after leaving ground
    public float jumpBufferTime = 0.2f; // Input buffer window

    private CharacterController controller;
    private Vector3 velocity;
    private float lastGroundedTime;
    private float lastJumpPressedTime;

    private InputAction moveAction;
    private InputAction jumpAction;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        
        // Use performed callback for reliable input detection
        jumpAction.performed += ctx => lastJumpPressedTime = Time.time;
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    bool IsGrounded()
    {
        // More reliable ground check using raycast
        return Physics.Raycast(transform.position, Vector3.down, 
            controller.height / 2 + groundCheckDistance);
    }

    void Update()
    {
        bool grounded = IsGrounded();
        
        if (grounded)
            lastGroundedTime = Time.time;

        // Movement
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * speed * Time.deltaTime);

        // Reset velocity when grounded
        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        // Jump with coyote time and input buffering
        if (Time.time - lastGroundedTime <= coyoteTime && 
            Time.time - lastJumpPressedTime <= jumpBufferTime)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            lastJumpPressedTime = -1f; // Consume the jump
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}