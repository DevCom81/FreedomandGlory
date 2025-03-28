using CameraTransition;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class WatchEnemyBoatTask : Task
    {
        #region Fields

        [SerializeField] private CombatCameraManager combatCamChange;
        [SerializeField] private Button watchButton;
        [SerializeField] private Button backButton;

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            combatCamChange = CombatCameraManager.Instance;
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

        #endregion

        #region Action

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

        #endregion

        #endregion
    }
}
