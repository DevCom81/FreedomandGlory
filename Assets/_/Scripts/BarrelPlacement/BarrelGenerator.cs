using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelGenerator : MonoBehaviour
    {
        [SerializeField] private BarrelDraggable barrelPrefab;
        [SerializeField] private BarrelType type;

        void OnMouseDown()
        {
            if (BarrelPlacementManager.Instance.inputEnabled == false) return;

            BarrelDraggable barrel = Instantiate(barrelPrefab, transform.position, Quaternion.identity);
            barrel.fromGenerator = true;
            barrel.type = type;
            barrel.isDragging = true;
            barrel.DisableCollider();
            BarrelPlacementManager.Instance.currentDrag = barrel;
        }
    }
}
