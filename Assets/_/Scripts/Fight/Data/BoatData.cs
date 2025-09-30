using System.Linq;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataBoat", menuName = "Pillow / DataBoat")]
    public class BoatData : ScriptableObject
    {
        [field: SerializeField] public ZoneData[] DataZones { get; private set; }
        [field: SerializeField] public float MaxHitPoints { get; private set; } = 100f;
        [field: SerializeField] public float MaxFloodPoints { get; private set; } = 100f;
        [field: SerializeField] public SerializableDictionary<Resource, ResourceCapacity> ResourceStorage { get; private set; } = new();
        public Resource[] Resources => ResourceStorage.Keys.ToArray();
    }

    [System.Serializable]
    public class ResourceCapacity
    {
        [field: SerializeField] public int MaxValue { get; private set; }
        [field: SerializeField] public int BaseValue { get; private set; }
    }
}