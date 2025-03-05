using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Managers;
using Quests;
using UnityEngine;

namespace Quests
{
    [CreateAssetMenu(fileName = "LocationObjective", menuName = "Quests/Objectives/Location", order = 1)]
    public class ObjectiveLocation : Objective
    {
        [SerializeField] ELocationId _locationId;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnLocationChanged.AddListener(OnLocationChanged);
            
        }
        private void OnLocationChanged(ELocationId location)
        {
            if (location.Equals(_locationId))
                CompleteObjective();
        }
    }
}
