using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Narration
{
    public class PassageReader : MonoBehaviour
    {
        [SerializeField] SceneLoader.Scene MainMenuScene = SceneLoader.Scene.MainMenu;
        [SerializeField] SceneLoader.Scene TutorialScene = SceneLoader.Scene.Tutorial;
        [SerializeField] SceneLoader.Scene BattleScene = SceneLoader.Scene.BattleTest;
        [SerializeField] SceneLoader.Scene TempestScene = SceneLoader.Scene.BattleTest;
        private NarrationManager _NarrationManager = null;
        private PassageDisplayer _PassageDisplayer = null;

        public NarrationManager NarrationManager { get => _NarrationManager; set => _NarrationManager = value; }
        public PassageDisplayer PassageDisplayer { get => _PassageDisplayer; set => _PassageDisplayer = value; }

        private System.Random random = new System.Random();

        public static bool TutorialDone = false;

        public void Read(PassageRawData passage)
        {
            ReadTags(passage.tags);
            
            if (passage.PassageID != NarrationManager.CurrentPassage.PassageID)
                return;

            string _body = ReadLinks(passage.body);
            if (_body != null)
            {
                _body = ApplyTextBodyEvent(_body);
                PassageDisplayer.SetBody(_body);
            }
        }
        private void ReadTags(string tags)
        {
            if (string.IsNullOrWhiteSpace(tags))
                return;

            bool offscreenSpeakerLine =
               (tags.Contains("c:narrator") ||
               tags.Contains("c:captain")) && tags.Contains("s:l");

            PassageDisplayer.SetNoCharacterTalking(offscreenSpeakerLine);
            string[] _tags = tags.Trim().Split(' ');
            foreach (string s in _tags)
            {
                if (s.Contains("c:"))
                {
                    string _characterName = s.Substring(2);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.SetCharacter(_characterName);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;

                    if (char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        _characterName = _characterName
                            .TrimEnd(_characterName[_characterName.Length - 1]);
                    }

                    PassageDisplayer.SetCharacter(_characterName, _poseInt, true, true);
                }
                else if (s.Contains("c2:"))
                {
                    string _characterName = s.Substring(3);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.SetCharacter(_characterName, 0, false);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;

                    if (char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        _characterName = _characterName
                            .TrimEnd(_characterName[_characterName.Length - 1]);
                    }

                    PassageDisplayer.SetCharacter(_characterName, _poseInt, false, true);
                }
                else if (s.Contains("c3:"))
                {
                    string _characterName = s.Substring(3);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.SetCharacter(_characterName);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;

                    if (char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        _characterName = _characterName
                            .TrimEnd(_characterName[_characterName.Length - 1]);
                    }

                    PassageDisplayer.SetCharacter(_characterName, _poseInt, true, false);
                }
                else if (s.Contains("s:l"))
                {
                    if (!offscreenSpeakerLine)
                        PassageDisplayer.SetCharacterTalking(true);
                }
                else if (s.Contains("s:r"))
                {
                    if (!offscreenSpeakerLine)
                        PassageDisplayer.SetCharacterTalking(false);
                }
                else if (s.Contains("l:"))
                {
                    string _locationName = s.Substring(2);
                    PassageDisplayer.SetBackground(_locationName);
                }
                else if (s.Contains("e:Choice"))
                {
                    NarrationManager.CurrentPassageIsChoice = true;
                }
                else if (s.Contains("e:Battle"))
                {
                    NarrationManager.CurrentPassageIsChoice = true;
                    NarrationManager.NarrationData.BattleResult.BattleID = NarrationManager.CurrentPassage.PassageID;
                    if (NarrationManager.NarrationData.BattleResult.Result == EBattleResult.DEFEAT)
                    {
                        NarrationManager.NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        NarrationManager.NarrationData.CurrentPassageID = NarrationManager.NarrationData.BattleResult.DefeatPassageID;
                        NarrationManager.Initialize(NarrationManager.NarrationData);
                    }
                    else if (NarrationManager.NarrationData.BattleResult.Result == EBattleResult.VICTORY)
                    {
                        NarrationManager.NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        NarrationManager.NarrationData.CurrentPassageID = NarrationManager.NarrationData.BattleResult.VictoryPassageID;
                        NarrationManager.Initialize(NarrationManager.NarrationData);
                    }
                    else
                    {
                        ReadLinks(NarrationManager.CurrentPassage.body);
                        BattleTag battleTag = ParseBattleTagFromToken(s);

                        if (!TutorialDone) 
                        { TutorialDone = true; 
                          SceneLoader.Load(TutorialScene, battleTag); 
                        } // Open Battle scene with BattleTag
                        else { SceneLoader.Load(BattleScene, battleTag); }
                    }
                }
                else if (s.Contains("e:Palos"))
                {
                    SceneLoader.Load(SceneLoader.Scene.Palos);
                }
                else if (s.Contains("e:Tempest"))
                {
                    NarrationManager.CurrentPassageIsChoice = true;

                    if (NarrationManager.NarrationData.BattleResult.Result == EBattleResult.DEFEAT)
                    {
                        NarrationManager.NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        NarrationManager.NarrationData.CurrentPassageID = NarrationManager.NarrationData.BattleResult.DefeatPassageID;
                        NarrationManager.Initialize(NarrationManager.NarrationData);
                    }
                    else if (NarrationManager.NarrationData.BattleResult.Result == EBattleResult.VICTORY)
                    {
                        NarrationManager.NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        NarrationManager.NarrationData.CurrentPassageID = NarrationManager.NarrationData.BattleResult.VictoryPassageID;
                        NarrationManager.Initialize(NarrationManager.NarrationData);
                    }
                    else
                    {
                        ReadLinks(NarrationManager.CurrentPassage.body);
                        SceneLoader.Load(TempestScene); // Open Tempest Scene    
                    }
                }
                else if (s.Contains("e:End"))
                {
                    if (NarrationManager.CurrentChapter.Scenes.Contains(NarrationManager.CurrentPassage.PassageID))
                    {
                        NarrationManager.NarrationData.CurrentSceneID = NarrationManager.CurrentPassage.PassageID;
                        NarrationManager.NarrationData.CurrentPassageID = string.Empty;
                        NarrationManager.Initialize(NarrationManager.NarrationData);
                    }
                    else if (NarrationManager.CurrentPassage.PassageID.Equals("MainMenu"))
                    {
                        SceneLoader.Load(MainMenuScene);
                    }
                }
            }
        }
        private string ReadLinks(string passageBody)
        {
            Dictionary<string, string> _links = new Dictionary<string, string>();

            string[] lines;

            StringBuilder _buffer = new StringBuilder();

            lines = passageBody.Split(new string[] { "\n" }, System.StringSplitOptions.None);

            for (long i = 0; i < lines.LongLength; i++)
            {
                if (lines[i].StartsWith("[["))
                {
                    int pipeIdx = lines[i].IndexOf('|');
                    if (pipeIdx == -1)
                    {
                        _links.Add("Next",lines[i].Replace("]]", ""));
                    }
                    else
                    {
                        string linkDescription = lines[i].Substring(2, pipeIdx - 2);
                        string conditionAndLink = lines[i].Substring(pipeIdx + 1).Replace("]]", "").Trim();
                        pipeIdx = conditionAndLink.IndexOf('|');
                        if (pipeIdx == -1)
                        {
                            _links.Add(linkDescription,conditionAndLink);
                        }
                        else
                        {
                            List<string> conditions;
                            if(conditionAndLink.Contains("-"))
                            {
                                conditions = conditionAndLink.Substring(0, pipeIdx).Split("-").ToList();
                                if (TestConditionsOR(conditions))
                                {
                                    _links.Add(linkDescription,conditionAndLink.Substring(pipeIdx + 1));
                                }
                            }
                            else
                            {    
                                conditions = conditionAndLink.Substring(0, pipeIdx).Split("+").ToList();
                                if (TestConditions(conditions))
                                {
                                    _links.Add(linkDescription,conditionAndLink.Substring(pipeIdx + 1));
                                }
                            }
                        }
                    }
                }
                else
                {
                    _buffer.AppendLine(lines[i]);
                }
            }
            if (NarrationManager.CurrentPassage.tags.Contains("e:Battle")||NarrationManager.CurrentPassage.tags.Contains("e:Tempest"))
            {
                NarrationManager.NextPassageID = null;
                NarrationManager.NarrationData.BattleResult.VictoryPassageID = _links.First().Value;
                NarrationManager.NarrationData.BattleResult.DefeatPassageID = _links.Last().Value;
                return null;
            }
            if (_links.Count == 1)
            {
                NarrationManager.NextPassageID = _links.First().Value;
                PassageDisplayer.ResetChoices();
                NarrationManager.CurrentPassageIsChoice = false;
            }
            else
            {
                NarrationManager.NextPassageID = null;
                PassageDisplayer.SetChoices(_links);
            }
            return _buffer.ToString();
        }
        public bool TestConditionsOR(List<string> conditions)
        {
            if (conditions.Count() == 0)
                return true;

            foreach (string condition in conditions)
            {
                bool c = TestCondition(condition);
                if (c)
                    return true;
            }
            return false;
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
                throw new PillowException($"Condition '" + condition + "' is missing parameter");
            }
            string conditionName = condition.Substring(0, pipeId);
            string[] conditionParams = condition.Substring(pipeId + 1).Trim().Split(",");

            switch (conditionName)
            {
                case "HasHappened":
                    if (conditionParams.Length < 2)
                    {
                        throw new PillowException($"Condition '" + condition + "' is missing parameter");
                    }
                    if(!NarrationManager.NarrationData.Choices.ContainsKey(conditionParams[0]))
                    {
                        return false;
                    }
                    bool one = NarrationManager.NarrationData.Choices.ContainsKey(conditionParams[0]);
                    bool two = NarrationManager.NarrationData.Choices[conditionParams[0]].Equals(conditionParams[1]);
                    Debug.Log(one);
                    Debug.Log(two);
                    if (NarrationManager.NarrationData.Choices[conditionParams[0]].Equals(conditionParams[1]))
                    {
                        return true;
                    }
                    break;
                case "HasNotHappened":
                    if (conditionParams.Length < 2)
                    {
                        throw new PillowException($"Condition '" + condition + "' is missing parameter");
                    }
                    if(!NarrationManager.NarrationData.Choices.ContainsKey(conditionParams[0]))
                    {
                        return true;
                    }
                    if (NarrationManager.NarrationData.Choices[conditionParams[0]].Equals(conditionParams[1]))
                    {
                        return false;
                    }
                    break;
                default: return false;
            }
            return false;
        }

        string ApplyTextBodyEvent(string passageBody)
        {
            string[] passageWords = passageBody.Trim().Split(' ','.', '\n');
            string buffer = passageBody.Trim();
        
            if(buffer.Contains("[Cap]"))
            {
                // buffer = buffer.Replace("[Cap]", crew.GetCaptain().GetName());
            }
            if(buffer.Contains("[Ship]"))
            {
                // buffer = buffer.Replace("[Ship]", crew.data.shipName);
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
                string[] effectParams = _effectArgs.Substring(pipeId+1).Trim().Split(',');
                switch(effectName)
                {
                    case "AddMorale":
                    case "AddMoral":
                        ApplyMoraleEffect(effectParams);
                        break;
                    case "UnlockCharacter" :
                        Character character = (Character)Enum.Parse(typeof(Character),effectParams[0]);
                        UnlockedCharacters.UnlockCharacter(character);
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
            NarrationManager.TxtVariable.Add(varArgs[0],newVar);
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
            string[] conditionValue = conditionArgs.Substring(pipeIdx+1).Trim().Split(',');
            
            switch (conditionName)
            {
                case "HasHappened":
                    break;
            }
                
        }
        return false;
    }

        private static BattleTag ParseBattleTagFromToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BattleTag.Default;

            // Remove any extra data (ex: JSON) if it got appended to the tag token.
            int jsonIndex = token.IndexOf('{');
            if (jsonIndex >= 0)
                token = token.Substring(0, jsonIndex);

            token = token.Trim().Replace("]", "").Trim();

            int startIdx = token.IndexOf("e:Battle", StringComparison.OrdinalIgnoreCase);
            if (startIdx < 0)
                return BattleTag.Default;

            // Extract everything after "e:Battle"
            string rest = token.Substring(startIdx + "e:Battle".Length).Trim();
            rest = rest.Trim(':', ' ');

            if (string.IsNullOrWhiteSpace(rest))
                return BattleTag.Default;

            string[] parts = rest.Split(':');

            bool TryParseDifficulty(string p, out BattleTag diff)
            {
                diff = BattleTag.Default;
                if (string.IsNullOrWhiteSpace(p)) return false;
                p = p.Trim();

                switch (p.ToLowerInvariant())
                {
                    case "default": diff = BattleTag.Default; return true;
                    case "early": diff = BattleTag.Early; return true;
                    case "mid": diff = BattleTag.Mid; return true;
                    case "late": diff = BattleTag.Late; return true;
                    case "boss": diff = BattleTag.Boss; return true;
                }
                return false;
            }

            bool IsFaction(string p, string factionLower)
            {
                return string.Equals(p?.Trim(), factionLower, StringComparison.OrdinalIgnoreCase);
            }

            string faction = null;
            BattleTag difficultyTag = BattleTag.Default;
            bool hasDifficulty = false;

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == null) continue;

                if (TryParseDifficulty(parts[i], out var diff))
                {
                    hasDifficulty = true;
                    difficultyTag = diff;
                    continue;
                }

                if (IsFaction(parts[i], "merchant")) faction = "merchant";
                if (IsFaction(parts[i], "pirate")) faction = "pirate";
                if (IsFaction(parts[i], "caravelle")) faction = "caravelle";
            }

            // If faction wasn't provided, keep merchant (original difficulty tags).
            if (string.IsNullOrWhiteSpace(faction) || faction == "merchant")
            {
                return hasDifficulty ? difficultyTag : BattleTag.Default;
            }

            // Map faction+diff to the extra enum values.
            if (faction == "pirate")
            {
                return difficultyTag switch
                {
                    BattleTag.Default => BattleTag.PirateDefault,
                    BattleTag.Early => BattleTag.PirateEarly,
                    BattleTag.Mid => BattleTag.PirateMid,
                    BattleTag.Late => BattleTag.PirateLate,
                    BattleTag.Boss => BattleTag.PirateBoss,
                    _ => BattleTag.PirateDefault
                };
            }

            if (faction == "caravelle")
            {
                return difficultyTag switch
                {
                    BattleTag.Default => BattleTag.CaravelleDefault,
                    BattleTag.Early => BattleTag.CaravelleEarly,
                    BattleTag.Mid => BattleTag.CaravelleMid,
                    BattleTag.Late => BattleTag.CaravelleLate,
                    BattleTag.Boss => BattleTag.CaravelleBoss,
                    _ => BattleTag.CaravelleDefault
                };
            }

            return BattleTag.Default;
        }

        private void ApplyMoraleEffect(string[] effectParams)
        {
            if (effectParams == null || effectParams.Length == 0)
            {
                Debug.LogWarning("[PassageReader] AddMorale/AddMoral ignoré: paramètres manquants.");
                return;
            }

            // Compat rétro: [=>AddMorale:-10] applique uniformément au bateau + officiers unlock.
            if (effectParams.Length == 1)
            {
                if (!TryParseIntSafe(effectParams[0], out int uniformDelta))
                {
                    Debug.LogWarning($"[PassageReader] AddMorale invalide: '{effectParams[0]}' n'est pas un nombre.");
                    return;
                }

                MoraleManager.AddMoralToCrewAndUnlockedOfficers(uniformDelta, MoralChangeReason.Narration);
                return;
            }

            string target = effectParams[0]?.Trim();
            if (!TryParseIntSafe(effectParams[1], out int delta))
            {
                Debug.LogWarning($"[PassageReader] AddMorale invalide: '{effectParams[1]}' n'est pas un nombre.");
                return;
            }

            if (string.IsNullOrWhiteSpace(target))
            {
                Debug.LogWarning("[PassageReader] AddMorale/AddMoral ignoré: cible vide.");
                return;
            }

            if (target.Equals("crew", StringComparison.OrdinalIgnoreCase))
            {
                MoraleManager.AddCrewMoral(delta, MoralChangeReason.Narration);
                return;
            }

            if (target.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                MoraleManager.AddMoralToCrewAndUnlockedOfficers(delta, MoralChangeReason.Narration);
                return;
            }

            if (Enum.TryParse(target, true, out Character characterTarget))
            {
                MoraleManager.AddCharacterMoral(characterTarget, delta, MoralChangeReason.Narration);
                return;
            }

            Debug.LogWarning($"[PassageReader] AddMorale/AddMoral ignoré: cible inconnue '{target}'.");
        }

        private static bool TryParseIntSafe(string value, out int parsed)
        {
            return int.TryParse(value?.Trim(), out parsed);
        }
    }
}
