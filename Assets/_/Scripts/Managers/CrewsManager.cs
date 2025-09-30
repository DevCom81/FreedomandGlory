using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    [field: SerializeField] public List<CrewComponent> CrewsToMove { get; private set; } = new();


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

        gameManager.GetManager<TimeManager>().TimeUpdated += OnTimeUpdated;
    }

    void OnTimeUpdated(float deltaTime)
    {
        foreach (var crew in CrewsToMove)
        {
            crew.transform.position = Vector3.MoveTowards(
                crew.transform.position,
                crew.MovementEndPosition,
                Time.deltaTime * crew.Second.Data.MovementSpeed
            );
        }

        foreach (var crew in CrewsToMove.ToList())
        {
            if (Vector3.Distance(crew.transform.position, crew.MovementEndPosition) < 0.01f)
            {
                CrewsToMove.Remove(crew);
                if (crew.InterractionTarget != null) crew.InterractionTarget.InterractionPressed();
            }
        }
    }

    public void MoveCrewToPosition(Vector3 position, CrewComponent crewComponent, IInputInterraction interraction = null)
    {
        if (!crewComponent)
        {
            return;
        }

        var oldMovement = CrewsToMove.FirstOrDefault(x => x == crewComponent);
        if (oldMovement)
        {
            CrewsToMove.Remove(oldMovement);
        }

        crewComponent.SetMovementEndPosition(position, interraction);
        CrewsToMove.Add(crewComponent);
    }
}