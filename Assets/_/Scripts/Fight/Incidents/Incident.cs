using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Incident
    {
        public event Action<Incident> IncidentCompleted;
        public event Action<Incident> IntensityChanged;
        public event Action<Incident> IncidentProgressed;
        [field: SerializeField] public int Intensity { get; protected set; } = 1;
        [field: SerializeField] public DataIncident DataIncident { get; private set; }
        public Timer TimerIntensity { get; private set; } = new Timer();
        public Timer TimerEffect { get; private set; } = new Timer();
        public bool Enable { get; private set; } = false;

        public Incident(DataIncident dataIncident)
        {
            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }

            DataIncident = dataIncident;
        }

        public void SetEnable(bool enable)
        {
            if (enable == true)
            {
                Enable = enable;
                TimerIntensity = new Timer();
                TimerEffect = new Timer();
                Intensity = 1;
            }
        }

        public void ProgressIncident(float deltaTime, Boat boat)
        {
            TimerIntensity.Progress(deltaTime);
            TimerEffect.Progress(deltaTime);

            if (TimerEffect.Finished)
            {
                boat.DecreaseHitPoints(DataIncident.ValueDamageHitPoint);
                boat.IncreaseFoolPoints(DataIncident.ValueFlood);
            }

            if (TimerIntensity.Finished)
            {
                SetIntensity(Intensity + DataIncident.StepIntensity);
            }
            
            IncidentProgressed?.Invoke(this);
        }

        public void DecreaseIntensity()
        {
            SetIntensity(Intensity - DataIncident.StepIntensity);
        }

        public void IncreaseIntensity()
        {
            SetIntensity(Intensity + DataIncident.StepIntensity);
        }   

        private void SetIntensity(int intensity)
        {
            var amount = DataIncident.StepIntensity;
            Intensity = Mathf.Clamp(intensity, 0, DataIncident.MaxIntensity);
            IntensityChanged?.Invoke(this);

            if (Intensity <= 0)
            {
                IncidentCompleted?.Invoke(this);
            }
        }
    }
}