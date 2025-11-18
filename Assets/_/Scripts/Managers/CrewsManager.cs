using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

public delegate void CallFunction(TaskComponent taskCanon);

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    private Dictionary<GameObject, CrewComponent> _crews = new();

    [field: SerializeField] private KeyCode _nextCrewKey = KeyCode.RightArrow;
    [field: SerializeField] private KeyCode _previousCrewKey = KeyCode.LeftArrow;

    private int _currentCrewIndex = -1;

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        for (int i = 0; i < gameManager.GameState.BoatPlayer.Seconds.Length; i++)
        {
            CrewComponent crew = Crews[i];
            Second second = GameState.BoatPlayer.Seconds[i];
            GetManager<TriggersManager>().Register(crew.Collider);
            crew.Initialize(second);
            _crews.Add(crew.gameObject, crew);
        }

        List<CrewComponent> crewComponents = Crews.ToList();

        foreach (var trigger in gameManager.GetManager<TriggersManager>().TriggersCollision)
        {
            trigger.BodyEntered += body => OnTriggerEvent(trigger, body, task => task.OnInterractTask());
            trigger.BodyExited += body => OnTriggerEvent(trigger, body, task => task.OnAbortInterractTask());
        }
    }

    private void Update()
    {
        HandleCrewSelectionInput();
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
}