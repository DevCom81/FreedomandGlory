using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<FireSpawnArea> _fires = new();
        
        public override void Setup()
        {
            _fires.ForEach(f => f.FireObject.SetActive(false));
            
            foreach (var fire in _fires)
            {
                fire.FireObject.transform.localPosition = fire.LocalPosition + Utils.GetRandomPointInRadius(fire.SpawnRadius);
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

        

        [Serializable]
        private struct FireSpawnArea
        {
            public GameObject FireObject;
            public Vector3 LocalPosition;
            public float SpawnRadius;
        }
    }
}
