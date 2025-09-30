using UnityEngine;

[System.Serializable]
public class GameState
{
    [field: SerializeField] public Fight.Boat BoatPlayer { get; private set; }
    [field: SerializeField] public Fight.Boat BoatEnnemy { get; private set; }

    public GameState(SystemGameManager _gameManager)
    {
        GameData gameData = _gameManager.GameData;

        BoatPlayer = new Fight.Boat(gameData.DataSeconds, gameData.DataBoatPlayer);
        BoatEnnemy = new Fight.Boat(gameData.DataSeconds, gameData.DataBoatEnnemy);
    }
}