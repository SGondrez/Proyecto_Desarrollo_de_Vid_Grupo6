
using UnityEngine;

[RequireComponent(typeof(RuneManager))]
[RequireComponent(typeof(PlayerHealth))]
public class HealthRune : MonoBehaviour
{
    [Header("Configuracion de la runa de salud")]
    [SerializeField] private int healAmount = 25;

    private RuneManager runeManager;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        runeManager = GetComponent<RuneManager>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        runeManager.RuneActivated += ApplyRune;
    }

    private void OnDisable()
    {
        runeManager.RuneActivated -= ApplyRune;
    }

    private void ApplyRune(RuneType rune)
    {
        if (rune != RuneType.Health)
            return;

        if (playerHealth.IsDead)
            return;

        playerHealth.Heal(healAmount);
    }
}
