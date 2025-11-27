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
        [Tooltip("Canons (GameObjects avec Cannon et TaskClickableObject) que l'IA peut utiliser pour tirer sur le joueur. Si vide, recherche automatique dans Enemy Ship.")]
        [SerializeField] 
        public GameObject[] AllowedCannons;
        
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
                _timeManager = FindObjectOfType<TimeManager>();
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
            if (AllowedCannons == null || AllowedCannons.Length == 0)
            {
                FindAllEnemyCannons();
            }
            
            // Mettre à jour les champs de debug
            _debugCrewsCount = _crewRoles.Count;
            _debugCannonsCount = AllowedCannons != null ? AllowedCannons.Length : 0;
            _debugInitialized = true;
            _isInitialized = true;
            
            Debug.Log($"[EnemyCrewsManager] === INITIALISATION TERMINÉE ===\n" +
                     $"  - Enemy Ship: {(_enemyShip != null ? _enemyShip.name : "NON TROUVÉ")}\n" +
                     $"  - Crews: {_crewRoles.Count}\n" +
                     $"  - PickupWaterTask: {(PickupWaterTask != null ? PickupWaterTask.name : "NON TROUVÉ")}\n" +
                     $"  - PickupPlankTask: {(PickupPlankTask != null ? PickupPlankTask.name : "NON TROUVÉ")}\n" +
                     $"  - PickupCannonballTask: {(PickupCannonballTask != null ? PickupCannonballTask.name : "NON TROUVÉ")}\n" +
                     $"  - AllowedCannons: {(AllowedCannons != null ? AllowedCannons.Length : 0)}");
            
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
        /// Gère l'extinction des feux (priorité 1).
        /// </summary>
        private void HandleFireExtinguishing(AIController[] availableCrews)
        {
            if (availableCrews == null || availableCrews.Length == 0) return;
            
            // Trouver tous les feux actifs du côté ennemi
            var activeFires = FindObjectsOfType<Fire>(true)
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
            var activeLeaks = FindObjectsOfType<Leak>(true)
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
            if (AllowedCannons == null || AllowedCannons.Length == 0) return;
            
            // Pour chaque canon autorisé
            foreach (var cannonGO in AllowedCannons)
            {
                if (cannonGO == null) continue;
                
                var cannonTaskClickable = cannonGO.GetComponent<TaskClickableObject>();
                var cannon = cannonGO.GetComponent<Cannon>();
                
                if (cannonTaskClickable == null || cannon == null) continue;
                if (cannonTaskClickable.action != ObjectAction.LoadCannon) continue;
                if (cannonTaskClickable.isOccupied) continue;
                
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
            if (!IsCrewAvailable(crew)) return;
            if (pickupTask.isOccupied || mainTask.isOccupied) return;
            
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
            if (!IsCrewAvailable(crew)) return;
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
        /// Appelé lorsqu'une tâche de pickup est complétée.
        /// </summary>
        private void OnPickupTaskCompleted(AIController crew, TaskClickableObject pickupTask, TaskClickableObject nextTask)
        {
            if (crew == null || nextTask == null) return;
            
            // Désabonner de l'événement
            pickupTask.OnTaskEnd -= () => OnPickupTaskCompleted(crew, pickupTask, nextTask);
            
            // Attendre un court délai pour que l'inventaire soit mis à jour
            StartCoroutine(DelayedTaskAssignment(crew, nextTask, 0.1f));
        }
        
        private System.Collections.IEnumerator DelayedTaskAssignment(AIController crew, TaskClickableObject task, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (crew != null && task != null && IsCrewAvailable(crew) && !task.isOccupied)
            {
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
            
            // Vérifier que le crew n'a pas déjà une tâche en cours
            if (_crewCurrentTask.ContainsKey(crew) && _crewCurrentTask[crew] != null)
            {
                var currentTask = _crewCurrentTask[crew];
                if (currentTask.isOccupied)
                {
                    return false;
                }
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
            
            var allObjects = FindObjectsOfType<GameObject>(true);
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
                    
                    AIController crew = crewSlotRole.slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    DisableCrewSelection(crew);
                    _crewRoles[crew] = crewSlotRole.role;
                    foundCrews.Add(crew);
                }
            }
            
            // Si aucun crew trouvé, chercher automatiquement
            if (foundCrews.Count == 0 && _enemyShip != null)
            {
                CrewSlot[] allCrewSlots = FindObjectsOfType<CrewSlot>(true);
                var enemyCrewSlots = allCrewSlots.Where(slot => 
                    slot != null && IsChildOfEnemyShip(slot.transform))
                    .ToArray();
                
                CrewRole[] defaultRoles = { CrewRole.Leak, CrewRole.Fire, CrewRole.Cannon };
                
                for (int i = 0; i < enemyCrewSlots.Length && i < defaultRoles.Length; i++)
                {
                    var slot = enemyCrewSlots[i];
                    if (slot == null) continue;
                    
                    AIController crew = slot.GetComponentInChildren<AIController>(true);
                    if (crew == null) continue;
                    
                    DisableCrewSelection(crew);
                    _crewRoles[crew] = defaultRoles[i];
                    foundCrews.Add(crew);
                }
            }
            
            Debug.Log($"[EnemyCrewsManager] {foundCrews.Count} crew(s) récupéré(s).");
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
            
            var allTasks = FindObjectsOfType<TaskClickableObject>(true);
            var enemyShipTasks = allTasks.Where(t => 
                t != null && IsChildOfEnemyShip(t.transform))
                .ToList();
            
            if (PickupWaterTask == null)
            {
                PickupWaterTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickWater, 
                    "PickWater", "PickUpWater", "TaskPickupWater");
            }
            
            if (PickupPlankTask == null)
            {
                PickupPlankTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickPlank, 
                    "PickPlank", "PickUpPlank", "TaskPickupPlank");
            }
            
            if (PickupCannonballTask == null)
            {
                PickupCannonballTask = FindPickupTaskInList(enemyShipTasks, 
                    ObjectAction.PickCannonball, 
                    "PickCannonball", "PickUpCannonball", "TaskPickupCannonball");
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
            var allTasks = FindObjectsOfType<TaskClickableObject>(true);
            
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
            List<GameObject> enemyCannons = new List<GameObject>();
            
            var allGameObjects = FindObjectsOfType<GameObject>(true);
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
                    enemyCannons.Add(taskCanonGO);
                }
            }
            
            AllowedCannons = enemyCannons.ToArray();
            Debug.Log($"[EnemyCrewsManager] {AllowedCannons.Length} canon(s) ennemi(s) trouvé(s).");
            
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
    }
}
