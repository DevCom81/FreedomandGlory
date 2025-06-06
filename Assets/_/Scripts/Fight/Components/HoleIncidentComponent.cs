using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Fight
{
    public class HoleIncidentComponent : IncidentComponent
    {
        public GameObject HoleGameObject;
        
        [SerializeField] private Vector3 _holeSizeAddedByStep = new(0.2f, 0, 0.2f);
        
        public override void Setup()
        {
            HoleGameObject.SetActive(false);
        }

        protected override void SetIncidentIntensityStep(int _incidentIntensity)
        {
            HoleGameObject.SetActive(_incidentIntensity > 0);
            Vector3 newScale = Vector3.one + _holeSizeAddedByStep * _incidentIntensity;
            HoleGameObject.transform.localScale = newScale;
        }
    }
}