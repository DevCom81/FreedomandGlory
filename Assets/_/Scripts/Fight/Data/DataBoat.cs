using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataBoat", menuName = "Pillow / DataBoat")]
    public class DataBoat : ScriptableObject
    {
         [field: SerializeField] public List<DataZone> DataZones { get; private set; } = new();
         [field: SerializeField] public float MaxHitPoints { get; private set; } = 100f;
         [field: SerializeField] public float MaxFloodPoints { get; private set; } = 100f;
    }
}