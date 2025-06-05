using Fight;
using UnityEngine;

[CreateAssetMenu(fileName = "DataSecond", menuName = "Pillow/DataSecond")]
public class DataSecond : ScriptableObject
{
    [SerializeField] private SerializableDictionary<DataTask, float> TaskEfficiency = new();
}
