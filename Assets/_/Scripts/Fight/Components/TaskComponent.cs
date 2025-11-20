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
        
        // ============================================================================================
        // MODIFICATION : Ajout d'un flag pour éviter les réductions multiples (désactivé pour TaskPump)
        // ============================================================================================
        // UTILITÉ : Ce flag empêche que la réduction d'inondation se déclenche plusieurs fois
        //           lors d'une même interaction. Pour la TaskPump, on permet plusieurs réductions
        //           pendant le combat (le flag est réinitialisé à chaque entrée dans le trigger).
        // ============================================================================================
        private bool _hasReducedFloodForThisInteraction = false;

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
        /// Appelé lorsqu'un membre d'équipage (Crew 1 ou 2) arrive à destination de la tâche.
        /// Cette méthode est déclenchée automatiquement quand le crew arrive à destination
        /// (dans le nouveau système sans triggers), après que le joueur ait sélectionné un Crew et cliqué sur la TaskPump.
        /// </summary>
        public void OnInterractTask()
        {
            if (CrewAssigned == null) return;

            Task.StartTask(CrewAssigned.Second);
            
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
            else
            {
                CrewAssigned.CrewAnimation.SwitchToIdle();
            }
        }

        // ============================================================================================
        // MODIFICATION : Ajout de la méthode IsPumpTask
        // ============================================================================================
        // UTILITÉ : Cette méthode permet d'identifier si la tâche actuelle est une TaskPump.
        //           Elle vérifie le nom du DataTask (ScriptableObject) et le nom du GameObject.
        //           Cette détection est nécessaire pour appliquer la réduction d'inondation
        //           uniquement à la pompe et pas aux autres tâches.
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
        /// Appelé lorsque le crew abandonne la tâche.
        /// Réinitialise le flag de réduction d'inondation pour permettre une nouvelle réduction
        /// lors de la prochaine interaction.
        /// </summary>
        public void OnAbortInterractTask()
        {
            Task.AbortTask();
            if (CrewAssigned)
            {
                CrewAssigned.TaskAssigned = null;
                CrewAssigned = null;
            }
            // Réinitialise le flag pour permettre une nouvelle réduction lors de la prochaine interaction
            _hasReducedFloodForThisInteraction = false;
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