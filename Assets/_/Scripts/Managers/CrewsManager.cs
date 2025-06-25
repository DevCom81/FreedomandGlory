using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    public List<MovementCrew> CrewsToMove = new ();
    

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
        
        gameManager.GetManager<TimeManager>().OnTimeUpdated += OnTimeUpdated;
    }

    void OnTimeUpdated(float deltaTime)
    {
        foreach (var entry in CrewsToMove)
        {
            entry.Crew.transform.position = Vector3.MoveTowards(
                entry.Crew.transform.position,
                entry.Crew.MovementEndPosition,
                Time.deltaTime * entry.Crew.Second.Data.MovementSpeed
            );
        }

        foreach (var entry in CrewsToMove.ToList())
        {
            if (Vector3.Distance(entry.Crew.transform.position, entry.Crew.MovementEndPosition) < Mathf.Epsilon)
            {
                CrewsToMove.Remove(entry);
            }
        }
    }

    public void MoveCrewToPosition(Vector3 position, CrewComponent crewComponent)
    {
        if (!crewComponent)
        {
            return;
        }
        
        var oldMovement = CrewsToMove.FirstOrDefault(x => x.Crew == crewComponent);
        if (oldMovement != null)
        {
            CrewsToMove.Remove(oldMovement);
        }

        CrewsToMove.Add(new MovementCrew(crewComponent, position));
    }
}

[Serializable]
public class MovementCrew
{
    public CrewComponent Crew;

    public MovementCrew(CrewComponent crew, Vector3 endPosition)
    {
        Crew = crew;
        Crew.SetMovementEndPosition(endPosition);
    }
}
