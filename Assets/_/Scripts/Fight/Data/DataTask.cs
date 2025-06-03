namespace Fight
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "DataTask", menuName = "Pillow / DataTask", order = 0)]
    public class DataTask : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; } = "Default Name Task";
        [field: SerializeField] public float Duration { get; private set; } = 1.0f;
        [field: SerializeField] public Resource Requirement { get; private set; }
        [field: SerializeField] public Resource Loot { get; private set; }
    }
} 