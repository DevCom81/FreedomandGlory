using UnityEngine;

namespace ResourcePlacement
{
    public class PlacementHolder : MonoBehaviour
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
            if (PlacementManager.Instance.currentDrag != null)
                PlacementManager.Instance.hoverHolder = this;
        }

        void OnMouseExit()
        {
            if (PlacementManager.Instance.hoverHolder == this)
                PlacementManager.Instance.hoverHolder = null;
        }

        public BarrelType Save()
        {
            BarrelType type = current ? current.type : BarrelType.None;
            PlacementData.PlaceBarrel(id, type);
            return type;
        }
    }
}
