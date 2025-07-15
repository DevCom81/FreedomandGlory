using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataBoat", menuName = "Pillow / DataBoat")]
    public class BoatData : ScriptableObject
    {
         [field: SerializeField] public ZoneData[] DataZones { get; private set; }
         [field: SerializeField] public float MaxHitPoints { get; private set; } = 100f;
         [field: SerializeField] public float MaxFloodPoints { get; private set; } = 100f;
         [field: SerializeField] public SerializableDictionary<Resource, int> DefaultResourceStorage { get; private set; } = new();
    }
}