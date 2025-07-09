using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    [field: SerializeField] public List<CrewComponent> CrewsToMove { get; private set; } = new ();
    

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

        foreach (var crew in Crews)
        {
            gameManager.GetManager<TriggersManager>().Register(crew.Collider);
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
            if (Vector3.Distance(crew.transform.position, crew.MovementEndPosition) < Mathf.Epsilon)
            {
                CrewsToMove.Remove(crew);
            }
        }
    }

    public void MoveCrewToPosition(Vector3 position, CrewComponent crewComponent)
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

        crewComponent.SetMovementEndPosition(position);
        CrewsToMove.Add(crewComponent);
    }
}