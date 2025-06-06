using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Zone
    {
        public event Action<Task> TaskAdded;
        public DataZone DataZone { get; private set; }
        [field: SerializeField] public List<Task> Tasks { get; private set; } = new();
        [field: SerializeField] public List<Incident> Incidents { get; private set; } = new();
        [field: SerializeField] public List<IncidentSpawnPoint> IncidentSpawnPoints { get; private set; } = new();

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
            var freePoints = GetFreeIncidentSpawnPoints();
            if (UnityEngine.Random.Range(0, 1.0f) < 0.5f && freePoints.Count > 0)
            {
                DataIncident dataIncident = incidents[UnityEngine.Random.Range(0, 1)];

                var incident = new Incident(dataIncident);
                var task = new Task(dataIncident.DataTask, incident);
                var spawnPoint = freePoints[UnityEngine.Random.Range(0, freePoints.Count)];
                var spawnedIncidentComponent = UnityEngine.Object.Instantiate(dataIncident.IncidentPrefab, spawnPoint.Point.position, Quaternion.identity);
                
                spawnedIncidentComponent.SetIncident(incident);
                spawnedIncidentComponent.Setup();
                Incidents.Add(incident);
                Tasks.Add(task);
                TaskAdded?.Invoke(task);
                return task;
            }

            return null;
        }
        
        private List<IncidentSpawnPoint> GetFreeIncidentSpawnPoints()
        {
            List<IncidentSpawnPoint> freePoints = new List<IncidentSpawnPoint>();
            foreach (var spawnPoint in IncidentSpawnPoints)
            {
                if (!spawnPoint.IsOccupied)
                {
                    freePoints.Add(spawnPoint);
                }
            }
            return freePoints;
        }
    }
}