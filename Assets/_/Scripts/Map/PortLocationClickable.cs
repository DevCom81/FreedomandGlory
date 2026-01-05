using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PortLocationClickable : MonoBehaviour
{
    [Header("Location Data")]
    [SerializeField] private string locationId;
    [SerializeField] private string displayName;
    [SerializeField] private bool isLocked = false;

    public string LocationId => locationId;
    public string DisplayName => displayName;
    public bool IsLocked => isLocked;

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
