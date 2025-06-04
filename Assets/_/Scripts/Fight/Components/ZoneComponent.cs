using Fight;
using NaughtyAttributes;
using UnityEngine;

public class ZoneComponent : MonoBehaviour
{
    [field: SerializeField, ReadOnly] public Zone Zone { get; private set; }
    [field: SerializeField] public TaskComponent[] TaskComponent { get; private set; }

    public void Initialize(Zone zone, Second second, GameUI gameUI, SystemGameManager gameManager, Boat boat)
    {
        Zone = zone;

        foreach (var taskComponent in TaskComponent)
        {
            taskComponent.Initialize(Zone.AddTask(taskComponent.DataTask), second, gameUI, gameManager, boat);
        }
    }
}