using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Tasks
{
    public class TimerTask : Task
    {
        #region Fields

        [SerializeField] protected float defaultTimer = 3f;
        protected float timer;

        protected Coroutine animationCoroutine;

        #endregion

        #region Properties

        public float Timer { get => timer; set => timer = value; }

        #endregion

        #region Events

        protected UnityEvent OnTaskStopped = new UnityEvent();

        #endregion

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

        protected virtual void StopTask()
        {
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
                animationCoroutine = null;
                OnTaskStopped?.Invoke();
            }
        }

        protected virtual IEnumerator AnimationTask()
        {
            InitializeTask();
            OnTaskInitialized?.Invoke();

            yield return new WaitForSeconds(timer);

            TaskCompleted();
            OnTaskCompleted?.Invoke();
        }
    }
}
