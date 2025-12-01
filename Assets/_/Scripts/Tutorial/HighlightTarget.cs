using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class HighlightTarget : MonoBehaviour
{
    [Header("Highlight Settings")]
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightIntensity = 2f;
    [SerializeField] private bool useOutline = true;
    [SerializeField] private float outlineWidth = 0.1f;

    private Renderer targetRenderer;
    private Material originalMaterial;
    private Material highlightMaterial;
    private bool isHighlighted = false;

    // Outline shader property IDs (standard Unity shader)
    private static readonly int OutlineColorID = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthID = Shader.PropertyToID("_OutlineWidth");

    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        if (targetRenderer != null)
        {
            originalMaterial = targetRenderer.material;
        }
    }

    public void EnableHighlight()
    {
        if (gameObject == null)
        {
            Debug.LogWarning("[HighlightTarget] GameObject is null!");
            return;
        }

        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
            if (targetRenderer == null)
            {
                targetRenderer = GetComponentInChildren<Renderer>();
            }
        }

        if (targetRenderer == null)
        {
            Debug.LogWarning($"[HighlightTarget] No renderer found on {gameObject.name}");
            return;
        }

        if (isHighlighted)
            return;

        isHighlighted = true;

        if (useOutline)
        {
            // Try to use outline shader if available
            if (TryEnableOutline())
            {
                return;
            }
        }

        // Fallback: Create a simple highlight material
        CreateHighlightMaterial();
    }

    private bool TryEnableOutline()
    {
        if (targetRenderer == null || originalMaterial == null)
            return false;

        // Check if material has outline support
        try
        {
            if (originalMaterial.HasProperty(OutlineWidthID))
            {
                // Create a copy of the material
                highlightMaterial = new Material(originalMaterial);
                highlightMaterial.SetFloat(OutlineWidthID, outlineWidth);
                
                if (highlightMaterial.HasProperty(OutlineColorID))
                {
                    highlightMaterial.SetColor(OutlineColorID, highlightColor);
                }

                if (targetRenderer != null)
                {
                    targetRenderer.material = highlightMaterial;
                    return true;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HighlightTarget] Failed to enable outline: {e.Message}");
        }

        return false;
    }

    private void CreateHighlightMaterial()
    {
        // Create a simple emissive highlight
        if (originalMaterial == null)
        {
            // Try to get the original material from the renderer
            if (targetRenderer != null)
            {
                originalMaterial = targetRenderer.material;
            }
        }

        if (originalMaterial != null && targetRenderer != null)
        {
            try
            {
                highlightMaterial = new Material(originalMaterial);
                
                // Try to enable emission
                if (highlightMaterial.HasProperty("_EmissionColor"))
                {
                    highlightMaterial.EnableKeyword("_EMISSION");
                    highlightMaterial.SetColor("_EmissionColor", highlightColor * highlightIntensity);
                }
                else
                {
                    // Fallback: tint the material
                    highlightMaterial.color = Color.Lerp(originalMaterial.color, highlightColor, 0.5f);
                }

                targetRenderer.material = highlightMaterial;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[HighlightTarget] Failed to create highlight material: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning($"[HighlightTarget] Cannot create highlight material: originalMaterial={originalMaterial != null}, targetRenderer={targetRenderer != null}");
        }
    }

    public void DisableHighlight()
    {
        if (!isHighlighted)
            return;

        isHighlighted = false;

        if (targetRenderer == null)
            return;

        // Restore original material
        if (originalMaterial != null)
        {
            targetRenderer.material = originalMaterial;
        }

        // Clean up highlight material
        if (highlightMaterial != null)
        {
            Destroy(highlightMaterial);
            highlightMaterial = null;
        }
    }

    private void OnDestroy()
    {
        DisableHighlight();
    }

    private void OnDisable()
    {
        DisableHighlight();
    }
}


