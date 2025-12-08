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

    public class EnemyCrewsManager : SystemManager
    {
        [Header("Crew Assignment")]
        [Tooltip("Assignez ici vos CrewSlot avec leurs rôles. Les AIController seront récupérés automatiquement depuis les enfants de ces slots.")]
        [SerializeField] private CrewSlotRole[] crewSlotRoles = new CrewSlotRole[3];
        
        private Dictionary<AIController, CrewRole> _crewRoles = new Dictionary<AIController, CrewRole>();
        private Dictionary<AIController, TaskClickableObject> _crewNextTask = new Dictionary<AIController, TaskClickableObject>();
        private Dictionary<AIController, TaskClickableObject> _crewCurrentTask = new Dictionary<AIController, TaskClickableObject>();
        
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
        
        [Header("Debug Info")]
        [SerializeField] private int _debugCrewsCount = 0;
        [SerializeField] private int _debugCannonsCount = 0;
        [SerializeField] private bool _debugInitialized = false;
        
        private GameObject _enemyShip;
        private TimeManager _timeManager;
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
                InitializeManually();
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
        
        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);
            Instance = this;
            
            Debug.Log("[EnemyCrewsManager] Initialisation en cours...");

            // Trouver EnemyShip
            _enemyShip = FindEnemyShip();
            if (_enemyShip == null)
            {
                Debug.LogError("[EnemyCrewsManager] EnemyShip non trouvé !");
                return;
            }
            
            // Récupérer TimeManager
            _timeManager = gameManager.GetManager<TimeManager>();
            if (_timeManager != null)
            {
                _timeManager.TimeUpdated += OnTimeUpdated;
            }

            // Initialiser le système
            InitializeSystem();
        }
        
        private void InitializeManually()
        {
            Debug.LogWarning("[EnemyCrewsManager] Initialisation manuelle...");
            
            if (_timeManager == null)
            {
                _timeManager = FindAnyObjectByType<TimeManager>();
                if (_timeManager != null)
                {
                    _timeManager.TimeUpdated += OnTimeUpdated;
                }
            }
            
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
            _debugInitialized = true;
            _isInitialized = true;
            
            Debug.Log($"[EnemyCrewsManager] === INITIALISATION TERMINÉE ===\n" +
                     $"  - Enemy Ship: {(_enemyShip != null ? _enemyShip.name : "NON TROUVÉ")}\n" +
                     $"  - Crews: {_crewRoles.Count}\n" +
                     $"  - PickupWaterTask: {(PickupWaterTask != null ? PickupWaterTask.name : "NON TROUVÉ")}\n" +
                     $"  - PickupPlankTask: {(PickupPlankTask != null ? PickupPlankTask.name : "NON TROUVÉ")}\n" +
                     $"  - PickupCannonballTask: {(PickupCannonballTask != null ? PickupCannonballTask.name : "NON TROUVÉ")}\n" +
                     $"  - Canons actifs: {GetActiveCannons().Length}");
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        private void OnTimeUpdated(float deltaTime)
        {
            // Le planificateur utilise Update() maintenant, mais on garde ça pour compatibilité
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
        /// Nettoie les références aux tâches qui sont terminées.
        /// </summary>
        private void CleanupCompletedTasks()
        {
            // Nettoyer les crews qui n'ont plus de tâche en cours
            var crewsToRemove = new List<AIController>();
            
            foreach (var kvp in _crewCurrentTask.ToList())
            {
                var crew = kvp.Key;
                var task = kvp.Value;
                
                if (crew == null)
                {
                    crewsToRemove.Add(crew);
                    continue;
                }
                
                // Si le crew n'est plus occupé et n'a pas de tâche suivante, nettoyer
                if (!crew.isOccupied && task != null && !task.isOccupied)
                {
                    // Vérifier si le crew a une tâche suivante
                    if (!_crewNextTask.ContainsKey(crew) || _crewNextTask[crew] == null)
                    {
                        // Vérifier si le NavMeshAgent n'a plus de chemin actif
                        var agent = crew.GetComponent<NavMeshAgent>();
                        if (agent != null && (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance))
                        {
                            crewsToRemove.Add(crew);
                        }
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
            
            // Pour chaque feu actif
            foreach (var fire in activeFires)
            {
                var taskClickable = fire.GetComponent<TaskClickableObject>();
                if (taskClickable == null || taskClickable.isOccupied) continue;
                if (taskClickable.action != ObjectAction.ExtinguishFire) continue;
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (taskClickable.TeamAffiliation != TeamAffiliation.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, TeamAffiliation.Enemy);
                }
                
                // Trouver un crew disponible avec rôle Fire
                var crew = availableCrews.FirstOrDefault(c => 
                    c != null &&
                    IsCrewAvailable(c) &&
                    _crewRoles.TryGetValue(c, out var role) && 
                    role == CrewRole.Fire);
                
                if (crew == null) continue;
                
                // Vérifier si la tâche nécessite une ressource
                if (taskClickable.resourceNeeded == ResourceType.WaterBucket)
                {
                    // Séquence: PickupWater → ExtinguishFire
                    var pickupTask = PickupWaterTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickWater", "PickUpWater", "TaskPickupWater");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.TeamAffiliation != TeamAffiliation.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, TeamAffiliation.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, taskClickable);
                        return;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, aller directement
                    AssignCrewToTask(crew, taskClickable);
                    return;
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
            
            // Pour chaque fuite active
            foreach (var leak in activeLeaks)
            {
                var taskClickable = leak.GetComponent<TaskClickableObject>();
                if (taskClickable == null || taskClickable.isOccupied) continue;
                if (taskClickable.action != ObjectAction.RepairShip) continue;
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (taskClickable.TeamAffiliation != TeamAffiliation.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, TeamAffiliation.Enemy);
                }
                
                // Trouver un crew disponible avec rôle Leak
                var crew = availableCrews.FirstOrDefault(c => 
                    c != null &&
                    IsCrewAvailable(c) &&
                    _crewRoles.TryGetValue(c, out var role) && 
                    role == CrewRole.Leak);
                
                if (crew == null) continue;
                
                // Vérifier si la tâche nécessite une ressource
                if (taskClickable.resourceNeeded == ResourceType.Plank)
                {
                    // Séquence: PickupPlank → RepairShip
                    var pickupTask = PickupPlankTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickPlank", "PickUpPlank", "TaskPickupPlank");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.TeamAffiliation != TeamAffiliation.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, TeamAffiliation.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, taskClickable);
                        return;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, aller directement
                    AssignCrewToTask(crew, taskClickable);
                    return;
                }
            }
        }
        
        /// <summary>
        /// Gère le tir au canon (priorité 3).
        /// </summary>
        private void HandleCannonShooting(AIController[] availableCrews)
        {
            if (availableCrews == null || availableCrews.Length == 0) return;
            
            var activeCannons = GetActiveCannons();
            if (activeCannons == null || activeCannons.Length == 0) return;
            
            // Pour chaque canon actif
            foreach (var cannonEntry in _cannonEntries)
            {
                if (cannonEntry == null || !cannonEntry.IsValidAndActive()) continue;
                
                var cannonGO = cannonEntry.cannonGameObject;
                var cannonTaskClickable = cannonEntry.GetTaskClickable();
                var cannon = cannonEntry.GetCannon();
                
                if (cannonTaskClickable == null || cannon == null) continue;
                if (cannonTaskClickable.action != ObjectAction.LoadCannon) continue;
                if (cannonTaskClickable.isOccupied) continue;
                
                // S'assurer que la tâche est configurée avec TeamAffiliation.Enemy
                if (cannonTaskClickable.TeamAffiliation != TeamAffiliation.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(cannonTaskClickable, TeamAffiliation.Enemy);
                }
                
                // Trouver un crew disponible avec rôle Cannon
                var crew = availableCrews.FirstOrDefault(c => 
                    c != null &&
                    IsCrewAvailable(c) &&
                    _crewRoles.TryGetValue(c, out var role) && 
                    role == CrewRole.Cannon);
                
                if (crew == null) continue;
                
                // Vérifier si la tâche nécessite une ressource
                if (cannonTaskClickable.resourceNeeded == ResourceType.Cannonball)
                {
                    // Séquence: PickupCannonball → LoadCannon
                    var pickupTask = PickupCannonballTask;
                    if (pickupTask == null)
                    {
                        pickupTask = FindPickupTaskByName("PickCannonball", "PickUpCannonball", "TaskPickupCannonball");
                    }
                    
                    // Configurer automatiquement TeamAffiliation.Enemy si trouvé
                    if (pickupTask != null && pickupTask.TeamAffiliation != TeamAffiliation.Enemy)
                    {
                        SetTeamAffiliationOnTaskClickableObject(pickupTask, TeamAffiliation.Enemy);
                    }
                    
                    if (pickupTask != null && !pickupTask.isOccupied)
                    {
                        AssignCrewToTaskSequence(crew, pickupTask, cannonTaskClickable);
                        return;
                    }
                }
                else
                {
                    // Pas de ressource nécessaire, aller directement
                    AssignCrewToTask(crew, cannonTaskClickable);
                    return;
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
                Debug.Log($"[EnemyCrewsManager] Crew {crew.name} n'est pas disponible pour une nouvelle séquence.");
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
            
            // S'abonner à l'événement OnTaskEnd pour chaîner les tâches
            pickupTask.OnTaskEnd += () => OnPickupTaskCompleted(crew, pickupTask, mainTask);
            
            Debug.Log($"[EnemyCrewsManager] Assignation séquence: {crew.name} → {pickupTask.name} → {mainTask.name}");
            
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
                Debug.LogError($"[EnemyCrewsManager] La tâche {task.name} n'a pas de targetPosition !");
                return;
            }
            
            // Nettoyer les références précédentes
            _crewNextTask.Remove(crew);
            _crewCurrentTask[crew] = task;
            
            Debug.Log($"[EnemyCrewsManager] Assignation: {crew.name} → {task.name} (action: {task.action})");
            
            // Déplacer le crew vers la tâche
            crew.MoveTo(task);
        }
        
        /// <summary>
        /// Nettoie les références d'un crew lorsqu'il a terminé toutes ses tâches.
        /// </summary>
        private void ClearCrewTaskReferences(AIController crew)
        {
            if (crew == null) return;
            
            // Nettoyer les références aux tâches
            if (_crewCurrentTask.ContainsKey(crew))
            {
                _crewCurrentTask.Remove(crew);
            }
            if (_crewNextTask.ContainsKey(crew))
            {
                _crewNextTask.Remove(crew);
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
                
                // Assigner la tâche principale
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
            
            // Vérifier si le crew a déjà une tâche assignée (séquence en cours)
            // Si le crew a une _crewCurrentTask ou _crewNextTask, il est déjà occupé
            if (_crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] != null)
            {
                var currentTask = _crewCurrentTask[crew];
                // Si la tâche est occupée, le crew est en train de l'exécuter
                if (currentTask.isOccupied)
                {
                    return false;
                }
                // Si le crew a une tâche assignée mais qu'elle n'est pas encore occupée,
                // cela signifie qu'il est en train de se déplacer vers elle
                // Vérifier si le NavMeshAgent a un chemin actif
                if (agent.hasPath && agent.pathPending == false && agent.remainingDistance > agent.stoppingDistance)
                {
                    return false; // Le crew est en train de se déplacer vers sa tâche
                }
            }
            
            // Vérifier si le crew a une tâche suivante assignée (séquence en cours)
            if (_crewNextTask.ContainsKey(crew) && _crewNextTask[crew] != null)
            {
                // Le crew est dans une séquence de tâches, ne pas le réassigner
                return false;
            }
            
            // Vérifier si le NavMeshAgent est en train de se déplacer
            if (agent.hasPath && !agent.pathPending && agent.remainingDistance > agent.stoppingDistance)
            {
                // Le crew est en train de se déplacer, ne pas le réassigner
                return false;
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
            
            // Si des CrewSlotRoles sont assignés dans l'inspecteur
            bool hasAssignedSlots = crewSlotRoles != null && crewSlotRoles.Length > 0 && 
                                   crewSlotRoles.Any(csr => csr != null && csr.slot != null);
            
            if (hasAssignedSlots)
            {
                foreach (var crewSlotRole in crewSlotRoles)
                {
                    if (crewSlotRole == null || crewSlotRole.slot == null) continue;
                    if (!IsChildOfEnemyShip(crewSlotRole.slot.transform)) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur le CrewSlot
                    SetTeamAffiliationOnCrewSlot(crewSlotRole.slot, TeamAffiliation.Enemy);
                    
                    AIController crew = crewSlotRole.slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur l'AIController
                    SetTeamAffiliationOnAIController(crew, TeamAffiliation.Enemy);
                    
                    // Mettre à jour l'inventaire avec le bon TeamAffiliation
                    UpdateAIControllerInventory(crew, TeamAffiliation.Enemy);
                    
                    DisableCrewSelection(crew);
                    _crewRoles[crew] = crewSlotRole.role;
                    foundCrews.Add(crew);
                }
            }
            
            // Si aucun crew trouvé, chercher automatiquement
            if (foundCrews.Count == 0 && _enemyShip != null)
            {
                CrewSlot[] allCrewSlots = FindObjectsByType<CrewSlot>(FindObjectsSortMode.None);
                var enemyCrewSlots = allCrewSlots.Where(slot => 
                    slot != null && IsChildOfEnemyShip(slot.transform))
                    .ToArray();
                
                CrewRole[] defaultRoles = { CrewRole.Leak, CrewRole.Fire, CrewRole.Cannon };
                
                for (int i = 0; i < enemyCrewSlots.Length && i < defaultRoles.Length; i++)
                {
                    var slot = enemyCrewSlots[i];
                    if (slot == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur le CrewSlot
                    SetTeamAffiliationOnCrewSlot(slot, TeamAffiliation.Enemy);
                    
                    AIController crew = slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    // Configurer automatiquement TeamAffiliation.Enemy sur l'AIController
                    SetTeamAffiliationOnAIController(crew, TeamAffiliation.Enemy);
                    
                    // Mettre à jour l'inventaire avec le bon TeamAffiliation
                    UpdateAIControllerInventory(crew, TeamAffiliation.Enemy);
                    
                    DisableCrewSelection(crew);
                    _crewRoles[crew] = defaultRoles[i];
                    foundCrews.Add(crew);
                }
            }
            
            Debug.Log($"[EnemyCrewsManager] {foundCrews.Count} crew(s) récupéré(s) et configuré(s) avec TeamAffiliation.Enemy.");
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
                SetTeamAffiliationOnTaskClickableObject(PickupWaterTask, TeamAffiliation.Enemy);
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
                SetTeamAffiliationOnTaskClickableObject(PickupPlankTask, TeamAffiliation.Enemy);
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
                SetTeamAffiliationOnTaskClickableObject(PickupCannonballTask, TeamAffiliation.Enemy);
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
                    SetTeamAffiliationOnTaskClickableObject(taskClickable, TeamAffiliation.Enemy);
                    
                    // Créer une nouvelle entrée de canon active par défaut
                    enemyCannons.Add(new CannonEntry
                    {
                        cannonGameObject = taskCanonGO,
                        isActive = true
                    });
                }
            }
            
            _cannonEntries = enemyCannons.ToArray();
            Debug.Log($"[EnemyCrewsManager] {_cannonEntries.Length} canon(s) ennemi(s) trouvé(s) et ajouté(s) à la liste. Tous sont actifs par défaut.");
            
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
            
            Debug.Log("[EnemyCrewsManager] Nouvelle entrée de canon ajoutée. Assignez le GameObject du canon dans l'inspecteur.");
            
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
            
            Debug.Log($"[EnemyCrewsManager] {removedCount} entrée(s) de canon invalide(s) retirée(s).");
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        [Button("Force Initialize")]
        [ContextMenu("Force Initialize")]
        public void ForceInitialize()
        {
            _crewRoles.Clear();
            _crewNextTask.Clear();
            _crewCurrentTask.Clear();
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
        private void SetTeamAffiliationOnAIController(AIController aiController, TeamAffiliation affiliation)
        {
            if (aiController == null) return;
            
            // Utiliser la méthode publique UpdateTeamAffiliation si disponible
            var updateMethod = typeof(AIController).GetMethod("UpdateTeamAffiliation", 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            
            if (updateMethod != null)
            {
                updateMethod.Invoke(aiController, new object[] { affiliation });
                Debug.Log($"[EnemyCrewsManager] TeamAffiliation.{affiliation} configuré sur AIController: {aiController.name} (via UpdateTeamAffiliation)");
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
                        Debug.Log($"[EnemyCrewsManager] TeamAffiliation.{affiliation} configuré sur AIController: {aiController.name}");
                    }
                }
                
                // Mettre à jour l'inventaire séparément
                UpdateAIControllerInventory(aiController, affiliation);
            }
        }
        
        /// <summary>
        /// Met à jour l'inventaire d'un AIController avec le bon TeamAffiliation.
        /// </summary>
        private void UpdateAIControllerInventory(AIController aiController, TeamAffiliation affiliation)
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
                    Debug.Log($"[EnemyCrewsManager] Inventaire mis à jour avec TeamAffiliation.{affiliation} pour AIController: {aiController.name}");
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
        private void SetTeamAffiliationOnCrewSlot(CrewSlot crewSlot, TeamAffiliation affiliation)
        {
            if (crewSlot == null) return;
            
            // CrewSlot a un champ public teamAffiliation
            if (crewSlot.teamAffiliation != affiliation)
            {
                crewSlot.teamAffiliation = affiliation;
                Debug.Log($"[EnemyCrewsManager] TeamAffiliation.{affiliation} configuré sur CrewSlot: {crewSlot.name}");
            }
        }
        
        /// <summary>
        /// Configure automatiquement TeamAffiliation sur un TaskClickableObject en utilisant la réflexion pour accéder au champ privé.
        /// </summary>
        private void SetTeamAffiliationOnTaskClickableObject(TaskClickableObject taskClickable, TeamAffiliation affiliation)
        {
            if (taskClickable == null) return;
            
            // Utiliser la propriété publique si disponible
            if (taskClickable.TeamAffiliation != affiliation)
            {
                // Utiliser la réflexion pour modifier le champ privé via SerializeField
                var field = typeof(TaskClickableObject).GetField("teamAffiliation", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(taskClickable, affiliation);
                    Debug.Log($"[EnemyCrewsManager] TeamAffiliation.{affiliation} configuré sur TaskClickableObject: {taskClickable.name}");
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
                if (task != null && task.TeamAffiliation != TeamAffiliation.Enemy)
                {
                    SetTeamAffiliationOnTaskClickableObject(task, TeamAffiliation.Enemy);
                    configuredCount++;
                }
            }
            
            Debug.Log($"[EnemyCrewsManager] {configuredCount} tâche(s) configurée(s) avec TeamAffiliation.Enemy.");
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
    }
}
