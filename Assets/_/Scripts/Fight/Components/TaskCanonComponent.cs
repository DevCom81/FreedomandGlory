using Fight;
using UnityEngine;

public class TaskCanonComponent : TaskComponent
{
    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.OnTaskCompleted += Fire;
    }

    public void Fire(Task task)
    {
        BoatOponent.DecreaseHitPoints(SystemGameManager.GameData.DammageCanonTask);
        Zone[] zones = BoatOponent.Zones;
        Zone zone = zones[Random.Range(0, zones.Length)];
        zone.Impact(SystemGameManager.GameData.DataIncidents);
    }
}