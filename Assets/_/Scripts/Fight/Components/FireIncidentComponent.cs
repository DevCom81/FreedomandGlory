using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    public class FireIncidentComponent : IncidentComponent
    {
        [SerializeField] private List<GameObject> _fires = new();

        public override void Setup()
        {
            _fires.ForEach(f => f.SetActive(false));
        }
        
        protected override void SetIncidentIntensityStep(int intensity)
        {
            for (int i = 0; i < _fires.Count; i++)
            {
                _fires[i].SetActive(i < intensity);
            }
        }
    }
}
