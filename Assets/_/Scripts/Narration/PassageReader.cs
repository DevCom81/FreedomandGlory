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
        [SerializeField] SceneLoader.Scene TempestScene = SceneLoader.Scene.BattleTest;
        private NarrationManager _NarrationManager = null;
        private PassageDisplayer _PassageDisplayer = null;

        public NarrationManager NarrationManager { get => _NarrationManager; set => _NarrationManager = value; }
        public PassageDisplayer PassageDisplayer { get => _PassageDisplayer; set => _PassageDisplayer = value; }

        public void Read(PassageRawData passage)
        {
            bool triggeredTransition = ReadTags(passage.tags);
            if (triggeredTransition)
                return;

            if (passage.PassageID != NarrationManager.CurrentPassage.PassageID)
                return;

            string _body = ReadLinks(passage.body);
            if (_body != null)
                PassageDisplayer.SetBody(_body);
        }

        private void ResumeAfterBattleOrLaunch(SceneLoader.Scene battleScene)
        {
            var nm = NarrationManager;
            var nd = nm != null ? nm.NarrationData : null;
            var br = nd != null ? nd.BattleResult : null;

            if (nm == null || nd == null)
            {
                Debug.LogError($"[{nameof(PassageReader)}] NarrationManager/NarrationData null. Impossible de reprendre après bataille.");
                return;
            }

            if (br == null)
            {
                Debug.LogError($"[{nameof(PassageReader)}] BattleResult null sur NarrationData. Impossible de décider Victory/Defeat.");
                // On lance quand même la bataille si on est sur le tag, sinon on ne peut pas reprendre.
                SceneLoader.Load(battleScene);
                return;
            }

            Debug.Log($"[{nameof(PassageReader)}] BattleResult.Result={br.Result} VictoryPassageID='{br.VictoryPassageID}' DefeatPassageID='{br.DefeatPassageID}'");

            // Reprise si un résultat existe
            if (br.Result == EBattleResult.DEFEAT)
            {
                string target = br.DefeatPassageID;
                br.Result = EBattleResult.NOT_STARTED;

                if (string.IsNullOrEmpty(target))
                {
                    Debug.LogError($"[{nameof(PassageReader)}] DefeatPassageID vide. Impossible de reprendre la narration.");
                    return;
                }

                nd.CurrentPassageID = target;
                nm.Initialize(nd);
                return;
            }

            if (br.Result == EBattleResult.VICTORY)
            {
                string target = br.VictoryPassageID;
                br.Result = EBattleResult.NOT_STARTED;

                if (string.IsNullOrEmpty(target))
                {
                    Debug.LogError($"[{nameof(PassageReader)}] VictoryPassageID vide. Impossible de reprendre la narration.");
                    return;
                }

                nd.CurrentPassageID = target;
                nm.Initialize(nd);
                return;
            }

            // Sinon on lance la bataille
            SceneLoader.Load(battleScene);
        }

        private bool ReadTags(string tags)
        {
            if (string.IsNullOrWhiteSpace(tags))
                return false;

            bool offscreenSpeakerLine =
               tags.Contains("c:narrator") ||
               tags.Contains("c:captain");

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
                else if(s.Contains("e:Battle"))
                {
                    NarrationManager.CurrentPassageIsChoice = true;

                    ReadLinks(NarrationManager.CurrentPassage.body);
                    ResumeAfterBattleOrLaunch(TutorialScene);

                    return true;
                }

                else if (s.Contains("e:Tempest"))
                {
                    NarrationManager.CurrentPassageIsChoice = true;

                    ReadLinks(NarrationManager.CurrentPassage.body);
                    ResumeAfterBattleOrLaunch(TempestScene);

                    return true;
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

            return false;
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
                            List<string> conditions = conditionAndLink.Substring(0, pipeIdx).Split("+").ToList();
                            if (TestConditions(conditions))
                            {
                                _links.Add(linkDescription,conditionAndLink.Substring(pipeIdx + 1));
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
            }
            else
            {
                NarrationManager.NextPassageID = null;
                PassageDisplayer.SetChoices(_links);
            }
            return _buffer.ToString();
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
                    if (NarrationManager.NarrationData.Choices[conditionParams[0]].Equals(conditionParams[1]))
                    {
                        return true;
                    }
                    break;
                default: return false;
            }
            return false;
        }
    }
}
