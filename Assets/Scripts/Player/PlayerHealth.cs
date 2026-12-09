using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    
    // Maximum player health
    private float maxHealth = 100f;

    // Current player health
    public float CurrentHealth { get; private set; }

    // Event when player health changes
    public static event Action<float> OnHealthChanged;

    // Event when player dies
    public static event Action OnPlayerDied;

    // Tracks whether the player is dead
    public bool isDead { get; private set; }

    private void Awake()
    {
        // Initialize player health
        maxHealth = Mathf.Max(1f, maxHealth);
        CurrentHealth = maxHealth;
        isDead = false;
    }

    private void OnEnable()
    {
        // Subscribe to enemy damage event
        EnemyController.OnDamageTaken += TakeDamage;
    }

    private void OnDisable()
    {
        // Unsubscribe from enemy damage event
        EnemyController.OnDamageTaken -= TakeDamage;
    }

    private void Start()
    {
        // Notify other scripts about initial health
        OnHealthChanged?.Invoke(CurrentHealth);
    }

    // Reduce player health
    public void TakeDamage(float amount)
    {
        // Prevent damage after death or invalid damage
        if (isDead || amount <= 0f)
            return;

        // Reduce health
        CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0f, maxHealth);

        // Notify health change
        OnHealthChanged?.Invoke(CurrentHealth);

        // Check whether the player has died
        if (CurrentHealth <= 0f)
        {
            isDead = true;

            // Notify other scripts about player death
            OnPlayerDied?.Invoke();
        }
    }

    // Restore player health
    public void Heal(float amount)
    {
        // Prevent healing after death or invalid healing
        if (isDead || amount <= 0f)
            return;

        // Restore health
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);

        // Notify health change
        OnHealthChanged?.Invoke(CurrentHealth);
    }
}