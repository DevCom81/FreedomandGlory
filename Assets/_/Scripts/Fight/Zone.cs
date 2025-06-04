using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Zone
    {
        public event Action<Task> TaskAdded;
        public DataZone DataZone { get; private set; }
        [field: SerializeField] public List<Task> Tasks { get; private set; } = new();
        public List<Incident> Incidents => Tasks.Select(t => t as Incident).ToList();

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

            Task task = new Task(dataTask);
            Tasks.Add(task);
            TaskAdded?.Invoke(task);
            return task;
        }

        public void Impact(DataIncident[] incidents)
        {
            if (UnityEngine.Random.Range(0, 1.0f) < 0.5f)
            {
                DataIncident dataIncident = incidents[UnityEngine.Random.Range(0, 1)];
                Incident incident = new Incident(dataIncident.DataTask, dataIncident);
                Tasks.Add(incident);
                TaskAdded?.Invoke(incident);
            }
        }
    }
}