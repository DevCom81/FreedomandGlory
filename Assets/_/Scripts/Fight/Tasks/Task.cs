using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Task
    {
        public event Action<Task> TaskCompleted;
        public event Action<Task> TaskAborted;
        public event Action<Task> TaskProgressed;
        public event Action<Task> TaskEnabled; 
        public event Action<Task> TaskDisabled; 
        public event Action<Task> TaskStartFailed;
        [field: SerializeField, ReadOnly] public TaskData DataTask { get; private set; }
        [field: SerializeField, ReadOnly] public Second Second { get; private set; }
        [field: SerializeField, ReadOnly] public bool Enabled { get; private set; } = true;
        public Timer TimerTask { get; private set; } = new Timer();
        public Incident Incident { get; private set; }
        public Boat Boat { get; private set; }
        public float Progress => TimerTask.TimeLeft;
        public bool Started => TimerTask.Started;
        public string Name => DataTask.Name;
        public Resource Requirement => DataTask.Requirement;
        public Resource Loot => DataTask.Loot;

        public Task(TaskData dataTask, Boat boat, Incident incident = null)
        {
            if (dataTask == null)
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");

            DataTask = dataTask;
            Incident = incident;
            Boat = boat;
        }

        public void StartTask(Second second)
        {
            if (CanPerformTask(second))
            {
                Second = second;
                TimerTask.StartTimer(DataTask.Duration);
            }
            else
            {
                TaskStartFailed?.Invoke(this);
            }
        }

        public void AbortTask()
        {
            if (TimerTask.Started)
            {
                TimerTask.CancelTimer();
                TaskAborted?.Invoke(this);
            }
        }

        public bool CanPerformTask(Second second)
        {
            return Enabled && second != null && (!Requirement || Requirement == second.Resource) && (!Loot || Boat.GetResourceAmount(Loot) > 0);
        }

        public bool TaskPerformed()
        {
            return TimerTask.Completed;
        }

        public virtual void ProgressTask(float deltaTime)
        {
            if (!CanPerformTask(Second))
                throw new InvalidOperationException("Cannot perform task: Requirement not set or Second is null.");

            TimerTask.Progress(deltaTime * Second.Data.GetTaskEfficiency(DataTask));
            TaskProgressed?.Invoke(this);

            if (TaskPerformed())
            {
                if (Loot && Boat.TryConsumeResource(Loot, 1)) Second.SetResource(Loot);
                if (DataTask.Requirement) Second.UseResource();
                if (Incident != null) Incident.DecreaseIntensity();

                TaskCompleted?.Invoke(this);
            }
        }

        public void SetEnable(bool enable)
        {
            if (enable)
            {
                if (Enabled)
                {
                    return;
                }
                Enabled = true;
                TaskEnabled?.Invoke(this);
            }
            else
            {
                if (!Enabled)
                {
                    return;
                }
                Enabled = false;
                TaskDisabled?.Invoke(this);
            }
        }
    }
}