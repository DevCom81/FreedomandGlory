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
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }
        public TaskComponent TaskAssigned { get; set; }
        public event Action<TaskComponent> TaskAssignFailed;
        private bool _alreadInAreaTask = false;

        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
            CrewAnimation.SwitchToIdle();
            SelectableComponent.Initialize();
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
                    position = TaskAssigned.AnchorSecondStartTask ? TaskAssigned.AnchorSecondStartTask.position : position;
                    // Vérifie que le Trigger existe avant d'accéder à Triggered pour éviter NullReferenceException
                    _alreadInAreaTask = TaskAssigned.Trigger != null && TaskAssigned.Trigger.Triggered;
                }
            }
            NavMeshAgent.SetDestination(position);
            CrewAnimation?.SwitchToWalk();
        }

        void Update()
        {
            if (FinishMoving() && TaskAssigned)
            {
                if (!TaskAssigned.Task.Started)
                {
                    if (_alreadInAreaTask)
                    {
                        TaskAssigned.Task.StartTask(Second);
                    }
                    else
                    {
                        CrewAnimation.SwitchToIdle();
                        TaskAssigned = null;
                    }
                }
                else
                {
                    TaskAssigned.LookAtAcnhor();
                }
            }
            else if (FinishMoving())
            {
                CrewAnimation.SwitchToIdle();
            }
        }

        private bool FinishMoving()
        {
            NavMeshAgent agent = NavMeshAgent;

            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
                return false;

            if (agent.pathPending) return false;
            if (agent.remainingDistance > agent.stoppingDistance) return false;
            if (agent.hasPath && agent.velocity.sqrMagnitude > 0.01f) return false;

            return true;
        }
    }
}