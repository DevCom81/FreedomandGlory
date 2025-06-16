using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataZone", menuName = "Pillow / DataZone", order = 0)]

    public class DataZone : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; } = "Default Name Zone";
        
        [field: SerializeField] public List<DataZone> AdjacentZones { get; private set; } = new();
    }
}
