using UnityEngine;
namespace Fight
{
    public class GameUI : SystemManager
    {
        [field: SerializeField] public BoatHUD BoatPlayerHUD { get; private set; }
        [field: SerializeField] public BoatHUD BoatEnemiHUD { get; private set; }

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);

            BoatPlayerHUD.Initialize(gameManager.GameState.BoatPlayer);
            BoatEnemiHUD.Initialize(gameManager.GameState.BoatEnnemy);
        }

        // public void SetActive(bool isActive)
        // {
        // }

        // public void SetTaskName(string taskName)
        // {
        // }

        // public void SetProgressSliderTask(float value)
        // {
        // }
    }
}
