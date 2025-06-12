using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<FireSpawnData> _fires = new();
        
        public override void Setup()
        {
            _fires.ForEach(f => f.FireObject.SetActive(false));
        }
        
        protected override void SetIncidentIntensityStep(int intensity)
        {
            for (int i = 0; i < _fires.Count; i++)
            {
                _fires[i].FireObject.SetActive(i < intensity);
            }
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
