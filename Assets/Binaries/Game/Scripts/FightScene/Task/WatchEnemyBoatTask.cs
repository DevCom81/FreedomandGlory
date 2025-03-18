using CameraTransition;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class WatchEnemyBoatTask : Task
    {
        [SerializeField] private CombatCamChange combatCamChange;
        [SerializeField] private Button watchButton;
        [SerializeField] private Button backButton;

        protected override void Start()
        {
            base.Start();
            watchButton.onClick.AddListener(StartWatching);
            backButton.onClick.AddListener(StopWatching);


            DisplayButton(false, watchButton);
            DisplayButton(false, backButton);
            OnTaskInitialized.AddListener(() => DisplayButton(true, watchButton));
            OnTaskStopped.AddListener(() => {
                DisplayButton(false, watchButton);
                DisplayButton(false, backButton);
            });
        }

        private void DisplayButton(bool _state, Button _actionButton)
        {
            _actionButton.gameObject.SetActive(_state);
        }

        private void StartWatching()
        {
            combatCamChange.OnClick(true);
            DisplayButton(false, watchButton);
            DisplayButton(true, backButton);
        }

        private void StopWatching()
        {
            combatCamChange.OnClick(false);
            DisplayButton(true, watchButton);
            DisplayButton(false, backButton);
        }
    }
}
