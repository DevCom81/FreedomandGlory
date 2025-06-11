using Fight;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DataSecond", menuName = "Pillow/DataSecond")]
public class DataSecond : ScriptableObject
{
    [field : SerializeField] public string Name { get; private set; }
    [SerializeField] private SerializableDictionary<DataTask, float> _taskEfficiency = new();
    
    public float GetTaskEfficiency(DataTask task)
    {
        if (_taskEfficiency.TryGetValue(task, out float efficiency))
        {
            return efficiency;
        }
        return 1.0f;
    }
}
