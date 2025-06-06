using System.Collections.Generic;
using Fight;
using NaughtyAttributes;
using UnityEngine;

public class ZoneComponent : MonoBehaviour
{
    [field: SerializeField, ReadOnly] public Zone Zone { get; private set; }
    [field: SerializeField] public TaskComponent[] TaskComponent { get; private set; }
    [field: SerializeField] public List<IncidentSpawnPoint> IncidentSpawnPoints { get; private set; } = new();

    public void Initialize(Zone zone, Second second, SystemGameManager gameManager, Boat boat)
    {
        Zone = zone;

        foreach (var taskComponent in TaskComponent)
        {
            taskComponent.Initialize(Zone.AddTask(taskComponent.DataTask), second, gameManager, boat);
        }

        Zone.IncidentAdded += OnIncidentAdded;
    }

    private void OnIncidentAdded(Incident incident)
    {
        List<IncidentSpawnPoint> freePoints = GetFreeIncidentSpawnPoints();
        
        if (freePoints.Count == 0)
        {
            Debug.LogWarning("No free incident spawn points available.");
            return;
        }
        
        IncidentSpawnPoint spawnPoint = freePoints[Random.Range(0, freePoints.Count)];
        IncidentComponent spawnedIncidentComponent = Instantiate(incident.DataIncident.IncidentPrefab, spawnPoint.Point.position, Quaternion.identity);
                
        spawnedIncidentComponent.Setup();
        spawnedIncidentComponent.SetIncident(incident);
        spawnPoint.CurrentIncidentComponent = spawnedIncidentComponent;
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