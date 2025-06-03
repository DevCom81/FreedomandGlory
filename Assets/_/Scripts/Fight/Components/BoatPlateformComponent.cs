using System;
using System.Collections.Generic;
using System.Linq;
using BattleShip;
using UnityEngine;

[Serializable]
public class MovementCrew
{
    public CrewComponent Crew;
    public Vector3 StartPosition;
    public Vector3 Direction;
    public float Progress;
}

public class BoatPlateformComponent : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public List<MovementCrew> CrewsToMove = new ();
    public Vector3 Direction;

    public void OnRightClick(Vector3 position)
    {
        CrewsToMove.Add(new MovementCrew()
        {
            Crew = CrewsManager.CurrentCrewSelect,
            StartPosition = CrewsManager.CurrentCrewSelect.transform.position,
            Direction = position - CrewsManager.CurrentCrewSelect.transform.position,
            Progress = 0f
        });

    }

    void Update()
    {
        foreach (var entry in CrewsToMove)
        {
            entry.Progress = Mathf.Clamp(entry.Progress + Time.deltaTime, 0f, 1f);
            entry.Crew.transform.position = entry.StartPosition + entry.Direction * entry.Progress;
        }

        foreach (var entry in CrewsToMove.ToList())
        {
            if (entry.Progress >= 1)
            {
                CrewsToMove.Remove(entry);
            }
        }
    }
}
