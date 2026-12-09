using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    // Reference to the NavMeshAgent component.
    private NavMeshAgent agent;

    // Reference to the enemy Animator component.
    private Animator animator;

    // Reference to the player's Transform.
    [SerializeField] private Transform player;

    private PlayerHealth playerHealth;

    // Notifies other scripts when the enemy deals damage.
    public static event Action<float> OnDamageTaken;

    private void Awake()
    {
        // Get the required components.
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        // Subscribe to the player's death event.
        PlayerHealth.OnPlayerDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        // Unsubscribe from the player's death event.
        PlayerHealth.OnPlayerDied -= HandlePlayerDied;
    }

    private void Update()
    {
        // Make the enemy follow the player.
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void HandlePlayerDied()
    {
        // Stop the enemy when the player dies.
        agent.isStopped = true;
        agent.ResetPath();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Notify other scripts that the enemy deals 25 damage.
            OnDamageTaken?.Invoke(25f);

            // Destroy the enemy after the collision.
            Destroy(gameObject);
        }
    }
}