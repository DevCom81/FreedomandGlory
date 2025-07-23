using System.Linq;
using UnityEngine;
namespace Fight
{
    public class GameUI : SystemManager
    {
        [field: SerializeField] public BoatHUD BoatPlayerHUD { get; private set; }
        [field: SerializeField] public BoatHUD BoatEnemiHUD { get; private set; }
        [field: SerializeField] public EndGameUI EndGameUI { get; private set; }
        [field: SerializeField] public CanonAimUI CanonAimUI { get; private set; }
        [field: SerializeField] public ResourceMissingUI ResourceMissingUI { get; private set; }

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);

            var gameState = gameManager.GameState;
            var gameData = gameManager.GameData;

            BoatPlayerHUD.Initialize(gameState.BoatPlayer, gameData.DataBoatPlayer.Resources);
            BoatEnemiHUD.Initialize(gameState.BoatEnnemy, gameData.DataBoatEnnemy.Resources);

            EndGameUI.Initialize(gameState.BoatPlayer, gameState.BoatEnnemy);
            CanonAimUI.Initialize(gameManager.GetManager<SelectionManager>(), gameManager.GetManager<BoatsManager>());
            ResourceMissingUI.Initialize(gameState.BoatPlayer.Zones, gameManager.GetManager<TimeManager>());
        }
    }
}
