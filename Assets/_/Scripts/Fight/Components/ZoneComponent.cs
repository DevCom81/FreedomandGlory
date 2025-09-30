using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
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
                var newIncident = Zone.AddIncident(incidentComponent.DataIncident);
                var incidentTask = Zone.AddIncidentTask(newIncident);
                incidentComponent.TaskFixComponent.Initialize(incidentTask, second, _gameManager, _boat);
                incidentComponent.Initialize(newIncident);
            }
        }
    }
}