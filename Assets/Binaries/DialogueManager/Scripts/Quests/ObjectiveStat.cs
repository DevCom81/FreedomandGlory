using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using StoryManager;
using UnityEngine;

namespace Quests
{
    public enum EStatCompare
    {
        OVER,
        EQUAL,
        UNDER,
    }
    [CreateAssetMenu(fileName = "StatObjective", menuName = "Quests/Objectives/Stat", order = 1)]
    public class ObjectiveStat : Objective
    {
        [SerializeField] protected EStatCompare compare;
        [SerializeField] protected int amount;   

        protected void OnStatChanged(int _value)
        {
            switch (compare)
            {
                case EStatCompare.OVER:
                    if (_value >= amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
                case EStatCompare.EQUAL:
                    if (_value == amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
                case EStatCompare.UNDER:
                    if (_value <= amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
            }
            
        }
    }
}
