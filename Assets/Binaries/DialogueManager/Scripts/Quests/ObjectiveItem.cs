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
        [SerializeField] ItemData _item;
        [SerializeField] int _amount;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnInventoryChanged.AddListener(OnInventoryChanged);
            TestObjective();
            
        }
        public override string Display()
        {
            return Description;
        }
        private void OnInventoryChanged()
        {
            if (_crew.data.inventory.GetItemAmount(_item.itemId) >= _amount)
                CompleteObjective();
        }
        protected override void TestObjective()
        {
            OnInventoryChanged();
        }
    }
}
