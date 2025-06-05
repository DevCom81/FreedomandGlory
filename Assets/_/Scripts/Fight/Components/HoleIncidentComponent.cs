using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    public class HoleIncidentComponent : IncidentComponent
    {
        public GameObject HoleGameObject;
        
        [SerializeField] private Vector3 _holeSizeMultiplierByStep = new(1.1f, 1f, 1.1f);
        
        public override void Setup()
        {
            HoleGameObject.SetActive(false);
        }

        protected override void SetIncidentIntensityStep(int _incidentIntensity)
        {
            HoleGameObject.SetActive(_incidentIntensity > 0);
            Vector3 newScale = _incidentIntensity * _holeSizeMultiplierByStep;
            HoleGameObject.transform.localScale = newScale;
        }
    }
}