using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Task
    {
        public event Action TaskCompleted;
        public event Action TaskAborted;
        public event Action TaskProgressed;
        public event Action TaskEnabled; 
        public event Action TaskDisabled; 
        public event Action TaskStartFailed;
        [field: SerializeField, ReadOnly] public TaskData DataTask { get; private set; }
        [field: SerializeField, ReadOnly] public Second Second { get; private set; }
        [field: SerializeField, ReadOnly] public bool Enabled { get; private set; } = true;
        public Timer TimerTask { get; private set; } = new Timer();
        [field: NonSerialized] public Incident Incident { get; private set; }
        [field: NonSerialized] public Boat Boat { get; private set; }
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
                TaskStartFailed?.Invoke();
            }
        }

        public void AbortTask()
        {
            if (TimerTask.Started)
            {
                TimerTask.CancelTimer();
                TaskAborted?.Invoke();
            }
        }

        public bool CanPerformTask(Second second)
        {
            return Enabled
                   && second != null
                   && (!Requirement || Requirement == second.Resource)
                   && (!Loot || Boat.GetResourceAmount(Loot) > 0);
        }

        public bool TaskPerformed()
        {
            return TimerTask.Completed;
        }

        public string GetCannotPerformReason(Second second)
        {
            if (!Enabled) return "Task disabled";
            if (second == null) return "Second null";
            if (Requirement && Requirement != second.Resource) return "Requirement not held";
            if (Loot && Boat.GetResourceAmount(Loot) <= 0) return "No loot available";
            return "Unknown";
        }

        public virtual void ProgressTask(float deltaTime)
        {
            if (!Started || TimerTask.Completed)
                return;

            if (!CanPerformTask(Second))
            {
                TaskStartFailed?.Invoke();
                return;
            }

            TimerTask.Progress(deltaTime * Second.Data.GetTaskEfficiency(DataTask));
            TaskProgressed?.Invoke();

            if (TaskPerformed())
            {
                if (Loot && Boat.TryConsumeResource(Loot, 1))
                    Second.SetResource(Loot);

                if (DataTask.Requirement)
                    Second.UseResource();

                if (Incident != null)
                    Incident.DecreaseIntensity();

                TaskCompleted?.Invoke();
            }
        }

        public void SetEnable(bool enable)
        {
            if (Enabled == enable)
                return;

            Enabled = enable;

            if (enable)
                TaskEnabled?.Invoke();
            else
                TaskDisabled?.Invoke();
        }
    }
}