using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "Role", menuName = "Pillow / Role", order = 0)]
    public class Role : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; } = "Default Role Name";
        [field: SerializeField] public SerializableDictionary<DataTask, float> TaskEfficiency { get; private set; }
    }
}