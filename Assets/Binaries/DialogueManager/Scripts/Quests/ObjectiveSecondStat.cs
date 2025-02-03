using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Inventory;
using Quests;
using StoryManager;
using UnityEngine;

namespace Quests
{
    public enum ESecondStat 
    {
        HEALTH,
        HAPPINESS,
        TRUST,
        MUNTY,
        PAY,
    }

    [CreateAssetMenu(fileName = "SecondStatObjective", menuName = "Quests/Objectives/SecondStat", order = 1)]
    public class ObjectiveSecondStat : ObjectiveStat
    {
        [SerializeField] ESecondStat _secondStat;
        [SerializeField] Second _affectedSecond;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnSecondStatChanged.AddListener(OnSecondStatChanged);
            
        }
        private void OnSecondStatChanged(ESecondStat stat,string name, int value)
        {
            if (!_affectedSecond.GetName().Equals(name))
                return;

            if (_secondStat == stat)
            {
                OnStatChanged(value);
            }
        }
        public override string Display()
        {
            switch (_secondStat)
            {
                case ESecondStat.HEALTH:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la santé de " + _affectedSecond.GetName() + " au dessus de " + _amount+"("+_affectedSecond.GetHealth()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la santé de " + _affectedSecond.GetName() + " à " + _amount+"("+_affectedSecond.GetHealth()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la santé de " + _affectedSecond.GetName() + " en dessous de " + _amount+"("+_affectedSecond.GetHealth()+")";
                    }
                break;
                case ESecondStat.HAPPINESS:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la joie de " + _affectedSecond.GetName() + " au dessus de " + _amount+"("+_affectedSecond.GetHappiness()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la joie de " + _affectedSecond.GetName() + " à " + _amount+"("+_affectedSecond.GetHappiness()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la joie de " + _affectedSecond.GetName() + " en dessous de " + _amount+"("+_affectedSecond.GetHappiness()+")";
                    }
                    break;
                case ESecondStat.TRUST:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter le respect de " + _affectedSecond.GetName() + " au dessus de " + _amount+"("+_affectedSecond.GetTrust()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter le respect de " + _affectedSecond.GetName() + " à " + _amount+"("+_affectedSecond.GetTrust()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser le respect de " + _affectedSecond.GetName() + " en dessous de " + _amount+"("+_affectedSecond.GetTrust()+")";
                    }
                break;
                case ESecondStat.MUNTY:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter la mutinerie de " + _affectedSecond.GetName() + " au dessus de " + _amount+"("+_affectedSecond.GetMutiny()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter la mutinerie de " + _affectedSecond.GetName() + " à " + _amount+"("+_affectedSecond.GetMutiny()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser la mutinerie de " + _affectedSecond.GetName() + " en dessous de " + _amount+"("+_affectedSecond.GetMutiny()+")";
                    }
                break;
                case ESecondStat.PAY:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: 
                            return "Augmenter le salaire de " + _affectedSecond.GetName() + " au dessus de " + _amount+"("+_affectedSecond.GetPay()+")";
                        case EStatCompare.EQUAL: 
                            return "Augmenter le salaire de " + _affectedSecond.GetName() + " à " + _amount+"("+_affectedSecond.GetPay()+")";
                        case EStatCompare.UNDER: 
                            return "Baisser le salaire de " + _affectedSecond.GetName() + " en dessous de " + _amount+"("+_affectedSecond.GetPay()+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        protected override void TestObjective()
        {
            switch (_secondStat)
            {
                case ESecondStat.HEALTH: OnSecondStatChanged(_secondStat, _affectedSecond.GetName(), _affectedSecond.GetHealth());
                    break;
                case ESecondStat.HAPPINESS: OnSecondStatChanged(_secondStat, _affectedSecond.GetName(), _affectedSecond.GetHappiness());
                    break;
                case ESecondStat.TRUST: OnSecondStatChanged(_secondStat, _affectedSecond.GetName(), _affectedSecond.GetTrust());
                    break;
                case ESecondStat.MUNTY: OnSecondStatChanged(_secondStat, _affectedSecond.GetName(), _affectedSecond.GetMutiny());
                    break;
                case ESecondStat.PAY: OnSecondStatChanged(_secondStat, _affectedSecond.GetName(), _affectedSecond.GetPay());
                    break;
            }
        }
    }
}
