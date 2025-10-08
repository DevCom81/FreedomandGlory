using System.Threading.Tasks;
using Fight;
using UnityEngine;

public class InputManager : SystemManager
{
    [field: SerializeField] public MonoBehaviour[] InputInterractions { get; private set; }
    [SerializeField] private LayerMask _leftClickIgnoreMask = (1 << 2);
    [SerializeField] private LayerMask _rightClickIgnoreMask = (1 << 2) | (1 << 24);

    private IMouseOver _currentMouseOver;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~_leftClickIgnoreMask))
        {
            if (hit.collider.TryGetComponent<IMouseOver>(out var mouseOver))
            {
                if (_currentMouseOver != mouseOver)
                {
                    _currentMouseOver?.OnMouseExit();
                    _currentMouseOver = mouseOver;
                    _currentMouseOver.OnMouseEnter();
                }
            }
            else
            {
                _currentMouseOver?.OnMouseExit();
                _currentMouseOver = null;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (hit.collider.TryGetComponent<IInputMouseLeftClick>(out var inputMouse))
                {
                    inputMouse.OnLeftClick(hit.point);
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            RaycastHit[] raycastHits = Physics.RaycastAll(ray, Mathf.Infinity, ~_rightClickIgnoreMask);

            IInputInterraction interraction = null;
            IInputMouseRightClick inputMouse = null;
            TaskComponent taskComponent;

            foreach (var raycastHit in raycastHits)
            {
                if (interraction == null)
                {
                    if (raycastHit.collider.TryGetComponent(out interraction))
                    {
                        taskComponent = raycastHit.collider.transform.parent.GetComponent<TaskComponent>();
                        taskComponent.CrewAssigned = GameManager.GetManager<CrewsManager>().GetCurrentCrewSelected();
                        taskComponent.CrewAssigned.TaskAssigned = taskComponent;
                    }
                }

                if (inputMouse == null) raycastHit.collider.TryGetComponent(out inputMouse);
            }

            inputMouse?.OnRightClick(hit.point, interraction);
        }
    }
}
