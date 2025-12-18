using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CrewManagement;
using Managers;
using Quests;
using UnityEngine;

namespace MyNameSpace
{
    public class PassageParser : MonoBehaviour
    {
    #region Fields
    [SerializeField] private Crew crew;
    public Dictionary<int,int> sailorsInStory = new Dictionary<int,int>(); 
    private System.Random random = new System.Random();
    private Dictionary<string, int> txtVariable = new Dictionary<string, int>();
    #endregion

    #region Methods
    public string ApplyTextTags(string passageBody)
    {
        string[] passageWords = passageBody.Trim().Split(' ', '.', '\n');
        string buffer = passageBody.Trim();

        if(buffer.Contains("[Cap]"))
        {
        buffer = buffer.Replace("[Cap]", crew.GetCaptain().GetName());
        }
        if(buffer.Contains("[Ship]"))
        {
            buffer = buffer.Replace("[Ship]", crew.data.shipName);
        }
        if(buffer.Contains("[Location]"))
        {
            buffer = buffer.Replace("[Location]", crew.location);
        }
        if(buffer.Contains("[Stat]"))
        {
            //[Stat|S1|Interest] => replaced by the interest of "S1"
        }
        foreach(string word in passageWords)
        {
            if(word.Contains("[!"))
            {
                int conditionStart = buffer.IndexOf("[!");
                int conditionEnd = buffer.IndexOf("[/!]", conditionStart);
                
                string conditionArgs = word.Replace("[!", "").Replace("]", "").Trim();

                string conditionalText = buffer.Substring(conditionStart, conditionEnd - conditionStart);

                buffer = buffer.Remove(conditionEnd, 4);

                if (!CheckConditionalText(conditionArgs))
                {
                    buffer = buffer.Replace(conditionalText,"");
                }
                else
                {
                    buffer = buffer.Replace(word, "");
                }
            }
            
            if(word.Contains("Sailor|"))
            {
                int tagEnd = word.IndexOf(']');
                string sailorArgs= word.Replace("[Sailor|", "").Replace("]", "").Trim();

                if (sailorArgs.Contains("Get"))
                {
                    Second sailor = GetSailor(sailorArgs.Substring(0,1));
                    string sailorDataString = GetSailorData(sailor, sailorArgs.Substring(4));
                    buffer = buffer.Replace(word, sailorDataString);
                }
                else
                {
                    Second sailor = GetSailor(sailorArgs);
                    if (sailor != null)
                        buffer = buffer.Replace("[Sailor|"+sailorArgs+"]", sailor.sailorData.sailorName);
                    else
                        buffer = buffer.Replace("[Sailor|"+sailorArgs+"]", "un matelot");
                }
            }
            if(word.Contains("[=>"))
            {
                int tagEnd = word.IndexOf(']');
                string effectArgs= word.Substring(3, tagEnd-3).Replace("]", "").Trim();

                ApplyEffect(effectArgs);

                buffer = buffer.Replace("[=>"+effectArgs+"]", "").Trim();
            }
            if (word.Contains("[var:"))
            {
                int tagEnd = word.IndexOf(']');
                string varArgs= word.Substring(5, tagEnd-5).Replace("]", "").Trim();

                ApplyVar(varArgs);

                buffer = buffer.Replace("[var:"+varArgs+"]", "").Trim();
            }
        }
        return buffer;
    }
    public Second GetSailor(string sailorArgs)
    {
        int sailorInStoryId = -1;
        if (!int.TryParse(sailorArgs.Substring(0,1), out sailorInStoryId))
        {
            throw new Exception("[Sailor] arguments must begin by a number");
        }
        if (sailorsInStory.ContainsKey(sailorInStoryId))
        {
            return crew.GetSeconds()[sailorsInStory[sailorInStoryId]];
        }

        IEnumerable<int> validValuesEnumerable = Enumerable
            .Range(0,crew.SecondCount());

        if(sailorArgs.Length != 1)
        {
            string[] args = sailorArgs.Substring(1).Split('|');

            if (args.Count() == 1)
            {
                string roleName = args[0];
                if (roleName.Contains('!'))
                {
                    roleName = roleName.Substring(1);
                        
                    validValuesEnumerable = validValuesEnumerable
                        .Where(i => !crew.GetSeconds()[i].GetRole().name.Contains(roleName));
                }
                else
                {
                validValuesEnumerable = validValuesEnumerable
                        .Where(i => crew.GetSeconds()[i].GetRole().name.Contains(roleName));
                }
                
            }
            else if (args.Count() == 2)
            {
                float value;
                if (float.TryParse(args[1], out value))
                {
                    // Stats Conditions
                    switch (args[0])
                    {
                        // Health
                        case "HealthOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetHealth()>=value);
                            break;
                        case "HealthUnder" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetHealth()<=value);
                            break;
                        case "HealthEqual" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetHealth() == value);
                            break;
                        //Moral
                        case "MoralOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMoral()>=value);
                            break;
                        case "MoralUnder" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMoral()<=value);
                            break;
                        case "MoralEqual" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMoral() == value);
                            break;
                        //Trust
                        case "TrustOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetTrust()>=value);
                            break;
                        case "TrustUnder" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetTrust()<=value);
                            break;
                        case "TrustEqual" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetTrust() == value);
                            break;
                        //Desired Pay
                        case "DesiredPayOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetDesiredPay()>=value);
                            break;
                        case "DesiredPayUnder" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetDesiredPay()<=value);
                            break;
                        case "DesiredPayEqual" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetDesiredPay() == value);
                            break;
                        //Mutiny
                        case "MutinyOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMutiny()>=value);
                            break;
                        case "MutinyUnder" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMutiny()<=value);
                            break;
                        case "MutinyEqual" : 
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetSeconds()[i].GetMutiny() == value);
                            break;
                        //Crewmate
                        case "PayDifferenceOver" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetPayDifference() >= value);
                            break;
                        case "PayDifferenceUnder" :
                            validValuesEnumerable = validValuesEnumerable
                                .Where(i => crew.GetPayDifference() < value);
                            break;
                    }
                }
            }
        }
        IEnumerable<int> uniqueValidValue = validValuesEnumerable
            .Where(i => !sailorsInStory.Keys.Contains(i));
        
        if (uniqueValidValue.Count() != 0)
            validValuesEnumerable = uniqueValidValue;

        int [] validValues = validValuesEnumerable.ToArray();

        if (validValues.Length == 0)
        {
            return crew.GetSeconds()[random.Next(crew.SecondCount())];
        }

        int sailorId = validValues[random.Next(validValues.Length)];
        sailorsInStory.Add(sailorInStoryId, sailorId);
        return crew.GetSeconds()[sailorId];

    }                
    public void ApplyEffect(string _effectArgs)
    {
        int pipeId = _effectArgs.IndexOf(':');
        if (pipeId == -1)
        {
            throw new Exception("Effect '"+_effectArgs+"' is missing parameter");
        }
        else 
        {
            //-- Parse given effect arguments --
            string effectName = _effectArgs.Substring(0, pipeId);
            string effectParams = _effectArgs.Substring(pipeId+1).Trim();
            string effectValue;
            Sailor affectedSailor = null;

            int pipe2Id = effectParams.IndexOf(':');
            if (pipe2Id != -1)
            {
                string affectedSailorTag = effectParams.Substring(1, 1);
                int affectedSailorId;
                if (int.TryParse(affectedSailorTag, out affectedSailorId))
                {
                    if (affectedSailorId == 0)
                    {
                        affectedSailor = crew.captain;
                        //Debug.Log("Affected Captain");
                    }
                    else
                    {
                        if (!sailorsInStory.ContainsKey(affectedSailorId))
                        {
                            throw new Exception("Sailor n°"+affectedSailorId+" doesn't exist");
                        }
                        affectedSailor = crew.GetSeconds()[sailorsInStory[affectedSailorId]];
                    }
                }
                else
                {
                    throw new Exception(affectedSailorTag + "isn't a number");
                }
                effectValue = effectParams.Substring(pipe2Id+1).Trim();
            }
            else
            {
                effectValue = effectParams;
            }

            //Sailor Stats
                int intValue;
                switch (effectName)
                {
                    //Health
                    case "SetHealth" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.SetSecondStat(ESecondStat.HEALTH,affectedSailor.GetName(), intValue);
                            else
                                crew.SetAllSecondStat(ESecondStat.HEALTH,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "AddHealth" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.AddSecondStat(ESecondStat.HEALTH,affectedSailor.GetName(), intValue);
                            else
                                crew.AddAllSecondStat(ESecondStat.HEALTH,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    //Moral
                    case "SetMoral" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.SetSecondStat(ESecondStat.MORAL,affectedSailor.GetName(), intValue);
                            else
                                crew.SetAllSecondStat(ESecondStat.MORAL, intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "AddMoral" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.AddSecondStat(ESecondStat.MORAL,affectedSailor.GetName(), intValue);
                            else
                                crew.SetAllSecondStat(ESecondStat.MORAL,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    //Trust
                    case "SetTrust" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.SetSecondStat(ESecondStat.TRUST,affectedSailor.GetName(), intValue);
                            else
                                crew.SetAllSecondStat(ESecondStat.TRUST,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "AddTrust" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.AddSecondStat(ESecondStat.TRUST,affectedSailor.GetName(), intValue);
                            else
                                crew.AddAllSecondStat(ESecondStat.TRUST,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    //Pay
                    case "SetPay" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.SetSecondStat(ESecondStat.PAY,affectedSailor.GetName(), intValue);
                            else
                                crew.SetAllSecondStat(ESecondStat.PAY,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "AddSecondPay" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if(affectedSailor != null)
                                crew.AddSecondStat(ESecondStat.PAY,affectedSailor.GetName(), intValue);
                            else
                                crew.AddAllSecondStat(ESecondStat.PAY,intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "AddCrewmatePay" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.AddCrewmatePay(intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    //Skills
                    case "AddSkill" :
                        if(affectedSailor != null)
                            crew.AddSkillLevel(affectedSailor.GetName(), effectValue);
                        else
                            throw new Exception("Effect '"+_effectArgs+"' : must must be apply to a specific Sailor");
                    break;
                    //Money
                    case "AddMoney" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.AddMoney(intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    case "SetMoney" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.SetMoney(intValue);
                        }
                        else
                        {
                            throw new Exception("Effect '"+_effectArgs+"' : value is not a number");
                        }
                    break;
                    // Add Crew Member
                    case "AddSecond" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.AddSecond(intValue);
                        }
                    break;
                    case "AddCrewmate" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.CrewmateManager.AddCrewmate(intValue);
                        }
                    break;
                    case "RemoveCrewmate" :
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.CrewmateManager.RemoveCrewmate(intValue);
                        }
                    break;
                    // General Statistique
                    case "AddReputation" :
                        string[] reputationParams = effectValue.Split(',');
                        crew.GetCaptain().AddReputation(reputationParams[0],int.Parse(reputationParams[1]));
                    break;
                    case "AddShipHealth" :
                        crew.ShipStat.AddHealth(int.Parse(effectValue)); 
                    break;
                    // Dialogue
                    case "Happens" :
                        DialogueManager.Instance.Happens(effectValue);
                        QuestObserver.Instance.OnEventHappens.Invoke(effectValue);
                    break;
                    case "RemoveHappened" :
                        DialogueManager.Instance.RemoveHappened(effectValue);
                    break;
                    case "Unlock" :
                        DialogueManager.Instance.UnlockScene(effectValue);
                    break;
                    case "Lock" :
                        DialogueManager.Instance.UnlockScene(effectValue, false);
                    break;
                    case "UnlockLocation" :
                        LocationManager.Instance.SetLocationLockState(effectValue, true);
                    break;
                    case "LockLocation" :
                        LocationManager.Instance.SetLocationLockState(effectValue, false);
                    break;
                    case "AddEffect":
                        if (affectedSailor != null)
                            affectedSailor.AddEffect(effectValue);
                        else
                            throw new Exception("Effect '"+_effectArgs+"' : must must be apply to a specific Sailor");
                    break;
                    case "UseItem" :
                        crew.inventory.UseItem(effectValue);
                    break;
                    case "AddItem" :
                        string[] itemParams = effectValue.Split(',');
                        int itemQuantity = int.Parse(itemParams[1]);
                        crew.inventory.AddItemToInventory(itemParams[0], itemQuantity);
                        
                        // Tracker les objets reçus si on est dans un contexte de victoire
                        if (CombatRewardTracker.Instance != null)
                        {
                            CombatRewardTracker.Instance.AddRewardItem(itemParams[0], itemQuantity);
                        }
                    break;
                    //Quest
                    case "UnlockQuest":
                        if (int.TryParse(effectValue, out intValue))
                        {
                            QuestManager.Instance.UnlockQuest(intValue);
                        }
                    break;
                    //StorySpecificEvent
                    case "ShareRum":
                        if (int.TryParse(effectValue, out intValue))
                        {
                            ShareRum(intValue);
                        }
                    break;
                    //Help
                    case "UnlockHelp":
                        if (int.TryParse(effectValue, out intValue))
                        {
                            crew.AddHelpPage(intValue);
                        }
                    break;
                    //Save
                    case "Save":
                        if (int.TryParse(effectValue, out intValue))
                        {
                            if (intValue == 0)
                                SaveManager.Instance.SaveGame(true);
                            else
                            {
                                SaveManager.Instance.SaveGame(false);
                            }
                        }
                    break;
                    case "Load" :
                        SaveManager.Instance.LoadGame();
                    break;
                }
        }
    }
    public void ApplyVar(string varString)
    {
        string[] varArgs = varString.Split(':');
        if (varArgs.Count() < 2)
            throw new Exception("ERROR : not enough parameters for var "+varString);
        
        int newVar = random.Next(int.Parse(varArgs[1]));
        txtVariable.Add(varArgs[0],newVar);
    }
    public string GetSailorData(Second sailor, string dataName)
    {
        
        return "";
    }
    public bool TestConditions(List<string> conditions)
    {
        if (conditions.Count() == 0)
            return true;

        foreach (string condition in conditions)
        {
            if (!TestCondition(condition))
                return false;
        }
        return true;
    }
    public bool TestCondition(string condition)
    {
        int pipeId = condition.IndexOf(':');
        if (pipeId == -1)
        {
            throw new Exception("Condition '"+condition+"' is missing parameter");
        }
        else 
        {
                //-- Parse given effect arguments --
            string conditionName = condition.Substring(0, pipeId);
            string conditionParams = condition.Substring(pipeId+1).Trim();
            string conditionValueString;
            Sailor affectedSailor = null;

            int pipe2Id = conditionParams.IndexOf(':');
            if (pipe2Id != -1)
            {
                if (conditionName.Equals("var"))
                {
                    string varName = conditionParams.Substring(0, pipe2Id);
                    string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                    if (!txtVariable.ContainsKey(varName))
                        throw new Exception("ERROR : No variable found with name " + varName);
                    return txtVariable[varName] == int.Parse(varValue);
                }
                if (conditionName.Equals("varBetween"))
                {
                    string varName = conditionParams.Substring(0, pipe2Id);
                    string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                    if (!txtVariable.ContainsKey(varName))
                        throw new Exception("ERROR : No variable found with name " + varName);
                    string[] range = varValue.Split('-');
                    return (txtVariable[varName] >= int.Parse(range[0]))&&(txtVariable[varName] < int.Parse(range[1]));
                }
                if (conditionName.Equals("ReputationOver"))
                {
                    string varName = conditionParams.Substring(0, pipe2Id);
                    string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                    return crew.GetCaptain().GetReputation(varName) >= int.Parse(varValue);
                }
                if (conditionName.Equals("ReputationUnder"))
                {
                    string varName = conditionParams.Substring(0, pipe2Id);
                    string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                    return crew.GetCaptain().GetReputation(varName) < int.Parse(varValue);
                }
                string affectedSailorTag = conditionParams.Substring(1, 1);
                int affectedSailorId;
                if (int.TryParse(affectedSailorTag, out affectedSailorId))
                {
                    if (!sailorsInStory.ContainsKey(affectedSailorId))
                    {
                        throw new Exception("Sailor n°"+affectedSailorId+" doesn't exist");
                    }
                    affectedSailor = crew.GetSeconds()[sailorsInStory[affectedSailorId]];
                }
                else
                {
                    throw new Exception(affectedSailorTag + "isn't a number");
                }
                conditionValueString = conditionParams.Substring(pipe2Id+1).Trim();
            }
            else
            {
                conditionValueString = conditionParams;
            }
            int conditionValueInt;
            if (int.TryParse(conditionValueString, out conditionValueInt))
            {
                switch (conditionName)
                {   
                    //Sailor Stats
                    case "SailorHealthUnder":
                        return crew.GetAverageStat(ESecondStat.HEALTH) < conditionValueInt;
                    case "SailorMoralUnder":
                        return crew.GetAverageStat(ESecondStat.MORAL) < conditionValueInt;
                    case "SailorTrustUnder":
                        return crew.GetAverageStat(ESecondStat.TRUST) < conditionValueInt;
                    case "SailorDesiredPayUnder":
                        return crew.GetAverageStat(ESecondStat.PAY) < conditionValueInt;
                    case "SailorMutinyUnder":
                        return crew.GetAverageStat(ESecondStat.MUTINY) < conditionValueInt;
                    case "PayDifferenceOver" :
                        return crew.GetPayDifference() >= conditionValueInt;
                    case "PayDifferenceUnder" :
                        return crew.GetPayDifference() < conditionValueInt;
                    case "HasEnoughCrewmate" :
                        return crew.CrewmateCount() >= conditionValueInt;
                    case "HasNotEnoughCrewmate" :
                        return crew.CrewmateCount() < conditionValueInt;
                }
            }
            else 
            {
                switch (conditionName)
                {
                    
                    case "HasHappened":
                        return DialogueManager.Instance.dialogueScriptableObject.data.happenedEvents.Contains(conditionValueString) == true;
                    case "HasntHappened":
                        return DialogueManager.Instance.dialogueScriptableObject.data.happenedEvents.Contains(conditionValueString) == false;
                    case "Inventory":
                        return crew.inventory.HasInventoryItem(conditionValueString);
                    case "HasRole":
                        switch(conditionValueString)
                        {
                            case "Navigator" : return crew.HasSecondWithRole(ERoleId.NAVIGATOR);
                            case "Gunner" : return crew.HasSecondWithRole(ERoleId.GUNNER);
                            case "Crewmate" : return crew.HasSecondWithRole(ERoleId.CREWMATE);
                            default : return false;
                        }
                    case "HasntRole":
                        switch(conditionValueString)
                        {
                            case "Navigator" : return !crew.HasSecondWithRole(ERoleId.NAVIGATOR);
                            case "Gunner" : return !crew.HasSecondWithRole(ERoleId.GUNNER);
                            case "Crewmate" : return !crew.HasSecondWithRole(ERoleId.CREWMATE);
                            default : return false;
                        }
                    case "HasCrewmateWithRole" :
                        return crew.CrewmateManager.GetCrewmatesByRole(crew.GetRoleByString(conditionValueString).id) > 0;
                }
            }
            
            
        }
        return false;
    }
    private bool CheckConditionalText(string conditionArgs)
    {
        int pipeIdx = conditionArgs.IndexOf(':');
        if (pipeIdx == -1)
        {
            throw new Exception("Condition '"+conditionArgs+"' is missing a value");
        }
        else 
        {
            string conditionName = conditionArgs.Substring(0, pipeIdx);
            string conditionValue = conditionArgs.Substring(pipeIdx+1).Trim();
            

            int intValue;
            if (int.TryParse(conditionValue, out intValue))
            {
                switch (conditionName)
                {
                    case "AvgMoralOver":
                        return crew.GetAverageStat(ESecondStat.MORAL) >= intValue;
                    case "OneMutinyOver":
                        return crew.GetAverageStat(ESecondStat.MUTINY) < intValue;
                }
            }
            else
            {
                switch (conditionName)
                {
                    case "HasHappened":
                        return DialogueManager.Instance.dialogueScriptableObject.data.happenedEvents.Contains(conditionValue) == true;
                    case "HasntHappened":
                        return DialogueManager.Instance.dialogueScriptableObject.data.happenedEvents.Contains(conditionValue) == false;
                    case "HasRole":
                        switch(conditionValue)
                        {
                            case "Navigator" : return crew.HasSecondWithRole(ERoleId.NAVIGATOR);
                            case "Gunner" : return crew.HasSecondWithRole(ERoleId.GUNNER);
                            case "Crewmate" : return crew.HasSecondWithRole(ERoleId.CREWMATE);
                            default : return false;
                        }
                    case "HasntRole":
                        switch(conditionValue)
                        {
                            case "Navigator" : return !crew.HasSecondWithRole(ERoleId.NAVIGATOR);
                            case "Gunner" : return !crew.HasSecondWithRole(ERoleId.GUNNER);
                            case "Crewmate" : return !crew.HasSecondWithRole(ERoleId.CREWMATE);
                            default : return false;
                        }
                    case "HasCrewmateWithRole" :
                        return crew.CrewmateManager.GetCrewmatesByRole(crew.GetRoleByString(conditionValue).id) > 0;
                }
            }
        }
        return false;
    }
    #endregion
    #region SpecificEvents
    private void ShareRum(int sharePercentage)
    {

        crew.inventory.UseItem("Rum", (int)(sharePercentage/100f * crew.inventory.GetItemAmount("Rum")));
    }
    #endregion
    }
}
