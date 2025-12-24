using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelPlacementSlot : MonoBehaviour
    {
        [field : SerializeField] public int id { get; private set; }
        private BarrelDraggable current;

        private Renderer slotRenderer;
        public BarrelType CurrentType => current ? current.type : BarrelType.None;

        private void Awake()
        {
            slotRenderer = GetComponentInChildren<Renderer>();
        }

        public bool CanPlace()
        {
            return current == null;
        }

        public void SetBarrel(BarrelDraggable barrel)
        {
            current = barrel;

            if (slotRenderer != null)
                slotRenderer.enabled = (current == null);

            BarrelPlacementManager.Instance?.NotifySlotChanged();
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
