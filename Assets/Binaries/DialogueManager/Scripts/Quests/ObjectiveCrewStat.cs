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
        [SerializeField] ECrewStat crewStat;
        [SerializeField] ERoleId role;
        public override void UnlockObjective(Crew _crew)
        {
            base.UnlockObjective(_crew);
            QuestObserver.Instance.OnCrewStatChanged.AddListener(OnCrewStatChanged);
            QuestObserver.Instance.OnCrewRoleChanged.AddListener(OnCrewRoleChanged);
            
        }
        public override string Display()
        {
            switch (crewStat)
            {
                case ECrewStat.MONEY:
                switch (compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de " + amount + " pieces d'or : ("+crew.GetMoney()+")";
                        case EStatCompare.EQUAL: return "Avoir " + amount + " pieces d'or : "+crew.GetMoney()+")";
                        case EStatCompare.UNDER:return "Avoir moins de " + amount + " pieces d'or : ("+crew.GetMoney()+")";
                    }
                break;
                case ECrewStat.CREWMATE_SALARY:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Augmenter le salaire des matelots au dessus de "+amount+" ("+crew.GetCrewMateSalary()+")";
                        case EStatCompare.EQUAL: return "Passer le salaire des matelots à "+amount+" ("+crew.GetCrewMateSalary()+")";
                        case EStatCompare.UNDER:return "Baisser le salaire des matelots en dessous de "+amount+" ("+crew.GetCrewMateSalary()+")";
                    }
                break;
                case ECrewStat.HEALTH:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la vie moyenne de votre équipage au dessus de "+amount+" ("+crew.GetAverageStat(ESecondStat.HEALTH)+")";
                        case EStatCompare.EQUAL: return "Passer la vie moyenne de votre équipage à "+amount+" ("+crew.GetAverageStat(ESecondStat.HEALTH)+")";
                        case EStatCompare.UNDER:return "Baisser la vie moyenne de votre équipage en dessous de "+amount+" ("+crew.GetAverageStat(ESecondStat.HEALTH)+")";
                    }
                break;
                case ECrewStat.HAPPINESS:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la joie de votre équipage au dessus de "+amount+" ("+crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                        case EStatCompare.EQUAL: return "Passer la joie de votre équipage à "+amount+" ("+crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                        case EStatCompare.UNDER:return "Baisser la joie de votre équipage en dessous de "+amount+" ("+crew.GetAverageStat(ESecondStat.HAPPINESS)+")";
                    }
                break;
                case ECrewStat.TRUST:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Augmenter le respect de votre équipage au dessus de "+amount+" ("+crew.GetAverageStat(ESecondStat.TRUST)+")";
                        case EStatCompare.EQUAL: return "Passer le respect de votre équipage à "+amount+" ("+crew.GetAverageStat(ESecondStat.TRUST)+")";
                        case EStatCompare.UNDER:return "Baisser le respect de votre équipage en dessous de "+amount+" ("+crew.GetAverageStat(ESecondStat.TRUST)+")";
                    }
                break;
                case ECrewStat.MUTINY:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Augmenter la mutinerie de votre équipage au dessus de "+amount+" ("+crew.GetAverageStat(ESecondStat.MUTINY)+")";
                        case EStatCompare.EQUAL: return "Passer la mutinerie de votre équipage à "+amount+" ("+crew.GetAverageStat(ESecondStat.MUTINY)+")";
                        case EStatCompare.UNDER:return "Baisser la mutinerie de votre équipage en dessous de "+amount+" ("+crew.GetAverageStat(ESecondStat.MUTINY)+")";
                    }
                break;
                case ECrewStat.NUMBER_OF_SECONDS:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de "+amount+" seconds ("+crew.SecondCount()+")";
                        case EStatCompare.EQUAL: return "Avoir "+amount+" seconds ("+crew.SecondCount()+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+amount+" seconds ("+crew.SecondCount()+")";
                    }
                break;
                case ECrewStat.NUMBER_OF_CREWMATES:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Avoir plus de "+amount+" matelots ("+crew.CrewmateCount()+")";
                        case EStatCompare.EQUAL: return "Avoir "+amount+" matelots ("+crew.CrewmateCount()+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+amount+" matelots ("+crew.CrewmateCount()+")";
                    }
                break;
                case ECrewStat.ROLE:
                    Crew c = crew;
                    Role Role = c.GetRoleById(role);
                    string roleName = Role.roleName;
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Avoir "+ amount + " " + roleName + " (" + crew.GetSecondWithRole(this.role)+")";
                        case EStatCompare.EQUAL: return "Avoir "+ amount + " " + roleName + " (" + crew.GetSecondWithRole(this.role)+")";
                        case EStatCompare.UNDER:return "Avoir moins de "+ amount + " " + roleName + " (" + crew.GetSecondWithRole(this.role)+")";
                    }
                break;
                case ECrewStat.TOTAL_CREW_SIZE:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Avoir un équipage de plus de "+amount+" personnes ("+crew.TotalCrewCount()+")";
                        case EStatCompare.EQUAL: return "Avoir un équipage de "+amount+" personnes ("+crew.TotalCrewCount()+")";
                        case EStatCompare.UNDER:return "Avoir un équipage de moins de "+amount+" personnes ("+crew.TotalCrewCount()+")";
                    }
                break;
                case ECrewStat.SHIP_LIFE:
                    switch (compare)
                    {
                        case EStatCompare.OVER: return "Votre navire doit avoir plus de "+amount+" points de vie ("+crew.ShipStat.CurrentHealth+")";
                        case EStatCompare.EQUAL: return "Votre navire doit avoir  "+amount+" points de vie ("+crew.ShipStat.CurrentHealth+")";
                        case EStatCompare.UNDER:return "Votre navire doit avoir  moins de "+amount+" points de vie ("+crew.ShipStat.CurrentHealth+")";
                    }
                break;
            }
            return "Description non disponible";
        }
        private void OnCrewStatChanged(ECrewStat _stat, int _value)
        {
            if (crewStat == ECrewStat.NUMBER_OF_CREWMATES)
            {
                UnityEngine.Debug.Log("nb crewmate " + crew.CrewmateManager.GetCrewmateTotal());
            }
            if (crewStat == _stat)
            {
                OnStatChanged(_value);
            }
        }
        private void OnCrewRoleChanged(ECrewStat _stat)
        {
            if (crewStat == _stat)
            {
                OnStatChanged(crew.GetSecondWithRole(role));
            }
        }
        protected override void TestObjective()
        {
            switch (crewStat)
            {
                case ECrewStat.MONEY: OnCrewStatChanged(ECrewStat.MONEY, crew.GetMoney());
                    break;
                case ECrewStat.HEALTH: OnCrewStatChanged(ECrewStat.HEALTH, crew.GetAverageStat(ESecondStat.HEALTH));
                    break;
                case ECrewStat.HAPPINESS: OnCrewStatChanged(ECrewStat.HAPPINESS, crew.GetAverageStat(ESecondStat.HAPPINESS));
                    break;
                case ECrewStat.TRUST: OnCrewStatChanged(ECrewStat.TRUST, crew.GetAverageStat(ESecondStat.TRUST));
                    break;
                case ECrewStat.MUTINY: OnCrewStatChanged(ECrewStat.MUTINY, crew.GetAverageStat(ESecondStat.MUTINY));
                    break;
                case ECrewStat.NUMBER_OF_SECONDS: OnCrewStatChanged(ECrewStat.NUMBER_OF_SECONDS, crew.SecondCount());
                    break;
                case ECrewStat.NUMBER_OF_CREWMATES: OnCrewStatChanged(ECrewStat.NUMBER_OF_CREWMATES, crew.CrewmateCount());
                    break;
                case ECrewStat.TOTAL_CREW_SIZE: OnCrewStatChanged(ECrewStat.TOTAL_CREW_SIZE, crew.TotalCrewCount());
                    break;
                case ECrewStat.ROLE: OnCrewRoleChanged(ECrewStat.ROLE);
                    break;
                case ECrewStat.CREWMATE_SALARY: OnCrewStatChanged(ECrewStat.CREWMATE_SALARY, crew.GetCrewMateSalary());
                    break;
                case ECrewStat.SHIP_LIFE: OnCrewStatChanged(ECrewStat.SHIP_LIFE, (int)math.ceil(crew.ShipStat.CurrentHealth));
                    break;
            }
        }
    }
}
