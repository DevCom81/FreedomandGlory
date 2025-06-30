using Fight;
using UnityEngine;

[CreateAssetMenu(fileName = "DataSecond", menuName = "Pillow/DataSecond")]
public class DataSecond : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Role Role { get; private set; }
    [field: SerializeField] public float MovementSpeed { get; private set; } = 1;

    public float GetTaskEfficiency(DataTask task)
    {
        if (Role.TaskEfficiency.TryGetValue(task, out float efficiency))
        {
            return efficiency;
        }
        return 1.0f;
    }
}
