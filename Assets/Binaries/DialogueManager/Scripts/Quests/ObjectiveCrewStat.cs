using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CrewManagement;
using InventoryManagement;
using Quests;
using StoryManager;
using Unity.Mathematics;
using UnityEngine;

namespace Quests
{
    public enum ECrewStat 
    {
        MONEY,
        HEALTH,
        HAPPINESS,
        TRUST,
        MUTINY,
        NUMBER_OF_SECONDS,
        NUMBER_OF_CREWMATES,
        TOTAL_CREW_SIZE,
        ROLE,
        CREWMATE_SALARY,
        SHIP_LIFE,
    }

    [CreateAssetMenu(fileName = "CrewStatObjective", menuName = "Quests/Objectives/CrewStat", order = 1)]
    public class ObjectiveCrewStat : ObjectiveStat
    {
        [SerializeField] ECrewStat _crewStat;
        [SerializeField] ERoleId _role;
        public override void UnlockObjective(Crew crew)
        {
            base.UnlockObjective(crew);
            QuestObserver.Instance.OnCrewStatChanged.AddListener(OnCrewStatChanged);
            QuestObserver.Instance.OnCrewRoleChanged.AddListener(OnCrewRoleChanged);
            
        }
        public override string Display()
        {
            switch (_crewStat)
            {
                case ECrewStat.MONEY:
                switch (_compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de " + _amount + " pieces d'or : ("+_crew.GetMoney()+")";
                        case EStatCompare.EQUAL: return "Avoir " + _amount + " pieces d'or : "+_crew.GetMoney()+")";
                        case EStatCompare.UNDER:return "Avoir moins de " + _amount + " pieces d'or : ("+_crew.GetMoney()+")";
                    }
                break;
                case ECrewStat.CREWMATE_SALARY:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Augmenter le salaire des matelots au dessus de "+_amount+" ("+_crew.GetCrewMateSalary()+")";
                        case EStatCompare.EQUAL: return "Passer le salaire des matelots à "+_amount+" ("+_crew.GetCrewMateSalary()+")";
                        case EStatCompare.UNDER:return "Baisser le salaire des matelots en dessous de "+_amount+" ("+_crew.GetCrewMateSalary()+")";
                    }
                break;
                case ECrewStat.HEALTH:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la vie moyenne de votre équipage au dessus de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HEALTH)+")";
                        case EStatCompare.EQUAL: return "Passer la vie moyenne de votre équipage à "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HEALTH)+")";
                        case EStatCompare.UNDER:return "Baisser la vie moyenne de votre équipage en dessous de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HEALTH)+")";
                    }
                break;
                case ECrewStat.HAPPINESS:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la joie de votre équipage au dessus de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                        case EStatCompare.EQUAL: return "Passer la joie de votre équipage à "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                        case EStatCompare.UNDER:return "Baisser la joie de votre équipage en dessous de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                    }
                break;
                case ECrewStat.TRUST:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Augmenter le respect de votre équipage au dessus de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.TRUST)+")";
                        case EStatCompare.EQUAL: return "Passer le respect de votre équipage à "+_amount+" ("+_crew.GetAverageStat(ESecondStat.TRUST)+")";
                        case EStatCompare.UNDER:return "Baisser le respect de votre équipage en dessous de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.TRUST)+")";
                    }
                break;
                case ECrewStat.MUTINY:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la mutinerie de votre équipage au dessus de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.MUTINY)+")";
                        case EStatCompare.EQUAL: return "Passer la mutinerie de votre équipage à "+_amount+" ("+_crew.GetAverageStat(ESecondStat.MUTINY)+")";
                        case EStatCompare.UNDER:return "Baisser la mutinerie de votre équipage en dessous de "+_amount+" ("+_crew.GetAverageStat(ESecondStat.MUTINY)+")";
                    }
                break;
                case ECrewStat.NUMBER_OF_SECONDS:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de "+_amount+" seconds ("+_crew.SecondCount()+")";
                        case EStatCompare.EQUAL: return "Avoir "+_amount+" seconds ("+_crew.SecondCount()+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+_amount+" seconds ("+_crew.SecondCount()+")";
                    }
                break;
                case ECrewStat.NUMBER_OF_CREWMATES:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de "+_amount+" matelots ("+_crew.CrewmateCount()+")";
                        case EStatCompare.EQUAL: return "Avoir "+_amount+" matelots ("+_crew.CrewmateCount()+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+_amount+" matelots ("+_crew.CrewmateCount()+")";
                    }
                break;
                case ECrewStat.ROLE:
                    Crew c = _crew;
                    Role role = c.GetRoleById(_role);
                    string roleName = role.roleName;
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Avoir "+_amount+" "+roleName+" ("+_crew.GetSecondWithRole(_role)+")";
                        case EStatCompare.EQUAL: return "Avoir "+_amount+" "+roleName+" ("+_crew.GetSecondWithRole(_role)+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+_amount+" "+roleName+" ("+_crew.GetSecondWithRole(_role)+")";
                    }
                break;
                case ECrewStat.TOTAL_CREW_SIZE:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Avoir un équipage de plus de "+_amount+" personnes ("+_crew.TotalCrewCount()+")";
                        case EStatCompare.EQUAL: return "Avoir un équipage de "+_amount+" personnes ("+_crew.TotalCrewCount()+")";
                        case EStatCompare.UNDER:return "Avoir un équipage de moins de "+_amount+" personnes ("+_crew.TotalCrewCount()+")";
                    }
                break;
                case ECrewStat.SHIP_LIFE:
                    switch (_compare)
                    {
                        case EStatCompare.OVER: return "Votre navire doit avoir plus de "+_amount+" points de vie ("+_crew.ShipStat.CurrentHealth+")";
                        case EStatCompare.EQUAL: return "Votre navire doit avoir  "+_amount+" points de vie ("+_crew.ShipStat.CurrentHealth+")";
                        case EStatCompare.UNDER:return "Votre navire doit avoir  moins de "+_amount+" points de vie ("+_crew.ShipStat.CurrentHealth+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        private void OnCrewStatChanged(ECrewStat stat, int value)
        {
            if (_crewStat == ECrewStat.NUMBER_OF_CREWMATES)
            {
                UnityEngine.Debug.Log("nb crewmate " + _crew.CrewmateManager.GetCrewmateTotal());
            }
            if (_crewStat == stat)
            {
                OnStatChanged(value);
            }
        }
        private void OnCrewRoleChanged(ECrewStat stat)
        {
            if (_crewStat == stat)
            {
                OnStatChanged(_crew.GetSecondWithRole(_role));
            }
        }
        protected override void TestObjective()
        {
            switch (_crewStat)
            {
                case ECrewStat.MONEY: OnCrewStatChanged(ECrewStat.MONEY, _crew.GetMoney());
                    break;
                case ECrewStat.HEALTH: OnCrewStatChanged(ECrewStat.HEALTH, _crew.GetAverageStat(ESecondStat.HEALTH));
                    break;
                case ECrewStat.HAPPINESS: OnCrewStatChanged(ECrewStat.HAPPINESS, _crew.GetAverageStat(ESecondStat.HAPPINESS));
                    break;
                case ECrewStat.TRUST: OnCrewStatChanged(ECrewStat.TRUST, _crew.GetAverageStat(ESecondStat.TRUST));
                    break;
                case ECrewStat.MUTINY: OnCrewStatChanged(ECrewStat.MUTINY, _crew.GetAverageStat(ESecondStat.MUTINY));
                    break;
                case ECrewStat.NUMBER_OF_SECONDS: OnCrewStatChanged(ECrewStat.NUMBER_OF_SECONDS, _crew.SecondCount());
                    break;
                case ECrewStat.NUMBER_OF_CREWMATES: OnCrewStatChanged(ECrewStat.NUMBER_OF_CREWMATES, _crew.CrewmateCount());
                    break;
                case ECrewStat.TOTAL_CREW_SIZE: OnCrewStatChanged(ECrewStat.TOTAL_CREW_SIZE, _crew.TotalCrewCount());
                    break;
                case ECrewStat.ROLE: OnCrewRoleChanged(ECrewStat.ROLE);
                    break;
                case ECrewStat.CREWMATE_SALARY: OnCrewStatChanged(ECrewStat.CREWMATE_SALARY, _crew.GetCrewMateSalary());
                    break;
                case ECrewStat.SHIP_LIFE: OnCrewStatChanged(ECrewStat.SHIP_LIFE, (int)math.ceil(_crew.ShipStat.CurrentHealth));
                    break;
            }
        }
    }
}
