using Fight;
using UnityEngine;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        public Second Second;
        [field: SerializeField] public Collider Collider { get; private set; }
        public Vector3 MovementEndPosition { get; private set; }
        
        public void SetMovementEndPosition(Vector3 position)
        {
            MovementEndPosition = position;
        }
    }
}