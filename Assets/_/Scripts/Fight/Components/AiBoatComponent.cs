using System.Linq;
using UnityEngine;
using BattleShip;

namespace Fight
{
    /// <summary>
    /// Composant d'IA pour le bateau ennemi.
    /// Gère le tir automatique des canons et la maintenance automatique (réparation des incidents).
    /// </summary>
    public class AiBoatComponent : MonoBehaviour
    {
        [Header("Combat - Tir des canons")]
        [field: SerializeField] public float ShootMinInterval { get; private set; } = 6f;
        [field: SerializeField] public float ShootMaxInterval { get; private set; } = 16f;
        public float ShootTimer { get; private set; }
        private TaskCanonComponent[] _taskCanons;
        
        [Header("Maintenance - Gestion des incidents")]
        [field: SerializeField] public float MaintenanceCheckInterval { get; private set; } = 2f;
<<<<<<< Updated upstream
        [field: SerializeField] public bool EnableMaintenanceAI { get; private set; } = true;
        private float _maintenanceCheckTimer;
=======
        [field: SerializeField] public float MaintenanceCheckTimer { get; private set; }
        [field: SerializeField] public bool EnableMaintenanceAI { get; private set; } = true;
>>>>>>> Stashed changes
        
        private BoatComponent _boatComponent;
        private Boat _boat;
        private CrewComponent[] _availableCrews;
        private SystemGameManager _gameManager;
        
        public float GetRandomShootInterval() => Random.Range(ShootMinInterval, ShootMaxInterval);
        
        public void Initialize(TimeManager timeManager, BoatComponent boatComponent)
        {
            _boatComponent = boatComponent;
            _gameManager = boatComponent.GetComponentInParent<SystemGameManager>();
            
            // Récupérer le bateau depuis le GameState
            if (_gameManager != null && _gameManager.GameState != null)
            {
                // Déterminer si c'est le bateau joueur ou ennemi
<<<<<<< Updated upstream
                var boatsManager = _gameManager.GetManager<BoatsManager>();
                bool isEnemyBoat = boatsManager != null && boatComponent == boatsManager.BoatComponentEnemy;
                _boat = isEnemyBoat ? _gameManager.GameState.BoatEnnemy : _gameManager.GameState.BoatPlayer;
=======
                bool isPlayerBoat = boatComponent == _gameManager.GetManager<BoatsManager>()?.BoatComponentPlayer;
                _boat = isPlayerBoat ? _gameManager.GameState.BoatPlayer : _gameManager.GameState.BoatEnnemy;
>>>>>>> Stashed changes
            }
            
            timeManager.TimeUpdated += OnTimeUpdated;
            ShootTimer = GetRandomShootInterval();
<<<<<<< Updated upstream
            _maintenanceCheckTimer = MaintenanceCheckInterval;
=======
            MaintenanceCheckTimer = MaintenanceCheckInterval;
>>>>>>> Stashed changes

            // Récupérer tous les canons
            _taskCanons = boatComponent.TaskComponents.Values
                .OfType<TaskCanonComponent>()
                .ToArray();
            
            // Récupérer les crews disponibles (pour la maintenance)
            UpdateAvailableCrews();
        }

        private void OnTimeUpdated(float deltaTime)
        {
            // Gestion du tir
            ShootTimer -= deltaTime;
            if (ShootTimer <= 0f)
            {
                Shoot();
                ShootTimer = GetRandomShootInterval();
            }
            
            // Gestion de la maintenance
            if (EnableMaintenanceAI)
            {
<<<<<<< Updated upstream
                _maintenanceCheckTimer -= deltaTime;
                if (_maintenanceCheckTimer <= 0f)
                {
                    HandleMaintenance();
                    _maintenanceCheckTimer = MaintenanceCheckInterval;
=======
                MaintenanceCheckTimer -= deltaTime;
                if (MaintenanceCheckTimer <= 0f)
                {
                    HandleMaintenance();
                    MaintenanceCheckTimer = MaintenanceCheckInterval;
>>>>>>> Stashed changes
                }
            }
        }

        private void Shoot()
        {
            if (_taskCanons.Length == 0)
                return;
            
            TaskCanonComponent _randomCanon = _taskCanons[Random.Range(0, _taskCanons.Length)];
            _randomCanon.Fire();
        }
        
        /// <summary>
        /// Gère la maintenance automatique du bateau en assignant des crews aux tâches d'incidents actifs.
        /// </summary>
        private void HandleMaintenance()
        {
            if (_boat == null || _boatComponent == null)
                return;
            
            UpdateAvailableCrews();
            
            if (_availableCrews.Length == 0)
                return;
            
            // Parcourir toutes les zones pour trouver les incidents actifs
            foreach (var zone in _boat.Zones)
            {
                // Chercher les incidents actifs dans cette zone
                var activeIncidents = zone.Incidents.Where(i => i.Enable && i.Intensity > 0).ToList();
                
                foreach (var incident in activeIncidents)
                {
                    // Trouver la tâche associée à cet incident
                    var incidentTask = zone.Tasks.FirstOrDefault(t => t.Incident == incident && t.Enabled);
                    
                    if (incidentTask != null)
                    {
                        // Trouver le TaskComponent correspondant
                        var taskComponent = _boatComponent.TaskComponents.Values
                            .FirstOrDefault(tc => tc.Task == incidentTask);
                        
                        if (taskComponent != null && taskComponent.CrewAssigned == null)
                        {
                            // Assigner un crew disponible à cette tâche
                            AssignCrewToTask(taskComponent, incidentTask);
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Assigne un crew disponible à une tâche de maintenance.
        /// </summary>
        private void AssignCrewToTask(TaskComponent taskComponent, Task task)
        {
            // Trouver un crew disponible (non assigné à une tâche)
            var availableCrew = _availableCrews.FirstOrDefault(c => c.TaskAssigned == null);
            
            if (availableCrew != null && task.CanPerformTask(availableCrew.Second))
            {
                // Assigner le crew à la tâche
                availableCrew.TaskAssigned = taskComponent;
                taskComponent.CrewAssigned = availableCrew;
                
                // Démarrer la tâche
                task.StartTask(availableCrew.Second);
                
                // Déplacer le crew vers la position de la tâche
                if (taskComponent.AnchorSecondStartTask != null)
                {
                    availableCrew.MoveTo(taskComponent.AnchorSecondStartTask.position);
                }
                
                Debug.Log($"[AiBoatComponent] Crew {availableCrew.name} assigné à la tâche {task.Name} pour réparer l'incident.");
            }
        }
        
        /// <summary>
        /// Met à jour la liste des crews disponibles pour ce bateau.
        /// </summary>
        private void UpdateAvailableCrews()
        {
            if (_gameManager == null || _boat == null)
                return;
            
            var crewsManager = _gameManager.GetManager<CrewsManager>();
            if (crewsManager == null)
                return;
            
            // Déterminer si c'est le bateau ennemi en comparant avec le GameState
            bool isEnemyBoat = _boat == _gameManager.GameState.BoatEnnemy;
            
            if (isEnemyBoat)
            {
                // Récupérer les crews ennemis
                _availableCrews = crewsManager.GetEnemyCrews();
            }
            else
            {
                // Récupérer les crews du joueur
                _availableCrews = crewsManager.Crews.Where(c => c != null).ToArray();
            }
        }
    }
}
