using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using UnityEngine;

namespace Quests
{
    [CreateAssetMenu(fileName = "ItemObjective", menuName = "Quests/Objectives/Item", order = 1)]
    public class ObjectiveItem : Objective
    {
        [SerializeField] ItemData item;
        [SerializeField] int amount;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnInventoryChanged.AddListener(OnInventoryChanged);
            TestObjective();
            
        }
        public override string Display()
        {
            return Description;
        }
        private void OnInventoryChanged()
        {
            if (amount == 0)
            {
                if (crew.inventory.GetItemAmount(item.itemId) == amount)
                    CompleteObjective();
            }
            else if (crew.inventory.GetItemAmount(item.itemId) >= amount)
            {
                CompleteObjective();
            }
        }
        protected override void TestObjective()
        {
            OnInventoryChanged();
        }
    }
}
