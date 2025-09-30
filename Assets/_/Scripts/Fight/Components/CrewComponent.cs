using Fight;
using UnityEngine;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        public Second Second;
        [field: SerializeField] public Collider Collider { get; private set; }
        public Vector3 MovementEndPosition { get; private set; }
        public IInputInterraction InterractionTarget { get; private set; }

        public void SetMovementEndPosition(Vector3 position, IInputInterraction interractionTarget)
        {
            MovementEndPosition = position;
            InterractionTarget = interractionTarget;
        }
        
        public void Initialize(Second second)
        {
            Second = second;
            gameObject.name = $"Crew of {second.Data.Name}";
        }
    }
}