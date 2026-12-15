using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Salud")]
    [SerializeField] private int maxHealth = 60;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    [Header("Muerte")]
    public float deathDuration = 1f;

    private Animator animator;
    private Rigidbody2D rb;
    private EnemyAI enemyAI;

    void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        CurrentHealth = maxHealth;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        enemyAI = GetComponent<EnemyAI>();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Max(
            CurrentHealth - damage, 0
        );

        Debug.Log(
            gameObject.name + " recibio dano. Salud: " +
            CurrentHealth + "/" + maxHealth
        );

        if (IsDead)
        {
            Die();
        }
    }

    void Die()
    {

        GetComponent<EnemyAudio>()?.PlayDeath();
        
        Debug.Log(gameObject.name + " ha muerto.");

        // Desactivar la inteligencia artificial.
        if (enemyAI != null)
            enemyAI.enabled = false;

        // Detener el movimiento.
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        // Reproducir la animacion de muerte.
        if (animator != null)
            animator.Play("Death", 0, 0f);

        // Eliminar al enemigo despues de la animacion.
        Destroy(gameObject, deathDuration);
    }

    [ContextMenu("Prueba - Recibir 20 de dano")]
    void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(20);
    }

    [ContextMenu("Prueba - Dano letal")]
    void TestDeath()
    {
        if (Application.isPlaying)
            TakeDamage(maxHealth);
    }
}