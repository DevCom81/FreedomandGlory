using Managers;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Events;

namespace Tasks
{
    public class EmptyWaterTask : TimerTask
    {
        [SerializeField] private ProgressBar waterProgressBar;
        [SerializeField] private float maxTimer = 10f;
        protected override void Start()
        {
            base.Start();
            OnTaskStopped.AddListener(StopEmptyWater);
            OnTaskCompleted.AddListener(EmptyWaterDone);
        }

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
        private void EmptyWaterDone()
        {
            Debug.Log("Empty Done");
        }
    }
}
