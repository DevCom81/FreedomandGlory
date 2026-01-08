using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Attributes;
using UnityEngine.AI;

namespace Fight
{
    [System.Serializable]
    public class CrewSlotRole
    {
        [Tooltip("Le CrewSlot à assigner à ce rôle")]
        public CrewSlot slot;
        
        [Tooltip("Le rôle assigné à ce CrewSlot")]
        public CrewRole role;
    }
    
    [System.Serializable]
    public class CannonEntry
    {
        [Tooltip("Le GameObject du canon (doit avoir Cannon et TaskClickableObject)")]
        public GameObject cannonGameObject;
        
        [Tooltip("Si coché, ce canon sera utilisé par l'IA. Si décoché, il sera ignoré.")]
        public bool isActive = true;
        
        /// <summary>
        /// Vérifie si ce canon est valide et actif.
        /// </summary>
        public bool IsValidAndActive()
        {
            if (cannonGameObject == null) return false;
            if (!isActive) return false;
            
            var cannon = cannonGameObject.GetComponent<Cannon>();
            var taskClickable = cannonGameObject.GetComponent<TaskClickableObject>();
            
            return cannon != null && taskClickable != null;
        }
        
        /// <summary>
        /// Récupère le composant Cannon du GameObject.
        /// </summary>
        public Cannon GetCannon()
        {
            if (cannonGameObject == null) return null;
            return cannonGameObject.GetComponent<Cannon>();
        }
        
        /// <summary>
        /// Récupère le composant TaskClickableObject du GameObject.
        /// </summary>
        public TaskClickableObject GetTaskClickable()
        {
            if (cannonGameObject == null) return null;
            return cannonGameObject.GetComponent<TaskClickableObject>();
        }
    }

    public enum CrewRole
    {
        Leak,   // Réparation des fuites
        Fire,   // Extinction des feux
        Cannon  // Tir au canon
    }

public class EnemyCrewsManager : MonoBehaviour
{
        [Header("Crew Assignment")]
        [Tooltip("Assignez ici vos CrewSlots ennemis (jusqu'à 4). Les AIController seront récupérés automatiquement depuis les enfants de ces slots. L'IA assignera automatiquement les tâches selon la priorité (Feu > Fuite > Canon) à tous les crews disponibles.")]
        [SerializeField] private CrewSlot[] enemyCrewSlots = new CrewSlot[4];
        
        private Dictionary<AIController, CrewRole> _crewRoles = new Dictionary<AIController, CrewRole>();
        private Dictionary<AIController, TaskClickableObject> _crewNextTask = new Dictionary<AIController, TaskClickableObject>();
        private Dictionary<AIController, TaskClickableObject> _crewCurrentTask = new Dictionary<AIController, TaskClickableObject>();
        private Dictionary<AIController, Action> _mainTaskCallbacks = new Dictionary<AIController, Action>();
        
        [Header("Pickup Tasks Configuration")]
        [Tooltip("Tâches de pickup pour les ressources. Si non assignées, le système tentera de les trouver automatiquement dans Enemy Ship.")]
        [SerializeField] 
        public TaskClickableObject PickupWaterTask;
        
        [SerializeField] 
        public TaskClickableObject PickupPlankTask;
        
        [SerializeField] 
        public TaskClickableObject PickupCannonballTask;
        
        [Header("Cannon Configuration")]
        [Tooltip("Liste des canons avec option d'activation. Chaque entrée permet de choisir un canon et de l'activer/désactiver. Si vide, recherche automatique dans Enemy Ship.")]
        [SerializeField] 
        private CannonEntry[] _cannonEntries = new CannonEntry[0];
        
        [Tooltip("(Déprécié - Utilisez _cannonEntries) Canons (GameObjects avec Cannon et TaskClickableObject) que l'IA peut utiliser pour tirer sur le joueur.")]
        [SerializeField] 
        [System.Obsolete("Utilisez _cannonEntries à la place")]
        private GameObject[] AllowedCannons;
        
        /// <summary>
        /// Récupère la liste des canons actifs.
        /// </summary>
        public GameObject[] GetActiveCannons()
        {
            if (_cannonEntries != null && _cannonEntries.Length > 0)
            {
                return _cannonEntries
                    .Where(entry => entry != null && entry.IsValidAndActive())
                    .Select(entry => entry.cannonGameObject)
                    .ToArray();
            }
            
            // Fallback vers l'ancien système pour compatibilité
            #pragma warning disable CS0618 // Type or member is obsolete
            if (AllowedCannons != null && AllowedCannons.Length > 0)
            {
                return AllowedCannons.Where(go => go != null).ToArray();
            }
            #pragma warning restore CS0618
            
            return new GameObject[0];
        }
        
        [Header("Task Scheduler")]
        [Tooltip("Intervalle entre les vérifications de tâches (en secondes).")]
        [SerializeField] private float _taskCheckInterval = 1.5f;
        private float _taskCheckTimer = 0f;
        
        [Tooltip("Temps maximum (en secondes) avant de forcer le nettoyage d'une tâche non occupée. Si un crew a une tâche assignée mais n'est pas occupé depuis ce temps, la référence sera nettoyée.")]
        [SerializeField] private float _taskTimeout = 5f;
        
        private Dictionary<AIController, float> _crewTaskStartTime = new Dictionary<AIController, float>();
        
        [Header("Debug Info")]
        [SerializeField] private int _debugCrewsCount = 0;
        [SerializeField] private int _debugCannonsCount = 0;
        //[SerializeField] private bool _debugInitialized = false;
        
        private GameObject _enemyShip;
        private bool _isInitialized = false;

