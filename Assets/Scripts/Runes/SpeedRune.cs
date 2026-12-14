
using UnityEngine;

[RequireComponent(typeof(RuneManager))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerHealth))]
public class SpeedRune : MonoBehaviour
{
    [Header("Configuracion de la runa de velocidad")]
    [SerializeField] private float speedPercentage = 35f;

    private RuneManager runeManager;
    private PlayerMovement movement;
    private PlayerHealth health;

    private float originalSpeed;
    private bool effectApplied;

    private void Awake()
    {
        runeManager = GetComponent<RuneManager>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        bool shouldApply =
            runeManager.isActiveAndEnabled &&
            runeManager.IsActive(RuneType.Speed) &&
            !health.IsDead;

        if (shouldApply && !effectApplied)
        {
            ApplyEffect();
        }
        else if (!shouldApply && effectApplied)
        {
            RemoveEffect();
        }
    }

    private void ApplyEffect()
    {
        originalSpeed = movement.moveSpeed;

        movement.moveSpeed = originalSpeed *
            (1f + speedPercentage / 100f);

        effectApplied = true;

        Debug.Log(
            "Runa de velocidad activada. Velocidad: " +
            movement.moveSpeed
        );
    }

    private void RemoveEffect()
    {
        if (!effectApplied)
            return;

        movement.moveSpeed = originalSpeed;

        effectApplied = false;

        Debug.Log(
            "Runa de velocidad finalizada. Velocidad: " +
            movement.moveSpeed
        );
    }

    private void OnDisable()
    {
        RemoveEffect();
    }
}
