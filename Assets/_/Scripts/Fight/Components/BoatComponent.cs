using System.Collections.Generic;
using Fight;
using UnityEngine;

public class BoatComponent : MonoBehaviour
{
    [field: SerializeField] public ZoneComponent[] ZoneComponents { get; private set; }
    public Dictionary<SelectableComponent, TaskComponent> TaskComponents { get; private set; } = new();
    [field: SerializeField] public AiBoatComponent AiBoatComponent { get; private set; }
    
    public void Initialize()
    {
        foreach (var zoneComponent in ZoneComponents)
        {
            foreach (var taskComponent in zoneComponent.TaskComponent)
            {
                TaskComponents.Add(taskComponent.SelectableComponent, taskComponent);
            }
        }
    }
}
