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
        [field: SerializeField] public CrewAnimation CrewAnimation  { get; private set; }
        [field: SerializeField] public Second Second { get; private set; }
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }
        public TaskComponent CurrentTask { get; set; }

        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
            CrewAnimation.SwitchToIdle();
        }

        public void SetMovementEndPosition(Vector3 position, IInputInterraction interractionTarget)
        {
            MovementEndPosition = position;
            InterractionTarget = interractionTarget;
        }

        public void SetMoveTo(Vector3 position)
        {
            NavMeshAgent.SetDestination(position);
            CrewAnimation.SwitchToWalk();
        }

        void Update()
        {
            if (SecondFinishMoving())
            {
                CrewAnimation.SwitchToIdle();
            }
        }

        private bool SecondFinishMoving()
        {
            NavMeshAgent a = NavMeshAgent;

            if (a == null || !a.isActiveAndEnabled || !a.isOnNavMesh)
                return false;

            if (a.pathPending) return false;
            if (a.remainingDistance > a.stoppingDistance) return false;
            if (a.hasPath && a.velocity.sqrMagnitude > 0.01f) return false;

            return true;
        }
    }
}