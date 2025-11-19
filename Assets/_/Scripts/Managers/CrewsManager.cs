using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

public delegate void CallFunction(TaskComponent taskCanon);

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    [field: SerializeField] public GameObject CrewEnemyPrefab { get; private set; }
    [field: SerializeField] public Transform EnemyCrewsParent { get; private set; }
    private Dictionary<GameObject, CrewComponent> _crews = new();
    private List<CrewComponent> _enemyCrews = new();

    [field: SerializeField] private KeyCode _nextCrewKey = KeyCode.RightArrow;
    [field: SerializeField] private KeyCode _previousCrewKey = KeyCode.LeftArrow;

    private int _currentCrewIndex = -1;

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        // Initialize player crews
        for (int i = 0; i < gameManager.GameState.BoatPlayer.Seconds.Length; i++)
        {
            CrewComponent crew = Crews[i];
            Second second = GameState.BoatPlayer.Seconds[i];
            GetManager<TriggersManager>().Register(crew.Collider);
            crew.Initialize(second);
            _crews.Add(crew.gameObject, crew);
        }

        // Initialize enemy crews using CrewEnemy prefab
        if (CrewEnemyPrefab != null && EnemyCrewsParent != null)
        {
            Fight.Boat enemyBoat = gameManager.GameState.BoatEnnemy;
            
            for (int i = 0; i < enemyBoat.Seconds.Length; i++)
            {
                GameObject crewInstance = Instantiate(CrewEnemyPrefab, EnemyCrewsParent);
                CrewComponent enemyCrew = crewInstance.GetComponent<CrewComponent>();
                
                // Try to find CrewComponent in children if not found on root
                if (enemyCrew == null)
                {
                    enemyCrew = crewInstance.GetComponentInChildren<CrewComponent>();
                }
                
                if (enemyCrew != null)
                {
                    Second second = enemyBoat.Seconds[i];
                    enemyCrew.Initialize(second);
                    _enemyCrews.Add(enemyCrew);
                    _crews.Add(enemyCrew.gameObject, enemyCrew);
                }
                else
                {
                    Debug.LogError($"[CrewsManager] CrewEnemy prefab does not have a CrewComponent component! Prefab: {CrewEnemyPrefab.name}");
                }
            }
        }
        else
        {
            if (CrewEnemyPrefab == null)
                Debug.LogWarning($"[CrewsManager] CrewEnemyPrefab is not assigned. Enemy crews will not be instantiated.");
            if (EnemyCrewsParent == null)
                Debug.LogWarning($"[CrewsManager] EnemyCrewsParent is not assigned. Enemy crews will not be instantiated.");
        }
    }

    private void Update()
    {
        HandleCrewSelectionInput();
    }

    private void HandleNumberSelectionInput()
    {
        if (Crews == null || Crews.Length == 0) return;

        KeyCode[] keys =
        {
        KeyCode.Alpha1, KeyCode.Alpha2,
        KeyCode.Alpha3, KeyCode.Alpha4,
        KeyCode.Alpha5, KeyCode.Alpha6,
        KeyCode.Alpha7, KeyCode.Alpha8,
        KeyCode.Alpha9, KeyCode.Alpha0,
    };

        for (int i = 0; i < keys.Length && i < Crews.Length; i++)
        {
            if (Input.GetKeyDown(keys[i]))
            {
                SelectCrew(i);
                break;
            }
        }
    }

    private void HandleCrewSelectionInput()
    {
        if (Input.GetKeyDown(_nextCrewKey))
        {
            SelectNextCrew();
        }
        else if (Input.GetKeyDown(_previousCrewKey))
        {
            SelectPreviousCrew();
        }
        else
        {
            HandleNumberSelectionInput();
        }
    }

    public void SelectNextCrew()
    {
        if (Crews == null || Crews.Length == 0) return;

        if (_currentCrewIndex == -1)
        {
            SelectCrew(0);
        }
        else
        {
            SelectCrew(_currentCrewIndex + 1);
        }
    }

    public void SelectPreviousCrew()
    {
        if (Crews == null || Crews.Length == 0) return;

        if (_currentCrewIndex == -1)
        {
            SelectCrew(Crews.Length - 1);
        }
        else
        {
            SelectCrew(_currentCrewIndex - 1);
        }
    }

    private void SelectCrew(int index)
    {
        if (Crews == null || Crews.Length == 0) return;

        index = (index + Crews.Length) % Crews.Length;
        _currentCrewIndex = index;

        CrewComponent crewToSelect = Crews[_currentCrewIndex];
        var selectable = crewToSelect.GetComponentInChildren<SelectableComponent>();

        if (!selectable)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: No SelectableComponent found for crew {crewToSelect.name}");
            return;
        }

        var selectionManager = GameManager.GetManager<SelectionManager>();
        selectionManager.Select(selectable);
    }

    public void OnTriggerEvent(TriggerCollision trigger, GameObject body, CallFunction callFunction)
    {
        if (_crews.TryGetValue(body, out var crew))
        {
            TaskComponent taskAssigned = crew.TaskAssigned;
            if (taskAssigned && taskAssigned.Trigger == trigger)
            {
                callFunction(taskAssigned);
            }
        }
        else
        {
            throw new PillowException($"{nameof(CrewsManager)}: The body from the trigger is not a crew.");
        }
    }

    public CrewComponent GetCurrentCrewSelected()
    {
        var currentlySelected = GameManager.GetManager<SelectionManager>().CurrentlySelected;
        if (!currentlySelected)
        {
            return null;
        }

        currentlySelected.transform.parent.TryGetComponent<CrewComponent>(out var crew);
        return crew;
    }
    
    /// <summary>
    /// Récupère tous les crews ennemis instanciés.
    /// </summary>
    public CrewComponent[] GetEnemyCrews()
    {
        return _enemyCrews.ToArray();
    }
}