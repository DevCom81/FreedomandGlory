using UnityEngine;

namespace Fight
{
    public class GameUI : SystemManager
    {
        [field: SerializeField] public BoatPlayerHUD BoatPlayerHUD { get; private set; }
        [field: SerializeField] public BoatEnemyHUD BoatEnemiHUD { get; private set; }
        [field: SerializeField] public EndGameUI EndGameUI { get; private set; }
        [field: SerializeField] public CanonAimUI CanonAimUI { get; private set; }
        [field: SerializeField] public ResourceMissingUI ResourceMissingUI { get; private set; }

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);

            var gameState = gameManager.GameState;

            BoatPlayerHUD.Initialize(gameState.BoatPlayer);
            BoatEnemiHUD.Initialize(gameState.BoatEnnemy);

            EndGameUI.Initialize(gameState.BoatPlayer, gameState.BoatEnnemy);
            CanonAimUI.Initialize(GetManager<SelectionManager>(), GetManager<BoatsManager>());
            
            ResourceMissingUI.Initialize(gameState.BoatPlayer.Zones, GetManager<TimeManager>(), GetManager<CrewsManager>().Crews);
        }
    }
}
