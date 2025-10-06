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
        public event Action<Resource, int> ResourceAdded;
        public event Action<Resource, int> ResourceConsumed;
        [field: SerializeField] public BoundedValue HitPoints { get; private set; }
        [field: SerializeField] public BoundedValue FloodPoints { get; private set; }
        [SerializeField] private SerializableDictionary<Resource, BoundedValue> _resourceStorage = new();
        [field: SerializeField] public Zone[] Zones { get; private set; }
        [field: SerializeField] public Second[] Seconds { get; private set; }
        public BoatData DataBoat { get; private set; }

        public Task[] Tasks => Zones.SelectMany(z => z.Tasks).ToArray();
        public Incident[] Incidents => Zones.SelectMany(z => z.Incidents).Where(t => t.Enable).ToArray();

        public Boat(SecondData[] dataSeconds, BoatData dataBoat)
        {
            HitPoints = new BoundedValue(0, dataBoat.MaxHitPoints, dataBoat.MaxHitPoints);
            FloodPoints = new BoundedValue(0, dataBoat.MaxFloodPoints);

            DataBoat = dataBoat;
            Zones = DataBoat.DataZones.Select(dz => new Zone(dz, this)).ToArray();
            Seconds = dataSeconds.Select(data => new Second(data)).ToArray();

            foreach (var resource in DataBoat.ResourceStorage)
            {
                _resourceStorage[resource.Key] = new BoundedValue(0, resource.Value.MaxValue, resource.Value.BaseValue);
            }

            foreach (var zone in Zones)
            {
                foreach (var adjacentZoneData in zone.DataZone.AdjacentZoneDatas)
                {
                    var adjacentZone = Zones.FirstOrDefault(z => z.DataZone == adjacentZoneData);
                    if (adjacentZone != null)
                        zone.AddAdjacentZone(adjacentZone);
                }
            }
        }

        public int GetResourceAmount(Resource resource)
        {
            if (_resourceStorage.TryGetValue(resource, out var boundedValue))
            {
                return (int)boundedValue.Value;
            }

            return 0;
        }

        public bool TryConsumeResource(Resource resource, int amount)
        {
            if (!_resourceStorage.TryGetValue(resource, out var boundedValue))
            {
                return false;
            }

            if (boundedValue.Value < amount)
            {
                return false;
            }

            boundedValue.DecreaseValue(amount);
            ResourceConsumed?.Invoke(resource, amount);
            return true;
        }

        public void AddResource(Resource resource, int amount)
        {
            if (!_resourceStorage.TryGetValue(resource, out var boundedValue))
            {
                return;
            }

            boundedValue.IncreaseValue(amount);
            ResourceAdded?.Invoke(resource, amount);
        }

        public void DecreaseHitPoints(float amount)
        {
            HitPoints.DecreaseValue(amount);
            HitPointsChanged?.Invoke(amount);
        }

        public void IncreaseFoolPoints(float amount)
        {
            FloodPoints.IncreaseValue(amount);
            FloodPointsChanged?.Invoke(amount);
        }
        
        public int GetIncidentAmount(IncidentData incidentData)
        {
            int amount = 0;
            foreach (Zone zone in Zones)
            {
                amount += zone.GetIncidentAmount(incidentData);
            }
            return amount;
        }
    }
}