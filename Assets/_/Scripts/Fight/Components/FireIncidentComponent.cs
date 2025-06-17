using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<FlameArea> _fires = new();
        
        public override void Setup()
        {
            _fires.ForEach(f => f.Flame.SetActive(false));
            
            foreach (var fire in _fires)
            {
                fire.Flame.transform.localPosition = fire.Position + Utils.GetRandomPointInRadius(fire.Radius);
            }
        }
        
        protected override void SetIncidentIntensityStep(int intensity)
        {
            for (int i = 0; i < _fires.Count; i++)
            {
                _fires[i].Flame.SetActive(i < intensity);
            }
        }

        private void OnDrawGizmos()
        {
            foreach (var fire in _fires)
            {
                if (fire.Flame != null)
                {
                    Gizmos.color = Color.red;
                    var pos = transform.TransformPoint(fire.Position);
                    DrawWireCircle(pos, fire.Radius);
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
        private struct FlameArea
        {
            public GameObject Flame;
            public Vector3 Position => Flame.transform.localPosition;
            public float Radius;
        }
    }
}
