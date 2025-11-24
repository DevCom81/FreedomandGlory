using UnityEngine;

namespace ResourcePlacement
{
    public enum BarrelType
    {
        None,
        Wood,
        Cannonball,
        Water
    }

    public class PlacementManager : MonoBehaviour
    {
        public static PlacementManager Instance;

        public BarrelDraggable currentDrag;
        public PlacementHolder hoverHolder;

        void Awake()
        {
            Instance = this;
        }

        void Update()
        {
            if (currentDrag != null && Input.GetMouseButtonUp(0))
            {
                currentDrag.ForceMouseUp();
            }
        }
    }
}
