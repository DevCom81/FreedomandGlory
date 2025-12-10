using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelDraggable : MonoBehaviour
    {
        public BarrelType type = BarrelType.None;
        public bool fromGenerator = false;
        public bool isDragging = false;

        private Vector3 originalPosition;
        private BarrelPlacementSlot currentHolder;

        [SerializeField] private LayerMask groundMask;
        [SerializeField] private Collider barrelCollider;

        [SerializeField] private AudioClip placeSFX;
        [SerializeField][Range(0f, 1f)] private float placeSFXVolume = 1f;

        void Start()
        {
            originalPosition = transform.position;
        }

        void OnMouseDown()
        {
            if (BarrelPlacementManager.Instance.inputEnabled == false) return;

            if (BarrelPlacementManager.Instance.currentDrag == null)
            {
                BarrelPlacementManager.Instance.currentDrag = this;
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
                transform.position = p;
            }
        }

        public void ForceMouseUp()
        {
            if (!isDragging) return;

            isDragging = false;
            BarrelPlacementManager.Instance.currentDrag = null;
            EnableCollider();

            if (BarrelPlacementManager.Instance.hoverHolder != null && BarrelPlacementManager.Instance.hoverHolder.CanPlace())
            {
                currentHolder = BarrelPlacementManager.Instance.hoverHolder;
                transform.position = currentHolder.transform.position;
                transform.parent = currentHolder.transform;
                currentHolder.SetBarrel(this);

                if (placeSFX != null)
                {
                    SFXManager.Instance.PlaySFX(placeSFX, transform, placeSFXVolume);
                }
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
