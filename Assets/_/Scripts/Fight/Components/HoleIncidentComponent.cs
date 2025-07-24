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
            TaskFixComponent.Task.SetEnable(true);
            TaskFixComponent.gameObject.SetActive(true);
        }
        
        public override void Deactivate()
        {
            TaskFixComponent.Task.SetEnable(false);
            TaskFixComponent.gameObject.SetActive(false);
        }


        public override void SetIncidentIntensityStep(int _incidentIntensity)
        {
            HoleGameObject.SetActive(_incidentIntensity > 0);
            Vector3 newScale = Vector3.one + _holeSizeAddedByStep * _incidentIntensity;
            HoleGameObject.transform.localScale = newScale;
        }
    }
}