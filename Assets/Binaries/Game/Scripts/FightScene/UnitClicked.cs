using Managers;
using UnityEngine;
using UnityEngine.Events;


namespace FightScene
{
    public class UnitClick : MonoBehaviour
    {
        #region Fields

        [SerializeField] private LayerMask layerMaskClickable;
        [SerializeField] private LayerMask layerMaskGround;
        [SerializeField] private UnityEvent groundMarker = new UnityEvent();

        private Camera mainCamera;
        private InputManager inputManager;
        private bool click;
        private bool multiple;

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void Awake()
        {
            mainCamera = Camera.main;
        }
        private void Start()
        {
            //inputManager = Managers.InputManager.Instance;
        }

        private void Update()
        {
            //click = inputManager.GetClickLeft();
            //multiple = inputManager.GetMultipleSelection();
            OnClick();
        }

        #endregion

        #region Click

        void OnClick()
        {
            if (Input.GetMouseButton(0))
            {
                RaycastHit hit;
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMaskClickable))
                {
                    Debug.Log($"hit = {hit.collider.gameObject}");
                    if (Input.GetKey(KeyCode.LeftShift))
                    {
                        UnitSelections.Instance.ShiftClickSelect(hit.collider.gameObject);
                    }
                    else
                    {
                        UnitSelections.Instance.ClickSelect(hit.collider.gameObject);
                    }
                }
                else
                {
                    if (!Input.GetKey(KeyCode.LeftShift))
                    {
                        UnitSelections.Instance.DeselectAll();
                    }
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                RaycastHit hit;
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMaskGround))
                {
                    groundMarker.Invoke();

                }
            }
        }

        #endregion

        #endregion
    }
}