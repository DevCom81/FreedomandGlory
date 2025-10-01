using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        for (int i = 0; i < gameManager.GameState.BoatPlayer.Seconds.Length; i++)
        {
            Second second = gameManager.GameState.BoatPlayer.Seconds[i];
            CrewComponent crew = Crews[i];
            gameManager.GetManager<TriggersManager>().Register(crew.Collider);
            crew.Initialize(second);
        }

        List<CrewComponent> crewComponents = Crews.ToList();

        foreach (var trigger in gameManager.GetManager<TriggersManager>().TriggersCollision)
        {
            trigger.BodyEntered += body =>
            {
                CrewComponent crewComponent = crewComponents.Find(elt => { return elt.gameObject == body; });
                TaskComponent taskAssigned = crewComponent.TaskAssigned;
                if (taskAssigned && taskAssigned.Trigger == trigger)
                {
                    taskAssigned.OnInterractTask();
                }
            };

            trigger.BodyExited += body =>
            {
                CrewComponent crewComponent = crewComponents.Find(elt => { return elt.gameObject == body; });
                TaskComponent taskAssigned = crewComponent.TaskAssigned;
                if (taskAssigned && taskAssigned.Trigger == trigger)
                {
                    taskAssigned.OnAbortInterractTask();
                }
            };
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