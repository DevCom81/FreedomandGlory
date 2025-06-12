using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<FireSpawnData> _fires = new();
        
        public override void Setup()
        {
            _fires.ForEach(f => f.FireObject.SetActive(false));
            
            foreach (var fire in _fires)
            {
                fire.FireObject.transform.localPosition = fire.LocalPosition + GetRandomPointInRadius(fire.SpawnRadius);
            }
        }
        
        protected override void SetIncidentIntensityStep(int intensity)
        {
            for (int i = 0; i < _fires.Count; i++)
            {
                _fires[i].FireObject.SetActive(i < intensity);
            }
        }

        private void OnDrawGizmos()
        {
            foreach (var fire in _fires)
            {
                if (fire.FireObject != null)
                {
                    Gizmos.color = Color.red;
                    var pos = transform.TransformPoint(fire.LocalPosition);
                    DrawWireCircle(pos, fire.SpawnRadius);
                }
            }
        }

        private void DrawWireCircle(Vector3 center, float radius, int segments = 32)
        {
            float angleStep = 360f / segments;
            Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * angleStep * Mathf.Deg2Rad;
                Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                Gizmos.DrawLine(prevPoint, nextPoint);
                prevPoint = nextPoint;
            }
        }

        private Vector3 GetRandomPointInRadius(float radius)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Mathf.Sqrt(Random.Range(0f, 1f)) * radius;
            float x = Mathf.Cos(angle) * distance;
            float z = Mathf.Sin(angle) * distance;
            return new Vector3(x, 0f, z);
        }

        [Serializable]
        private struct FireSpawnData
        {
            public GameObject FireObject;
            public Vector3 LocalPosition;
            public float SpawnRadius;
        }
    }
}
