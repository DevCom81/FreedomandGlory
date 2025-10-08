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
        public event Action<Incident> Striked;
        [field: SerializeField] public ZoneData DataZone { get; private set; }
        [field: SerializeField] public List<Task> Tasks { get; private set; } = new();
        [field: SerializeField] public List<Incident> Incidents { get; private set; } = new();
        [field: SerializeField] public List<Zone> AdjacentZones { get; private set; } = new();
        public Boat Boat { get; private set; }
        private Dictionary<IncidentData, int> IncidentAmount { get; set; } = new Dictionary<IncidentData, int>();

        public Zone(ZoneData dataZone, Boat boat = null)
        {
            DataZone = dataZone ?? throw new ArgumentNullException(nameof(dataZone), "DataZone cannot be null");
            Boat = boat;
        }

        public Task AddTask(TaskData dataTask, bool enabled = true)
        {
            if (dataTask == null)
            {
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");
            }

            var task = new Task(dataTask, Boat, null);
            task.SetEnable(enabled);
            Tasks.Add(task);
            TaskAdded?.Invoke(task);
            return task;
        }

        public Incident AddIncident(IncidentData dataIncident)
        {
            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }

            var incident = new Incident(dataIncident);
            Incidents.Add(incident);
            if (IncidentAmount.ContainsKey(dataIncident))
            {
                IncidentAmount[dataIncident]++;
            }
            else
            {
                IncidentAmount.Add(dataIncident, 1);
            }
            incident.IncidentTrySpread += () => TrySpreadIncident(incident);
            incident.IncidentCompleted += () => RemoveIncident(incident.DataIncident);
            IncidentAdded?.Invoke(incident);
            return incident;
        }

        public void RemoveIncident(IncidentData incidentData)
        {
            if (!IncidentAmount.ContainsKey(incidentData))
            {
                throw new PillowException($"[ {nameof(Zone)} ] The {nameof(IncidentData)} {nameof(incidentData)} is not a key");
            }
            IncidentAmount[incidentData]--;
            if (IncidentAmount[incidentData] == 0)
            {
                IncidentAmount.Remove(incidentData);
            }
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
                }
            }
        }

        public Task AddIncidentTask(Incident incident, bool enabled = false)
        {
            var task = new Task(incident.DataIncident.DataTask, Boat, incident);
            task.SetEnable(enabled);
            Tasks.Add(task);
            TaskAdded?.Invoke(task);
            return task;
        }

        public int GetIncidentAmount(IncidentData incidentData)
        {
            return IncidentAmount[incidentData];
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

        public Task Impact(IncidentData[] _incidents)
        {
            if (Random.Range(0, 1.0f) < 0.5f && Incidents.Any())
            {
                Incident incident = Incidents[Random.Range(0, Incidents.Count)];

                if (incident.Enable == false)
                {
                    incident.EnableIncident();
                }
                else
                {
                    incident.IncreaseIntensity();
                }
                Striked?.Invoke(incident);
            }

            return null;
        }
    }
}