namespace Fight
{
    public class GameUI : SystemManager
    {
        public BoatHUD BoatPlayerHUD { get; private set; }
        public BoatHUD BoatEnemiHUD { get; private set; }

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);
            // Connect events with the UI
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
