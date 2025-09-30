using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using Dialogue;
using UnityEngine;
using Managers;

namespace Quests
{
    [CreateAssetMenu(fileName = "EventObjective", menuName = "Quests/Objectives/Event", order = 1)]
    public class ObjectiveEvent : Objective
    {
        [SerializeField] string @event;
        [SerializeField] SO_Dialogue dialogue;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnEventHappens.AddListener(OnEventHappens);
            
        }
        private void OnEventHappens(string _eventName)
        {
            if (@event.Equals(_eventName))
            {
                DialogueManager.Instance.RemoveHappened(_eventName);
                CompleteObjective();
            }
        }
        protected override void TestObjective()
        {
            if (dialogue.data.happenedEvents.Contains(@event))
                CompleteObjective();
        }
    }
}
