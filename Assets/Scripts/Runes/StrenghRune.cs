
using UnityEngine;

[RequireComponent(typeof(RuneManager))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerHealth))]
public class StrengthRune : MonoBehaviour
{
    [Header("Configuracion de la runa de fuerza")]
    [SerializeField] private float strengthPercentage = 35f;

    private RuneManager runeManager;
    private PlayerCombat combat;
    private PlayerHealth health;

    private int originalDamage;
    private bool effectApplied;

    private void Awake()
    {
        runeManager = GetComponent<RuneManager>();
        combat = GetComponent<PlayerCombat>();
        health = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        bool shouldApply =
            runeManager.isActiveAndEnabled &&
            runeManager.IsActive(RuneType.Strength) &&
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
        originalDamage = combat.attackDamage;

        combat.attackDamage = Mathf.RoundToInt(
            originalDamage *
            (1f + strengthPercentage / 100f)
        );

        effectApplied = true;

        Debug.Log(
            "Runa de fuerza activada. Dano: " +
            combat.attackDamage
        );
    }

    private void RemoveEffect()
    {
        if (!effectApplied)
            return;

        combat.attackDamage = originalDamage;

        effectApplied = false;

        Debug.Log(
            "Runa de fuerza finalizada. Dano: " +
            combat.attackDamage
        );
    }

    private void OnDisable()
    {
        RemoveEffect();
    }
}
