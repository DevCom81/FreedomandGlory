using UnityEngine;

namespace ResourcePlacement
{
    public class PlacementHolder : MonoBehaviour
    {
        private BarrelDraggable current;

        public bool CanPlace()
        {
            return current == null;
        }

        public void SetBarrel(BarrelDraggable barrel)
        {
            current = barrel;
        }

        void OnMouseEnter()
        {
            if (PlacementManager.Instance.currentDrag != null)
                PlacementManager.Instance.hoverHolder = this;
        }

        void OnMouseExit()
        {
            if (PlacementManager.Instance.hoverHolder == this)
                PlacementManager.Instance.hoverHolder = null;
        }
    }
}
