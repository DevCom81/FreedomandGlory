using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Events;

namespace Tasks
{
    public class TimerTask : Task
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] protected ProgressTask progressTask;
        [SerializeField] protected float defaultTimer = 3f;
        protected float timer;

        protected Coroutine animationCoroutine;

        #endregion

        #region Properties

        public float Timer { get => timer; set => timer = value; }

        #endregion

        #region Events

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();

            if(progressTask == null)
            {
                progressTask = GetComponentInChildren<ProgressTask>();
            }
        }

        #endregion

        #region Task

        protected override void InitializeTask()
        {
            base.InitializeTask();

            timer = defaultTimer / crewMember.GetTaskBonus(role);
        }

        protected override void PerformTask()
        {
            animationCoroutine = StartCoroutine(AnimationTask());
        }

        protected override void TaskCompleted()
        {
            base.TaskCompleted();
            animationCoroutine = null;
        }

        protected override void StopTask()
        {
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
                animationCoroutine = null;
                scriptableCharacter.playerLogo.ProgressTask?.StopProgressTask();
                OnTaskStopped?.Invoke();
            }
        }

        protected virtual IEnumerator AnimationTask()
        {
            InitializeTask();
            OnTaskInitialized?.Invoke();

            scriptableCharacter.playerLogo.ProgressTask?.StartProgressTask(timer);

            yield return new WaitForSeconds(timer);

            TaskCompleted();
            OnTaskCompleted?.Invoke();
        }

        #endregion

        #endregion
    }
}
