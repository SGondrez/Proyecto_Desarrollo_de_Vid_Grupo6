
using UnityEngine;

[RequireComponent(typeof(RuneManager))]
public class RuneVisuals : MonoBehaviour
{
    [Header("Prefabs de las runas")]
    [SerializeField] private GameObject healthRunePrefab;
    [SerializeField] private GameObject speedRunePrefab;
    [SerializeField] private GameObject strengthRunePrefab;

    [Header("Configuracion visual")]
    [SerializeField]
    private Vector3 visualOffset =
        new Vector3(0f, 0.4f, 0f);

    [SerializeField] private float visualScale = 1f;
    [SerializeField] private float defaultDuration = 2f;

    private RuneManager runeManager;

    private void Awake()
    {
        runeManager = GetComponent<RuneManager>();
    }

    private void OnEnable()
    {
        runeManager.RuneActivated += ShowRune;
    }

    private void OnDisable()
    {
        runeManager.RuneActivated -= ShowRune;
    }

    private void ShowRune(RuneType rune)
    {
        GameObject prefab = null;

        switch (rune)
        {
            case RuneType.Health:
                prefab = healthRunePrefab;
                break;

            case RuneType.Speed:
                prefab = speedRunePrefab;
                break;

            case RuneType.Strength:
                prefab = strengthRunePrefab;
                break;
        }

        if (prefab == null)
            return;

        GameObject effect = Instantiate(prefab, transform);

        effect.transform.localPosition = visualOffset;
        effect.transform.localRotation = Quaternion.identity;
        effect.transform.localScale = Vector3.one * visualScale;

        SpriteRenderer playerSprite =
            GetComponent<SpriteRenderer>();

        SpriteRenderer effectSprite =
            effect.GetComponent<SpriteRenderer>();

        if (playerSprite != null && effectSprite != null)
        {
            effectSprite.sortingLayerID =
                playerSprite.sortingLayerID;

            effectSprite.sortingOrder =
                playerSprite.sortingOrder + 5;
        }

        float duration = defaultDuration;

        Animator animator = effect.GetComponent<Animator>();

        if (animator != null &&
            animator.runtimeAnimatorController != null)
        {
            AnimationClip[] clips =
                animator.runtimeAnimatorController.animationClips;

            if (clips.Length > 0)
            {
                duration = clips[0].length;

                for (int i = 1; i < clips.Length; i++)
                {
                    duration = Mathf.Max(
                        duration,
                        clips[i].length
                    );
                }
            }
        }

        Destroy(effect, duration);
    }
}
