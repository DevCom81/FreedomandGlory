using System;
using System.Linq;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Boat
    {
        [field: SerializeField] public float HitPoints { get; private set; }
        [field: SerializeField] public float MaxHitPoints { get; private set; }
        [field: SerializeField] public float FloodPoints { get; private set; }
        [field: SerializeField] public float MaxFloodPoints { get; private set; }
        [field: SerializeField] public Zone[] Zones { get; private set; }
        [field: SerializeField] public Second[] Seconds { get; private set; }

        public Boat(float maxHitPoints, float maxFloodPoints, int quantityZones, int quantitySeconds, DataZone[] dataZone)
        {
            MaxHitPoints = maxHitPoints;
            MaxFloodPoints = maxFloodPoints;

            Zones = dataZone.Select(dz => new Zone(dz)).ToArray();
            Seconds = new Second[quantitySeconds].Select(_ => new Second()).ToArray();
        }

        public void DecreaseHitPoints(float amount)
        {
            HitPoints = Mathf.Clamp(HitPoints - amount, 0, MaxHitPoints);
        }

        public void IncreaseFoolPoints(float amount)
        {
            FloodPoints = Mathf.Clamp(FloodPoints + amount, 0, MaxFloodPoints);
        }
    }
}