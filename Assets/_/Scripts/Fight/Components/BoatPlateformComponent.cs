using System;
using System.Collections.Generic;
using System.Linq;
using BattleShip;
using UnityEngine;

[Serializable]
/*
 Should be moved to CrewComponent
*/
public class MovementCrew
{
    public CrewComponent Crew;
    public Vector3 StartPosition;
    public Vector3 EndPosition;
    public Vector3 Direction;
}

public class BoatPlateformComponent : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public List<MovementCrew> CrewsToMove = new ();
    public Vector3 Direction;

    public void OnRightClick(Vector3 position)
    {
        var currentCrewSelected = CrewsManager.GetCurrentCrewSelected();
        if (currentCrewSelected)
        {
            var oldMovement = CrewsToMove.FirstOrDefault(x => x.Crew == currentCrewSelected);
            if (oldMovement != null)
            {
                CrewsToMove.Remove(oldMovement);
            }
            CrewsToMove.Add(new MovementCrew()
            {
                Crew = currentCrewSelected,
                StartPosition = currentCrewSelected.transform.position,
                EndPosition = position,
                Direction = position - currentCrewSelected.transform.position,
            });
        }
    }

    void Update()
    {
        foreach (var entry in CrewsToMove)
        {
            entry.Crew.transform.position = Vector3.MoveTowards(
                entry.Crew.transform.position,
                entry.EndPosition,
                Time.deltaTime * entry.Crew.Second.Data.MovementSpeed
            );
        }

        foreach (var entry in CrewsToMove.ToList())
        {
            if (Vector3.Distance(entry.Crew.transform.position, entry.EndPosition) < Mathf.Epsilon)
            {
                CrewsToMove.Remove(entry);
            }
        }
    }
}
