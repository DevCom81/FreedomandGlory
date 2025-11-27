using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

namespace Fight
{
    public delegate void CallFunction(TaskComponent taskComponent);

    public class EnemyCrewsManager : SystemManager
    {
        [Header("Crew Assignment")]
        [Tooltip("Assignez ici vos CrewSlot (empty game objects avec le script CrewSlot). Les CrewComponent seront récupérés automatiquement depuis les enfants de ces slots.")]
        [SerializeField] private CrewSlot[] _enemyCrewSlots;
        
        private Dictionary<GameObject, CrewComponent> _enemyCrews = new();
        
        [Header("Automatic Task Assignment")]
        [SerializeField] private float _taskCheckInterval = 2f;
        private float _taskCheckTimer = 0f;
        
        private BoatComponent _enemyBoatComponent;
        private Boat _enemyBoat;
        private TimeManager _timeManager;

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);

            // Récupérer le bateau ennemi
            var boatsManager = gameManager.GetManager<BoatsManager>();
            if (boatsManager != null)
            {
                _enemyBoatComponent = boatsManager.BoatComponentEnemy;
            }
            
            _enemyBoat = gameManager.GameState.BoatEnnemy;
            _timeManager = gameManager.GetManager<TimeManager>();
            
            if (_timeManager != null)
            {
                _timeManager.TimeUpdated += OnTimeUpdated;
            }

            // Récupérer automatiquement les crews depuis les CrewSlots du bateau ennemi
            CollectCrewsFromSlots();

            // Si des CrewSlots sont assignés manuellement, les utiliser
            if (_enemyCrews.Count == 0 && _enemyCrewSlots != null && _enemyCrewSlots.Length > 0)
            {
                CollectCrewsFromAssignedSlots();
            }
            
            if (_enemyCrews.Count == 0)
            {
                Debug.LogWarning("[EnemyCrewsManager] Aucun crew trouvé ! Vérifiez que :\n" +
                               "1. Des CrewSlots sont assignés dans le tableau 'Enemy Crew Slots'\n" +
                               "2. Les CrewSlots ont des prefabs assignés et un crewIndex valide\n" +
                               "3. Les prefabs contiennent un CrewComponent");
            }

