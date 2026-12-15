
using System;
using UnityEngine;

public enum RuneType
{
    Health,
    Speed,
    Strength
}

public class RuneManager : MonoBehaviour
{
    [Header("Configuracion general")]
    [SerializeField] private float runeDuration = 30f;
    [SerializeField] private float runeCooldown = 15f;

    [Range(1, 2)]
    [SerializeField] private int maxActiveRunes = 2;

    private readonly float[] activeUntil = new float[3];
    private readonly float[] readyAt = new float[3];
    private readonly bool[] wasActive = new bool[3];

    public event Action<RuneType> RuneActivated;

    public int ActiveCount
    {
        get
        {
            int count = 0;

            foreach (RuneType rune in Enum.GetValues(typeof(RuneType)))
            {
                if (IsActive(rune))
                    count++;
            }

            return count;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        CheckExpiredRunes();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            TryActivate(RuneType.Health);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            TryActivate(RuneType.Speed);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            TryActivate(RuneType.Strength);
    }

    public bool TryActivate(RuneType rune)
    {
        PlayerHealth health = GetComponent<PlayerHealth>();

        if (health == null || health.IsDead)
            return false;

        int index = (int)rune;

        if (IsActive(rune))
        {
            Debug.Log("La runa " + rune + " ya esta activa.");
            return false;
        }

        if (Time.time < readyAt[index])
        {
            Debug.Log(
                "La runa " + rune +
                " esta en recuperacion. Restan " +
                Mathf.CeilToInt(GetRemainingCooldown(rune)) +
                " segundos."
            );

            return false;
        }

        if (ActiveCount >= Mathf.Clamp(maxActiveRunes, 1, 2))
        {
            Debug.Log("Solo puedes tener dos runas activas.");
            return false;
        }

        activeUntil[index] = Time.time + runeDuration;

        readyAt[index] = activeUntil[index] + runeCooldown;

        wasActive[index] = true;

        RuneActivated?.Invoke(rune);

        Debug.Log("Runa activada: " + rune);

        return true;
    }

    public bool IsActive(RuneType rune)
    {
        return Time.time < activeUntil[(int)rune];
    }

    public float GetRemainingDuration(RuneType rune)
    {
        return Mathf.Max(
            0f,
            activeUntil[(int)rune] - Time.time
        );
    }

    public float GetRemainingCooldown(RuneType rune)
    {
        if (IsActive(rune))
            return 0f;

        return Mathf.Max(
            0f,
            readyAt[(int)rune] - Time.time
        );
    }

    private void CheckExpiredRunes()
    {
        foreach (RuneType rune in Enum.GetValues(typeof(RuneType)))
        {
            int index = (int)rune;

            if (wasActive[index] && !IsActive(rune))
            {
                wasActive[index] = false;

                Debug.Log(
                    "Runa finalizada: " + rune +
                    ". Inicia su recuperacion."
                );
            }
        }
    }
}
