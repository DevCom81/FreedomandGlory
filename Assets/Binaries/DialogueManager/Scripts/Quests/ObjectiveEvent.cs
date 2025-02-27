using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using StoryManager;
using UnityEngine;

namespace Quests
{
    [CreateAssetMenu(fileName = "EventObjective", menuName = "Quests/Objectives/Event", order = 1)]
    public class ObjectiveEvent : Objective
    {
        [SerializeField] string _event;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnEventHappens.AddListener(OnEventHappens);
            
        }
        private void OnEventHappens(string eventName)
        {
            if (_event.Equals(eventName))
                CompleteObjective();
        }
        protected override void TestObjective()
        {
            //TODO
        }
    }
}
