using System;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    // Reference to the Animator component
    private Animator playerAnim;

    // Notifies other scripts when the death animation finishes.
    public static event Action OnDeathAnimationCompleted;

    private void Awake()
    {
        // Get the Animator from this object or its children
        playerAnim = GetComponentInChildren<Animator>();

    }

    private void OnEnable()
    {
        // Listen for the player's death.
        PlayerHealth.OnPlayerDied += HandleDeathAnim;
    }

    private void OnDisable()
    {
        // Stop listening for the player's death.
        PlayerHealth.OnPlayerDied -= HandleDeathAnim;
    }

    // Update movement-related animation parameters
    public void UpdateMovementAnimation(
        Vector2 moveInput,
        bool isMoving,
        bool isRunning,
        float verticalVelocity,
        bool isGrounded)
    {

        // Update movement Blend Tree parameters
        playerAnim.SetFloat("MoveX", moveInput.x, 0.1f, Time.deltaTime);
        playerAnim.SetFloat("MoveY", moveInput.y, 0.1f, Time.deltaTime);

        // Determine animation speed
        float animationSpeed = 0f;

        if (isMoving)
        {
            animationSpeed = isRunning ? 2f : 1f;
        }

        // Update movement speed
        playerAnim.SetFloat("Speed", animationSpeed, 0.1f, Time.deltaTime);

        // Update jumping and falling parameters
        playerAnim.SetFloat("VerticalVelocity", verticalVelocity, 0.1f, Time.deltaTime);

        // Update ground detection
        playerAnim.SetBool("Grounded", isGrounded);
    }

    // Play the jump animation
    public void HandleJumpAnim()
    {
        playerAnim.SetTrigger("Jump");
    }

    // Play the death animation
    public void HandleDeathAnim()
    {

        playerAnim.SetTrigger("Die");
    }

    // Notify other scripts when the death animation is completed.
    public void HandleDeathAnimationCompleted()
    {
        
        OnDeathAnimationCompleted?.Invoke();
    }
}