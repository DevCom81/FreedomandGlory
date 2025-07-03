using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Task
    {
        public event Action<Task> OnTaskCompleted;
        public event Action<Task> OnTaskAborted;
        public event Action<Task> OnTaskProgressed;
        [field: SerializeField, ReadOnly] public DataTask DataTask { get; private set; }
        [field: SerializeField, ReadOnly] public Second Second { get; private set; }
        public Timer TimerTask { get; private set; } = new Timer();
        public Incident Incident { get; private set; }
        public Boat Boat { get; private set; }
        public float Progress => TimerTask.TimeLeft;
        public bool Started => TimerTask.Started;
        public string Name => DataTask.Name;
        public Resource Requirement => DataTask.Requirement;
        public Resource Loot => DataTask.Loot;

        public Task(DataTask dataTask, Incident incident = null, Boat boat = null)
        {
            if (dataTask == null)
            {
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");
            }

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
                throw new InvalidOperationException("Cannot start task: Requirement not met or Second is null.");
            }
        }
        
        public void AbortTask()
        {
            if (TimerTask.Started)
            {
                TimerTask.CancelTimer();
                OnTaskAborted?.Invoke(this);
            }
        }

        public bool CanPerformTask(Second second)
        {
            return second != null && (!Requirement || Requirement == second.Resource) && (!Loot || Boat.GetResourceAmount(Loot) > 0);
        }

        public bool TaskPerformed()
        {
            return TimerTask.Completed;
        }

        public virtual void PerformTask(float deltaTime)
        {
            if (!CanPerformTask(Second))
            {
                throw new InvalidOperationException("Cannot perform task: Requirement not set or Second is null.");
            }
            
            TimerTask.Progress(deltaTime * Second.Data.GetTaskEfficiency(DataTask));
            OnTaskProgressed?.Invoke(this);

            if (TaskPerformed())
            {
                if (Loot && Boat.TryConsumeResource(Loot, 1))
                {
                    Second.SetResource(Loot);
                }
                if (DataTask.Requirement) Second.UseResource();
                if(Incident != null) Incident.DecreaseIntensity();
                OnTaskCompleted?.Invoke(this);
            }
        }
    }
}