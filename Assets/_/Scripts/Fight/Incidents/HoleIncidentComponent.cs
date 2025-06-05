using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    public class HoleIncidentComponent : IncidentComponent
    {
        public GameObject HoleGameObject;
        
        public override void Setup()
        {
            HoleGameObject.SetActive(false);
        }

        protected override void SetIncidentIntensityStep(int _incidentIntensity)
        {
            HoleGameObject.SetActive(_incidentIntensity > 0);
        }
    }
}