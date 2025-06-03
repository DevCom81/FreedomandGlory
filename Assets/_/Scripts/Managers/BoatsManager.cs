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
            ZonesPlayer[i].Initialize(boat.Zones[i], boat.Seconds[0]);
        }
    }
}