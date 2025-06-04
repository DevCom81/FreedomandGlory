using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Task
    {
        public event Action<Task> OnTaskCompleted;
        public event Action<Task> OnTaskProgressed;
        [field: SerializeField, ReadOnly] public DataTask DataTask { get; private set; }
        [field: SerializeField, ReadOnly] public float Progress { get; private set; }
        [field: SerializeField, ReadOnly] public Second Second { get; private set; }
        [field: SerializeField, ReadOnly] public bool Started { get; private set; } = false;
        public string Name => DataTask.Name;
        public Resource Requirement => DataTask.Requirement;
        public float Duration => DataTask.Duration;

        public Task(DataTask dataTask)
        {
            if (dataTask == null)
            {
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");
            }

            DataTask = dataTask;
            Progress = 0f;
        }

        public void StartTask(Second second)
        {
            if (CanPerformTask(second))
            {
                Second = second;
                Progress = 0f;
                Started = true;
            }
            else
            {
                throw new InvalidOperationException("Cannot start task: Requirement not met or Second is null.");
            }
        }

        public bool CanPerformTask(Second second)
        {
            return second != null && (!Requirement || Requirement == second.Resource);
        }

        public bool TaskPerformed()
        {
            return Progress >= Duration;
        }

        public virtual void PerformTask(float deltaTime)
        {
            if (!CanPerformTask(Second))
            {
                throw new InvalidOperationException("Cannot perform task: Requirement not set or Second is null.");
            }

            Progress = Mathf.Clamp(Progress + deltaTime, 0, Duration);
            OnTaskProgressed?.Invoke(this);

            if (TaskPerformed())
            {
                if (DataTask.Loot) Second.SetResource(DataTask.Loot);
                if (DataTask.Requirement) Second.UseResource();

                OnTaskCompleted?.Invoke(this);
            }
        }
    }
}