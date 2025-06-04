using Fight;
using UnityEngine;

public class TaskCanonComponent : TaskComponent
{
    public override void Initialize(Task task, Second second, GameUI gameUI, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameUI, gameManager, boat);
        task.OnTaskCompleted += Fire;
    }

    public void Fire(Task task)
    {
        Zone[] zones = BoatOponent.Zones;
        Zone zone = zones[Random.Range(0, zones.Length)];
        zone.Impact(SystemGameManager.GameData.DataIncidents);
    }
}