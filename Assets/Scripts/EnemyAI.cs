using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform player;
    public CapsuleCollider2D playerCollider;

    [Header("Movimiento")]
    public float moveSpeed = 2.5f;
    public float detectionRange = 5f;
    public float attackRange = 1f;

    [Header("Combate")]
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;
    public float attackWindup = 0.3f;
    public float attackDuration = 0.6f;

    private Rigidbody2D rb;
    private Animator animator;
    private CapsuleCollider2D enemyCollider;
    private PlayerHealth playerHealth;

    private string currentAnimation = "";

    private bool isAttacking;
    private bool damageApplied;

    private float nextAttackTime;
    private float damageTime;
    private float attackEndTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyCollider = GetComponent<CapsuleCollider2D>();
    }

    void Start()
    {
        if (player == null)
        {
            PlayerHealth foundPlayer =
                FindObjectOfType<PlayerHealth>();

            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();

            if (playerCollider == null)
            {
                playerCollider =
                    player.GetComponentInChildren<CapsuleCollider2D>();
            }
        }
    }

    void FixedUpdate()
    {
        // Detener al enemigo si Clary no existe o ha muerto.
        if (player == null || playerHealth == null ||
            playerHealth.IsDead)
        {
            rb.velocity = Vector2.zero;
            isAttacking = false;
            PlayAnimation("Idle");
            return;
        }

        Vector2 targetPosition = playerCollider != null
            ? (Vector2)playerCollider.bounds.center
            : (Vector2)player.position;

        Vector2 enemyPosition = enemyCollider != null
            ? (Vector2)enemyCollider.bounds.center
            : (Vector2)transform.position;

        float distance = Vector2.Distance(
            enemyPosition,
            targetPosition
        );

        // Procesar un ataque en curso.
        if (isAttacking)
        {
            rb.velocity = Vector2.zero;

            if (!damageApplied && Time.time >= damageTime)
            {
                damageApplied = true;

                if (distance <= attackRange)
                {
                    playerHealth.TakeDamage(attackDamage);

                    Debug.Log("El enemigo golpeo a Clary.");
                }
                else
                {
                    Debug.Log("Clary esquivo el ataque.");
                }
            }

            if (Time.time >= attackEndTime)
            {
                isAttacking = false;
                PlayAnimation("Idle");
            }

            return;
        }

        // Atacar.
        if (distance <= attackRange)
        {
            rb.velocity = Vector2.zero;

            if (Time.time >= nextAttackTime)
            {
                StartAttack();
            }
            else
            {
                PlayAnimation("Idle");
            }
        }

        // Perseguir.
        else if (distance <= detectionRange)
        {
            Vector2 direction =
                (targetPosition - enemyPosition).normalized;

            rb.velocity = direction * moveSpeed;

            PlayAnimation("Walk");
        }

        // Permanecer en reposo.
        else
        {
            rb.velocity = Vector2.zero;
            PlayAnimation("Idle");
        }
    }

    void StartAttack()
    {
        GetComponent<EnemyAudio>()?.PlayAttack();

        isAttacking = true;
        damageApplied = false;

        damageTime = Time.time +
            Mathf.Max(0f, attackWindup);

        attackEndTime = Time.time +
            Mathf.Max(attackWindup, attackDuration);

        nextAttackTime = Time.time +
            Mathf.Max(attackCooldown, attackDuration, attackWindup); 

        animator.Play("Attack", 0, 0f);
        currentAnimation = "Attack";
    }

    void PlayAnimation(string animationName)
    {
        if (currentAnimation == animationName)
            return;

        animator.Play(animationName, 0, 0f);
        currentAnimation = animationName;
    }

    void OnDisable()
    {
        if (rb != null)
            rb.velocity = Vector2.zero;

        isAttacking = false;
        currentAnimation = "";
    }

    void OnDrawGizmosSelected()
    {
        CapsuleCollider2D ownCollider =
            GetComponent<CapsuleCollider2D>();

        Vector3 origin = ownCollider != null
            ? ownCollider.bounds.center
            : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange);

        if (playerCollider != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawLine(
                origin,
                playerCollider.bounds.center
            );

            Gizmos.DrawWireSphere(
                playerCollider.bounds.center,
                0.08f
            );
        }
    }
}