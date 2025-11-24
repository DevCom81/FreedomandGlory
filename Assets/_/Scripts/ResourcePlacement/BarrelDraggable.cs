using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelDraggable : MonoBehaviour
    {
        public BarrelType type = BarrelType.None;
        public bool fromGenerator = false;
        public bool isDragging = false;

        private Vector3 originalPosition;
        private PlacementHolder currentHolder;

        [SerializeField] private LayerMask groundMask;
        [SerializeField] private Collider barrelCollider;

        void Start()
        {
            originalPosition = transform.position;
        }

        void OnMouseDown()
        {
            if (PlacementManager.Instance.currentDrag == null)
            {
                PlacementManager.Instance.currentDrag = this;
                isDragging = true;

                if (currentHolder)
                    currentHolder.SetBarrel(null);

                currentHolder = null;
                DisableCollider();
            }
        }

        void Update()
        {
            if (!isDragging) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                Vector3 p = hit.point;
                p.y = originalPosition.y;
                transform.position = p;
            }
        }

        public void ForceMouseUp()
        {
            if (!isDragging) return;

            isDragging = false;
            PlacementManager.Instance.currentDrag = null;
            EnableCollider();

            if (PlacementManager.Instance.hoverHolder != null && PlacementManager.Instance.hoverHolder.CanPlace())
            {
                currentHolder = PlacementManager.Instance.hoverHolder;
                transform.position = currentHolder.transform.position;
                currentHolder.SetBarrel(this);
                return;
            }

            if (fromGenerator)
            {
                Destroy(gameObject);
            }
            else
            {
                transform.position = originalPosition;
            }
        }

        public void EnableCollider()
        {
            barrelCollider.enabled = true;
        }

        public void DisableCollider()
        {
            barrelCollider.enabled = false;
        }
    }
}
