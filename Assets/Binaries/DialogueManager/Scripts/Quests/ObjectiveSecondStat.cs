using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Quests;
using StoryManager;
using UnityEngine;

namespace Quests
{

    [CreateAssetMenu(fileName = "SecondStatObjective", menuName = "Quests/Objectives/SecondStat", order = 1)]
    public class ObjectiveSecondStat : ObjectiveStat
    {
        [SerializeField] ESecondStat secondStat;
        [SerializeField] Second affectedSecond;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnSecondStatChanged.AddListener(OnSecondStatChanged);
            
        }
        private void OnSecondStatChanged(ESecondStat _stat, string _name, int _value)
        {
            if (!affectedSecond.GetName().Equals(_name))
                return;

            if (secondStat == _stat)
            {
                OnStatChanged(_value);
            }
        }
        public override string Display()
        {
            switch (secondStat)
            {
                case ESecondStat.HEALTH:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la santé de " + affectedSecond.GetName() + " au dessus de " + amount+"("+affectedSecond.GetHealth()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la santé de " + affectedSecond.GetName() + " à " + amount+"("+affectedSecond.GetHealth()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la santé de " + affectedSecond.GetName() + " en dessous de " + amount+"("+affectedSecond.GetHealth()+")";
                    }
                break;
                case ESecondStat.HAPPINESS:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la joie de " + affectedSecond.GetName() + " au dessus de " + amount+"("+affectedSecond.GetHappiness()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la joie de " + affectedSecond.GetName() + " à " + amount+"("+affectedSecond.GetHappiness()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la joie de " + affectedSecond.GetName() + " en dessous de " + amount+"("+affectedSecond.GetHappiness()+")";
                    }
                    break;
                case ESecondStat.TRUST:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter le respect de " + affectedSecond.GetName() + " au dessus de " + amount+"("+affectedSecond.GetTrust()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter le respect de " + affectedSecond.GetName() + " à " + amount+"("+affectedSecond.GetTrust()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser le respect de " + affectedSecond.GetName() + " en dessous de " + amount+"("+affectedSecond.GetTrust()+")";
                    }
                break;
                case ESecondStat.MUTINY:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la mutinerie de " + affectedSecond.GetName() + " au dessus de " + amount+"("+affectedSecond.GetMutiny()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la mutinerie de " + affectedSecond.GetName() + " à " + amount+"("+affectedSecond.GetMutiny()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la mutinerie de " + affectedSecond.GetName() + " en dessous de " + amount+"("+affectedSecond.GetMutiny()+")";
                    }
                break;
                case ESecondStat.PAY:
                    switch (compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter le salaire de " + affectedSecond.GetName() + " au dessus de " + amount+"("+affectedSecond.GetPay()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter le salaire de " + affectedSecond.GetName() + " à " + amount+"("+affectedSecond.GetPay()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser le salaire de " + affectedSecond.GetName() + " en dessous de " + amount+"("+affectedSecond.GetPay()+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        protected override void TestObjective()
        {
            switch (secondStat)
            {
                case ESecondStat.HEALTH: OnSecondStatChanged(secondStat, affectedSecond.GetName(), affectedSecond.GetHealth());
                    break;
                case ESecondStat.HAPPINESS: OnSecondStatChanged(secondStat, affectedSecond.GetName(), affectedSecond.GetHappiness());
                    break;
                case ESecondStat.TRUST: OnSecondStatChanged(secondStat, affectedSecond.GetName(), affectedSecond.GetTrust());
                    break;
                case ESecondStat.MUTINY: OnSecondStatChanged(secondStat, affectedSecond.GetName(), affectedSecond.GetMutiny());
                    break;
                case ESecondStat.PAY: OnSecondStatChanged(secondStat, affectedSecond.GetName(), affectedSecond.GetPay());
                    break;
            }
        }
    }
}
