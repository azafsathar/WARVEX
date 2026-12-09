using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Input System
    private InputSystem_Actions controls;
    private Vector2 moveInput;

    // Player Components
    private CharacterController playerController;
    private PlayerAnimation playerAnimation;

    // Camera reference
    [SerializeField] private Transform cameraTransform;

    // Movement Settings
    [SerializeField] private float walkSpeed = 1f;
    [SerializeField] private float runSpeed = 2f;
    [SerializeField] private float rotationSpeed = 10f;

    // Jump and Gravity Settings
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float gravity = -9.81f;

    // Movement Variables
    private float currentSpeed;
    private float verticalVelocity;

    // Player States
    private bool isRunning;
    private bool jumpRequested;
    private bool isGrounded;
    private bool isMoving;
    private bool isDead;

    private void Awake()
    {
        // Create Input System controls
        controls = new InputSystem_Actions();

        // Get player components
        playerController = GetComponent<CharacterController>();
        playerAnimation = GetComponent<PlayerAnimation>();

    }

    private void OnEnable()
    {
        // Enable player input
        controls.Player.Enable();

        // Subscribe to the player's death event
        PlayerHealth.OnPlayerDied += Die;
    }

    private void OnDisable()
    {
        // Disable player input
        controls.Player.Disable();

        // Unsubscribe from the death event
        PlayerHealth.OnPlayerDied -= Die;
    }

    private void OnDestroy()
    {
        // Dispose of the Input System controls
        controls.Dispose();
    }

    private void Update()
    {
        // Stop processing movement after death
        if (isDead)
            return;

        // Read player input
        ReadPlayerInput();

        // Check whether the player is grounded
        isGrounded = playerController.isGrounded;

        // Handle jumping
        HandleJump();

        // Apply gravity
        ApplyGravity();

        // Handle player movement and rotation
        HandleMovement();

        // Update ground detection after movement
        isGrounded = playerController.isGrounded;

        // Update player animations
        UpdateAnimation();
    }

    // Read movement, sprint, and jump inputs
    private void ReadPlayerInput()
    {
        // Read movement input
        moveInput = controls.Player.Move.ReadValue<Vector2>();

        // Check whether sprint is being held
        isRunning = controls.Player.Sprint.IsPressed();

        // Check whether the player is moving
        isMoving = moveInput.sqrMagnitude > 0.01f;

        // Detect jump input
        if (controls.Player.Jump.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    // Calculate movement direction based on the camera's direction
    private Vector3 CameraRelativeMovement()
    {
        // Get the camera's forward and right directions
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        // Remove the vertical direction to keep movement on the ground
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        // Normalize camera directions to get consistent movement directions
        cameraForward.Normalize();
        cameraRight.Normalize();

        // Calculate movement direction relative to the camera
        Vector3 movementDirection = cameraForward * moveInput.y + cameraRight * moveInput.x;

        // Prevent the player from moving faster diagonally
        if (movementDirection.sqrMagnitude > 1f)
        {
            movementDirection.Normalize();
        }

        return movementDirection;
    }

    // Handle player movement
    private void HandleMovement()
    {
        // Choose walking or running speed
        currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Calculate movement direction
        Vector3 movementDirection = CameraRelativeMovement();

        // Rotate player towards movement direction
        HandleRotation(movementDirection);

        // Calculate horizontal movement
        Vector3 finalMovement = movementDirection * currentSpeed;

        // Apply vertical velocity
        finalMovement.y = verticalVelocity;

        // Move the player
        playerController.Move(finalMovement * Time.deltaTime);
    }

    // Rotate player towards movement direction
    private void HandleRotation(Vector3 movementDirection)
    {
        if (movementDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    // Handle player jumping and ground detection
    private void HandleJump()
    {
        // Check whether the player is touching the ground
        isGrounded = playerController.isGrounded;

        // Keep the player slightly grounded when standing on the ground
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Check whether a jump was requested
        if (jumpRequested)
        {
            // Allow jumping only when the player is on the ground
            if (isGrounded)
            {
                // Calculate the upward velocity required for the jump height
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                playerAnimation.HandleJumpAnim();
            }

            // Reset the jump request
            jumpRequested = false;
        }
    }

    // Apply gravity continuously
    private void ApplyGravity()
    {
        verticalVelocity += gravity * Time.deltaTime;
    }

    // Update player animations
    private void UpdateAnimation()
    {
        // Send movement information to PlayerAnimation
        playerAnimation.UpdateMovementAnimation( moveInput, isMoving, isRunning, verticalVelocity, isGrounded);
    }

    // Called when the player dies
    public void Die()
    {
        if (isDead)
            return;

        // Mark player as dead
        isDead = true;

        // Cancel any pending jump
        jumpRequested = false;

        // Play death animation through PlayerAnimation
        playerAnimation.HandleDeathAnim();
    }

    // Handle collisions with Rigidbody objects
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Ignore objects without a movable Rigidbody
        if (body == null || body.isKinematic)
            return;

        // Calculate horizontal push direction
        Vector3 pushDirection = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z).normalized;

        // Push strength
        float pushPower = 3f;

        // Apply impulse force
        body.AddForce(pushDirection * pushPower, ForceMode.Impulse);
    }
}