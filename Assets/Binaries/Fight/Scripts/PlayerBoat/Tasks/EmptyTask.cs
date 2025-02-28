using interactable;
using Managers;
using System.Collections;
using System.Collections.Generic;
using Tools;
using UI;
using UnityEngine;
using UnityEngine.Events;

namespace Tools
{
    public class EmptyTask : MonoBehaviour, ITaskable
    {
        private UnityEvent emptyWaterEvent = new UnityEvent();
        [SerializeField] private CoroutinesStates coroutineStates;
        [SerializeField] private ProgressBar progressBar;
        [SerializeField] private float maxTimer = 10f;

        private void Start()
        {
            emptyWaterEvent.AddListener(EmptyWaterDone);
        }
        public void PerformTask(Task task)
        {
            task.Stage = ETaskStage.SETUP;
            task.Timer = maxTimer * progressBar.Progress;
            progressBar.StartProgress(0f, task.Timer);
            StartCoroutine(coroutineStates.EmptyWaterCoroutine(emptyWaterEvent, task));
        }

        public void EmptyWaterDone()
        {
            Debug.Log("Empty Done");
        }
    }
}
