using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Incident
    {
        public event Action<Incident> IncidentCompleted;
        public event Action<Incident> IntensityChanged;
        public event Action<Incident> IncidentEnabled;
        public event Action<Incident> IncidentTrySpread;
        public event Action<Incident> IncidentProgressed;
        [field: SerializeField] public int Intensity { get; protected set; } = 1;
        [field: SerializeField] public IncidentData DataIncident { get; private set; }
        public Timer TimerIntensity { get; private set; } = new Timer();
        public Timer TimerEffect { get; private set; } = new Timer();
        public bool Enable { get; private set; } = false;

        public Incident(IncidentData dataIncident)
        {
            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }

            DataIncident = dataIncident;
        }

        public void SetEnable(bool enable)
        {
            Enable = enable;
            if (enable)
            {
                TimerIntensity.StartTimer(DataIncident.TimeoutIntensity);
                TimerEffect.StartTimer(DataIncident.TimeoutEffect);
                SetIntensity(1);
            }
        }

        public void EnableIncident()
        {
            SetEnable(true);
            IncidentEnabled?.Invoke(this);
        }

        public void ProgressIncident(float deltaTime, Boat boat)
        {
            TimerIntensity.Progress(deltaTime);
            TimerEffect.Progress(deltaTime);

            if (TimerEffect.Finished)
            {
                boat.DecreaseHitPoints(DataIncident.ValueDamageHitPoint);
                boat.IncreaseFoolPoints(DataIncident.ValueFlood);
                TimerEffect.StartTimer(DataIncident.TimeoutEffect);
            }

            if (TimerIntensity.Finished)
            {
                IncreaseIntensity();
                TimerIntensity.StartTimer(DataIncident.TimeoutIntensity);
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
            
            if (DataIncident.CanSpread && UnityEngine.Random.value < DataIncident.SpreadingChance)
            {
                IncidentTrySpread?.Invoke(this);
            }
        }

        private void SetIntensity(int intensity)
        {
            var amount = DataIncident.StepIntensity;
            Intensity = Mathf.Clamp(intensity, 0, DataIncident.MaxIntensity);
            IntensityChanged?.Invoke(this);

            if (Intensity <= 0)
            {
                SetEnable(false);
                IncidentCompleted?.Invoke(this);
            }
        }

        public bool IsTheSameIncidentType(Incident otherIncident)
        {
            return DataIncident == otherIncident.DataIncident;
        }
    }
}