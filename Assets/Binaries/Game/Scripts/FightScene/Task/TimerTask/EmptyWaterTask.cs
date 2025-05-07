using UI;
using UnityEngine;

namespace Tasks
{
    public class EmptyWaterTask : TimerTask
    {
        #region Fields

        [SerializeField] private ProgressBar waterProgressBar;
        [SerializeField] private float maxTimer = 10f;

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            OnTaskStopped.AddListener(StopEmptyWater);
            OnTaskCompleted.AddListener(EmptyWaterDone);
        }

        #endregion

        #region Progress Task

        protected override void InitializeTask()
        {
            base.InitializeTask();
            timer = maxTimer * waterProgressBar.Progress;
            waterProgressBar.StartProgress(0f, timer);
        }

        private void StopEmptyWater()
        {
            waterProgressBar.StopProgress();
        }

        protected override void CanPerformTask()
        {
            canPerformTask = waterProgressBar.Progress > 0f;
        }

        #endregion

        #region State

        private void EmptyWaterDone()
        {
            //Debug.Log("Empty Done");
        }

        #endregion

        #endregion
    }
}
