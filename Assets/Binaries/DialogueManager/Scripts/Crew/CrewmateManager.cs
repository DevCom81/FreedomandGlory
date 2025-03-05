using System.Collections;
using System.Collections.Generic;
using Quests;
using UnityEngine;

namespace CrewManagement
{
    public class CrewmateManager
    {
        #region Champs
        //CONSTANTS
        const float _crewmateBonusCoef = 0.1f;
        const float _otherRoleBonusCoef = 0.3f;
        //PRIVATE
        public SerializableDictionary<ERoleId,int> _crewmateDictionary = new SerializableDictionary<ERoleId, int>();
        #endregion

        #region Methods
        #region Accessors
            public int GetCrewmateTotal()
            {
                int crewmateTotal = 0;
                foreach(KeyValuePair<ERoleId,int> keyValue in _crewmateDictionary)
                {
                    crewmateTotal += keyValue.Value;
                }
                return crewmateTotal;
            }
            public int GetCrewmatesByRole(ERoleId roleId)
            {
                if (_crewmateDictionary.ContainsKey(roleId))
                    return _crewmateDictionary[roleId];
                else
                    return 0;
            }
            public float GetCrewmatesBonus(ERoleId roleId)
            {
                float bonus = 1;
                if (_crewmateDictionary.ContainsKey(roleId))
                {
                    if (roleId == ERoleId.CREWMATE)
                        bonus += _crewmateDictionary[roleId] * _crewmateBonusCoef;
                    else
                        bonus += _crewmateDictionary[roleId] * _otherRoleBonusCoef;
                }
                return bonus;
            }
        #endregion
            public void AddCrewmate(int crewmateNumber = 1)
            {
                if (_crewmateDictionary.ContainsKey(ERoleId.CREWMATE))
                {
                    _crewmateDictionary[ERoleId.CREWMATE] += crewmateNumber;
                }
                else
                {
                    _crewmateDictionary.Add(ERoleId.CREWMATE, crewmateNumber);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void AddCrewmate(ERoleId roleId, int crewmateNumber = 1)
            {
                if (_crewmateDictionary.ContainsKey(roleId))
                {
                    _crewmateDictionary[roleId] += crewmateNumber;
                }
                else
                {
                    _crewmateDictionary.Add(roleId, crewmateNumber);
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void RemoveCrewmate(int crewmateNumber = 1)
            {
                if (_crewmateDictionary.ContainsKey(ERoleId.CREWMATE))
                {
                    if (_crewmateDictionary[ERoleId.CREWMATE] > 0)
                        _crewmateDictionary[ERoleId.CREWMATE] -= crewmateNumber;
                }
                QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.NUMBER_OF_CREWMATES, GetCrewmateTotal());
            }
            public void RemoveCrewmate(ERoleId roleId, int crewmateNumber = 1)
            {
                if (_crewmateDictionary.ContainsKey(roleId))
                {
                    if (_crewmateDictionary[roleId] > 0)
                        _crewmateDictionary[roleId] -= crewmateNumber;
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
