using BattleShip;
using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        [field: SerializeField] public TaskData DataTask { get; private set; }
        [field: SerializeField] public SelectableComponent SelectableComponent { get; private set; }
        [field: SerializeField] public TriggerCollision Trigger { get; private set; }
        [field: SerializeField] public Transform AnchorSecondStartTask { get; private set; }
        public Task Task { get; private set; }
        public CrewComponent CrewAssigned { get; set; }
        public SystemGameManager SystemGameManager { get; private set; }
        public Boat BoatOponent { get; private set; }
        

        public virtual void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
        {
            Task = task;
            SystemGameManager = gameManager;
            BoatOponent = boat;

            task.TaskCompleted += () =>
            {
                if (CrewAssigned)
                {
                    CrewAssigned.TaskAssigned = null;
                    CrewAssigned = null;
                }
            };

            // ============================================================================================
            // MODIFICATION : Alignement de TaskPump sur le même schéma que les autres tâches
            // ============================================================================================
            // UTILITÉ : Pour TaskPump, la réduction d'inondation se fait maintenant dans TaskCompleted
            //           au lieu de OnInterractTask(), alignant ainsi TaskPump sur le même modèle que
            //           Extinguish (qui réduit l'intensité de l'incident) et RepairHole (qui répare la fuite).
            //           Cela garantit que la réduction se fait uniquement quand la tâche est complétée,
            //           après la progression du timer, et non pas immédiatement à l'entrée dans le trigger.
            //           Compatible avec l'IA ennemie qui utilise TaskComponent de manière générique.
            // ============================================================================================
            if (IsPumpTask())
            {
                task.TaskCompleted += OnPumpTaskCompleted;
            }

            // ============================================================================================
            // MODIFICATION : Initialisation automatique du Trigger si il est null
            // ============================================================================================
            // UTILITÉ : Pour TaskPump, le champ Trigger peut être null dans le prefab, mais un trigger
            //           enfant existe. Cette modification trouve automatiquement le trigger enfant et
            //           l'assigne au champ Trigger, permettant ainsi la détection correcte des interactions.
            // ============================================================================================
            if (Trigger == null)
            {
                // Cherche un TriggerCollision dans les enfants
                TriggerCollision triggerInChildren = GetComponentInChildren<TriggerCollision>();
                if (triggerInChildren != null)
                {
                    Trigger = triggerInChildren;
                    Debug.Log($"[TaskComponent] Trigger auto-initialisé pour {gameObject.name}: {Trigger.name}");
                }
                else
                {
                    Debug.LogWarning($"[TaskComponent] Aucun TriggerCollision trouvé dans les enfants de {gameObject.name}");
                }
            }

            if (AnchorSecondStartTask) AnchorSecondStartTask.gameObject.SetActive(false);
            SelectableComponent.Initialize();
        }

        /// <summary>
<<<<<<< HEAD
        /// Appelé lorsqu'un membre d'équipage (Crew 1 ou 2) arrive à destination de la tâche.
        /// Cette méthode est déclenchée automatiquement quand le crew arrive à destination
        /// (dans le nouveau système sans triggers), après que le joueur ait sélectionné un Crew et cliqué sur la TaskPump.
=======
        /// Appelé lorsqu'un membre d'équipage (Crew 1 ou 2) entre dans le BoxCollider de la tâche.
        /// Cette méthode est déclenchée automatiquement quand le crew entre dans le trigger,
        /// après que le joueur ait sélectionné un Crew et cliqué sur la tâche.
