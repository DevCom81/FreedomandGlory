using Fight;
using UnityEngine;

[System.Serializable]
public class GameState
{
    [field: SerializeField] public Boat BoatPlayer { get; private set; }
    [field: SerializeField] public Boat BoatEnnemy { get; private set; }

    public GameState(SystemGameManager _gameManager)
    {
        GameData gameData = _gameManager.GameData;

        BoatPlayer = new Boat(gameData.MaxHitPoints, gameData.MaxFloodPoints, gameData.QuantityZones, gameData.QuantitySeconds, gameData.DataZones);
        BoatEnnemy = new Boat(gameData.MaxHitPoints, gameData.MaxFloodPoints, gameData.QuantityZones, gameData.QuantitySeconds, gameData.DataZones);
    }
}