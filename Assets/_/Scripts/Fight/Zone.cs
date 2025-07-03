using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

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

            var incident = new Incident(dataIncident);
            Incidents.Add(incident);
            IncidentAdded?.Invoke(incident);
            incident.IncidentTrySpread += TrySpreadIncident;
            return incident;
        }

        private void TrySpreadIncident(Incident incident)
        {
            if (AdjacentZones.Count == 0)
            {
                return;
            }
            
            var adjacentZone = AdjacentZones[Random.Range(0, AdjacentZones.Count)];
                
            var newIncident = adjacentZone.Incidents
                .Where(i => i.IsTheSameIncidentType(incident))
                .OrderBy(i => Random.value)
                .FirstOrDefault();

            if (newIncident != null)
            {
                if (newIncident.Enable)
                {
                    newIncident.IncreaseIntensity();
                }
                else
                {
                    newIncident.EnableIncident();
                    CreateIncidentTask(newIncident);
                }
            }
        }

        public Task CreateIncidentTask(Incident incident)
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
            if (Random.Range(0, 1.0f) < 0.5f && Incidents.Count > 0)
            {
                if (!Incidents.Any())
                {
                    return null;
                }
                
                Incident incident = Incidents[Random.Range(0, Incidents.Count)];

                if (incident.Enable == false)
                {
                    incident.EnableIncident();
                    return CreateIncidentTask(incident);
                }
                else
                {
                    incident.IncreaseIntensity();
                };
            }

            return null;
        }
    }
}