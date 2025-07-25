using System.Linq;
using UnityEngine;

namespace Fight
{
    public class AiBoatComponent : MonoBehaviour
    {
        [field: SerializeField] public float ShootMinInterval { get; private set; } = 6f;
        [field: SerializeField] public float ShootMaxInterval { get; private set; } = 16f;
        public float ShootTimer { get; private set; }
        private TaskCanonComponent[] _taskCanons;
        
        public void Initialize(TimeManager timeManager, BoatComponent boatComponent)
        {
            timeManager.TimeUpdated += OnTimeUpdated;
            ShootTimer = GetRandomShootInterval();

            _taskCanons = boatComponent.TaskComponents.Values
                .OfType<TaskCanonComponent>()
                .ToArray();
        }

        private void OnTimeUpdated(float deltaTime)
        {
            ShootTimer -= deltaTime;
            if (ShootTimer <= 0f)
            {
                Shoot();
                ShootTimer = GetRandomShootInterval();
            }
        }

        private void Shoot()
        {
            if (_taskCanons.Length == 0)
                return;
            
            TaskCanonComponent _randomCanon = _taskCanons[Random.Range(0, _taskCanons.Length)];
            _randomCanon.Fire(null);
        }

        public float GetRandomShootInterval()
        {
            return Random.Range(ShootMinInterval, ShootMaxInterval);
        }
    }
}