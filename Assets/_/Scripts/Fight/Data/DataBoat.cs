using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataBoat", menuName = "Pillow / DataBoat")]
    public class DataBoat : ScriptableObject
    {
         [field: SerializeField] public DataZone[] DataZones { get; private set; }
         [field: SerializeField] public float MaxHitPoints { get; private set; } = 100f;
         [field: SerializeField] public float MaxFloodPoints { get; private set; } = 100f;
         [field: SerializeField] public SerializableDictionary<Resource, int> MaxResourceStorage { get; private set; } = new();
    }
}