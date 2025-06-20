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
        [field: SerializeField] public DataZone DataZone { get; private set; }
        [field: SerializeField] public List<Task> Tasks { get; private set; } = new();
        [field: SerializeField] public List<Incident> Incidents { get; private set; } = new();
        [field: SerializeField] public List<Zone> AdjacentZones { get; private set; } = new();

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

        public Incident AddIncident(DataIncident dataIncident)
        {
            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }

            var incident = new Incident(dataIncident, this);
            Incidents.Add(incident);
            IncidentAdded?.Invoke(incident);
            return incident;
        }

        public Task OnIncidentEnabled(Incident incident)
        {
            var task = new Task(incident.DataIncident.DataTask, incident);
            Tasks.Add(task);
            TaskAdded?.Invoke(task);
            IncidentAdded?.Invoke(incident);
            return task;
        }

        public void AddAdjacentZone(Zone zone)
        {
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Adjacent Zone cannot be null");
            }

            if (!AdjacentZones.Contains(zone))
            {
                AdjacentZones.Add(zone);
            }
        }

        public Task Impact(DataIncident[] _incidents)
        {
            if (UnityEngine.Random.Range(0, 1.0f) < 0.5f && Incidents.Count > 0)
            {
                Incident incident = Incidents[UnityEngine.Random.Range(0, Incidents.Count)];

                if (incident.Enable == false)
                {
                    return incident.EnableIncident();
                }
                else
                {
                    incident.IncreaseIntensity();
                }
            }

            return null;
        }
    }
}