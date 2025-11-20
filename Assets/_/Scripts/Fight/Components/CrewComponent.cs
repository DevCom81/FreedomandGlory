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
            // Vérifie que les composants nécessaires sont présents
            if (NavMeshAgent == null)
            {
                Debug.LogWarning($"NavMeshAgent is null on {gameObject.name}. Cannot move.");
                return;
            }

            if (TaskAssigned)
            {
                // Vérifie que le Task est initialisé avant d'accéder à ses méthodes
                if (TaskAssigned.Task == null || !TaskAssigned.Task.CanPerformTask(Second))
                {
                    TaskAssignFailed?.Invoke(TaskAssigned);
                    TaskAssigned = null;
                    return;
                }
                else
                {
                    // Aller au point d'ancrage de la tâche si défini
                    position = TaskAssigned.AnchorSecondStartTask ? TaskAssigned.AnchorSecondStartTask.position : position;
                    // Fin de la dépendance aux triggers: pas de ResetCollider()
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
                // Démarrer la tâche automatiquement à l'arrivée (plus de trigger requis)
                if (!TaskAssigned.Task.Started)
                {
                    TaskAssigned.OnInterractTask();
                }

                // S'orienter vers l'ancre si présente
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
