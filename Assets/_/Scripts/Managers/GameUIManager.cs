using UnityEngine;

namespace Fight
{
    public class GameUIManager : SystemManager
    {
        [SerializeField] private GameUI _gameUIPrefab;
        
        public GameUI GameUI { get; private set; }
        
        public override void Initialize(SystemGameManager gameManager)
        {
            GameUI = Instantiate(_gameUIPrefab);
            GameUI.Initialize(gameManager);
        }
    }
}