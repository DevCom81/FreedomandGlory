using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Incident
    {
        public event Action IncidentCompleted;
        public event Action IntensityChanged;
        public event Action IncidentEnabled;
        public event Action IncidentTrySpread;
        public event Action IncidentProgressed;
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
                // Réinitialiser les timers à 0 et les redémarrer pour le nouvel incident
                TimerIntensity.CancelTimer();
                TimerEffect.CancelTimer();
                TimerIntensity.StartTimer(DataIncident.TimeoutIntensity);
                TimerEffect.StartTimer(DataIncident.TimeoutEffect);
                SetIntensity(1);
            }
            else
            {
                // Annuler les timers quand l'incident est désactivé (réparé)
                // Cela garantit que le timer sera réinitialisé à 0 pour le prochain incident
                TimerIntensity.CancelTimer();
                TimerEffect.CancelTimer();
            }
        }

        public void EnableIncident()
        {
            SetEnable(true);
            IncidentEnabled?.Invoke();
        }

        public void ProgressIncident(float deltaTime, Boat boat)
        {
            // Ne progresser les timers que si l'incident est activé
            // (sécurité supplémentaire, même si BoatsManager vérifie déjà Enable)
            if (!Enable)
                return;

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
            
            IncidentProgressed?.Invoke();
        }

        public void DecreaseIntensity()
        {
            if(DataIncident)
                SetIntensity(Intensity - DataIncident.StepIntensity);
        }

        public void IncreaseIntensity()
        {
            SetIntensity(Intensity + DataIncident.StepIntensity);
            
            if (DataIncident.CanSpread && UnityEngine.Random.value < DataIncident.SpreadingChance)
            {
                IncidentTrySpread?.Invoke();
            }
        }

        private void SetIntensity(int intensity)
        {
            var amount = DataIncident.StepIntensity;
            Intensity = Mathf.Clamp(intensity, 0, DataIncident.MaxIntensity);
            IntensityChanged?.Invoke();

            if (Intensity <= 0)
            {
                SetEnable(false);
                IncidentCompleted?.Invoke();
            }
        }

        public bool IsTheSameIncidentType(Incident otherIncident)
        {
            return DataIncident == otherIncident.DataIncident;
        }
    }
}