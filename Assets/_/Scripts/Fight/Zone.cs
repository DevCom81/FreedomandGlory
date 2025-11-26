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
        [field: SerializeField, NonSerialized] public List<Zone> AdjacentZones { get; private set; } = new();
        [field: NonSerialized] public Boat Boat { get; private set; }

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
            incident.IncidentTrySpread += () => TrySpreadIncident(incident);
            incident.IncidentCompleted += () => RemoveIncident(incident.DataIncident);
            IncidentAdded?.Invoke(incident);
            return incident;
        }

        public void RemoveIncident(IncidentData incidentData)
        {
            
        }

        /// <summary>
        /// Tente de propager un incident vers une zone adjacente.
        /// </summary>
        private void TrySpreadIncident(Incident incident)
        {
            if (AdjacentZones.Count == 0)
            {
                return;
            }

            var adjacentZone = AdjacentZones[Random.Range(0, AdjacentZones.Count)];

            // Chercher si un incident du même type existe déjà dans la zone adjacente
            var existingIncident = adjacentZone.Incidents
                .Where(i => i.IsTheSameIncidentType(incident))
                .OrderBy(i => Random.value)
                .FirstOrDefault();

            if (existingIncident != null)
            {
                // L'incident existe déjà, l'activer ou augmenter son intensité
                if (existingIncident.Enable)
                {
                    existingIncident.IncreaseIntensity();
                }
                else
                {
                    existingIncident.EnableIncident();
                }
            }
            else
            {
                // Aucun incident de ce type n'existe dans la zone adjacente
                // Créer un nouvel incident (mais il n'aura pas d'IncidentComponent visuel)
                Incident newIncident = adjacentZone.AddIncident(incident.DataIncident);
                newIncident.EnableIncident();
                
                // Créer la tâche associée
                adjacentZone.AddIncidentTask(newIncident, enabled: true);
                
                Debug.Log($"[Zone] Incident propagé : {incident.DataIncident.Name} de {DataZone.Name} vers {adjacentZone.DataZone.Name}");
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

        /// <summary>
        /// Appelé lorsqu'un boulet de canon touche cette zone.
        /// Crée ou active des incidents (fuites/incendies) avec probabilité.
        /// </summary>
        /// <param name="_incidents">Tableau des types d'incidents possibles (Fire, Flood/Leak)</param>
        /// <returns>La tâche créée pour l'incident, ou null</returns>
        public Task Impact(IncidentData[] _incidents)
        {
            if (_incidents == null || _incidents.Length == 0)
            {
                Debug.LogWarning($"[Zone] Impact appelé mais aucun IncidentData fourni.");
                return null;
            }

            // Probabilité qu'un incident soit créé (70% par défaut)
            float incidentChance = 0.7f;
            if (Random.Range(0f, 1f) > incidentChance)
            {
                return null; // Pas d'incident cette fois
            }

            // Choisir aléatoirement un type d'incident depuis le tableau
            IncidentData chosenIncidentData = _incidents[Random.Range(0, _incidents.Length)];
            
            if (chosenIncidentData == null)
            {
                Debug.LogWarning($"[Zone] IncidentData choisi est null.");
                return null;
            }

            // Chercher si un incident de ce type existe déjà dans la zone
            // (les incidents sont créés depuis les IncidentComponent lors de l'initialisation)
            Incident existingIncident = Incidents
                .FirstOrDefault(i => i.DataIncident == chosenIncidentData);

            if (existingIncident != null)
            {
                // L'incident existe déjà (créé depuis un IncidentComponent), l'activer ou augmenter son intensité
                if (!existingIncident.Enable)
                {
                    existingIncident.EnableIncident();
                }
                else
                {
                    existingIncident.IncreaseIntensity();
                }
                Striked?.Invoke(existingIncident);
                
                // Retourner la tâche associée si elle existe
                Task associatedTask = Tasks.FirstOrDefault(t => t.Incident == existingIncident);
                if (associatedTask != null)
                {
                    associatedTask.SetEnable(true);
                }
                
                return associatedTask;
            }
            else
            {
                // Aucun incident de ce type n'existe dans la zone
                // Cela signifie qu'il n'y a pas d'IncidentComponent pour ce type dans cette zone
                // On peut quand même créer l'incident, mais il n'aura pas de visualisation
                Incident newIncident = AddIncident(chosenIncidentData);
                newIncident.EnableIncident();
                
                // Créer la tâche associée pour réparer cet incident
                Task incidentTask = AddIncidentTask(newIncident, enabled: true);
                
                Striked?.Invoke(newIncident);
                
                Debug.LogWarning($"[Zone] Nouvel incident créé sans IncidentComponent : {chosenIncidentData.Name} dans la zone {DataZone.Name}. " +
                               $"Assurez-vous que la zone a un IncidentComponent pour ce type d'incident pour la visualisation.");
                
                return incidentTask;
            }
        }
    }
}