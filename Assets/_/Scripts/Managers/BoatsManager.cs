using Fight;
using UnityEngine;

public class BoatsManager : SystemManager
{
    [field: SerializeField] public ZoneComponent[] ZonesPlayer { get; private set; }
    [field: SerializeField] public ZoneComponent[] ZonesEnemy { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        Boat playerBoat = gameManager.GameState.BoatPlayer;
        Boat enemyBoat = gameManager.GameState.BoatEnnemy;

        for (int i = 0; i < playerBoat.Zones.Length; i++)
        {
            ZonesPlayer[i].Initialize(playerBoat.Zones[i], playerBoat.Seconds[0], gameManager, GameManager.GameState.BoatEnnemy);
        }

        for (int i = 0; i < enemyBoat.Zones.Length; i++)
        {
            ZonesEnemy[i].Initialize(enemyBoat.Zones[i], enemyBoat.Seconds[0], gameManager, GameManager.GameState.BoatPlayer);
        }

        GameManager.GetManager<TimeManager>().OnTimeUpdated += OnTimeUpdated;
    }

    void OnDisable()
    {
        GameManager.GetManager<TimeManager>().OnTimeUpdated -= OnTimeUpdated;
    }

    private void OnTimeUpdated(float deltaTime)
    {
        foreach (var boat in new[] { GameManager.GameState.BoatPlayer, GameManager.GameState.BoatEnnemy })
        {
            foreach (var zone in boat.Zones)
            {
                foreach (var task in zone.Tasks)
                {
                    if (task.Started && !task.TaskPerformed())
                    {
                        task.ProgressTask(deltaTime);
                    }
                }

                foreach (var incident in zone.Incidents)
                {
                    if (incident.Enable)
                    {
                        incident.ProgressIncident(deltaTime, boat);
                    }
                }
            }
        }
    }
}