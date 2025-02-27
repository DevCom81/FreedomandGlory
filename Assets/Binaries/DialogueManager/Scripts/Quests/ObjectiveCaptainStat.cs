using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using StoryManager;
using UnityEngine;

namespace Quests
{
    public enum ECaptainStat 
    {
        HEALTH,
        REPUTATION,
    }

    [CreateAssetMenu(fileName = "CaptainStatObjective", menuName = "Quests/Objectives/CaptainStat", order = 1)]
    public class ObjectiveCaptainStat : ObjectiveStat
    {
        [SerializeField] ECaptainStat _captainStat;
        [SerializeField] string _reputationWith;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnCaptainStatChanged.AddListener(OnCaptainStatChanged);
            
        }
        private void OnCaptainStatChanged(ECaptainStat stat, int value)
        {
            if (_captainStat == stat)
            {
                OnStatChanged(value);
            }
        }
        private void OnReputationChanged(ECaptainStat stat, string name, int value)
        {
            if (_captainStat == stat && _reputationWith == name)
            {
                OnStatChanged(value);
            }
        }
        public override string Display()
        {
            switch (_captainStat)
            {
                case ECaptainStat.HEALTH:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter votre santé au dessus de " + _amount+"("+_crew.GetCaptain().GetHealth()+")";
                        case EStatCompare.EQUAL: 
                            return "Avoir une santé égale à " + _amount+"("+_crew.GetCaptain().GetHealth()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser votre santé en dessous de " + _amount+"("+_crew.GetCaptain().GetHealth()+")";
                    }
                break;
                case ECaptainStat.REPUTATION:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter votre reputation au dessus de " + _amount+" avec "+_reputationWith+" ("+_crew.GetCaptain().GetReputation(_reputationWith)+")";
                        case EStatCompare.EQUAL: 
                            return "Avoir une reputation de " + _amount+" avec "+_reputationWith+" ("+_crew.GetCaptain().GetReputation(_reputationWith)+")";
                        case EStatCompare.UNDER: 
                            return "Baisser votre reputation en dessous de " + _amount+" avec "+_reputationWith+" ("+_crew.GetCaptain().GetReputation(_reputationWith)+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        protected override void TestObjective()
        {
            switch (_captainStat)
            {
                case ECaptainStat.HEALTH: OnCaptainStatChanged(ECaptainStat.HEALTH, _crew.GetCaptain().GetHealth());
                    break;
                case ECaptainStat.REPUTATION: OnReputationChanged(ECaptainStat.REPUTATION,_reputationWith, _crew.GetCaptain().GetReputation(_reputationWith));
                    break;
            }

        }
    }
}
