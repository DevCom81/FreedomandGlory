using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

public delegate void CallFunction(TaskComponent taskCanon);

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    [field: SerializeField] private CrewSlot[] _playerCrewSlots;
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
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        KeyCode[] keys =
        {
        KeyCode.Alpha1, KeyCode.Alpha2,
        KeyCode.Alpha3, KeyCode.Alpha4,
        KeyCode.Alpha5, KeyCode.Alpha6,
        KeyCode.Alpha7, KeyCode.Alpha8,
        KeyCode.Alpha9, KeyCode.Alpha0,
    };

        for (int i = 0; i < keys.Length && i < _playerCrewSlots.Length; i++)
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
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        if (_currentCrewIndex == -1)
            SelectCrew(0);
        else
            SelectCrew(_currentCrewIndex + 1);
    }

    public void SelectPreviousCrew()
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        if (_currentCrewIndex == -1)
            SelectCrew(_playerCrewSlots.Length - 1);
        else
            SelectCrew(_currentCrewIndex - 1);
    }

    private void SelectCrew(int index)
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        index = (index + _playerCrewSlots.Length) % _playerCrewSlots.Length;
        _currentCrewIndex = index;

        CrewSlot slot = _playerCrewSlots[_currentCrewIndex];
        if (slot == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: _playerCrewSlots[{_currentCrewIndex}] is null");
            return;
        }

        // Find the SelectableCharacter inside this slot
        var characterToSelect = slot.GetComponentInChildren<SelectableCharacter>();
        if (characterToSelect == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: No SelectableCharacter found in slot {slot.name}");
            return;
        }

        // Same logic as your SelectableCharacter.OnMouseDown
        var ai = characterToSelect.GetComponent<AIController>();
        if (ai == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: No AIController on {characterToSelect.name}");
            return;
        }

        if (SelectionAIManager.Instance == null)
        {
            Debug.LogError($"{nameof(CrewsManager)}: SelectionAIManager.Instance is null – missing manager in scene?");
            return;
        }

        Debug.Log($"{nameof(CrewsManager)}: Selecting crew index {_currentCrewIndex} ({characterToSelect.name}) via keyboard");
        SelectionAIManager.Instance.SelectCharacter(ai);
    }

    public void OnTriggerEvent(TriggerCollision trigger, GameObject body, CallFunction callFunction)
    {
        if (_crews.TryGetValue(body, out var crew))
        {
            TaskComponent taskAssigned = crew.TaskAssigned;
            if (taskAssigned)
            {
                // ============================================================================================
                // MODIFICATION : Amélioration de la détection du trigger pour gérer les cas où Trigger est null
                // ============================================================================================
                // UTILITÉ : Cette modification permet de détecter correctement quand un crew entre dans
                //           le trigger d'une tâche, même si le champ Trigger du TaskComponent est null
                //           (comme pour TaskPump). On utilise GetComponentInParent pour trouver le TaskComponent
                //           depuis le trigger, ce qui fonctionne même si le trigger est un enfant indirect.
                // ============================================================================================
                bool isCorrectTrigger = false;
                
                if (taskAssigned.Trigger != null)
                {
                    // Cas normal : le Trigger est assigné et correspond
                    isCorrectTrigger = taskAssigned.Trigger == trigger;
                }
                else
                {
                    // Cas spécial : le Trigger est null (comme pour TaskPump)
                    // On cherche le TaskComponent dans les parents du trigger
                    TaskComponent taskFromTrigger = trigger.transform.GetComponentInParent<TaskComponent>();
                    isCorrectTrigger = taskFromTrigger == taskAssigned;
                    
                    // Si GetComponentInParent ne trouve rien, on vérifie en remontant manuellement la hiérarchie
                    if (!isCorrectTrigger)
                    {
                        Transform current = trigger.transform;
                        Transform taskTransform = taskAssigned.transform;
                        
                        // Remonte la hiérarchie jusqu'à trouver le TaskComponent ou atteindre la racine
                        while (current != null)
                        {
                            if (current == taskTransform)
                            {
                                isCorrectTrigger = true;
                                break;
                            }
                            
                            // Vérifie aussi si le TaskComponent est sur ce GameObject
                            TaskComponent taskOnCurrent = current.GetComponent<TaskComponent>();
                            if (taskOnCurrent == taskAssigned)
                            {
                                isCorrectTrigger = true;
                                break;
                            }
                            
                            current = current.parent;
                        }
                    }
                    
                    // Pour TaskPump spécifiquement : vérifie aussi si le trigger est un enfant direct ou indirect
                    // Cela permet de gérer le cas où TaskPump a un trigger enfant mais le champ Trigger n'est pas assigné
                    if (!isCorrectTrigger && (taskAssigned.name.Contains("Pump") || taskAssigned.name.Contains("pump")))
                    {
                        Transform triggerTransform = trigger.transform;
                        Transform taskTransform = taskAssigned.transform;
                        
                        // Vérifie si le trigger est un enfant de TaskPump (même indirect)
                        if (triggerTransform.IsChildOf(taskTransform))
                        {
                            isCorrectTrigger = true;
                        }
                        else
                        {
                            // Si le trigger n'est pas un enfant, on cherche tous les triggers enfants de TaskPump
                            // pour voir si TaskPump a un trigger qui devrait être utilisé
                            TriggerCollision[] triggersInTask = taskTransform.GetComponentsInChildren<TriggerCollision>();
                            foreach (var triggerInTask in triggersInTask)
                            {
                                if (triggerInTask == trigger)
                                {
                                    isCorrectTrigger = true;
                                    break;
                                }
                            }
                        }
                    }
                }
                
                if (isCorrectTrigger)
                {
                    callFunction(taskAssigned);
                }
                else if (taskAssigned.name.Contains("Pump") || taskAssigned.name.Contains("pump"))
                {
                    // Debug détaillé pour comprendre la structure
                    TaskComponent taskFromTrigger = trigger.transform.GetComponentInParent<TaskComponent>();
                    Debug.LogWarning($"[CrewsManager] TaskPump assignée mais trigger ne correspond pas. " +
                                    $"Trigger: {trigger.name} (GameObject: {trigger.gameObject.name}), " +
                                    $"Task: {taskAssigned.name}, " +
                                    $"TaskFromTrigger: {(taskFromTrigger != null ? taskFromTrigger.name : "null")}, " +
                                    $"Trigger.parent: {(trigger.transform.parent != null ? trigger.transform.parent.name : "null")}");
                }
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
