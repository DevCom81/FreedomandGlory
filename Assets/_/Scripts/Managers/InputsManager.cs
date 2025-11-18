using Fight;
using Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;
using BattleShip;


public class InputManager : SystemManager
{
    [field: SerializeField] public MonoBehaviour[] InputInterractions { get; private set; }
    [field: SerializeField] public SO_Dialogue SODialogues { get; private set; }
    [SerializeField] private LayerMask _leftClickIgnoreMask = (1 << 2);
    [SerializeField] private LayerMask _rightClickIgnoreMask = (1 << 2) | (1 << 24);

    private IMouseOver _currentMouseOver;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7))
        {
            FinishFight(false);
        }

        if (Input.GetKeyDown(KeyCode.F6))
        {
            FinishFight(true);
        }

        if (Input.GetKeyDown(KeyCode.F5))
        {
            SceneManager.LoadScene(2);
        }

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
            TaskComponent taskComponent = null;
            CrewComponent crew = GameManager.GetManager<CrewsManager>().GetCurrentCrewSelected();

            foreach (var raycastHit in raycastHits)
            {
                if (interraction == null)
                {
                    if (raycastHit.collider.TryGetComponent(out interraction))
                    {
                        taskComponent = raycastHit.collider.transform.parent.GetComponent<TaskComponent>();
                    }
                }

                if (inputMouse == null) raycastHit.collider.TryGetComponent(out inputMouse);
            }

            if (crew)
            {
                crew.TaskAssigned = taskComponent;
            }

            if (taskComponent)
            {
                taskComponent.CrewAssigned = crew;
            }

            if (crew)
            {
                inputMouse?.OnRightClick(hit.point, interraction);
            }
        }

        MoveCamera();
    }

    public void FinishFight(bool winned)
    {
        SODialogues.data.returnToText = true;
        SODialogues.battleStatus = winned ? EBattleStatus.VICTORY : EBattleStatus.DEFEAT;
        SceneManager.LoadScene(1);
    }

    private void MoveCamera()
    {
        float position = Input.mousePosition.x;
        position = Mathf.Clamp(position, 0, Screen.width);
        position = Mathf.InverseLerp(0, Screen.width, position);
        GameManager.GetManager<CameraManager>().MoveCamera(position);
    }
}
