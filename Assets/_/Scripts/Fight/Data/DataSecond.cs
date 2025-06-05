using Fight;
using UnityEngine;

[CreateAssetMenu(fileName = "DataSecond", menuName = "Pillow/DataSecond")]
public class DataSecond : ScriptableObject
{
    [field : SerializeField] public string Name { get; private set; }
    [SerializeField] private SerializableDictionary<DataTask, float> TaskEfficiency = new();
    
    public float GetTaskEfficiency(DataTask task)
    {
        if (TaskEfficiency.TryGetValue(task, out float efficiency))
        {
            return efficiency;
        }
        return 1.0f;
    }
}
