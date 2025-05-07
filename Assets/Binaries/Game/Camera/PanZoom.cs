using UnityEngine;

namespace RTS_Cam
{
    public class PanZoom : MonoBehaviour
    {
        #region Champs
        [SerializeField] private Vector2 panLimit; // Limites du déplacement de la caméra
        [SerializeField] private float zoomSpeed = 0.5f; // Vitesse de zoom
        [SerializeField] private float minZoom = 5f; // Zoom minimum
        [SerializeField] private float maxZoom = 20f; // Zoom maximum

        private Vector3 _touchStart;
        #endregion

        #region Unity LifeCycle
        void Update()
        {
            HandlePan();
            HandleZoom();
        }
        #endregion

        #region Methods
        private void HandlePan()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _touchStart = Input.mousePosition;
            }

            if (Input.GetMouseButton(0))
            {
                Vector3 direction = Camera.main.ScreenToViewportPoint(Input.mousePosition - _touchStart);
                Vector3 move = new Vector3(-direction.x * panLimit.x, -direction.y * panLimit.y, 0);

                // Log pour vérifier la direction
                //Debug.Log($"Moving camera by {move}");

                // Appliquer les limites de déplacement
                Vector3 newPos = Camera.main.transform.position + move;
                newPos.x = Mathf.Clamp(newPos.x, -panLimit.x, panLimit.x);
                newPos.y = Mathf.Clamp(newPos.y, -panLimit.y, panLimit.y);

                Camera.main.transform.position = newPos;
            }
        }

        private void HandleZoom()
        {
            float scrollData = Input.GetAxis("Mouse ScrollWheel");
            Camera.main.orthographicSize -= scrollData * zoomSpeed;

            // Appliquer les limites de zoom
            Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize, minZoom, maxZoom);
        }
        #endregion
    }
}