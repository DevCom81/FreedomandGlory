using System;
using Fight;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AI;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        [field: SerializeField] public SelectableComponent SelectableComponent { get; private set; }
        [field: SerializeField] public Collider Collider { get; private set; }
        [field: SerializeField] public NavMeshAgent NavMeshAgent { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public CrewAnimation CrewAnimation { get; private set; }
        [field: SerializeField, ReadOnly] public Second Second { get; private set; }
        [field: SerializeField] private SecondResourceUI SecondResourceUI;
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }
        public TaskComponent TaskAssigned { get; set; }
        public event Action<TaskComponent> TaskAssignFailed;

        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
            CrewAnimation.SwitchToIdle();
            SelectableComponent.Initialize();
            SecondResourceUI ui = Instantiate(SecondResourceUI, transform);
            ui.Initialize(second);
        }

        public void MoveTo(Vector3 position)
        {
            // V√©rifie que les composants n√©cessaires sont pr√©sents
            if (NavMeshAgent == null)
            {
                Debug.LogWarning($"NavMeshAgent is null on {gameObject.name}. Cannot move.");
                return;
            }

            if (TaskAssigned)
            {
                // V√©rifie que le Task est initialis√© avant d'acc√©der √† ses m√©thodes
                if (TaskAssigned.Task == null || !TaskAssigned.Task.CanPerformTask(Second))
                {
                    TaskAssignFailed?.Invoke(TaskAssigned);
                    TaskAssigned = null;
                    return;
                }
                else
                {
                    // Aller au point díancrage de la t‚che si dÈfini
                    position = TaskAssigned.AnchorSecondStartTask ? TaskAssigned.AnchorSecondStartTask.position : position;
<<<<<<< HEAD
                    // V√©rifie que le Trigger existe avant d'acc√©der √† Triggered pour √©viter NullReferenceException
                    _alreadInAreaTask = TaskAssigned.Trigger != null && TaskAssigned.Trigger.Triggered;
=======
                    // Fin de la dÈpendance aux triggers: pas de ResetCollider()
>>>>>>> CanonDamage
                }
            }

            NavMeshAgent.SetDestination(position);
            CrewAnimation?.SwitchToWalk();
        }

        void Update()
        {
            if (!FinishMoving())
                return;

            if (TaskAssigned)
            {
                // DÈmarrer la t‚che automatiquement ‡ líarrivÈe (plus de trigger requis)
                if (!TaskAssigned.Task.Started)
                {
                    TaskAssigned.OnInterractTask();
                }

                // Síorienter vers líancre si prÈsente
                TaskAssigned.LookAtAnchor();
            }
            else
            {
                CrewAnimation.SwitchToIdle();
            }
        }

        private bool FinishMoving()
        {
            var agent = NavMeshAgent;
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
                return false;

            if (agent.pathPending) return false;
            if (agent.remainingDistance > agent.stoppingDistance) return false;
            if (agent.hasPath && agent.velocity.sqrMagnitude > 0.01f) return false;

            return true;
        }
    }
}