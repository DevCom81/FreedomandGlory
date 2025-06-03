namespace Fight
{
    public class TasksManagers : SystemManager
    {
        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);
            GameManager.GetManager<TimeManager>().OnTimeUpdated += OnTimeUpdated;
        }

        void OnDisable()
        {
            GameManager.GetManager<TimeManager>().OnTimeUpdated -= OnTimeUpdated;
        }

        private void OnTimeUpdated(float deltaTime)
        {
            foreach (var zone in GameManager.GameState.BoatPlayer.Zones)
            {
                foreach (var task in zone.Tasks)
                {
                    if (task.Started && !task.TaskPerformed())
                    {
                        task.PerformTask(deltaTime);
                        GameManager.GetManager<GameUI>().SetProgressSliderTask(task.Progress);
                    }
                }
            }
        }
    }
}

