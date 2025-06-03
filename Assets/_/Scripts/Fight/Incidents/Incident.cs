using System;
using NUnit.Framework.Constraints;
using UnityEngine;

namespace Fight
{
    public enum EIncidentType
    {
        Fire,
        Hole
    }

    [Serializable]
    public class Incident : Task
    {
        public event Action<Incident> OnStepIncidentCompleted;
        public event Action<Incident> OnIncidentCompleted;
        public event Action<Incident> OnIntensityChanged;
        [field: SerializeField] public int Intensity { get; protected set; }
        [field: SerializeField] public DataIncident DataIncident { get; private set; }
        [field: SerializeField] public float ProgressIncident { get; protected set; }
        public float TimeoutIncident => DataIncident.TimeoutEffect;

        public Incident(DataTask dataTask, DataIncident dataIncident) : base(dataTask)
        {
            if (dataTask == null)
            {
                throw new ArgumentNullException(nameof(dataTask), "DataTask cannot be null");
            }

            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }

            DataIncident = dataIncident;
            ProgressIncident = 0f;
        }
        
        public void PerformIncident(float deltaTime, Boat boat)
        {
            ProgressIncident = Mathf.Clamp(ProgressIncident + deltaTime, 0, TimeoutIncident);

            if (ProgressIncident >= TimeoutIncident)
            {
                ProgressIncident = 0f;

                boat.DecreaseHitPoints(DataIncident.ValueDamageHitPoint);
                boat.IncreaseFoolPoints(DataIncident.ValueFlood);
            }
        }

        public override void PerformTask(float deltaTime)
        {
            base.PerformTask(deltaTime);

            if (TaskPerformed())
            {
                Intensity = Mathf.Clamp(Intensity - DataIncident.StepIntensity, 0, DataIncident.MaxIntensity);
                OnIntensityChanged?.Invoke(this);

                if (Intensity > 0)
                {
                    OnStepIncidentCompleted?.Invoke(this);
                }
                else
                {
                    OnIncidentCompleted?.Invoke(this);
                }
            }
        }
    }
}