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
        [SerializeField] ECaptainStat captainStat;
        [SerializeField] string reputationWith;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnCaptainStatChanged.AddListener(OnCaptainStatChanged);
            
        }
        private void OnCaptainStatChanged(ECaptainStat _stat, int _value)
        {
            if (captainStat == _stat)
            {
                OnStatChanged(_value);
            }
        }
        private void OnReputationChanged(ECaptainStat _stat, string _name, int _value)
        {
            if (captainStat == _stat && reputationWith == _name)
            {
                OnStatChanged(_value);
            }
        }
        public override string Display()
        {
            switch (captainStat)
            {
                case ECaptainStat.HEALTH:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter votre santé au dessus de " + amount+"("+crew.GetCaptain().GetHealth()+")";
                        case EStatCompare.EQUAL: 
                            return "Avoir une santé égale à " + amount+"("+crew.GetCaptain().GetHealth()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser votre santé en dessous de " + amount+"("+crew.GetCaptain().GetHealth()+")";
                    }
                break;
                case ECaptainStat.REPUTATION:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter votre reputation au dessus de " + amount+" avec "+reputationWith+" ("+crew.GetCaptain().GetReputation(reputationWith)+")";
                        case EStatCompare.EQUAL: 
                            return "Avoir une reputation de " + amount+" avec "+reputationWith+" ("+crew.GetCaptain().GetReputation(reputationWith)+")";
                        case EStatCompare.UNDER: 
                            return "Baisser votre reputation en dessous de " + amount+" avec "+reputationWith+" ("+crew.GetCaptain().GetReputation(reputationWith)+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        protected override void TestObjective()
        {
            switch (captainStat)
            {
                case ECaptainStat.HEALTH: OnCaptainStatChanged(ECaptainStat.HEALTH, crew.GetCaptain().GetHealth());
                    break;
                case ECaptainStat.REPUTATION: OnReputationChanged(ECaptainStat.REPUTATION,reputationWith, crew.GetCaptain().GetReputation(reputationWith));
                    break;
            }

        }
    }
}
