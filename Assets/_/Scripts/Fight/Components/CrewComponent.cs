using Fight;
using UnityEngine;
using UnityEngine.AI;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        [field: SerializeField] public Collider Collider { get; private set; }
        [field: SerializeField] public NavMeshAgent NavMeshAgent { get; private set; }
        [field: SerializeField] public Second Second { get; private set; }
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        public TaskComponent CurrentTask { get; set; }

        public void SetMovementEndPosition(Vector3 position, IInputInterraction interractionTarget)
        {
            MovementEndPosition = position;
            InterractionTarget = interractionTarget;
        }

        public void SetMoveTo(Vector3 position)
        {
            NavMeshAgent.SetDestination(position);
            Animator.SetFloat(Animator.StringToHash("Blend"), 1);
        }

        void Update()
        {
            // if (NavMeshAgent.pathPending)
            // {
                
            // }
        }

        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
            Animator.SetFloat(Animator.StringToHash("Blend"), 0);
            Animator.Play("Blend Tree");
        }
    }
}