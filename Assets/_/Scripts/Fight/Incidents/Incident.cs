using System;
using System.Linq;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Incident
    {
        public event Action<Incident> IncidentCompleted;
        public event Action<Incident> IntensityChanged;
        public event Action<Incident> IncidentPerformed;
        [field: SerializeField] public int Intensity { get; protected set; } = 1;
        [field: SerializeField] public DataIncident DataIncident { get; private set; }
        public Zone Zone { get; private set; }
        public Timer TimerIntensity { get; private set; } = new Timer();
        public Timer TimerEffect { get; private set; } = new Timer();
        public bool Enable { get; private set; } = false;

        public Incident(DataIncident dataIncident, Zone zone)
        {
            if (dataIncident == null)
            {
                throw new ArgumentNullException(nameof(dataIncident), "DataIncident cannot be null");
            }
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Zone cannot be null");
            }

            DataIncident = dataIncident;
            Zone = zone;
        }

        public void SetEnable(bool enable)
        {
            if (enable == true)
            {
                Enable = enable;
                TimerIntensity = new Timer();
                TimerEffect = new Timer();
                TimerIntensity.StartTimer(DataIncident.TimeoutIntensity);
                TimerEffect.StartTimer(DataIncident.TimeoutEffect);
                SetIntensity(1);
            }
        }

        public Task EnableIncident()
        {
            SetEnable(true);
            return Zone.OnIncidentEnabled(this);
        }

        public void PerformIncident(float deltaTime, Boat boat)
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
            
            IncidentPerformed?.Invoke(this);
        }

        public void DecreaseIntensity()
        {
            SetIntensity(Intensity - DataIncident.StepIntensity);
        }

        public void IncreaseIntensity()
        {
            SetIntensity(Intensity + DataIncident.StepIntensity);
            
            if (DataIncident.IsSpreading && UnityEngine.Random.value < DataIncident.SpreadingChance)
            {
                TrySpreadIncident();
            }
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
        
        private void TrySpreadIncident()
        {
            foreach (var adjacentZone in Zone.AdjacentZones)
            {
                var newIncident = adjacentZone.Incidents
                    .Where(i => i.IsTheSameIncidentType(this) && !i.Enable)
                    .OrderBy(i => UnityEngine.Random.value)
                    .FirstOrDefault();
                
                if (newIncident == null)
                {
                    continue;
                }

                newIncident.EnableIncident();
                return;
            }
        }

        public bool IsTheSameIncidentType(Incident otherIncident)
        {
            return DataIncident == otherIncident.DataIncident;
        }
    }
}