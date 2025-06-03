using Fight;
using NaughtyAttributes;
using UnityEngine;

public class ZoneComponent : MonoBehaviour
{
    [field: SerializeField, ReadOnly] public Zone Zone { get; private set; }

    [field: SerializeField] public DataTask[] DataTask { get; private set; }

    public void Initialize(Zone zone)
    {
        Zone = zone;

        foreach (var task in DataTask)
        {
            zone.AddTask(task);
        }
    }
}