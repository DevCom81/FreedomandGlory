using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataBoat", menuName = "Pillow / DataBoat")]
    public class BoatData : ScriptableObject
    {
         [field: SerializeField] public ZoneData[] DataZones { get; private set; }
         [field: SerializeField] public float MaxHitPoints { get; private set; } = 100f;
         [field: SerializeField] public float MaxFloodPoints { get; private set; } = 100f;
         [field: SerializeField] public SerializableDictionary<Resource, RessourceStorage> ResourceStorage { get; private set; } = new();
    }

    [System.Serializable]
    public class RessourceStorage
    {
        [field: SerializeField] public int MaxValue { get; private set; }
        [field: SerializeField] public int BaseValue { get; private set; }
    }
}