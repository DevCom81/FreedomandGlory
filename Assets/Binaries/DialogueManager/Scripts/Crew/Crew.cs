using System;
using System.Collections.Generic;
using InventoryManagement;
using Quests;
using Stat;
using StoryManager;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace CrewManagement
{
    [CreateAssetMenu(fileName = "Crew", menuName = "Crew & Ship/Crew", order = 2)]
    public class Crew : ScriptableObject
    {
        #region Champs
        //PUBLIC
        public Captain captain;
        public string shipName;
        public ShipStat shipStat;
        public string location = "Unknown Location";
        public int crewmateSalary = 1;
        public AvailableItemList availableItemList;
        public Inventory inventory;
        public List<Second> allSeconds;
        public List<Second> employedSeconds;
        public List<Role> crewRoles = new List<Role>();

        //PRIVATE
        private CrewmateManager crewmateManager = new CrewmateManager();
        public int money;

        public ShipStat ShipStat { get => shipStat; set => shipStat = value; }
        public List<Second> EmployedSeconds { get => employedSeconds; set => employedSeconds = value; }
        public List<Second> AllSeconds { get => allSeconds; set => allSeconds = value; }
        public CrewmateManager CrewmateManager { get => crewmateManager; set => crewmateManager = value; }
        #endregion
        #region Events
        #endregion
        #region Inventory and Money
        //inventory

        //Money
        public int GetMoney() {return money;}
            public void SetMoney(int money) 
            {
                this.money = money;
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, this.money);
            }
            public void AddMoney(int money) 
            {
                this.money += money;
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, this.money);
            }
            public int GetCrewMateSalary() {return crewmateSalary;}
        #endregion

        #region Seconds list
            public List<Second> GetSeconds() {return EmployedSeconds;}
            public void AddSecond(int secondId)
            {
                foreach (Second s in AllSeconds)
                {
                    if (s.Id == secondId)
                    {
                        AddSecond(s);
                    }
                }
            }
            private void AddSecond(Second second)
            {
                if (!EmployedSeconds.Contains(second))
                {
                    EmployedSeconds.Add(second);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, EmployedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCrewCount());
                }
                else
                    throw new System.Exception(second.sailorName + " is already in the crew");
            }
            public void RemoveSecond(int secondId)
            {
                foreach (Second s in AllSeconds)
                {
                    if (s.Id == secondId)
                    {
                        RemoveSecond(s);
                    }
                }
            }
            private void RemoveSecond(Second second)
            {
                if (EmployedSeconds.Contains(second))
                {
                    EmployedSeconds.Remove(second);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, EmployedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCrewCount());
                }
                else
                    throw new System.Exception(second.sailorName + " is not part of the crew");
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
            
        #endregion
            #region oldStat
            //Health 
            public int GetHealthAverage()
            {
                if (EmployedSeconds.Count == 0)
                    return 0;
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += s.GetHealth();
                return res/EmployedSeconds.Count;
            }
            public void SetHealth(int health)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.SetHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                }
            }
            public void AddHealth(int health)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.AddHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                }
            }
            public int GetSecondHealth(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetHealth();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondHealth(string name, int health)
            {
                if (name.Equals(captain.GetName()))
                {
                    captain.SetHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                    return;
                }
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.SetHealth(health);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void AddSecondHealth(string name, int health)
            {
                if (name.Equals(captain.GetName()))
                {
                    captain.AddHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                    return;
                }
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.AddHealth(health);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondHealthUnder(int value)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetHealth()<=value)
                        return true;
                }
                return false;
            }
            //Hapiness
            public int GetHappinessAverage()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += s.GetHappiness();
                return res/EmployedSeconds.Count;
            }
            public void SetHappiness(int happiness)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.SetHappiness(happiness);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                }
            }
            public void AddHappiness(int happiness)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.AddHappiness(happiness);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                }
            }
            public int GetSecondHappiness(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetHappiness();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondHappiness(string name, int happiness)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.SetHappiness(happiness);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void AddSecondHappiness(string name, int happiness)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.AddHappiness(happiness);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondHappinessUnder(int value)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetHappiness()<=value)
                        return true;
                }
                return false;
            }
            //Trust
            public int GetTrustAverage()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += s.GetTrust();
                return res/EmployedSeconds.Count;
            }
            public void SetTrust(int trust)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.SetTrust(trust);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                }
            }
            public void AddTrust(int trust)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.AddTrust(trust);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                }
            }
            public int GetSecondTrust(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetTrust();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondTrust(string name, int trust)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.SetTrust(trust);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void AddSecondTrust(string name, int trust)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.AddTrust(trust);
                        QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            } 
            public bool SecondTrustUnder(int value)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetTrust()<=value)
                        return true;
                }
                return false;
            }
            //Pay
            public int GetCrewPay()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += (int)s.GetPay();
                return res + CrewmateCount() * crewmateSalary;
            }
            public int GetAvgSecondPay()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += (int)s.GetPay();
                return res/math.max(EmployedSeconds.Count,1);
            }
            public int GetCrewmatePay() {return crewmateSalary;}
            public int GetPayDifference()
            {
                return GetAvgSecondPay() - crewmateSalary;
            }
            public void SetSecondPay(int pay)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.SetPay(pay);
                }
            }
            public void AddSecondPay(int pay)
            {
                foreach (Second s in EmployedSeconds)
                {
                    s.AddPay(pay);
                }
            }
            public int GetSecondPay(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetPay();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondPay(string name, int pay)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.SetPay(pay);
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void AddSecondPay(string name, int pay)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.AddPay(pay);
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            //Desired Pay
            public int GetSecondDesiredPay(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        return s.GetDesiredPay()-captain.GetReputation("Crew");
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondDesiredPayUnder(int value)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetDesiredPay()<=value)
                        return true;
                }
                return false;
            }
            //Mutiny
            public int GetMunityAverage()
            {
                int res = 0;
                foreach (Second s in EmployedSeconds)
                    res += s.GetMutiny();
                return res/EmployedSeconds.Count;
            }
            public int GetSecondMutiny(string name)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetMutiny();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondMutinyUnder(int value)
            {
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetMutiny()<=value)
                        return true;
                }
                return false;
            }
        
        #endregion
        
        #region Crewmates
            public int CrewmateCount() 
            {
                return CrewmateManager.GetCrewmateTotal();
            }
            public void AddCrewmatePay(int pay) 
            {
                crewmateSalary += pay;
                if (crewmateSalary < 1)
                    crewmateSalary = 1;
            }
        #endregion

        #region Captain
            public Captain GetCaptain() {return captain;}  
        #endregion

        #region Sailor Skils
            public void AddSkillLevel(string sailorName, string skillName, int xp = 1)
            {
                Role role = GetRoleByString(skillName);
                foreach (Second s in EmployedSeconds)
                {
                    if (s.GetName().Equals(sailorName))
                    {
                        s.AddSkillXp(role.Id, xp);
                        return;
                    }
                }
                if (sailorName.Equals(captain.GetName()))
                {
                    captain.AddSkillXp(role.Id, xp);
                }
                throw new System.Exception("Given name"+ sailorName +" do not exist in crew list");
            }
        #endregion

        #region Roles
            public List<Role> GetRoles() {return crewRoles;}
            public void SetSecondRole(Second sailor, string roleName)
            {
                Role role = null;
                foreach(Role r in crewRoles)
                {
                    if (r.roleName.Equals(roleName))
                        role = r; 
                }
                if (role)
                {
                    sailor.SetRole(role);
                    QuestObserver.Instance.OnCrewRoleChanged.Invoke(ECrewStat.ROLE);
                }
            }
            public int GetSecondWithRole(ERoleId roleId)
            {
                int number = 0;
                foreach (Second character in EmployedSeconds)
                {
                    if (character.GetRole().Id == roleId)
                        number++;
                }
                return number;
            }
            public Role GetRoleByString(string roleName)
            {
                foreach (Role r in crewRoles)
                    if (r.roleName.Equals(roleName))
                        return r;
                        
                return null;
            }
            public Role GetRoleById(ERoleId roleID)
            {
                foreach (Role r in crewRoles)
                    if (r.id == roleID)
                        return r;
                        
                return null;
            }
            public bool HasSecondWithRole(ERoleId role)
            {
                foreach (Second character in EmployedSeconds)
                {
                    if (character.GetRole().Id == role)
                        return true;
                }
                return false;
            }
        #endregion

        #region Events
            public void DayPassed()
            {
                money -= GetCrewPay();
                if (money < 0)
                {
                    // Values are tbd
                    AddHappiness(money);
                    AddTrust(money*2);

                    money = 0;
                }
                else
                {
                    // Values are tbd
                    AddHappiness(1);
                    AddTrust(2);
                }

                int missingFood = inventory.GetItemAmount("Food") - TotalCrewCount()+1;
                inventory.UseItem("Food", TotalCrewCount()+1);
                if (missingFood < 0)
                {
                    // Values are tbd
                    AddHappiness(missingFood);
                    AddTrust(missingFood * 2);
                }
                else
                {
                    // Values are tbd
                    AddHappiness(5);
                    AddTrust(10);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MUTINY, GetMunityAverage());
            }
        #endregion

        #region Location
            public void SetLocation(string loc) 
            {
                location = loc;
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
                if (s.sailorName.Equals(name))
                {
                    return s;
                }
            }
            return null;
        }
    }
}
