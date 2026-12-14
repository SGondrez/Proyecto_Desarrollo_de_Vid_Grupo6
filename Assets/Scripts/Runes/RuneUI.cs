
using UnityEngine;
using TMPro;

public class RuneUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RuneManager runeManager;
    [SerializeField] private TMP_Text runeText;

    private void Update()
    {
        if (runeManager == null || runeText == null)
            return;

        runeText.text =
            "<b>RUNAS (" +
            runeManager.ActiveCount + "/2)</b>\n\n" +

            "[1] Salud: " +
            GetRuneStatus(RuneType.Health) + "\n" +

            "[2] Velocidad: " +
            GetRuneStatus(RuneType.Speed) + "\n" +

            "[3] Fuerza: " +
            GetRuneStatus(RuneType.Strength);
    }

    private string GetRuneStatus(RuneType rune)
    {
        if (runeManager.IsActive(rune))
        {
            int seconds = Mathf.CeilToInt(
                runeManager.GetRemainingDuration(rune)
            );

            return "<color=#60DB85>Activa: " +
                seconds + "s</color>";
        }

        float cooldown =
            runeManager.GetRemainingCooldown(rune);

        if (cooldown > 0f)
        {
            int seconds = Mathf.CeilToInt(cooldown);

            return "<color=#FFB74D>Espera: " +
                seconds + "s</color>";
        }

        if (runeManager.ActiveCount >= 2)
        {
            return "<color=#AAAAAA>Bloqueada</color>";
        }

        return "<color=#FFFFFF>Disponible</color>";
    }
}
