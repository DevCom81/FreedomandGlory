using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "DataIncident", menuName = "Pillow / Incident", order = 0)]
    public class IncidentData : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public int StepIntensity { get; private set; }
        [field: SerializeField] public int MaxIntensity { get; private set; }
        [field: SerializeField] public float TimeoutEffect { get; private set; }
        [field: SerializeField] public float TimeoutIntensity { get; private set; }
        [field: SerializeField] public int ValueDamageHitPoint { get; private set; }
        [field: SerializeField] public int ValueFlood { get; private set; }
        [field: SerializeField] public bool CanSpread { get; private set; }

        [field: SerializeField, EnableIf("CanSpread")] public float SpreadingChance { get; private set; }
        [field: SerializeField] public TaskData DataTask { get; private set; }
    }
}