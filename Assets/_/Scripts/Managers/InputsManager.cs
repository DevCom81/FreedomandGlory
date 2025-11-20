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
            Vector3 clickPosition = Vector3.zero;
            bool hasClickPosition = false;

            foreach (var raycastHit in raycastHits)
            {
                if (!hasClickPosition)
                {
                    clickPosition = raycastHit.point;
                    hasClickPosition = true;
                }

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
                // ============================================================================================
                // MODIFICATION : Ajout du déplacement automatique du crew vers la tâche
                // ============================================================================================
                // UTILITÉ : Cette modification corrige un bug où le crew ne se déplaçait pas vers
                //           la TaskPump après avoir été assigné. Maintenant, quand une tâche est
                //           assignée au crew, il se déplace automatiquement vers elle.
                //           Le système utilise l'AnchorSecondStartTask si disponible (position précise
                //           pour le crew), sinon la position du clic comme point de destination.
                //           Cela permet au crew d'atteindre la TaskPump et de déclencher la réduction
                //           d'inondation en entrant dans le BoxCollider.
                // ============================================================================================
                // Si une tâche est assignée, déplacer le crew vers la tâche
                if (taskComponent != null)
                {
                    // Utilise l'AnchorSecondStartTask si disponible, sinon la position du clic
                    Vector3 targetPosition = taskComponent.AnchorSecondStartTask != null 
                        ? taskComponent.AnchorSecondStartTask.position 
                        : (hasClickPosition ? clickPosition : crew.transform.position);
                    crew.MoveTo(targetPosition);
                }
                else
                {
                    // Sinon, utilise le comportement par défaut (BoatPlateformComponent)
                    if (hasClickPosition)
                    {
                        inputMouse?.OnRightClick(clickPosition, interraction);
                    }
                }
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
