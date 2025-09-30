using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataZone", menuName = "Pillow / DataZone", order = 0)]

    public class ZoneData : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; } = "Default Name Zone";
        
        [field: SerializeField] public ZoneData[] AdjacentZoneDatas { get; private set; }
    }
}
