using UnityEngine;

public class YSorting : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D characterCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        characterCollider = GetComponent<CapsuleCollider2D>();
    }

    void LateUpdate()
    {
        float positionY = characterCollider != null
            ? characterCollider.bounds.center.y
            : transform.position.y;

        spriteRenderer.sortingOrder =
            Mathf.RoundToInt(-positionY * 100);
    }
}