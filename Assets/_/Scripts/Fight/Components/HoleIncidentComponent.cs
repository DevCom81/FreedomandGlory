using UnityEngine;

namespace Fight
{
    public class HoleIncidentComponent : IncidentComponent
    {
        public GameObject HoleGameObject;
        
        [SerializeField] private Vector3 _holeSizeAddedByStep = new(0.2f, 0, 0.2f);

        
        public override void Initialize(Incident incident)
        {
            base.Initialize(incident);
            HoleGameObject.SetActive(false);
        }

        public override void Activate()
        {
            throw new System.NotImplementedException("You need to implement the activation of the hole incident and its fix task.");
        }
        
        public override void Deactivate()
        {
            throw new System.NotImplementedException("You need to implement the deactivation of the hole incident and its fix task.");
        }


        public override void SetIncidentIntensityStep(int _incidentIntensity)
        {
            HoleGameObject.SetActive(_incidentIntensity > 0);
            Vector3 newScale = Vector3.one + _holeSizeAddedByStep * _incidentIntensity;
            HoleGameObject.transform.localScale = newScale;
        }
    }
}