>>>>>>> main-NTS
        /// </summary>
        public void OnInterractTask()
        {
            if (CrewAssigned == null) return;

            Task.StartTask(CrewAssigned.Second);
<<<<<<< HEAD
            
            // ============================================================================================
            // MODIFICATION : Réduction de l'inondation pour la TaskPump
            // ============================================================================================
            // UTILITÉ : Cette section ajoute la fonctionnalité de réduction d'inondation lorsque
            //           le crew utilise la pompe (TaskPump). La réduction de 10 points se fait
            //           quand le crew arrive à destination et que la tâche démarre (nouveau système sans triggers).
            //           La réduction peut être effectuée plusieurs fois pendant le combat : chaque fois
            //           que le crew arrive à destination et démarre la tâche, la réduction se fait à nouveau.
            //           Progression complète (nouveau système) :
            //           1. Le joueur sélectionne un Crew (1 ou 2)
            //           2. Le joueur clique sur la TaskPump
            //           3. Le Crew se déplace jusqu'à l'objet (grâce à InputsManager)
            //           4. Le Crew arrive à destination (FinishMoving() retourne true)
            //           5. OnInterractTask() est appelé automatiquement (nouveau système)
            //           6. La réduction d'inondation s'effectue (10 points)
            //           7. Si le crew repart et revient, la réduction se fait à nouveau
            // ============================================================================================
            bool isPump = IsPumpTask();
            if (isPump)
            {
                // Pour la TaskPump, on permet plusieurs réductions pendant le combat
                // Le flag est réinitialisé à chaque démarrage de tâche (nouveau système)
                _hasReducedFloodForThisInteraction = false;
                
                if (SystemGameManager != null && SystemGameManager.GameState != null)
                {
                    // Réduit l'inondation du bateau du joueur de 10 points
                    // Cette réduction se fait à chaque fois que le crew arrive à destination et démarre la tâche
                    float currentFlood = SystemGameManager.GameState.BoatPlayer.FloodPoints.Value;
                    SystemGameManager.GameState.BoatPlayer.DecreaseFloodPoints(10f);
                    float newFlood = SystemGameManager.GameState.BoatPlayer.FloodPoints.Value;
                    Debug.Log($"[TaskPump] Réduction d'inondation : {currentFlood} -> {newFlood} (réduit de 10 points)");
                }
                else
                {
                    Debug.LogWarning($"[TaskPump] SystemGameManager ou GameState est null. Impossible de réduire l'inondation.");
                }
            }
=======
>>>>>>> main-NTS
            
            // Gestion des animations selon le type de tâche
            if (Task.DataTask.name.Contains("PickUp"))
            {
                CrewAssigned.CrewAnimation.SwitchToTaskCollect();
                LookAtAnchor();
            }
            else if (Task.DataTask.name.Contains("ShootCanon"))
            {
                CrewAssigned.CrewAnimation.SwitchToTaskCanon();
                LookAtAnchor();
            }
            else if (IsPumpTask())
            {
                // Animation pour la pompe (identique à idle pour l'instant)
                CrewAssigned.CrewAnimation.SwitchToIdle();
                LookAtAnchor();
            }
            else
            {
                CrewAssigned.CrewAnimation.SwitchToIdle();
            }
        }

        // ============================================================================================
        // MODIFICATION : Ajout de la méthode IsPumpTask et OnPumpTaskCompleted
        // ============================================================================================
        // UTILITÉ : Ces méthodes permettent d'identifier et de gérer TaskPump de manière alignée
        //           avec les autres tâches (Extinguish, RepairHole). La réduction d'inondation
        //           se fait maintenant dans TaskCompleted, comme pour les autres tâches qui modifient
        //           l'état du bateau (Incident.DecreaseIntensity()).
        // ============================================================================================
        /// <summary>
        /// Vérifie si cette tâche est une TaskPump (pompe à eau).
        /// La détection se fait en vérifiant le nom du DataTask ou du GameObject.
        /// </summary>
        /// <returns>True si c'est une TaskPump, False sinon</returns>
        private bool IsPumpTask()
        {
            // Vérifie d'abord le nom du DataTask (ScriptableObject de la tâche)
            if (DataTask != null && (DataTask.name.Contains("Pump") || DataTask.name.Contains("pump")))
            {
                return true;
            }
            // Vérifie ensuite le nom du GameObject (ex: "TaskPump")
            if (gameObject.name.Contains("Pump") || gameObject.name.Contains("pump"))
            {
                return true;
            }
            return false;
        }

        /// <summary>
<<<<<<< HEAD
        /// Appelé lorsque le crew abandonne la tâche.
        /// Réinitialise le flag de réduction d'inondation pour permettre une nouvelle réduction
        /// lors de la prochaine interaction.
=======
        /// Appelé lorsque la TaskPump est complétée.
        /// Réduit l'inondation du bateau associé à la tâche (joueur ou ennemi).
        /// Cette méthode est alignée sur le même schéma que Extinguish et RepairHole :
        /// - Extinguish : réduit l'intensité de l'incident via Incident.DecreaseIntensity()
        /// - RepairHole : réduit l'intensité de l'incident via Incident.DecreaseIntensity()
        /// - PumpWater : réduit l'inondation du bateau via Boat.DecreaseFloodPoints()
        /// </summary>
        private void OnPumpTaskCompleted()
        {
            if (Task == null || Task.Boat == null)
            {
                Debug.LogWarning($"[TaskPump] Task ou Boat est null. Impossible de réduire l'inondation.");
                return;
            }

            // Réduit l'inondation du bateau associé à la tâche (peut être joueur ou ennemi)
            // Cela fonctionne automatiquement pour les deux grâce à Task.Boat
            const float floodReductionAmount = 10f;
            float currentFlood = Task.Boat.FloodPoints.Value;
            Task.Boat.DecreaseFloodPoints(floodReductionAmount);
            float newFlood = Task.Boat.FloodPoints.Value;
            
            Debug.Log($"[TaskPump] Réduction d'inondation pour {Task.Boat.DataBoat.name}: {currentFlood} -> {newFlood} (réduit de {floodReductionAmount} points)");
        }

        /// <summary>
        /// Appelé lorsque le crew sort du BoxCollider de la tâche.
>>>>>>> main-NTS
        /// </summary>
        public void OnAbortInterractTask()
        {
            Task.AbortTask();
            if (CrewAssigned)
            {
                CrewAssigned.TaskAssigned = null;
                CrewAssigned = null;
            }
<<<<<<< HEAD
            // Réinitialise le flag pour permettre une nouvelle réduction lors de la prochaine interaction
            _hasReducedFloodForThisInteraction = false;
=======
>>>>>>> main-NTS
        }

        public void LookAtAnchor()
        {
            if (AnchorSecondStartTask && CrewAssigned)
            {
                CrewAssigned.transform.rotation = AnchorSecondStartTask.rotation;
            }
        }

        // Conserv� pour compatibilit� mais non utilis� si on ne veut plus de triggers
        public void ResetCollider()
        {
            if (Trigger && Trigger.Collider)
            {
                Trigger.Collider.enabled = false;
                Trigger.Collider.enabled = true;
            }
        }
    }
}