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
        [SerializeField] protected EStatCompare _compare;
        [SerializeField] protected int _amount;   

        protected void OnStatChanged(int value)
        {
            switch (_compare)
            {
                case EStatCompare.OVER:
                    if (value >= _amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
                case EStatCompare.EQUAL:
                    if (value == _amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
                case EStatCompare.UNDER:
                    if (value <= _amount)
                        CompleteObjective();
                    else
                        IsDone = false;
                break;
            }
            
        }
    }
}