            // Enregistre les triggers pour les crews ennemis
            foreach (var trigger in gameManager.GetManager<TriggersManager>().TriggersCollision)
            {
                trigger.BodyEntered += body => OnTriggerEvent(trigger, body, task => task.OnInterractTask());
                trigger.BodyExited += body => OnTriggerEvent(trigger, body, task => task.OnAbortInterractTask());
            }
        }
        
        /// <summary>
        /// Récupère automatiquement les crews depuis les CrewSlots du bateau ennemi.
        /// </summary>
        private void CollectCrewsFromSlots()
        {
            if (_enemyBoatComponent == null)
            {
                Debug.LogWarning("[EnemyCrewsManager] EnemyBoatComponent est null. Impossible de récupérer les crews depuis les slots.");
                return;
            }
            
            // Chercher tous les CrewSlots dans le bateau ennemi
            CrewSlot[] crewSlots = _enemyBoatComponent.GetComponentsInChildren<CrewSlot>();
            
            if (crewSlots == null || crewSlots.Length == 0)
            {
                return; // Pas d'erreur, on essaiera les slots assignés manuellement
            }
            
            CollectCrewsFromSlotsArray(crewSlots, "bateau ennemi");
        }
        
        /// <summary>
        /// Récupère les crews depuis les CrewSlots assignés manuellement dans l'inspecteur.
        /// </summary>
        private void CollectCrewsFromAssignedSlots()
        {
            if (_enemyCrewSlots == null || _enemyCrewSlots.Length == 0)
                return;
            
            CollectCrewsFromSlotsArray(_enemyCrewSlots, "tableau Enemy Crew Slots");
        }
        
        /// <summary>
        /// Récupère les CrewComponent depuis un tableau de CrewSlot.
        /// </summary>
        private void CollectCrewsFromSlotsArray(CrewSlot[] crewSlots, string source)
        {
            List<CrewComponent> foundCrews = new List<CrewComponent>();
            
            foreach (var slot in crewSlots)
            {
                if (slot == null)
                {
                    Debug.LogWarning($"[EnemyCrewsManager] Un CrewSlot null trouvé dans le tableau.");
                    continue;
                }
                
                // Vérifier si le prefab est déjà instancié dans le slot
                CrewComponent crew = slot.GetComponentInChildren<CrewComponent>(true); // true = inclure les objets inactifs
                
                // Si aucun crew n'est trouvé, essayer d'instancier le prefab au runtime
                if (crew == null)
                {
                    if (Application.isPlaying)
                    {
                        Debug.Log($"[EnemyCrewsManager] Aucun CrewComponent trouvé dans CrewSlot '{slot.name}'. Tentative d'instanciation du prefab...");
                        crew = InstantiateCrewFromSlot(slot);
                    }
                    else
                    {
                        Debug.LogWarning($"[EnemyCrewsManager] CrewSlot '{slot.name}' n'a pas de CrewComponent instancié. " +
                                       $"Le prefab sera instancié au runtime ou doit être instancié en mode éditeur via le script CrewSlot.");
                    }
                }
                else
                {
                    Debug.Log($"[EnemyCrewsManager] CrewComponent trouvé dans CrewSlot '{slot.name}': {crew.name}");
                }
                
                if (crew != null && !_enemyCrews.ContainsKey(crew.gameObject))
                {
                    foundCrews.Add(crew);
                }
                else if (crew == null)
                {
                    Debug.LogWarning($"[EnemyCrewsManager] Aucun CrewComponent trouvé dans les enfants du CrewSlot '{slot.name}'. " +
                                   $"Vérifiez que :\n" +
                                   $"1. Le CrewSlot a des prefabs assignés dans 'crewPrefabs' (actuellement: {(slot.crewPrefabs != null ? slot.crewPrefabs.Length.ToString() : "null")} prefabs)\n" +
                                   $"2. Le 'crewIndex' pointe vers un prefab valide (actuellement: {slot.crewIndex})\n" +
                                   $"3. Le prefab du crew contient un CrewComponent");
                }
                else if (_enemyCrews.ContainsKey(crew.gameObject))
                {
                    Debug.Log($"[EnemyCrewsManager] CrewComponent '{crew.name}' déjà enregistré, ignoré.");
                }
            }
            
            // Initialiser les crews trouvés
            if (foundCrews.Count > 0)
            {
                int secondIndex = 0;
                foreach (var crew in foundCrews)
                {
                    if (secondIndex < GameState.BoatEnnemy.Seconds.Length)
                    {
                        Second second = GameState.BoatEnnemy.Seconds[secondIndex];
                        GetManager<TriggersManager>().Register(crew.Collider);
                        crew.Initialize(second);
                        _enemyCrews.Add(crew.gameObject, crew);
                        secondIndex++;
                    }
                }
                
                Debug.Log($"[EnemyCrewsManager] {foundCrews.Count} crews récupérés depuis les CrewSlots du {source}.");
            }
        }
        
        /// <summary>
        /// Instancie le prefab du crew depuis un CrewSlot au runtime.
        /// </summary>
        private CrewComponent InstantiateCrewFromSlot(CrewSlot slot)
        {
            if (slot.crewPrefabs == null || slot.crewPrefabs.Length == 0)
            {
                Debug.LogWarning($"[EnemyCrewsManager] CrewSlot '{slot.name}' n'a pas de prefabs assignés.");
                return null;
            }
            
            if (slot.crewIndex < 0 || slot.crewIndex >= slot.crewPrefabs.Length)
            {
                Debug.LogWarning($"[EnemyCrewsManager] CrewSlot '{slot.name}' a un crewIndex invalide ({slot.crewIndex}). Doit être entre 0 et {slot.crewPrefabs.Length - 1}.");
                return null;
            }
            
            GameObject prefabToSpawn = slot.crewPrefabs[slot.crewIndex];
            if (prefabToSpawn == null)
            {
                Debug.LogWarning($"[EnemyCrewsManager] CrewSlot '{slot.name}' : le prefab à l'index {slot.crewIndex} est null.");
                return null;
            }
            
            // Instancier le prefab
            GameObject instance = Instantiate(prefabToSpawn, slot.transform);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            
            // Chercher le CrewComponent dans l'instance
            CrewComponent crew = instance.GetComponent<CrewComponent>();
            if (crew == null)
            {
                crew = instance.GetComponentInChildren<CrewComponent>();
            }
            
            if (crew != null)
            {
                Debug.Log($"[EnemyCrewsManager] Prefab instancié depuis CrewSlot '{slot.name}' : {prefabToSpawn.name}");
            }
            else
            {
                Debug.LogError($"[EnemyCrewsManager] Le prefab '{prefabToSpawn.name}' instancié depuis CrewSlot '{slot.name}' ne contient pas de CrewComponent !");
            }
            
            return crew;
        }
        
        private void OnTimeUpdated(float deltaTime)
        {
            _taskCheckTimer -= deltaTime;
            if (_taskCheckTimer <= 0f)
            {
                HandleAutomaticTaskAssignment();
                _taskCheckTimer = _taskCheckInterval;
            }
        }
        
        /// <summary>
        /// Gère l'assignation automatique des tâches aux crews ennemis.
        /// </summary>
        private void HandleAutomaticTaskAssignment()
        {
            if (_enemyBoat == null || _enemyBoatComponent == null)
                return;
            
            var availableCrews = GetAvailableCrews();
            if (availableCrews.Length == 0)
                return;
            
            // 1. Réparer les fuites (Leak) : s'équiper de planches puis réparer
            HandleLeakRepair(availableCrews);
            
            // 2. Eteindre les incendies (Fire) : s'équiper d'un sceau d'eau puis éteindre
            HandleFireExtinguishing(availableCrews);
            
            // 3. Pump task : si l'inondation > 80%, utiliser la pompe
            HandlePumpTask(availableCrews);
            
            // 4. Tir au canon : s'équiper d'un boulet puis charger le canon
            HandleCannonReload(availableCrews);
        }
        
        /// <summary>
        /// Gère la réparation des fuites.
        /// </summary>
        private void HandleLeakRepair(CrewComponent[] availableCrews)
        {
            // Parcourir toutes les zones pour trouver les fuites actives
            foreach (var zone in _enemyBoat.Zones)
            {
                // Chercher les incidents de type Leak actifs
                var activeLeaks = zone.Incidents.Where(i => 
                    i.Enable && 
                    i.Intensity > 0 && 
                    (i.DataIncident.name.Contains("Leak") || i.DataIncident.name.Contains("Hole"))
                ).ToList();
                
                foreach (var leak in activeLeaks)
                {
                    // Trouver la tâche de réparation associée
                    var repairTask = zone.Tasks.FirstOrDefault(t => 
                        t.Incident == leak && 
                        t.Enabled &&
                        (t.DataTask.name.Contains("Repair") || t.DataTask.name.Contains("Hole"))
                    );
                    
                    if (repairTask != null)
                    {
                        var repairTaskComponent = _enemyBoatComponent.TaskComponents.Values
                            .FirstOrDefault(tc => tc.Task == repairTask);
                        
                        if (repairTaskComponent != null && repairTaskComponent.CrewAssigned == null)
                        {
                            // Vérifier si le crew a besoin de planches
                            var crew = availableCrews.FirstOrDefault(c => c.TaskAssigned == null);
                            if (crew != null)
                            {
                                // Chercher une tâche PickUpPlank
                                var pickupPlankTask = FindPickupTask("PickUpPlank", "Plank");
                                
                                if (pickupPlankTask != null && pickupPlankTask.CrewAssigned == null)
                                {
                                    // Assigner d'abord la tâche de pickup de planche
                                    AssignCrewToTask(pickupPlankTask, crew);
                                }
                                else
                                {
                                    // Si pas de tâche pickup disponible ou déjà assignée, assigner directement la réparation
                                    // Le système gérera automatiquement si le crew a besoin de planches
                                    AssignCrewToTask(repairTaskComponent, crew);
                                }
                            }
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Gère l'extinction des incendies.
        /// </summary>
        private void HandleFireExtinguishing(CrewComponent[] availableCrews)
        {
            // Parcourir toutes les zones pour trouver les incendies actifs
            foreach (var zone in _enemyBoat.Zones)
            {
                // Chercher les incidents de type Fire actifs
                var activeFires = zone.Incidents.Where(i => 
                    i.Enable && 
                    i.Intensity > 0 && 
                    (i.DataIncident.name.Contains("Fire") || i.DataIncident.name.Contains("fire"))
                ).ToList();
                
                foreach (var fire in activeFires)
                {
                    // Trouver la tâche d'extinction associée
                    var extinguishTask = zone.Tasks.FirstOrDefault(t => 
                        t.Incident == fire && 
                        t.Enabled &&
                        (t.DataTask.name.Contains("Extinguish") || t.DataTask.name.Contains("Fire"))
                    );
                    
                    if (extinguishTask != null)
                    {
                        var extinguishTaskComponent = _enemyBoatComponent.TaskComponents.Values
                            .FirstOrDefault(tc => tc.Task == extinguishTask);
                        
                        if (extinguishTaskComponent != null && extinguishTaskComponent.CrewAssigned == null)
                        {
                            var crew = availableCrews.FirstOrDefault(c => c.TaskAssigned == null);
                            if (crew != null)
                            {
                                // Chercher une tâche PickUpWater
                                var pickupWaterTask = FindPickupTask("PickUpWater", "Water");
                                
                                if (pickupWaterTask != null && pickupWaterTask.CrewAssigned == null)
                                {
                                    // Assigner d'abord la tâche de pickup d'eau
                                    AssignCrewToTask(pickupWaterTask, crew);
                                }
                                else
                                {
                                    // Si pas de tâche pickup disponible ou déjà assignée, assigner directement l'extinction
                                    // Le système gérera automatiquement si le crew a besoin d'eau
                                    AssignCrewToTask(extinguishTaskComponent, crew);
                                }
                            }
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Gère l'utilisation de la pompe si l'inondation > 80%.
        /// </summary>
        private void HandlePumpTask(CrewComponent[] availableCrews)
        {
            // Vérifier le niveau d'inondation
            float floodPercentage = (_enemyBoat.FloodPoints.Value / _enemyBoat.FloodPoints.Max) * 100f;
            
            if (floodPercentage > 80f)
            {
                // Chercher une tâche de pompe
                var pumpTaskComponent = _enemyBoatComponent.TaskComponents.Values
                    .FirstOrDefault(tc => 
                        tc != null && 
                        (tc.name.Contains("Pump") || tc.name.Contains("pump") || 
                         (tc.DataTask != null && (tc.DataTask.name.Contains("Pump") || tc.DataTask.name.Contains("pump"))))
                    );
                
                if (pumpTaskComponent != null && pumpTaskComponent.CrewAssigned == null)
                {
                    var crew = availableCrews.FirstOrDefault(c => c.TaskAssigned == null);
                    if (crew != null)
                    {
                        AssignCrewToTask(pumpTaskComponent, crew);
                    }
                }
            }
        }
        
        /// <summary>
        /// Gère le rechargement des canons.
        /// </summary>
        private void HandleCannonReload(CrewComponent[] availableCrews)
        {
            // Chercher tous les canons du bateau ennemi
            var cannonTasks = _enemyBoatComponent.TaskComponents.Values
                .OfType<TaskCanonComponent>()
                .Where(tc => tc.CrewAssigned == null)
                .ToList();
            
            foreach (var cannonTask in cannonTasks)
            {
                // Vérifier si le canon a besoin d'être rechargé
                // (On suppose qu'un canon sans crew assigné peut être rechargé)
                var crew = availableCrews.FirstOrDefault(c => c.TaskAssigned == null);
                if (crew != null)
                {
                    // Chercher une tâche PickUpCannonball
                    var pickupCannonballTask = FindPickupTask("PickUpCannonball", "Cannonball");
                    
                    if (pickupCannonballTask != null && pickupCannonballTask.CrewAssigned == null)
                    {
                        // Assigner d'abord la tâche de pickup de boulet
                        AssignCrewToTask(pickupCannonballTask, crew);
                    }
                    else
                    {
                        // Si pas de tâche pickup disponible ou déjà assignée, assigner directement le chargement du canon
                        // Le système gérera automatiquement si le crew a besoin d'un boulet
                        AssignCrewToTask(cannonTask, crew);
                    }
                }
            }
        }
        
        /// <summary>
        /// Trouve une tâche de pickup par son nom.
        /// </summary>
        private TaskComponent FindPickupTask(string taskName, string resourceName)
        {
            return _enemyBoatComponent.TaskComponents.Values
                .FirstOrDefault(tc => 
                    tc != null && 
                    (tc.name.Contains(taskName) || 
                     (tc.DataTask != null && tc.DataTask.name.Contains(taskName)) ||
                     tc.name.Contains(resourceName) ||
                     (tc.DataTask != null && tc.DataTask.name.Contains(resourceName)))
                );
        }
        
        /// <summary>
        /// Assigne un crew à une tâche.
        /// </summary>
        private void AssignCrewToTask(TaskComponent taskComponent, CrewComponent crew)
        {
            if (taskComponent == null || crew == null)
                return;
            
            // Assigner le crew à la tâche
            crew.TaskAssigned = taskComponent;
            taskComponent.CrewAssigned = crew;
            
            // Démarrer la tâche si elle n'est pas une tâche de pickup (les pickups sont gérées différemment)
            if (!taskComponent.name.Contains("PickUp") && 
                !(taskComponent.DataTask != null && taskComponent.DataTask.name.Contains("PickUp")))
            {
                if (taskComponent.Task != null && taskComponent.Task.CanPerformTask(crew.Second))
                {
                    taskComponent.Task.StartTask(crew.Second);
                }
            }
            
            // Déplacer le crew vers la position de la tâche
            if (taskComponent.AnchorSecondStartTask != null)
            {
                crew.MoveTo(taskComponent.AnchorSecondStartTask.position);
            }
            else
            {
                crew.MoveTo(taskComponent.transform.position);
            }
            
            Debug.Log($"[EnemyCrewsManager] Crew {crew.name} assigné à la tâche {taskComponent.name}");
        }

        public void OnTriggerEvent(TriggerCollision trigger, GameObject body, CallFunction callFunction)
        {
            if (_enemyCrews.TryGetValue(body, out var crew))
            {
                TaskComponent taskAssigned = crew.TaskAssigned;
                if (taskAssigned)
                {
                    // Même logique de détection de trigger que CrewsManager
                    bool isCorrectTrigger = false;
                    
                    if (taskAssigned.Trigger != null)
                    {
                        isCorrectTrigger = taskAssigned.Trigger == trigger;
                    }
                    else
                    {
                        TaskComponent taskFromTrigger = trigger.transform.GetComponentInParent<TaskComponent>();
                        isCorrectTrigger = taskFromTrigger == taskAssigned;
                        
                        if (!isCorrectTrigger)
                        {
                            Transform current = trigger.transform;
                            Transform taskTransform = taskAssigned.transform;
                            
                            while (current != null)
                            {
                                if (current == taskTransform)
                                {
                                    isCorrectTrigger = true;
                                    break;
                                }
                                
                                TaskComponent taskOnCurrent = current.GetComponent<TaskComponent>();
                                if (taskOnCurrent == taskAssigned)
                                {
                                    isCorrectTrigger = true;
                                    break;
                                }
                                
                                current = current.parent;
                            }
                        }
                        
                        if (!isCorrectTrigger && (taskAssigned.name.Contains("Pump") || taskAssigned.name.Contains("pump")))
                        {
                            Transform triggerTransform = trigger.transform;
                            Transform taskTransform = taskAssigned.transform;
                            
                            if (triggerTransform.IsChildOf(taskTransform))
                            {
                                isCorrectTrigger = true;
                            }
                            else
                            {
                                TriggerCollision[] triggersInTask = taskTransform.GetComponentsInChildren<TriggerCollision>();
                                foreach (var triggerInTask in triggersInTask)
                                {
                                    if (triggerInTask == trigger)
                                    {
                                        isCorrectTrigger = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    
                    if (isCorrectTrigger)
                    {
                        callFunction(taskAssigned);
                    }
                }
            }
        }

        public CrewComponent[] GetAvailableCrews()
        {
            return _enemyCrews.Values.Where(crew => crew != null && crew.TaskAssigned == null).ToArray();
        }

        public CrewComponent[] GetAllCrews()
        {
            return _enemyCrews.Values.Where(crew => crew != null).ToArray();
        }
    }
}


