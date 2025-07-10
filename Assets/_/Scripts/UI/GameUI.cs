using TMPro;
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

            BoatPlayerHUD.Initialize(gameManager.GameState.BoatPlayer);
            BoatEnemiHUD.Initialize(gameManager.GameState.BoatEnnemy);
            EndGameUI.Initialize(gameManager.GameState.BoatPlayer, gameManager.GameState.BoatEnnemy);
            CanonAimUI.Initialize(gameManager.GetManager<SelectionManager>(), gameManager.GetManager<BoatsManager>());
            ResourceMissingUI.Initialize(gameManager.GameState.BoatPlayer.Zones, gameManager.GetManager<TimeManager>());
        }
    }
}
