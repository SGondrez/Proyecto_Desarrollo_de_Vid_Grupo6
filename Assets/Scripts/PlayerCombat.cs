using UnityEngine;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combate")]
    public int attackDamage = 20;
    public float attackRange = 1.2f;
    public float attackCooldown = 0.5f;
    public float attackDuration = 0.5f;
    public float attackWindup = 0.2f;

    private Animator animator;
    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerHealth health;
    private CapsuleCollider2D playerCollider;

    private Vector2 attackDirection = Vector2.down;

    private bool isAttacking;
    private bool damageApplied;

    private float nextAttackTime;
    private float damageTime;
    private float attackEndTime;

    [Header("Audio")]
    [SerializeField] private AudioSource swordAudio;


    

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();

        playerCollider =
            GetComponent<CapsuleCollider2D>();
    }

    void LateUpdate()
    {

        if (Time.timeScale == 0f)
            return;

        // Impedir ataques si Clary ha muerto.
        if (health.IsDead)
        {
            if (isAttacking)
                EndAttack();

            return;
        }

        // Procesar un ataque en curso.
        if (isAttacking)
        {
            rb.velocity = Vector2.zero;

            if (!damageApplied && Time.time >= damageTime)
            {
                damageApplied = true;
                ApplyDamage();
            }

            if (Time.time >= attackEndTime)
            {
                EndAttack();
            }

            return;
        }

        // Iniciar ataque con espacio.
        if (Input.GetKeyDown(KeyCode.Space) &&
            Time.time >= nextAttackTime &&
            movement.enabled)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {

        if (swordAudio != null && swordAudio.clip != null)
        {
            swordAudio.PlayOneShot(swordAudio.clip);
        }
        
        // Obtener la ultima direccion de Clary.
        float x = animator.GetFloat("LastX");
        float y = animator.GetFloat("LastY");

        attackDirection = new Vector2(x, y);

        if (attackDirection == Vector2.zero)
            attackDirection = Vector2.down;

        attackDirection.Normalize();

        isAttacking = true;
        damageApplied = false;

        // Detener temporalmente el movimiento.
        movement.enabled = false;
        rb.velocity = Vector2.zero;

        animator.SetFloat("Speed", 0f);

        // Reproducir la animacion correspondiente.
        if (attackDirection.y > 0.5f)
        {
            animator.Play("Clary_Attack_North", 0, 0f);
        }
        else if (attackDirection.y < -0.5f)
        {
            animator.Play("Clary_Attack_South", 0, 0f);
        }
        else if (attackDirection.x > 0.5f)
        {
            animator.Play("Clary_Attack_East", 0, 0f);
        }
        else
        {
            animator.Play("Clary_Attack_West", 0, 0f);
        }

        // Configurar los tiempos del ataque.
        damageTime = Time.time +
            Mathf.Max(0f, attackWindup);

        attackEndTime = Time.time +
            Mathf.Max(attackDuration, attackWindup);

        nextAttackTime = Time.time +
            Mathf.Max(
                attackCooldown,
                attackDuration,
                attackWindup
            );
    }

    void ApplyDamage()
    {
        Vector2 origin = playerCollider != null
            ? (Vector2)playerCollider.bounds.center
            : (Vector2)transform.position;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            origin,
            attackRange
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            Vector2 directionToEnemy =
                ((Vector2)hit.bounds.center - origin).normalized;

            float directionCheck = Vector2.Dot(
                attackDirection,
                directionToEnemy
            );

            // Solo golpear enemigos ubicados delante.
            if (directionCheck >= 0.5f &&
                damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(attackDamage);

                Debug.Log("Clary golpeo a " + enemy.name);
            }
        }
    }

    void EndAttack()
    {
        isAttacking = false;

        animator.SetFloat("Speed", 0f);
        animator.Play("Idle", 0, 0f);

        if (!health.IsDead)
        {
            movement.enabled = true;
        }
    }

    void OnDisable()
    {
        if (isAttacking && health != null)
            EndAttack();
    }

    void OnDrawGizmosSelected()
    {
        CapsuleCollider2D col =
            GetComponent<CapsuleCollider2D>();

        Vector3 origin = col != null
            ? col.bounds.center
            : transform.position;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(origin, attackRange);

        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            origin,
            origin + (Vector3)attackDirection * attackRange
        );
    }
}