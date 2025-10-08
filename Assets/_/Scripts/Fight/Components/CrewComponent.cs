using System;
using Fight;
using UnityEngine;
using UnityEngine.AI;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        [field: SerializeField] public Collider Collider { get; private set; }
        [field: SerializeField] public NavMeshAgent NavMeshAgent { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public CrewAnimation CrewAnimation { get; private set; }
        [field: SerializeField] public Second Second { get; private set; }
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }
        public TaskComponent TaskAssigned { get; set; }
        public event Action<TaskComponent> TaskAssignFailed;

        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
            CrewAnimation.SwitchToIdle();
        }

        public void MoveTo(Vector3 position)
        {
            if (TaskAssigned)
            {
                if (!TaskAssigned.Task.CanPerformTask(Second))
                {
                    TaskAssignFailed?.Invoke(TaskAssigned);
                    TaskAssigned = null;
                    return;
                }
                else
                {
                    position = TaskAssigned.AnchorSecondStartTask ? TaskAssigned.AnchorSecondStartTask.position : position;
                }
            }
            NavMeshAgent.SetDestination(position);
            CrewAnimation.SwitchToWalk();
        }

        void Update()
        {
            if (SecondFinishMoving() && TaskAssigned)
            {
                if (!TaskAssigned.Task.Started)
                {
                    CrewAnimation.SwitchToIdle();
                }
                else
                {
                    TaskAssigned.LookAtAcnhor();
                }
            }
            else
            {
                if (SecondFinishMoving()) CrewAnimation.SwitchToIdle();
            }
        }

        private bool SecondFinishMoving()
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