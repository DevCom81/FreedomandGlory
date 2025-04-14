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
        [SerializeField] ELocationId locationId;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnLocationChanged.AddListener(OnLocationChanged);
            
        }
        private void OnLocationChanged(ELocationId _location)
        {
            if (_location.Equals(locationId))
                CompleteObjective();
        }
    }
}
