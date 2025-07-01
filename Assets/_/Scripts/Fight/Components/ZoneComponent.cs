using System;
using Fight;
using NaughtyAttributes;
using UnityEngine;

public class ZoneComponent : MonoBehaviour
{
    [field: SerializeField, ReadOnly] public Zone Zone { get; private set; }
    [field: SerializeField] public TaskComponent[] TaskComponent { get; private set; }
    [field: SerializeField] public IncidentComponent[] IncidentComponent { get; private set; }
    [field: SerializeField] public Collider ZoneCollider { get; private set; }

    public void Initialize(Zone zone, Second second, SystemGameManager _gameManager, Boat _boat)
    {
        Zone = zone;

        foreach (var taskComponent in TaskComponent)
        {
            taskComponent.Initialize(Zone.AddTask(taskComponent.DataTask), second, _gameManager, _boat);
        }

        foreach (var incidentComponent in IncidentComponent)
        {
            zone.IncidentAdded += incident =>
            {
                if (incident == incidentComponent.Incident)
                {
                    incidentComponent.Initialize(incident);
                    incidentComponent.Activate();
                }
            };
            incidentComponent.Initialize(Zone.AddIncident(incidentComponent.DataIncident));
            incidentComponent.Activate();
        }
    }
}