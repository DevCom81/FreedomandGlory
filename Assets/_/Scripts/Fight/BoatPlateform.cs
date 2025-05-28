using System.Collections.Generic;
using BattleShip;
using UnityEngine;

public class BoatPlateform : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public List<(Crew, Vector3)> CrewsToMove = new List<(Crew, Vector3)>();


    void Start()
    {
        Debug.Log("BoatPlateform initialized with " + CrewsManager + " crews.");
    }

    public void OnRightClick(Vector3 position)
    {
        CrewsToMove.Add((CrewsManager.CurrentCrewSelect, position));
    }


    void Update()
    {
        foreach (var entry in CrewsToMove)
        {
            Vector3 direction = (entry.Item2 - entry.Item1.transform.position).normalized;

            entry.Item1.transform.position += direction * Time.deltaTime;
        }
    }
}
