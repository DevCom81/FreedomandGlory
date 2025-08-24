using Fight;
using UnityEngine;

public class BoatsManager : SystemManager
{
    public BoatComponent[] BoatComponents => new[] { BoatComponentPlayer, BoatComponentEnemy };
    [field: SerializeField] public BoatComponent BoatComponentPlayer { get; private set; }
    [field: SerializeField] public BoatComponent BoatComponentEnemy { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);
        foreach (var boatComponent in BoatComponents)
        {
            boatComponent.Initialize();
            if (boatComponent.AiBoatComponent)
            {
                boatComponent.AiBoatComponent.Initialize(GameManager.GetManager<TimeManager>(), boatComponent);
            }
        }

        Boat playerBoat = gameManager.GameState.BoatPlayer;
        Boat enemyBoat = gameManager.GameState.BoatEnnemy;

        for (int i = 0; i < playerBoat.Zones.Length; i++)
        {
            BoatComponentPlayer.ZoneComponents[i].Initialize(playerBoat.Zones[i], playerBoat.Seconds[0], gameManager, GameManager.GameState.BoatEnnemy);
        }

        for (int i = 0; i < enemyBoat.Zones.Length; i++)
        {
            BoatComponentEnemy.ZoneComponents[i].Initialize(enemyBoat.Zones[i], enemyBoat.Seconds[0], gameManager, GameManager.GameState.BoatPlayer);
        }

        GameManager.GetManager<TimeManager>().TimeUpdated += OnTimeUpdated;
    }

    void OnDisable()
    {
        GameManager.GetManager<TimeManager>().TimeUpdated -= OnTimeUpdated;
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