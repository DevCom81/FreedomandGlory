using System;
using System.Linq;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Boat
    {
        public event Action<float> HitPointsChanged;
        public event Action<float> FloodPointsChanged;
        [field: SerializeField] public float HitPoints { get; private set; }
        [field: SerializeField] public float MaxHitPoints { get; private set; }
        [field: SerializeField] public float FloodPoints { get; private set; }
        [field: SerializeField] public float MaxFloodPoints { get; private set; }
        [field: SerializeField] public Zone[] Zones { get; private set; }
        [field: SerializeField] public Second[] Seconds { get; private set; }

        public Task[] Tasks => Zones.SelectMany(z => z.Tasks).ToArray();
        public Incident[] Incidents => Zones.SelectMany(z => z.Incidents).Where(t => t.Enable).ToArray();

        public Boat(float maxHitPoints, float maxFloodPoints, DataSecond[] dataSeconds, DataZone[] dataZone)
        {
            MaxHitPoints = maxHitPoints;
            MaxFloodPoints = maxFloodPoints;
            HitPoints = maxHitPoints;
            FloodPoints = 0;

            Zones = dataZone.Select(dz => new Zone(dz)).ToArray();
            Seconds = dataSeconds.Select(data => new Second(data)).ToArray();
        }

        public void DecreaseHitPoints(float amount)
        {
            HitPoints = Mathf.Clamp(HitPoints - amount, 0, MaxHitPoints);
            HitPointsChanged?.Invoke(amount);
        }

        public void IncreaseFoolPoints(float amount)
        {
            FloodPoints = Mathf.Clamp(FloodPoints + amount, 0, MaxFloodPoints);
            FloodPointsChanged?.Invoke(amount);
        }
    }
}