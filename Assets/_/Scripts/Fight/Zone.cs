using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Zone
    {
        public event Action<Task> TaskAdded;
        public event Action<Incident> IncidentAdded;
        public DataZone DataZone { get; private set; }
        [field: SerializeField] public List<Task> Tasks { get; private set; } = new();
        [field: SerializeField] public List<Incident> Incidents { get; private set; } = new();
        

        public Zone(DataZone dataZone)
        {
            DataZone = dataZone ?? throw new ArgumentNullException(nameof(dataZone), "DataZone cannot be null");
        }

        public Task AddTask(DataTask dataTask)
        {
            if (dataTask == null)
            {
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");
            }

            var task = new Task(dataTask);
            Tasks.Add(task);
            TaskAdded?.Invoke(task);
            return task;
        }

        public Task Impact(DataIncident[] incidents)
        {
            if (UnityEngine.Random.Range(0, 1.0f) < 0.5f)
            {
                DataIncident dataIncident = incidents[UnityEngine.Random.Range(0, 1)];

                var incident = new Incident(dataIncident);
                var task = new Task(dataIncident.DataTask, incident);
                
                Incidents.Add(incident);
                Tasks.Add(task);
                TaskAdded?.Invoke(task);
                IncidentAdded?.Invoke(incident);
                return task;
            }

            return null;
        }
    }
}