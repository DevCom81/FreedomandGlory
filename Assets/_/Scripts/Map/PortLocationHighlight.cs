using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PortLocationHighlight : MonoBehaviour
{
    [SerializeField] private Color highlightColor = new Color(1.2f, 1.2f, 1.2f);

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    private void OnMouseEnter()
    {
        spriteRenderer.color = highlightColor;
    }

    private void OnMouseExit()
    {
        spriteRenderer.color = originalColor;
    }
}
