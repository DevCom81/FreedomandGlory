using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelPlacementSlot : MonoBehaviour
    {
        [field : SerializeField] public int id { get; private set; }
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
            if (BarrelPlacementManager.Instance.currentDrag != null)
                BarrelPlacementManager.Instance.hoverHolder = this;
        }

        void OnMouseExit()
        {
            if (BarrelPlacementManager.Instance.hoverHolder == this)
                BarrelPlacementManager.Instance.hoverHolder = null;
        }

        public BarrelType Save()
        {
            BarrelType type = current ? current.type : BarrelType.None;
            BarrelPlacementData.PlaceBarrel(id, type);
            return type;
        }

        public bool IsEmpty()
        {
            return current == null;
        }
    }
}