        /// <summary>
        /// Instance statique pour accès depuis d'autres scripts.
        /// </summary>
        public static EnemyCrewsManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
        Instance = this;
            }
    }

    private void Start()
    {
            // Initialisation de secours si Initialize n'a pas été appelé
            if (!_isInitialized)
            {
                Initialize();
            }
        }
        
        private void Update()
        {
            // Planificateur périodique autonome
            if (_isInitialized && _crewRoles.Count > 0)
            {
                _taskCheckTimer -= Time.deltaTime;
                if (_taskCheckTimer <= 0f)
                {
                    ProcessTaskScheduler();
                    _taskCheckTimer = _taskCheckInterval;
                }
            }
        }
        
        private void Initialize()
        {            
            if (_enemyShip == null)
            {
                _enemyShip = FindEnemyShip();
            }
            
            InitializeSystem();
        }
        
        private void InitializeSystem()
        {
            // Collecter les crews
            CollectCrewsFromSlots();
            
            // Trouver les tâches de pickup
            FindPickupTasksInEnemyShip();
            
            // Trouver les canons
            var activeCannons = GetActiveCannons();
            if (activeCannons == null || activeCannons.Length == 0)
            {
                FindAllEnemyCannons();
            }
            
            // Mettre à jour les champs de debug
            _debugCrewsCount = _crewRoles.Count;
            _debugCannonsCount = GetActiveCannons().Length;
            //_debugInitialized = true;
            _isInitialized = true;
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        /// <summary>
        /// Planificateur périodique principal - appelé toutes les _taskCheckInterval secondes.
        /// </summary>
        private void ProcessTaskScheduler()
        {
            if (_crewRoles.Count == 0)
            {
                return;
            }
            
            // Nettoyer les références aux tâches terminées
            CleanupCompletedTasks();
            
            // Vérifier et réassigner les crews qui ont des ressources mais pas de tâche
            ReassignCrewsWithResources();
            
            // Récupérer les crews disponibles (non occupés et avec NavMeshAgent actif)
            var availableCrews = GetAvailableCrews();
            if (availableCrews.Length == 0)
            {
                return;
            }
            
            // Priorité: Fire > Leak > Cannon
            HandleFireExtinguishing(availableCrews);
            HandleLeakRepair(availableCrews);
            HandleCannonShooting(availableCrews);
        }
        
        /// <summary>
        /// Réassigne les crews qui ont des ressources dans leur inventaire mais pas de tâche assignée.
        /// Nettoie aussi les crews qui ont terminé leurs tâches mais qui sont encore marqués comme occupés.
        /// </summary>
        private void ReassignCrewsWithResources()
        {
            foreach (var crew in _crewRoles.Keys)
            {
                if (crew == null) continue;
                if (crew.inventory == null) continue;
                
                // Vérifier si le crew a une ressource mais pas de tâche assignée
                bool hasResource = crew.inventory.heldType != ResourceType.None;
                bool hasTask = _crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] != null;
                bool hasNextTask = _crewNextTask.ContainsKey(crew) && _crewNextTask[crew] != null;
                
                // Si le crew n'est pas occupé mais a des références de tâches, nettoyer
                if (!crew.isOccupied && (hasTask || hasNextTask))
                {
                    var agent = crew.GetComponent<NavMeshAgent>();
                    if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
                    {
                        // Vérifier si le crew est vraiment arrêté
                        bool agentStopped = !agent.hasPath || agent.remainingDistance <= agent.stoppingDistance;
                        if (agentStopped)
                        {
                            // Le crew est arrêté et n'est pas occupé, nettoyer les références
                            ClearCrewTaskReferences(crew);
                        }
                    }
                }
                
                // Si le crew a une ressource mais pas de tâche assignée, nettoyer pour permettre la réassignation
                if (hasResource && !hasTask && !hasNextTask)
                {
                    var agent = crew.GetComponent<NavMeshAgent>();
                    if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
                    {
                        // Le crew est disponible, nettoyer les références pour qu'il soit réassigné
                        ClearCrewTaskReferences(crew);
                    }
                }
            }
        }
        
        /// <summary>
        /// Nettoie les références aux tâches qui sont terminées.
        /// </summary>
        private void CleanupCompletedTasks()
        {
            // Nettoyer les crews qui n'ont plus de tâche en cours
            var crewsToRemove = new List<AIController>();
            float currentTime = Time.time;
            
            foreach (var kvp in _crewCurrentTask.ToList())
            {
                var crew = kvp.Key;
                var task = kvp.Value;
                
                if (crew == null)
                {
                    crewsToRemove.Add(crew);
                    continue;
                }
                
                // Vérifier l'état du NavMeshAgent
                var agent = crew.GetComponent<NavMeshAgent>();
                bool agentStopped = agent == null || !agent.hasPath || agent.remainingDistance <= agent.stoppingDistance;
                
                // Vérifier le timeout : si le crew a une tâche assignée depuis trop longtemps sans être occupé
                bool hasTimedOut = false;
                if (_crewTaskStartTime.ContainsKey(crew))
                {
                    float timeSinceTaskStart = currentTime - _crewTaskStartTime[crew];
                    if (timeSinceTaskStart > _taskTimeout && !crew.isOccupied && !task.isOccupied)
                    {
                        hasTimedOut = true;
                    }
                }
                
                // Si le crew n'est plus occupé, vérifier si la tâche est vraiment terminée
                if (!crew.isOccupied || hasTimedOut)
                {
                    // Vérifier si le crew a une tâche suivante
                    bool hasNextTask = _crewNextTask.ContainsKey(crew) && _crewNextTask[crew] != null;
                    
                    if (!hasNextTask)
                    {
                        // Pas de tâche suivante, vérifier l'état de la tâche actuelle
                        // Si la tâche n'est plus occupée OU si le crew est arrêté OU timeout, nettoyer
                        if (task == null || !task.isOccupied || agentStopped || hasTimedOut)
                        {
                            crewsToRemove.Add(crew);
                        }
                    }
                    else
                    {
                        // Il y a une tâche suivante, mais vérifier si elle est toujours valide
                        var nextTask = _crewNextTask[crew];
                        if (nextTask == null || (!nextTask.isOccupied && agentStopped) || hasTimedOut)
                        {
                            // La tâche suivante est terminée ou invalide, nettoyer
                            _crewNextTask.Remove(crew);
                            if (task == null || !task.isOccupied || agentStopped || hasTimedOut)
                            {
                                crewsToRemove.Add(crew);
                            }
                        }
                    }
                }
            }
            
            // Nettoyer aussi les références de tâches suivantes qui sont terminées
            foreach (var kvp in _crewNextTask.ToList())
            {
                var crew = kvp.Key;
                var nextTask = kvp.Value;
                
                if (crew == null || nextTask == null)
                {
                    _crewNextTask.Remove(crew);
                    continue;
                }
                
                // Si le crew n'est plus occupé et la tâche suivante n'est plus occupée, nettoyer
                if (!crew.isOccupied && !nextTask.isOccupied)
                {
                    var agent = crew.GetComponent<NavMeshAgent>();
                    if (agent != null && (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance))
                    {
                        // La tâche suivante semble terminée, nettoyer
                        _crewNextTask.Remove(crew);
                    }
                }
            }
            
            foreach (var crew in crewsToRemove)
            {
                ClearCrewTaskReferences(crew);
            }
        }
        
        /// <summary>
        /// Gère l'extinction des feux (priorité 1).
        /// </summary>
        private void HandleFireExtinguishing(AIController[] availableCrews)
        {
            if (availableCrews == null || availableCrews.Length == 0) return;
            
            // Trouver tous les feux actifs du côté ennemi
            var activeFires = FindObjectsByType<Fire>(FindObjectsSortMode.None)
                .Where(f => f != null && 
                           f.gameObject.activeInHierarchy && 
                           f.Side == BoatSide.Enemy &&
                           f.CurrentTier > 0)
                .ToList();
            
            if (activeFires.Count == 0) return;
            
            // Pour chaque feu actif, essayer d'assigner un crew
            foreach (var fire in activeFires)
            {
                var taskClickable = fire.GetComponent<TaskClickableObject>();
                if (taskClickable == null || taskClickable.isOccupied) continue;
                if (taskClickable.action != ObjectAction.ExtinguishFire) continue;
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (taskClickable.teamAffiliation != BoatSide.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, BoatSide.Enemy);
                }
                
                // Récupérer les crews disponibles à nouveau (car certains peuvent avoir été assignés)
                var currentAvailableCrews = GetAvailableCrews();
                if (currentAvailableCrews.Length == 0) break; // Plus de crews disponibles
                
                // Vérifier si la tâche nécessite une ressource
                if (taskClickable.resourceNeeded == ResourceType.WaterBucket)
                {
                    // PRIORISER : Chercher d'abord un crew qui a déjà l'eau
                    var crewWithWater = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c) &&
                        c.inventory != null &&
                        c.inventory.Has(ResourceType.WaterBucket));
                    
                    if (crewWithWater != null)
                    {
                        // Le crew a déjà l'eau, aller directement au feu
                        AssignCrewToTask(crewWithWater, taskClickable);
                        continue;
                    }
                    
                    // Aucun crew n'a d'eau, chercher un crew disponible normal
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Le crew n'a pas l'eau, vérifier si le EnemyShip a de l'eau disponible
                    bool hasWaterInShipInventory = ResourceManager.Instance != null && 
                                                  ResourceManager.Instance.enemyUsableWaterBuckets > 0;
                    
                    if (!hasWaterInShipInventory)
                    {
                        // Pas d'eau disponible dans l'inventaire du EnemyShip, ne pas assigner
                        continue;
                    }
                    
                    // L'inventaire du EnemyShip a de l'eau, séquence: PickupWater → ExtinguishFire
                    var pickupTask = PickupWaterTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickWater", "PickUpWater", "TaskPickupWater");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.teamAffiliation != BoatSide.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, BoatSide.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, taskClickable);
                        // Continuer pour assigner d'autres crews à d'autres feux
                        continue;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, chercher un crew disponible
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Aller directement
                    AssignCrewToTask(crew, taskClickable);
                    // Continuer pour assigner d'autres crews à d'autres feux
                    continue;
                }
            }
        }
        
        /// <summary>
        /// Gère la réparation des fuites (priorité 2).
        /// </summary>
        private void HandleLeakRepair(AIController[] availableCrews)
        {
            if (availableCrews == null || availableCrews.Length == 0) return;
            
            // Trouver toutes les fuites actives du côté ennemi
            var activeLeaks = FindObjectsByType<Leak>(FindObjectsSortMode.None)
                .Where(l => l != null && 
                           l.gameObject.activeInHierarchy && 
                           l.Side == BoatSide.Enemy &&
                           l.CurrentTier > 0)
                .ToList();
            
            if (activeLeaks.Count == 0) return;
            
            // Pour chaque fuite active, essayer d'assigner un crew
            foreach (var leak in activeLeaks)
            {
                var taskClickable = leak.GetComponent<TaskClickableObject>();
                if (taskClickable == null || taskClickable.isOccupied) continue;
                if (taskClickable.action != ObjectAction.RepairShip) continue;
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (taskClickable.teamAffiliation != BoatSide.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, BoatSide.Enemy);
                }
                
                // Récupérer les crews disponibles à nouveau (car certains peuvent avoir été assignés)
                var currentAvailableCrews = GetAvailableCrews();
                if (currentAvailableCrews.Length == 0) break; // Plus de crews disponibles
                
                // Vérifier si la tâche nécessite une ressource
                if (taskClickable.resourceNeeded == ResourceType.Plank)
                {
                    // PRIORISER : Chercher d'abord un crew qui a déjà la planche
                    var crewWithPlank = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c) &&
                        c.inventory != null &&
                        c.inventory.Has(ResourceType.Plank));
                    
                    if (crewWithPlank != null)
                    {
                        // Le crew a déjà la planche, aller directement à la fuite
                        AssignCrewToTask(crewWithPlank, taskClickable);
                        continue;
                    }
                    
                    // Aucun crew n'a de planche, chercher un crew disponible normal
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Le crew n'a pas la planche, vérifier si le EnemyShip a des planches disponibles
                    bool hasPlanksInShipInventory = ResourceManager.Instance != null && 
                                                   ResourceManager.Instance.enemyUsablePlanks > 0;
                    
                    if (!hasPlanksInShipInventory)
                    {
                        // Pas de planches disponibles dans l'inventaire du EnemyShip, ne pas assigner
                        continue;
                    }
                    
                    // L'inventaire du EnemyShip a des planches, séquence: PickupPlank → RepairShip
                    var pickupTask = PickupPlankTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickPlank", "PickUpPlank", "TaskPickupPlank");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.teamAffiliation != BoatSide.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, BoatSide.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, taskClickable);
                        // Continuer pour assigner d'autres crews à d'autres fuites
                        continue;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, chercher un crew disponible
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Aller directement
                    AssignCrewToTask(crew, taskClickable);
                    // Continuer pour assigner d'autres crews à d'autres fuites
                    continue;
                }
            }
        }
        
        /// <summary>
        /// Gère le tir au canon (priorité 3) - seulement si aucun feu/fuite n'est disponible.
        /// </summary>
        private void HandleCannonShooting(AIController[] availableCrews)
        {
            if (availableCrews == null || availableCrews.Length == 0) return;
            
            // Vérifier d'abord s'il y a des feux ou fuites actifs (priorité plus haute)
            var activeFires = FindObjectsByType<Fire>(FindObjectsSortMode.None)
                .Where(f => f != null && 
                           f.gameObject.activeInHierarchy && 
                           f.Side == BoatSide.Enemy &&
                           f.CurrentTier > 0)
                .ToList();
            
            var activeLeaks = FindObjectsByType<Leak>(FindObjectsSortMode.None)
                .Where(l => l != null && 
                           l.gameObject.activeInHierarchy && 
                           l.Side == BoatSide.Enemy &&
                           l.CurrentTier > 0)
                .ToList();
            
            // Si des feux ou fuites sont actifs, ne pas assigner de crews aux canons
            // (sauf si tous les crews sont déjà occupés par des tâches prioritaires)
            if (activeFires.Count > 0 || activeLeaks.Count > 0)
            {
                // Vérifier si tous les crews disponibles sont déjà occupés par des tâches prioritaires
                var crewsOnPriorityTasks = _crewCurrentTask.Keys
                    .Where(crew => crew != null && _crewCurrentTask[crew] != null)
                    .Select(crew => _crewCurrentTask[crew])
                    .Where(task => task != null && 
                                  (task.action == ObjectAction.ExtinguishFire || 
                                   task.action == ObjectAction.RepairShip))
                    .Count();
                
                // Si tous les crews sont sur des tâches prioritaires, ne pas assigner aux canons
                if (crewsOnPriorityTasks >= availableCrews.Length)
                {
                    return;
                }
            }
            
            var activeCannons = GetActiveCannons();
            if (activeCannons == null || activeCannons.Length == 0) return;
            
            // Limiter le nombre de crews assignés aux canons (un seul par canon, maximum)
            int assignedCannonCrews = 0;
            int maxCannonCrews = Mathf.Min(availableCrews.Length, _cannonEntries.Count(entry => entry != null && entry.IsValidAndActive()));
            
            // Pour chaque canon actif
            foreach (var cannonEntry in _cannonEntries)
            {
                if (cannonEntry == null || !cannonEntry.IsValidAndActive()) continue;
                if (assignedCannonCrews >= maxCannonCrews) break; // Limite atteinte
                
                var cannonGO = cannonEntry.cannonGameObject;
                var cannonTaskClickable = cannonEntry.GetTaskClickable();
                var cannon = cannonEntry.GetCannon();
                
                if (cannonTaskClickable == null || cannon == null) continue;
                if (cannonTaskClickable.action != ObjectAction.LoadCannon) continue;
                if (cannonTaskClickable.isOccupied) continue;
                
                // Vérifier si un crew est déjà assigné à ce canon
                bool isCannonAssigned = _crewCurrentTask.Values.Any(t => t == cannonTaskClickable) ||
                                       _crewNextTask.Values.Any(t => t == cannonTaskClickable);
                if (isCannonAssigned) continue; // Un crew est déjà assigné à ce canon
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (cannonTaskClickable.teamAffiliation != BoatSide.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(cannonTaskClickable, BoatSide.Enemy);
                }
                
                // Récupérer les crews disponibles à nouveau (car certains peuvent avoir été assignés)
                var currentAvailableCrews = GetAvailableCrews();
                if (currentAvailableCrews.Length == 0) break; // Plus de crews disponibles
                
                // Vérifier si la tâche nécessite une ressource
                if (cannonTaskClickable.resourceNeeded == ResourceType.Cannonball)
                {
                    // PRIORISER : Chercher d'abord un crew qui a déjà le boulet
                    var crewWithCannonball = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c) &&
                        c.inventory != null &&
                        c.inventory.Has(ResourceType.Cannonball));
                    
                    if (crewWithCannonball != null)
                    {
                        // Le crew a déjà le boulet, aller directement au canon
                        AssignCrewToTask(crewWithCannonball, cannonTaskClickable);
                        assignedCannonCrews++;
                        continue;
                    }
                    
                    // Aucun crew n'a de boulet, chercher un crew disponible normal
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Le crew n'a pas le boulet, vérifier si le EnemyShip a des boulets disponibles
                    bool hasCannonballsInShipInventory = ResourceManager.Instance != null && 
                                                        ResourceManager.Instance.enemyUsableCannonballs > 0;
                    
                    if (!hasCannonballsInShipInventory)
                    {
                        // Pas de boulets disponibles dans l'inventaire du EnemyShip, ne pas assigner
                        continue;
                    }
                    
                    // L'inventaire du EnemyShip a des boulets, séquence: PickupCannonball → LoadCannon
                    var pickupTask = PickupCannonballTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickCannonball", "PickUpCannonball", "TaskPickupCannonball");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.teamAffiliation != BoatSide.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, BoatSide.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, cannonTaskClickable);
                        assignedCannonCrews++;
                        // Continuer pour assigner d'autres crews à d'autres canons (dans la limite)
                        continue;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, chercher un crew disponible
                    var crew = currentAvailableCrews.FirstOrDefault(c => 
                        c != null &&
                        IsCrewAvailable(c));
                    
                    if (crew == null) continue;
                    
                    // Aller directement
                    AssignCrewToTask(crew, cannonTaskClickable);
                    assignedCannonCrews++;
                    // Continuer pour assigner d'autres crews à d'autres canons (dans la limite)
                    continue;
                }
            }
        }
        
        /// <summary>
        /// Assigne un crew à une séquence de tâches (pickup puis action principale).
        /// </summary>
        private void AssignCrewToTaskSequence(AIController crew, TaskClickableObject pickupTask, TaskClickableObject mainTask)
        {
            if (crew == null || pickupTask == null || mainTask == null) return;
            if (!IsCrewAvailable(crew)) 
            {
                return;
            }
            if (pickupTask.isOccupied || mainTask.isOccupied) return;
            
            // Nettoyer les références précédentes si elles existent
            if (_crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] != null)
            {
                var oldTask = _crewCurrentTask[crew];
                oldTask.OnTaskEnd -= () => OnPickupTaskCompleted(crew, oldTask, mainTask);
            }
            _crewNextTask.Remove(crew);
            
            // Stocker la tâche suivante
            _crewNextTask[crew] = mainTask;
            _crewCurrentTask[crew] = pickupTask;
            
            // Enregistrer le temps de début de la tâche pour le timeout
            _crewTaskStartTime[crew] = Time.time;
            
            // S'abonner à l'événement OnTaskEnd pour chaîner les tâches
            pickupTask.OnTaskEnd += () => OnPickupTaskCompleted(crew, pickupTask, mainTask);
                        
            // Déplacer le crew vers la tâche de pickup
            crew.MoveTo(pickupTask);
        }
        
        /// <summary>
        /// Assigne un crew à une tâche unique.
        /// </summary>
        private void AssignCrewToTask(AIController crew, TaskClickableObject task)
        {
            if (crew == null || task == null) return;
            if (task.isOccupied) return;
            if (task.targetPosition == null)
            {
                return;
            }
            
            // Nettoyer les références précédentes et les callbacks
            if (_mainTaskCallbacks.ContainsKey(crew) && _crewCurrentTask.ContainsKey(crew))
            {
                var oldTask = _crewCurrentTask[crew];
                if (oldTask != null && _mainTaskCallbacks[crew] != null)
                {
                    oldTask.OnTaskEnd -= _mainTaskCallbacks[crew];
                }
                _mainTaskCallbacks.Remove(crew);
            }
            
            _crewNextTask.Remove(crew);
            _crewCurrentTask[crew] = task;
            
            // Enregistrer le temps de début de la tâche pour le timeout
            _crewTaskStartTime[crew] = Time.time;
            
            // Créer et stocker le callback pour permettre la désinscription correcte
            Action callback = () => OnMainTaskCompleted(crew, task);
            _mainTaskCallbacks[crew] = callback;
            
            // S'abonner à l'événement OnTaskEnd pour permettre la répétition des tâches
            task.OnTaskEnd += callback;
                        
            // Déplacer le crew vers la tâche
            crew.MoveTo(task);
        }
        
        /// <summary>
        /// Appelé lorsqu'une tâche principale est complétée. Nettoie les références pour permettre la répétition.
        /// </summary>
        private void OnMainTaskCompleted(AIController crew, TaskClickableObject task)
        {
            if (crew == null || task == null) return;
            
            // Désabonner de l'événement en utilisant le callback stocké
            if (_mainTaskCallbacks.ContainsKey(crew))
            {
                task.OnTaskEnd -= _mainTaskCallbacks[crew];
                _mainTaskCallbacks.Remove(crew);
            }
            
            // Nettoyer les références pour que le crew redevienne disponible
            ClearCrewTaskReferences(crew);
            
            // Forcer une vérification immédiate pour réassigner le crew si nécessaire
            StartCoroutine(DelayedTaskRecheck(crew, 0.2f));
        }
        
        private System.Collections.IEnumerator DelayedTaskRecheck(AIController crew, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            // Vérifier si le crew est toujours disponible et peut être réassigné
            if (crew != null && !crew.isOccupied && IsCrewAvailable(crew))
            {
                // Le crew est disponible, forcer une vérification des tâches
                ProcessTaskScheduler();
            }
        }
        
        /// <summary>
        /// Nettoie les références d'un crew lorsqu'il a terminé toutes ses tâches.
        /// </summary>
        private void ClearCrewTaskReferences(AIController crew)
        {
            if (crew == null) return;
            
            // Nettoyer les callbacks
            if (_mainTaskCallbacks.ContainsKey(crew) && _crewCurrentTask.ContainsKey(crew))
            {
                var task = _crewCurrentTask[crew];
                if (task != null && _mainTaskCallbacks[crew] != null)
                {
                    task.OnTaskEnd -= _mainTaskCallbacks[crew];
                }
                _mainTaskCallbacks.Remove(crew);
            }
            
            // Nettoyer les références aux tâches
            if (_crewCurrentTask.ContainsKey(crew))
            {
                _crewCurrentTask.Remove(crew);
            }
            if (_crewNextTask.ContainsKey(crew))
            {
                _crewNextTask.Remove(crew);
            }
            
            // Nettoyer le temps de début de tâche
            if (_crewTaskStartTime.ContainsKey(crew))
            {
                _crewTaskStartTime.Remove(crew);
            }
        }
        
        /// <summary>
        /// Appelé lorsqu'une tâche de pickup est complétée.
        /// </summary>
        private void OnPickupTaskCompleted(AIController crew, TaskClickableObject pickupTask, TaskClickableObject nextTask)
        {
            if (crew == null || nextTask == null) return;
            
            // Désabonner de l'événement
            pickupTask.OnTaskEnd -= () => OnPickupTaskCompleted(crew, pickupTask, nextTask);
            
            // Nettoyer la référence à la tâche de pickup
            if (_crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] == pickupTask)
            {
                _crewCurrentTask.Remove(crew);
            }
            
            // Attendre un court délai pour que l'inventaire soit mis à jour
            StartCoroutine(DelayedTaskAssignment(crew, nextTask, 0.1f));
        }
        
        private System.Collections.IEnumerator DelayedTaskAssignment(AIController crew, TaskClickableObject task, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (crew != null && task != null && !task.isOccupied)
            {
                // Nettoyer la référence à la tâche suivante avant d'assigner la tâche principale
                _crewNextTask.Remove(crew);
                
                // Assigner la tâche principale (qui s'abonnera automatiquement à OnTaskEnd)
                AssignCrewToTask(crew, task);
            }
        }
        
        /// <summary>
        /// Vérifie si un crew est vraiment disponible pour une nouvelle tâche.
        /// </summary>
        private bool IsCrewAvailable(AIController crew)
        {
            if (crew == null) return false;
            if (crew.isOccupied) return false;
            
            // Vérifier que le NavMeshAgent est actif et sur le NavMesh
            var agent = crew.GetComponent<NavMeshAgent>();
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            {
                return false;
            }
            
            // PRIORITÉ SPÉCIALE : Si le crew a une ressource dans son inventaire,
            // il devrait être disponible même s'il a des références de tâches (pour réassignation)
            bool hasResource = crew.inventory != null && crew.inventory.heldType != ResourceType.None;
            
            // Vérifier si le crew a une tâche suivante assignée (séquence en cours)
            if (_crewNextTask.ContainsKey(crew) && _crewNextTask[crew] != null)
            {
                // Si le crew a une ressource, nettoyer la référence pour permettre la réassignation
                if (hasResource)
                {
                    _crewNextTask.Remove(crew);
                }
                else
                {
                    return false; // Le crew est dans une séquence de tâches
                }
            }
            
            // Vérifier si le crew a déjà une tâche assignée
            if (_crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] != null)
            {
                var currentTask = _crewCurrentTask[crew];
                
                // Si la tâche est occupée, le crew est en train de l'exécuter
                if (currentTask.isOccupied)
                {
                    return false;
                }
                
                // Si le crew a une tâche assignée mais qu'elle n'est pas encore occupée,
                // vérifier si le NavMeshAgent a un chemin actif (en déplacement)
                if (agent.hasPath && agent.pathPending == false && agent.remainingDistance > agent.stoppingDistance)
                {
                    // Si le crew a une ressource, permettre la réassignation même en déplacement
                    if (hasResource)
                    {
                        // Nettoyer la référence pour permettre la réassignation
                        _crewCurrentTask.Remove(crew);
                        return true;
                    }
                    return false; // Le crew est en train de se déplacer vers sa tâche
                }
                
                // Si la tâche n'est pas occupée et le crew n'est plus en déplacement,
                // la tâche est probablement terminée - le crew peut être réassigné
                if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance)
                {
                    // La tâche semble terminée, nettoyer la référence
                    _crewCurrentTask.Remove(crew);
                    return true;
                }
            }
            
            // Vérifier si le NavMeshAgent est en train de se déplacer (sans tâche assignée)
            if (agent.hasPath && !agent.pathPending && agent.remainingDistance > agent.stoppingDistance)
            {
                // Si le crew a une ressource, permettre la réassignation même en déplacement
                if (hasResource)
                {
                    return true; // Le crew a une ressource, priorité pour réassignation
                }
                return false; // Le crew est en train de se déplacer sans tâche assignée
            }
            
            return true;
        }
        
        /// <summary>
        /// Récupère tous les crews disponibles.
        /// </summary>
        public AIController[] GetAvailableCrews()
        {
            return _crewRoles.Keys
                .Where(crew => crew != null && IsCrewAvailable(crew))
                .ToArray();
        }
        
        public AIController[] GetAllCrews()
        {
            return _crewRoles.Keys.Where(crew => crew != null).ToArray();
        }
        
        public bool IsEnemyCrew(AIController ai)
        {
            if (ai == null) return false;
            return _crewRoles.ContainsKey(ai);
        }
        
        // ========== MÉTHODES DE DÉTECTION ==========
        
        private GameObject FindEnemyShip()
        {
            GameObject found = GameObject.Find("EnemyShip");
            if (found != null) return found;
            
            found = GameObject.Find("Enemy Ship");
            if (found != null) return found;
            
            var allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            found = allObjects.FirstOrDefault(obj => 
                obj.name.Contains("EnemyShip") || 
                obj.name.Contains("Enemy Ship") ||
                (obj.name.Contains("Enemy") && obj.name.Contains("Ship")));
            
            return found;
        }
        
        private bool IsChildOfEnemyShip(Transform t)
        {
            Transform current = t;
            int maxDepth = 20;
            int depth = 0;
            
            while (current != null && depth < maxDepth)
            {
                string name = current.name;
                if (name.Contains("Enemy Ship") || name.Contains("EnemyShip") || 
                    (name.Contains("Enemy") && name.Contains("Ship")))
                {
                    return true;
                }
                current = current.parent;
                depth++;
            }
            
            return false;
        }
        
        private void CollectCrewsFromSlots()
        {
            List<AIController> foundCrews = new List<AIController>();
            
            // Si des CrewSlots sont assignés dans l'inspecteur
            bool hasAssignedSlots = enemyCrewSlots != null && enemyCrewSlots.Length > 0 && 
                                   enemyCrewSlots.Any(slot => slot != null);
            
            if (hasAssignedSlots)
            {
                foreach (var slot in enemyCrewSlots)
                {
                    if (slot == null) continue;
                    if (!IsChildOfEnemyShip(slot.transform)) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur le CrewSlot
                    SetTeamAffiliationOnCrewSlot(slot, BoatSide.Enemy);
                    
                    AIController crew = slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur l'AIController
                    SetTeamAffiliationOnAIController(crew, BoatSide.Enemy);
                    
                    // Mettre à jour l'inventaire avec le bon TeamAffiliation
                    UpdateAIControllerInventory(crew, BoatSide.Enemy);
                    
                    DisableCrewSelection(crew);
                    // Assigner un rôle par défaut (mais le système n'utilisera plus ces rôles pour filtrer)
                    // Les rôles sont conservés pour compatibilité mais ne sont plus utilisés pour l'assignation des tâches
                    _crewRoles[crew] = CrewRole.Fire; // Rôle par défaut, non utilisé pour le filtrage
                    foundCrews.Add(crew);
                }
            }
            
            // Si aucun crew trouvé, chercher automatiquement
            if (foundCrews.Count == 0 && _enemyShip != null)
            {
                CrewSlot[] allCrewSlots = FindObjectsByType<CrewSlot>(FindObjectsSortMode.None);
                var autoEnemyCrewSlots = allCrewSlots.Where(slot => 
                    slot != null && IsChildOfEnemyShip(slot.transform))
                    .ToArray();
                
                // Limiter à 4 crewslots maximum
                int maxSlots = Mathf.Min(autoEnemyCrewSlots.Length, 4);
                
                for (int i = 0; i < maxSlots; i++)
                {
                    var slot = autoEnemyCrewSlots[i];
                    if (slot == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur le CrewSlot
                    SetTeamAffiliationOnCrewSlot(slot, BoatSide.Enemy);
                    
                    AIController crew = slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur l'AIController
                    SetTeamAffiliationOnAIController(crew, BoatSide.Enemy);
                    
                    // Mettre à jour l'inventaire avec le bon TeamAffiliation
                    UpdateAIControllerInventory(crew, BoatSide.Enemy);
                    
                    DisableCrewSelection(crew);
                    // Assigner un rôle par défaut (mais le système n'utilisera plus ces rôles pour filtrer)
                    _crewRoles[crew] = CrewRole.Fire; // Rôle par défaut, non utilisé pour le filtrage
                    foundCrews.Add(crew);
                }
            }
        }
        
        private void DisableCrewSelection(AIController crew)
        {
            if (crew == null) return;
            
            var selectableCharacter = crew.GetComponent<SelectableCharacter>();
            if (selectableCharacter != null)
            {
                selectableCharacter.enabled = false;
            }
            
            var selectableCharacters = crew.GetComponentsInChildren<SelectableCharacter>(true);
            foreach (var sc in selectableCharacters)
            {
                if (sc != null && sc != selectableCharacter)
                {
                    sc.enabled = false;
                }
            }
            
            var selectableGO = crew.transform.Find("SelectableCharacter");
            if (selectableGO != null)
            {
                selectableGO.gameObject.SetActive(false);
            }
        }
        
        private void FindPickupTasksInEnemyShip()
        {
            if (_enemyShip == null) _enemyShip = FindEnemyShip();
            if (_enemyShip == null) return;
            
            var allTasks = FindObjectsByType<TaskClickableObject>(FindObjectsSortMode.None);
            var enemyShipTasks = allTasks.Where(t => 
                t != null && IsChildOfEnemyShip(t.transform))
                .ToList();
            
            if (PickupWaterTask == null)
            {
                PickupWaterTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickWater, 
                    "PickWater", "PickUpWater", "TaskPickupWater");
            }
            
            // Configurer automatiquement TeamAffiliation.Enemy sur PickupWaterTask
            if (PickupWaterTask != null)
            {
                SetTeamAffiliationOnTaskClickableObject(PickupWaterTask, BoatSide.Enemy);
            }
            
            if (PickupPlankTask == null)
            {
                PickupPlankTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickPlank, 
                    "PickPlank", "PickUpPlank", "TaskPickupPlank");
            }
            
            // Configurer automatiquement TeamAffiliation.Enemy sur PickupPlankTask
            if (PickupPlankTask != null)
            {
                SetTeamAffiliationOnTaskClickableObject(PickupPlankTask, BoatSide.Enemy);
            }
            
            if (PickupCannonballTask == null)
            {
                PickupCannonballTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickCannonball, 
                    "PickCannonball", "PickUpCannonball", "TaskPickupCannonball");
            }
            
            // Configurer automatiquement TeamAffiliation.Enemy sur PickupCannonballTask
            if (PickupCannonballTask != null)
            {
                SetTeamAffiliationOnTaskClickableObject(PickupCannonballTask, BoatSide.Enemy);
            }
        }
        
        private TaskClickableObject FindPickupTaskInList(List<TaskClickableObject> tasks, ObjectAction action, params string[] names)
        {
            var found = tasks.FirstOrDefault(t => t != null && t.action == action);
            if (found != null) return found;
            
            foreach (var name in names)
            {
                found = tasks.FirstOrDefault(t => 
                    t != null && 
                    (t.name.ToLower().Contains(name.ToLower()) ||
                     (t.gameObject != null && t.gameObject.name.ToLower().Contains(name.ToLower()))));
                
                if (found != null) return found;
            }
            
            return null;
        }
        
        private TaskClickableObject FindPickupTaskByName(params string[] names)
        {
            var allTasks = FindObjectsByType<TaskClickableObject>(FindObjectsSortMode.None);
            
            foreach (var name in names)
            {
                var found = allTasks.FirstOrDefault(t => 
                    t != null && 
                    (t.name.ToLower().Contains(name.ToLower()) ||
                     (t.gameObject != null && t.gameObject.name.ToLower().Contains(name.ToLower()))));
                
                if (found != null) return found;
            }
            
            return null;
        }
        
        [Button("Find All Enemy Cannons")]
        [ContextMenu("Find All Enemy Cannons")]
        public void FindAllEnemyCannons()
        {
            List<CannonEntry> enemyCannons = new List<CannonEntry>();
            
            var allGameObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            var taskCanonObjects = allGameObjects.Where(go => 
                go != null && 
                (go.name == "TaskCanon" || go.name.Contains("TaskCanon")))
                .ToList();
            
            foreach (var taskCanonGO in taskCanonObjects)
            {
                if (taskCanonGO == null) continue;
                if (!IsChildOfEnemyShip(taskCanonGO.transform)) continue;
                
                var cannon = taskCanonGO.GetComponent<Cannon>();
                var taskClickable = taskCanonGO.GetComponent<TaskClickableObject>();
                
                if (cannon != null && taskClickable != null && taskClickable.action == ObjectAction.LoadCannon)
                {
                    // Configurer automatiquement TeamAffiliation.Enemy sur le TaskClickableObject du canon
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, BoatSide.Enemy);
                    
                    // Créer une nouvelle entrée de canon active par défaut
                    enemyCannons.Add(new CannonEntry
                    {
                        cannonGameObject = taskCanonGO,
                        isActive = true
                    });
                }
            }
            
            _cannonEntries = enemyCannons.ToArray();
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        /// <summary>
        /// Ajoute un canon à la liste des canons actifs.
        /// Utile pour ajouter manuellement des canons dans l'inspecteur.
        /// </summary>
        [Button("Add Cannon Manually")]
        [ContextMenu("Add Empty Cannon Entry")]
        public void AddCannonEntry()
        {
            var newEntry = new CannonEntry
            {
                cannonGameObject = null,
                isActive = true
            };
            
            var list = _cannonEntries != null ? _cannonEntries.ToList() : new List<CannonEntry>();
            list.Add(newEntry);
            _cannonEntries = list.ToArray();
                        
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        /// <summary>
        /// Retire toutes les entrées de canons invalides (GameObject null).
        /// </summary>
        [Button("Remove Invalid Cannon Entries")]
        [ContextMenu("Remove Invalid Cannon Entries")]
        public void RemoveInvalidCannonEntries()
        {
            if (_cannonEntries == null || _cannonEntries.Length == 0) return;
            
            var validEntries = _cannonEntries
                .Where(entry => entry != null && entry.cannonGameObject != null)
                .ToArray();
            
            int removedCount = _cannonEntries.Length - validEntries.Length;
            _cannonEntries = validEntries;
                        
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        [Button("Force Initialize")]
        [ContextMenu("Force Initialize")]
        public void ForceInitialize()
        {
            // Nettoyer tous les callbacks avant de nettoyer les références
            foreach (var kvp in _mainTaskCallbacks.ToList())
            {
                if (kvp.Key != null && _crewCurrentTask.ContainsKey(kvp.Key))
                {
                    var task = _crewCurrentTask[kvp.Key];
                    if (task != null && kvp.Value != null)
                    {
                        task.OnTaskEnd -= kvp.Value;
                    }
                }
            }
            
            _crewRoles.Clear();
            _crewNextTask.Clear();
            _crewCurrentTask.Clear();
            _mainTaskCallbacks.Clear();
            _crewTaskStartTime.Clear();
            _isInitialized = false;
            InitializeSystem();
        }
        
        [Button("Force Check Tasks")]
        [ContextMenu("Force Check Tasks")]
        public void ForceCheckTasks()
        {
            ProcessTaskScheduler();
        }
        
        [ContextMenu("Disable All Enemy Crew Selection")]
        public void DisableAllEnemyCrewSelection()
        {
            foreach (var crew in _crewRoles.Keys)
            {
                if (crew != null)
                {
                    DisableCrewSelection(crew);
                }
            }
        }
        
        // ========== MÉTHODES DE CONFIGURATION AUTOMATIQUE TEAM AFFILIATION ==========
        
        /// <summary>
        /// Configure automatiquement TeamAffiliation sur un AIController et met à jour son inventaire.
        /// </summary>
        private void SetTeamAffiliationOnAIController(AIController aiController, BoatSide affiliation)
        {
            if (aiController == null) return;
            
            // Utiliser la méthode publique UpdateTeamAffiliation si disponible
            var updateMethod = typeof(AIController).GetMethod("UpdateTeamAffiliation", 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            
            if (updateMethod != null)
            {
                updateMethod.Invoke(aiController, new object[] { affiliation });
            }
            else
            {
                // Fallback : utiliser la réflexion pour modifier le champ privé
                if (aiController.TeamAffiliation != affiliation)
                {
                    var field = typeof(AIController).GetField("teamAffiliation", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (field != null)
                    {
                        field.SetValue(aiController, affiliation);
                    }
                }
                
                // Mettre à jour l'inventaire séparément
                UpdateAIControllerInventory(aiController, affiliation);
            }
        }
        
        /// <summary>
        /// Met à jour l'inventaire d'un AIController avec le bon TeamAffiliation.
        /// </summary>
        private void UpdateAIControllerInventory(AIController aiController, BoatSide affiliation)
        {
            if (aiController == null) return;
            
            // Utiliser la réflexion pour accéder au champ privé inventory
            var inventoryField = typeof(AIController).GetField("inventory", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (inventoryField != null)
            {
                var inventory = inventoryField.GetValue(aiController) as CharacterInventory;
                if (inventory != null)
                {
                    inventory.UpdateTeamAffiliation(affiliation);
                }
                else
                {
                    Debug.LogWarning($"[EnemyCrewsManager] L'inventaire de {aiController.name} est null. Il sera initialisé avec le bon TeamAffiliation lors de l'utilisation.");
                }
            }
            else
            {
                Debug.LogWarning($"[EnemyCrewsManager] Impossible d'accéder au champ inventory de {aiController.name}.");
            }
        }
        
        /// <summary>
        /// Configure automatiquement TeamAffiliation sur un CrewSlot en utilisant la réflexion pour accéder au champ public.
        /// </summary>
        private void SetTeamAffiliationOnCrewSlot(CrewSlot crewSlot, BoatSide affiliation)
        {
            if (crewSlot == null) return;
            
            // CrewSlot a un champ public teamAffiliation
            if (crewSlot.teamAffiliation != affiliation)
            {
                crewSlot.teamAffiliation = affiliation;
            }
        }
        
        /// <summary>
        /// Configure automatiquement TeamAffiliation sur un TaskClickableObject en utilisant la réflexion pour accéder au champ privé.
        /// </summary>
        private void SetTeamAffiliationOnTaskClickableObject(TaskClickableObject taskClickable, BoatSide affiliation)
        {
            if (taskClickable == null) return;
            
            // Utiliser la propriété publique si disponible
            if (taskClickable.teamAffiliation != affiliation)
            {
                // Utiliser la réflexion pour modifier le champ privé via SerializeField
                var field = typeof(TaskClickableObject).GetField("teamAffiliation", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(taskClickable, affiliation);
                }
            }
        }
        
        /// <summary>
        /// Configure automatiquement TeamAffiliation.Enemy sur tous les TaskClickableObject trouvés dans EnemyShip.
        /// Utile pour s'assurer que toutes les tâches ennemies sont correctement configurées.
        /// </summary>
        [Button("Auto-Configure All Enemy Tasks")]
        [ContextMenu("Auto-Configure All Enemy Tasks")]
        public void AutoConfigureAllEnemyTasks()
        {
            if (_enemyShip == null) _enemyShip = FindEnemyShip();
            if (_enemyShip == null)
            {
                Debug.LogWarning("[EnemyCrewsManager] EnemyShip non trouvé. Impossible de configurer les tâches.");
                return;
            }
            
            var allTasks = FindObjectsByType<TaskClickableObject>(FindObjectsSortMode.None);
            var enemyShipTasks = allTasks.Where(t => 
                t != null && IsChildOfEnemyShip(t.transform))
                .ToList();
            
            int configuredCount = 0;
            foreach (var task in enemyShipTasks)
            {
                if (task != null && task.teamAffiliation != BoatSide.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(task, BoatSide.Enemy);
                    configuredCount++;
                }
            }
                        
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
    }
}
