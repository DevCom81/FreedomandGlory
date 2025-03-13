using System;
using System.Collections;
using System.Collections.Generic;
using Quests;
using UnityEngine;

namespace CrewManagement
{
    [Serializable]
    public class CrewmateManagerData
    {
        public SerializableDictionary<ERoleId,int> crewmateDictionary = new SerializableDictionary<ERoleId, int>();
    }
    public class CrewmateManager
    {
        #region Champs
        //CONSTANTS
        const float _crewmateBonusCoef = 0.1f;
        const float _otherRoleBonusCoef = 0.3f;
        //PRIVATE
        [SerializeField] public CrewmateManagerData data = new CrewmateManagerData();
        #endregion

        #region Methods
        #region Accessors
            public int GetCrewmateTotal()
            {
                int crewmateTotal = 0;
                foreach(KeyValuePair<ERoleId,int> keyValue in data.crewmateDictionary)
                {
                    crewmateTotal += keyValue.Value;
                }
                return crewmateTotal;
            }
            public int GetCrewmatesByRole(ERoleId roleId)
            {
                if (data.crewmateDictionary.ContainsKey(roleId))
                    return data.crewmateDictionary[roleId];
                else
                    return 0;
            }
            public float GetCrewmatesBonus(ERoleId roleId)
            {
                float bonus = 1;
                if (data.crewmateDictionary.ContainsKey(roleId))
                {
                    if (roleId == ERoleId.CREWMATE)
                        bonus += data.crewmateDictionary[roleId] * _crewmateBonusCoef;
                    else
                        bonus += data.crewmateDictionary[roleId] * _otherRoleBonusCoef;
                }
                return bonus;
            }
        #endregion
            public void AddCrewmate(int crewmateNumber = 1)
            {
                if (data.crewmateDictionary.ContainsKey(ERoleId.CREWMATE))
                {
                    data.crewmateDictionary[ERoleId.CREWMATE] += crewmateNumber;
                }
                else
                {
                    data.crewmateDictionary.Add(ERoleId.CREWMATE, crewmateNumber);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void AddCrewmate(ERoleId roleId, int crewmateNumber = 1)
            {
                if (data.crewmateDictionary.ContainsKey(roleId))
                {
                    data.crewmateDictionary[roleId] += crewmateNumber;
                }
                else
                {
                    data.crewmateDictionary.Add(roleId, crewmateNumber);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void RemoveCrewmate(int crewmateNumber = 1)
            {
                if (data.crewmateDictionary.ContainsKey(ERoleId.CREWMATE))
                {
                    if (data.crewmateDictionary[ERoleId.CREWMATE] > 0)
                        data.crewmateDictionary[ERoleId.CREWMATE] -= crewmateNumber;
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void RemoveCrewmate(ERoleId roleId, int crewmateNumber = 1)
            {
                if (data.crewmateDictionary.ContainsKey(roleId))
                {
                    if (data.crewmateDictionary[roleId] > 0)
                        data.crewmateDictionary[roleId] -= crewmateNumber;
                }
                else
                {
                    throw new System.Exception("No crewmates found with role : " + roleId.ToString());
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
        #endregion
    }
}
