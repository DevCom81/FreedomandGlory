using Fight;
using UnityEngine;

public class BoatsManager : SystemManager
{
    [field: SerializeField] public ZoneComponent[] ZonesPlayer { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        Boat boat = gameManager.GameState.BoatPlayer;

        for (int i = 0; i < boat.Zones.Length; i++)
        {
            ZonesPlayer[i].Initialize(boat.Zones[i], boat.Seconds[0], gameManager.GetManager<GameUI>(), gameManager, GameManager.GameState.BoatEnnemy);
        }
        GameManager.GetManager<TimeManager>().OnTimeUpdated += OnTimeUpdated;
    }

    void OnDisable()
    {
        GameManager.GetManager<TimeManager>().OnTimeUpdated -= OnTimeUpdated;
    }

    private void OnTimeUpdated(float deltaTime)
    {
        foreach (var zone in GameManager.GameState.BoatPlayer.Zones)
        {
            foreach (var task in zone.Tasks)
            {
                if (task.Started && !task.TaskPerformed())
                {
                    task.PerformTask(deltaTime);
                    // GameManager.GetManager<GameUI>().SetProgressSliderTask(task.Progress);
                }
            }
        }
    }
}