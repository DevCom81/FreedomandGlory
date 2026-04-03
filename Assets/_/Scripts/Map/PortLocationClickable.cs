using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class PortLocationClickable : MonoBehaviour
{
    [Header("Location Data")]
    [SerializeField] private string locationId;
    [SerializeField] private string passage;
    [SerializeField] private string displayName;
    [SerializeField] private bool isLocked = false;

    [Header("Hover Label (optional)")]
    [SerializeField] private TMP_Text hoverLabel;

    public string LocationId => locationId;
    public string Passage => passage;
    public string DisplayName => displayName;
    public bool IsLocked => isLocked;

    private void Awake()
    {
        if (hoverLabel == null)
            hoverLabel = GetComponentInChildren<TMP_Text>(true);

        if (hoverLabel != null)
        {
            hoverLabel.text = displayName;
            hoverLabel.gameObject.SetActive(false);
        }
    }

    public void SetHovered(bool hovered)
    {
        if (hoverLabel == null)
            return;

        if (!hovered)
        {
            hoverLabel.gameObject.SetActive(false);
            return;
        }

        if (isLocked)
            hoverLabel.text = "???";
        else
            hoverLabel.text = displayName;

        hoverLabel.gameObject.SetActive(true);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = isLocked ? Color.red : Color.green;
        var col = GetComponent<Collider2D>();
        if (col is BoxCollider2D box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.offset, box.size);
        }
    }
#endif
}
