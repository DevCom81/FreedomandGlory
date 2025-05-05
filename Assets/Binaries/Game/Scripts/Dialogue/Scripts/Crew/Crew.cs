using System;
using System.Collections.Generic;
using System.Linq;
using Boat;
using InventoryManagement;
using Managers;
using NUnit.Framework.Internal;
using Quests;
using Dialogue;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace CrewManagement
{
    [Serializable]
    public class CrewData
    {
        public CaptainData captainData;
        public string shipName;
        public int crewmateSalary = 1;
        public InventoryData inventoryData;
        public List<SecondData> employedSecondsData;
        public CrewmateManagerData crewmateManagerData;
        public int money;
        public List<int> unlockedHelpPageIds = new List<int>();
    }

    [CreateAssetMenu(fileName = "Crew", menuName = "Crew & Ship/Crew", order = 2)]
    public class Crew : ScriptableObject
    {
        #region Champs
        //PUBLIC
        public CrewData data;

        public Captain captain;
        public Inventory inventory;
        public List<Second> employedSeconds;

        public string location = "Unknown Location";
        
        public AvailableItemList availableItemList;
        
        public List<Second> allSeconds;
        
        public List<Role> crewRoles = new List<Role>();

        //PRIVATE
        private CrewmateManager crewmateManager = new CrewmateManager();

        [SerializeField] private BoatStats boatStats;

        public BoatStats ShipStat { get => boatStats;}
        public List<Second> EmployedSeconds { get => employedSeconds; set => employedSeconds = value; }
        public List<Second> AllSeconds { get => allSeconds; set => allSeconds = value; }
        public CrewmateManager CrewmateManager { get => crewmateManager; set => crewmateManager = value; }
        #endregion
        #region Events

        #endregion

        private void OnValidate()
        {
            SetData();
        }
        public void OnLoad()
        {
            employedSeconds.Clear();
            foreach(SecondData _secondData in data.employedSecondsData)
            {
                Second second = GetSecondInAllSecondsById(_secondData.id);
                if (second != null)
                {
                    second.secondData = _secondData;
                    second.OnLoad();
                    second.role = GetRoleById(_secondData.sailorData.roleId);
                    employedSeconds.Add(second);
                }
            }
            crewmateManager.data = data.crewmateManagerData;
            captain.captainData = data.captainData;
            inventory.data = data.inventoryData;
            inventory.OnLoad();
        }
        public void SetData()
        {
            data.captainData = captain.captainData;
            data.inventoryData = inventory.data;
            data.employedSecondsData = employedSeconds.Select(second => second.secondData).ToList();
            data.crewmateManagerData = crewmateManager.data;
        }
        #region Inventory and Money
        //inventory

        //Money
        public int GetMoney() {return data.money;}
            public void SetMoney(int _money) 
            {
                data.money = _money;
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, data.money);
            }
            public void AddMoney(int _money) 
            {
                data.money += _money;
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, data.money);
            }
            public int GetCrewMateSalary() {return data.crewmateSalary;}
        #endregion

        #region Seconds list
            public List<Second> GetSeconds() {return EmployedSeconds;}
            public void AddSecond(int _secondId)
            {
                foreach (Second s in AllSeconds)
                {
                    if (s.Id == _secondId)
                    {
                        AddSecond(s);
                    }
                }
            }
            private void AddSecond(Second _second)
            {
                if (!EmployedSeconds.Contains(_second))
                {
                    EmployedSeconds.Add(_second);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, EmployedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCrewCount());
                }
                else
                    throw new System.Exception(_second.sailorData.sailorName + " is already in the crew");
            }
            public void RemoveSecond(int _secondId)
            {
                foreach (Second s in AllSeconds)
                {
                    if (s.Id == _secondId)
                    {
                        RemoveSecond(s);
                    }
                }
            }
            private void RemoveSecond(Second _second)
            {
                if (EmployedSeconds.Contains(_second))
                {
                    EmployedSeconds.Remove(_second);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, EmployedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCrewCount());
                }
                else
                    throw new System.Exception(_second.sailorData.sailorName + " is not part of the crew");
            }
            public int SecondCount() {return EmployedSeconds.Count;}
            public int TotalCrewCount() {return EmployedSeconds.Count + CrewmateManager.GetCrewmateTotal();}
        #endregion

        #region Seconds Stats

            public int GetAverageStat(ESecondStat _eSecondStat)
            {
                if (EmployedSeconds.Count == 0)
                    return 0;

                int res = 0;
                foreach (Second s in EmployedSeconds)
                {
                    switch (_eSecondStat)
                    {
                        case ESecondStat.HEALTH:
                            res += s.GetHealth();
                            break;
                        case ESecondStat.HAPPINESS:
                            res += s.GetHappiness();
                            break;
                        case ESecondStat.TRUST:
                            res += s.GetTrust();
                            break;
                        case ESecondStat.PAY:
                            res += s.GetPay();
                            break;
                        case ESecondStat.MUTINY:
                            res += s.GetMutiny();
                            break;
                        case ESecondStat.DESIRED_PAY:
                            res += s.GetDesiredPay();
                            break;
                    }
                }
                return res/EmployedSeconds.Count;
            }
            public void SetAllSecondStat(ESecondStat _eSecondStat, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                    return;

                foreach (Second s in EmployedSeconds)
                {
                    switch (_eSecondStat)
                    {
                        case ESecondStat.HEALTH:
                            s.SetHealth(_amount);
                            break;
                        case ESecondStat.HAPPINESS:
                            s.SetHappiness(_amount);
                            break;
                        case ESecondStat.TRUST:
                            s.SetTrust(_amount);
                            break;
                        case ESecondStat.PAY:
                            s.SetPay(_amount);
                            break;
                        case ESecondStat.MUTINY:
                            break;
                        case ESecondStat.DESIRED_PAY:
                            break;
                    }
                }
            }
            public void AddAllSecondStat(ESecondStat _eSecondStat, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                    return;

                foreach (Second s in EmployedSeconds)
                {
                    switch (_eSecondStat)
                    {
                        case ESecondStat.HEALTH:
                            s.AddHealth(_amount);
                            break;
                        case ESecondStat.HAPPINESS:
                            s.AddHappiness(_amount);
                            break;
                        case ESecondStat.TRUST:
                            s.AddTrust(_amount);
                            break;
                        case ESecondStat.PAY:
                            s.AddPay(_amount);
                            break;
                        case ESecondStat.MUTINY:
                            break;
                        case ESecondStat.DESIRED_PAY:
                            break;
                    }
                }
            }
            public int GetSecondStat(ESecondStat _eSecondStat, string _name)
            {
                if (EmployedSeconds.Count == 0)
                    return 0;

                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                return s.GetHealth();
                            case ESecondStat.HAPPINESS:
                                return s.GetHappiness();
                            case ESecondStat.TRUST:
                                return s.GetTrust();
                            case ESecondStat.PAY:
                                return s.GetPay();
                            case ESecondStat.MUTINY:
                                return s.GetMutiny();
                            case ESecondStat.DESIRED_PAY:
                                return s.GetDesiredPay();
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public void SetSecondStat(ESecondStat _eSecondStat, string _name, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                    return;

                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                s.SetHealth(_amount);
                                break;
                            case ESecondStat.HAPPINESS:
                                s.SetHappiness(_amount);
                                break;
                            case ESecondStat.TRUST:
                                s.SetTrust(_amount);
                                break;
                            case ESecondStat.PAY:
                                s.SetPay(_amount);
                                break;
                            case ESecondStat.MUTINY:
                                break;
                            case ESecondStat.DESIRED_PAY:
                                break;
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public void AddSecondStat(ESecondStat _eSecondStat, string _name, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                    return;

                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                s.AddHealth(_amount);
                                break;
                            case ESecondStat.HAPPINESS:
                                s.AddHappiness(_amount);
                                break;
                            case ESecondStat.TRUST:
                                s.AddTrust(_amount);
                                break;
                            case ESecondStat.PAY:
                                s.AddPay(_amount);
                                break;
                            case ESecondStat.MUTINY:
                                break;
                            case ESecondStat.DESIRED_PAY:
                                break;
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public bool SecondStatUnder(ESecondStat _eSecondStat, string _name, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                {
                    throw new System.Exception("Crew is empty");
                }
                    
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                return s.GetHealth() < _amount;
                            case ESecondStat.HAPPINESS:
                                return s.GetHappiness() < _amount;
                            case ESecondStat.TRUST:
                                return s.GetTrust() < _amount;
                            case ESecondStat.PAY:
                                return s.GetPay() < _amount;
                            case ESecondStat.MUTINY:
                                return s.GetMutiny() < _amount;
                            case ESecondStat.DESIRED_PAY:
                                return s.GetDesiredPay() < _amount;
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public bool SecondStatOver(ESecondStat _eSecondStat, string _name, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                {
                    throw new System.Exception("Crew is empty");
                }
                    
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                return s.GetHealth() > _amount;
                            case ESecondStat.HAPPINESS:
                                return s.GetHappiness() > _amount;
                            case ESecondStat.TRUST:
                                return s.GetTrust() > _amount;
                            case ESecondStat.PAY:
                                return s.GetPay() > _amount;
                            case ESecondStat.MUTINY:
                                return s.GetMutiny() > _amount;
                            case ESecondStat.DESIRED_PAY:
                                return s.GetDesiredPay() > _amount;
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public bool SecondStatEqual(ESecondStat _eSecondStat, string _name, int _amount)
            {
                if (EmployedSeconds.Count == 0)
                {
                    throw new System.Exception("Crew is empty");
                }
                    
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_name))
                        switch (_eSecondStat)
                        {
                            case ESecondStat.HEALTH:
                                return s.GetHealth() == _amount;
                            case ESecondStat.HAPPINESS:
                                return s.GetHappiness() == _amount;
                            case ESecondStat.TRUST:
                                return s.GetTrust() == _amount;
                            case ESecondStat.PAY:
                                return s.GetPay() == _amount;
                            case ESecondStat.MUTINY:
                                return s.GetMutiny() == _amount;
                            case ESecondStat.DESIRED_PAY:
                                return s.GetDesiredPay() == _amount;
                        }
                }
                throw new System.Exception("Given name "+ name +" do not exist in crew list");
            }
            public int GetCrewPay()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += (int)s.GetPay();
                return res + CrewmateCount() * data.crewmateSalary;
            }
            public int GetPayDifference()
            {
                return GetAverageStat(ESecondStat.PAY) - data.crewmateSalary;
            }
        #endregion
        
        #region Crewmates
            public int CrewmateCount() 
            {
                return CrewmateManager.GetCrewmateTotal();
            }
            public void AddCrewmatePay(int _pay) 
            {
                data.crewmateSalary += _pay;
                if (data.crewmateSalary < 1)
                    data.crewmateSalary = 1;
            }
        #endregion

        #region Captain
            public Captain GetCaptain() {return captain;}  
        #endregion

        #region Sailor Skils
            public void AddSkillLevel(string _sailorName, string _skillName, int _xp = 1)
            {
                Role role = GetRoleByString(_skillName);
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(_sailorName))
                    {
                        s.AddSkillXp(role.Id, _xp);
                        return;
                    }
                }
                if (_sailorName.Equals(captain.GetName()))
                {
                    captain.AddSkillXp(role.Id, _xp);
                }
                throw new System.Exception("Given name"+ _sailorName +" do not exist in crew list");
            }
        #endregion

        #region Roles
            public List<Role> GetRoles() {return crewRoles;}
            public void SetSecondRole(Second _sailor, string _roleName)
            {
                Role role = null;
                foreach(Role r in crewRoles)
                {
                    if (r.roleName.Equals(_roleName))
                        role = r; 
                }
                if (role)
                {
                    _sailor.SetRole(role);
                    QuestObserver.Instance.OnCrewRoleChanged.Invoke(ECrewStat.ROLE);
                }
            }
            public int GetSecondWithRole(ERoleId _roleId)
            {
                int number = 0;
                foreach (Second character in EmployedSeconds)
                {
                    if (character.GetRole().Id == _roleId)
                        number++;
                }
                return number;
            }
            public Role GetRoleByString(string _roleName)
            {
                foreach (Role r in crewRoles)
                    if (r.roleName.Equals(_roleName))
                        return r;
                        
                return null;
            }
            public Role GetRoleById(ERoleId _roleID)
            {
                foreach (Role r in crewRoles)
                    if (r.id == _roleID)
                        return r;
                        
                return null;
            }
            public bool HasSecondWithRole(ERoleId _role)
            {
                foreach (Second character in EmployedSeconds)
                {
                    if (character.GetRole().Id == _role)
                        return true;
                }
                return false;
            }
        #endregion

        #region Events
            public void DayPassed()
            {
                data.money -= GetCrewPay();
                if (data.money < 0)
                {
                    // Values are tbd
                    AddAllSecondStat(ESecondStat.HAPPINESS,data.money);
                    AddAllSecondStat(ESecondStat.TRUST,data.money*2);

                    data.money = 0;
                }
                else
                {
                    // Values are tbd
                    AddAllSecondStat(ESecondStat.HAPPINESS,1);
                    AddAllSecondStat(ESecondStat.TRUST,2);
                }

                int missingFood = inventory.GetItemAmount("Food") - TotalCrewCount()+1;
                inventory.UseItem("Food", TotalCrewCount()+1);
                if (missingFood < 0)
                {
                    // Values are tbd
                    AddAllSecondStat(ESecondStat.HAPPINESS,missingFood);
                    AddAllSecondStat(ESecondStat.TRUST,missingFood * 2);
                }
                else
                {
                    // Values are tbd
                    AddAllSecondStat(ESecondStat.HAPPINESS,5);
                    AddAllSecondStat(ESecondStat.TRUST,10);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MUTINY, GetAverageStat(ESecondStat.MUTINY));
            }
        #endregion

        #region Location
            public void SetLocation(ELocationId loc) 
            {
                QuestObserver.Instance.OnLocationChanged.Invoke(loc);
            }
            public string GetCurrentLocationTitle() 
            {
                return location;
            }
        #endregion

        public Second GetSecondInAllSecondsByName(string name)
        {
            foreach (Second s in AllSeconds)
            {
                if (s.sailorData.sailorName.Equals(name))
                {
                    return s;
                }
            }
            return null;
        }
        public Second GetSecondInAllSecondsById(int id)
        {
            foreach (Second s in AllSeconds)
            {
                if (s.secondData.id == id)
                {
                    return s;
                }
            }
            return null;
        }
        public void AddHelpPage(int id)
        {
            data.unlockedHelpPageIds.Add(id);
        }
    }
}
