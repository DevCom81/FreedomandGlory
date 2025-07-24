using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<FlameArea> _fires = new();
        
        public override void Initialize(Incident incident)
        {
            base.Initialize(incident);
            for (int i = 0; i < _fires.Count; i++)
            {
                var area = _fires[i];
                area.Flame.SetActive(false);
                area.Position = Vector3.one;
                area.Position = area.Flame.transform.localPosition;
            }
        }

        public override void Activate()
        {
            foreach (var fire in _fires)
            {
                fire.Flame.transform.localPosition = fire.Position + Utils.GetRandomPointInRadius(fire.Radius);
            }
            TaskFixComponent.Task.SetEnable(true);
            TaskFixComponent.gameObject.SetActive(true);
        }
        
        public override void Deactivate()
        {
            TaskFixComponent.Task.SetEnable(false);
            TaskFixComponent.gameObject.SetActive(false);
        }
        
        public override void SetIncidentIntensityStep(int intensity)
        {
            for (int i = 0; i < _fires.Count; i++)
            {
                var flameArea = _fires[i];
                bool newActive = i < intensity;

                if (!flameArea.Flame.activeSelf && newActive)
                {
                    flameArea.Flame.transform.localPosition = flameArea.Position + Utils.GetRandomPointInRadius(flameArea.Radius);
                }
                
                flameArea.Flame.SetActive(newActive);
            }
        }

        private void OnDrawGizmos()
        {
            foreach (var fire in _fires)
            {
                if (fire.Flame != null)
                {
                    Gizmos.color = Color.red;
                    var pos = transform.TransformPoint(fire.Flame.transform.localPosition);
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
            [HideInInspector] public Vector3 Position;
            public float Radius;
        }
    }
}