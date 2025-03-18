using UnityEngine;

namespace UI
{
    public class OverlayFollowObject : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = Vector3.zero;
        [SerializeField] private bool isReadyToFollow = false;
        public Transform Object; // Assigne ici le joueur depuis l'inspecteur

        void Start()
        {
            gameObject.SetActive(true);
        }


        void Update()
        {
            if (isReadyToFollow)
            {
                Vector3 screenPos = Camera.main.WorldToScreenPoint(Object.position + offset);
                transform.position = screenPos;
            }

        }
        public void FollowObject(Transform _object)
        {
            isReadyToFollow = true;
            Object = _object;
        }
    }
}
