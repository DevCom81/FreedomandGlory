using System;
using System.Collections.Generic;
using Inventory;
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
        public List<Second> _employedSeconds;
        public List<Second> _allSeconds;
        public Captain _captain;
        public List<Role> _crewRoles = new List<Role>();
        public string _shipName;
        public ShipStat _shipStat;
        public string _location = "Unknown Location";
        public int _crewmateSalary = 1;
        public AvailableItemList _availableItemList;

        //PRIVATE
        private System.Random _random = new System.Random();
        public SerializableDictionary<ItemData, int> _inventoryItems = new SerializableDictionary<ItemData, int>();
        public CrewmateManager _crewmateManager = new CrewmateManager();
        public int _money;

        public ShipStat ShipStat { get => _shipStat; set => _shipStat = value; }
        #endregion
        #region Events
        #endregion
        #region Inventory and Money
        //inventory
        public SerializableDictionary<ItemData, int> GetInventoryItems() {return _inventoryItems;}
            public void AddItemToInventory(ItemData item) 
            { 
                if (_inventoryItems.ContainsKey(item))
                {
                    _inventoryItems[item]++;
                }
                else
                {
                    _inventoryItems.Add(item,1);
                }
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            public void AddItemToInventory(ItemData item, int amount) 
            { 
                if (_inventoryItems.ContainsKey(item))
                {
                    _inventoryItems[item]+=amount;
                }
                else
                {
                    _inventoryItems.Add(item,amount);
                }
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            public void AddItemToInventory(string itemId, int amount) 
            { 
                ItemData itemData = _availableItemList.GetItemDataFromId(itemId);
                AddItemToInventory(itemData, amount);

            }
            public bool HasInventoryItem(string itemId)
            {
                foreach(ItemData item in _inventoryItems.Keys)
                {
                    if (itemId.Equals(item._itemId))
                        return true;
                }
                return false;
            }
            public void UseItem(string itemId)
            {
                if (!HasInventoryItem(itemId))
                    return;
                
                ItemData itemData = GetItemById(itemId);
                if(_inventoryItems[itemData] > 1)
                    _inventoryItems[itemData]--;
                else
                    _inventoryItems.Remove(itemData);
                QuestObserver.Instance.OnInventoryChanged.Invoke();

            }
            public void UseItem(string itemId, int num)
            {
                if (!HasInventoryItem(itemId))
                    return;
                
                ItemData itemData = GetItemById(itemId);
                if(_inventoryItems[itemData] > num)
                    _inventoryItems[itemData] -= num;
                else
                    _inventoryItems.Remove(itemData);
                QuestObserver.Instance.OnInventoryChanged.Invoke();

            }
            public void ClearInventory()
            {
                _inventoryItems.Clear();
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            private ItemData GetItemById(string itemId)
            {
                foreach(ItemData item in _inventoryItems.Keys)
                {
                    if (itemId.Equals(item._itemId))
                        return item;
                }
                return null;
            }
            public int GetItemNumber(string itemId)
            {
                foreach(ItemData item in _inventoryItems.Keys)
                {
                    if (itemId.Equals(item._itemId))
                        return _inventoryItems[item];
                }
                return 0;
            }

        //Money
            public int GetMoney() {return _money;}
            public void SetMoney(int money) 
            {
                _money = money;
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, _money);
            }
            public void AddMoney(int money) 
            {
                _money += money;
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MONEY, _money);
            }
            public int GetCrewMateSalary() {return _crewmateSalary;}
        #endregion

        #region Seconds list
            public List<Second> GetSeconds() {return _employedSeconds;}
            public void AddSecond(int secondId)
            {
                foreach (Second s in _allSeconds)
                {
                    if (s.Id == secondId)
                    {
                        AddSecond(s);
                    }
                }
            }
            public void AddSecond(Second sailor)
            {
                if (!_employedSeconds.Contains(sailor))
                {
                    _employedSeconds.Add(sailor);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, _employedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCount());
                }
                else
                    throw new System.Exception(sailor.name + " is already in the crew");
            }
            public void RemoveSecond(Second sailor)
            {
                if (_employedSeconds.Contains(sailor))
                {
                    _employedSeconds.Remove(sailor);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_SECONDS, _employedSeconds.Count);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCount());
                }
                else
                    throw new System.Exception(sailor.name + " is not part of the crew");
            }
            public int SecondCount() {return _employedSeconds.Count;}
            public int TotalCount() {return _employedSeconds.Count + _crewmateManager.GetCrewmateTotal();}
        #endregion

        #region Seconds Stats
            //Health 
            public int GetHealthAverage()
            {
                int res = 0;
                foreach (Second s in _employedSeconds)
                    res += s.GetHealth();
                return res/_employedSeconds.Count;
            }
            public void SetHealth(int health)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.SetHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                }
            }
            public void AddHealth(int health)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.AddHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                }
            }
            public int GetSecondHealth(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetHealth();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondHealth(string name, int health)
            {
                if (name.Equals(_captain.GetName()))
                {
                    _captain.SetHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                    return;
                }
                foreach (Second s in _employedSeconds)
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
                if (name.Equals(_captain.GetName()))
                {
                    _captain.AddHealth(health);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HEALTH, GetHealthAverage());
                    return;
                }
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
                    res += s.GetHappiness();
                return res/_employedSeconds.Count;
            }
            public void SetHappiness(int happiness)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.SetHappiness(happiness);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                }
            }
            public void AddHappiness(int happiness)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.AddHappiness(happiness);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.HAPPINESS, GetHappinessAverage());
                }
            }
            public int GetSecondHappiness(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetHappiness();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondHappiness(string name, int happiness)
            {
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
                    res += s.GetTrust();
                return res/_employedSeconds.Count;
            }
            public void SetTrust(int trust)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.SetTrust(trust);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                }
            }
            public void AddTrust(int trust)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.AddTrust(trust);
                    QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TRUST, GetTrustAverage());
                }
            }
            public int GetSecondTrust(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetTrust();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondTrust(string name, int trust)
            {
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
                    res += (int)s.GetPay();
                return res + GetCrewmateTotal() * _crewmateSalary;
            }
            public int GetAvgSecondPay()
            {
                int res = 0;
                foreach (Second s in _employedSeconds)
                    res += (int)s.GetPay();
                return res/math.max(_employedSeconds.Count,1);
            }
            public int GetCrewmatePay() {return _crewmateSalary;}
            public int GetPayDifference()
            {
                return GetAvgSecondPay() - _crewmateSalary;
            }
            public void SetSecondPay(int pay)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.SetPay(pay);
                }
            }
            public void AddSecondPay(int pay)
            {
                foreach (Second s in _employedSeconds)
                {
                    s.AddPay(pay);
                }
            }
            public int GetSecondPay(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetPay();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondPay(string name, int pay)
            {
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.AddPay(pay);
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            //Interest
            public string GetSecondInterestString(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetInterestsString();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public string[] GetSecondInterestArray(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetInterestsArray();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public void SetSecondInterest(string name, string interest)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        s.SetInterest(interest);
                        return;
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }            
            public void AddSecondInterest(string name, string interest)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        s.AddInterest(interest);
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            //Desired Pay
            public int GetSecondDesiredPay(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                    {
                        return s.GetDesiredPay()-_captain.GetReputation("Crew");
                    }
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondDesiredPayUnder(int value)
            {
                foreach (Second s in _employedSeconds)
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
                foreach (Second s in _employedSeconds)
                    res += s.GetMutiny();
                return res/_employedSeconds.Count;
            }
            public int GetSecondMutiny(string name)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(name))
                        return s.GetMutiny();
                }
                throw new System.Exception("Given name"+ name +" do not exist in crew list");
            }
            public bool SecondMutinyUnder(int value)
            {
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetMutiny()<=value)
                        return true;
                }
                return false;
            }
        #endregion
        
        #region Crewmates
            public void AddCrewmate(int crewmateNumber = 1) 
            {
                _crewmateManager.AddCrewmate(crewmateNumber);
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, _crewmateManager.GetCrewmateTotal());
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCount());
            }
            public void AddCrewmate(ERoleId roleId, int crewmateNumber = 1) 
            {
                _crewmateManager.AddCrewmate(roleId, crewmateNumber);
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, _crewmateManager.GetCrewmateTotal());
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.TOTAL_CREW_SIZE, TotalCount());
            }
            public void RemoveCrewmate(int crewmateNumber = 1) 
            {
                _crewmateManager.RemoveCrewmate(crewmateNumber);
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, _crewmateManager.GetCrewmateTotal());
            }
            public void RemoveCrewmate(ERoleId roleId, int crewmateNumber = 1) 
            {
                _crewmateManager.RemoveCrewmate(roleId, crewmateNumber);
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, _crewmateManager.GetCrewmateTotal());
            }
            public int GetCrewmateTotal() 
            {
                return _crewmateManager.GetCrewmateTotal();
            }
            public int GetCrewmatesByRole(ERoleId roleId) 
            {
                return _crewmateManager.GetCrewmatesByRole(roleId);
            }
            public float GetCrewmatesBonus(ERoleId roleId) 
            {
                return _crewmateManager.GetCrewmatesBonus(roleId);
            }
            public void AddCrewmatePay(int pay) 
            {
                _crewmateSalary += pay;
                if (_crewmateSalary < 1)
                    _crewmateSalary = 1;
            }
        #endregion

        #region Captain
            public Captain GetCaptain() {return _captain;}
            public string GetCaptainName() {return _captain.GetName();}    
        #endregion

        #region Sailor Skils
            public void AddSkillLevel(string sailorName, string skillName, int xp = 1)
            {
                Role role = GetRole(skillName);
                foreach (Second s in _employedSeconds)
                {
                    if (s.GetName().Equals(sailorName))
                    {
                        s.AddSkillXp(role.Id, xp);
                        return;
                    }
                }
                if (sailorName.Equals(_captain.GetName()))
                {
                    _captain.AddSkillXp(role.Id, xp);
                }
                throw new System.Exception("Given name"+ sailorName +" do not exist in crew list");
            }
        #endregion

        #region Roles
            public List<Role> GetRoles() {return _crewRoles;}
            public void SetSecondRole(Second sailor, string roleName)
            {
                Role role = null;
                foreach(Role r in _crewRoles)
                {
                    if (r._name.Equals(roleName))
                        role = r; 
                }
                if (role)
                {
                    sailor.SetRole(role);
                    QuestObserver.Instance.OnCrewRoleChanged.Invoke(ECrewStat.ROLE);
                }
            }
            public int GetSecondByRole(ERoleId roleId)
            {
                int number = 0;
                foreach (Second character in _employedSeconds)
                {
                    if (character.GetRole().Id == roleId)
                        number++;
                }
                return number;
            }
            public Role GetRole(string roleName)
            {
                foreach (Role r in _crewRoles)
                    if (r._name.Equals(roleName))
                        return r;
                        
                return null;
            }
            public Role GetRole(ERoleId roleID)
            {
                foreach (Role r in _crewRoles)
                    if (r._id == roleID)
                        return r;
                        
                return null;
            }
            public bool HasCrewCharacterWithRole(ERoleId role)
            {
                foreach (Second character in _employedSeconds)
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
                _money -= GetCrewPay();
                if (_money < 0)
                {
                    AddHappiness(_money);
                    AddTrust(_money*2);
                    _money = 0;
                }
                else
                {
                    AddHappiness(1);
                    AddTrust(2);
                }

                int missingFood = GetItemNumber("Food") - TotalCount()+1;
                UseItem("Food", TotalCount()+1);
                if (missingFood < 0)
                {
                    AddHappiness(missingFood);
                    AddTrust(missingFood * 2);
                }
                else
                {
                    AddHappiness(5);
                    AddTrust(10);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.MUTINY, GetMunityAverage());
            }
        #endregion

        #region Location
            public void SetLocation(string loc) 
            {
                _location = loc;
                QuestObserver.Instance.OnLocationChanged.Invoke(loc);
            }
            public string GetCurrentLocationTitle() 
            {
                return _location;
            }
        #endregion

        public Second GetSecondInAllSecondsByName(string name)
        {
            foreach (Second s in _allSeconds)
            {
                if (s._name.Equals(name))
                {
                    return s;
                }
            }
            return null;
        }
    }
}
