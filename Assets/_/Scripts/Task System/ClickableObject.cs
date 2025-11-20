using UnityEngine;

public class ClickableObject : MonoBehaviour
{
    public Transform targetPosition;
    public ObjectAction action;

    [field : SerializeField] public bool forceRotate { get; private set; } = false;

    [Header("Hover")]
    [SerializeField] private GameObject hoverSphere;
    [SerializeField] private float hoverSphereScale = 1.2f;
    [SerializeField] private Vector3 hoverSphereOffset = new Vector3(0f, 0.5f, 0f);

    void Awake()
    {
        EnsureHoverSphere();
        SetHover(false);
        targetPosition.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        SetHover(false);
    }

    public void OnClick()
    {
        // Send order to AI Manager
        SelectionAIManager.Instance.SendOrder(targetPosition.position, action, this);
    }

    public void OnHoverEnter()
    {
        SetHover(true);
    }

    public void OnHoverExit()
    {
        SetHover(false);
    }

    // Sets the hover sphere active state
    private void SetHover(bool active)
    {
        if (hoverSphere != null) hoverSphere.SetActive(active);
    }

    // Ensures the hover sphere exists
    private void EnsureHoverSphere()
    {
        if (hoverSphere == null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "HoverSphere";
            go.transform.SetParent(transform, false);
            go.transform.localPosition = hoverSphereOffset;
            go.transform.localScale = Vector3.one * hoverSphereScale;

            var col = go.GetComponent<Collider>();
            if (col != null) col.enabled = false;
            go.layer = LayerMask.NameToLayer("Ignore Raycast");

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            hoverSphere = go;
            hoverSphere.SetActive(false);
        }
    }
}

// Enum defining possible actions on clickable objects
public enum ObjectAction
{
    PickCannonball,
    LoadCannon,
    PickPlank,
    RepairShip,
    PickWater,
    ExtinguishFire
}
