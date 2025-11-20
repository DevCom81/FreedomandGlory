using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Dialogue;
using Narration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Narration
{
    public class NarrationManager : BaseManager<SO_NarrationData>
    {
        [field: SerializeField] public SO_NarrationData NarrationData { get; private set; }
        [field: SerializeField] public PassageDisplayer PassageDisplayer { get; private set; }
        [field: SerializeField] private Dictionary<string, PassageRawData> Passages;
        [field: SerializeField] private SO_ChapterData CurrentChapter;
        [field: SerializeField] private PassageRawData CurrentPassage;
        private bool CurrentPassageIsChoice = false;
        private string NextPassageID = null;
        public override void Initialize(SO_NarrationData narrationData)
        {
            if (narrationData)
                NarrationData = narrationData;

            if (!NarrationData)
                throw new PillowException($"{nameof(NarrationManager)} No {nameof(NarrationData)} refered. The {nameof(NarrationManager)} need a {nameof(NarrationData)}");

            PassageDisplayer.NarrationManager = this;
            // Get current Scene and parse it
            string _currentScene = CurrentChapter.Scenes[NarrationData.CurrentSceneID].text;
            Passages = TwineParser.Parse(_currentScene);


            // Get current passage
            if (!NarrationData.CurrentPassageID.Equals(""))
            {
                if (!Passages.ContainsKey(NarrationData.CurrentPassageID))
                    ReadPassage(GetStartPassage());
                else
                    ReadPassage(Passages[NarrationData.CurrentPassageID]);
            }
            else
            {
                ReadPassage(GetStartPassage());
            }
        }

        void Update()
        {
            if (Input.GetKeyUp("space")||Input.GetMouseButtonUp(0))
            {
                if (!CurrentPassageIsChoice && !string.IsNullOrEmpty(NextPassageID))
                {
                    ReadPassage(NextPassageID);
                }
            }
        }

        private PassageRawData GetStartPassage()
        {
            foreach (KeyValuePair<string, PassageRawData> _passage in Passages)
            {
                if (_passage.Value.tags.Contains("e:Start"))
                {
                    return _passage.Value;
                }
            }
            return null;
        }
        public void ReadStory(string nextSceneID)
        {
            NarrationData.CurrentSceneID = nextSceneID;
            Passages.Clear();
            Passages = TwineParser.Parse(CurrentChapter.Scenes[NarrationData.CurrentSceneID].text);
            ReadPassage(GetStartPassage());
        }
        
        public void ReadPassage(string passageID)
        {
            if (string.IsNullOrEmpty(passageID))
            {
                UnityEngine.Debug.LogWarning($"[NarrationManager] Attempted to read passage with empty or null ID. Falling back to start passage.");
                ReadPassage(GetStartPassage());
                return;
            }

            if (!Passages.ContainsKey(passageID))
            {
                UnityEngine.Debug.LogWarning($"[NarrationManager] Passage ID '{passageID}' not found in Passages dictionary. Falling back to start passage.");
                ReadPassage(GetStartPassage());
                return;
            }

            ReadPassage(Passages[passageID]);
        }
        public void ReadPassage(PassageRawData nextPassage)
        {
            if (CurrentPassageIsChoice)
            {
                NarrationData.Choices.Add(CurrentPassage.PassageID, nextPassage.PassageID);
                CurrentPassageIsChoice = false;
            }
            CurrentPassage = nextPassage;
            NarrationData.CurrentPassageID = CurrentPassage.PassageID;
            ReadTags(CurrentPassage.tags);
            ReadLinks(CurrentPassage.body);
            PassageDisplayer.PassageBody.text = CurrentPassage.body;
        }

        private void ReadTags(string tags)
        {
            string[] _tags = tags.Trim().Split(' ');
            foreach (string s in _tags)
            {
                if (s.Contains("c:"))
                {
                    string _characterName = s.Substring(2);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(false);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;
                    Character c;

                    if (System.Char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        c = CurrentChapter.Characters[_characterName.TrimEnd(_characterName[_characterName.Length - 1])];
                    }
                    else
                    {
                        c = CurrentChapter.Characters[_characterName];
                    }

                    if (c.characterSprites.Count > 0)
                    {
                        PassageDisplayer.ImageLeftCharacter.sprite = c.characterSprites[_poseInt];
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(false);
                    }
                    PassageDisplayer.NameLeftCharacter.text = c.characterName;
                }
                else if (s.Contains("c2:"))
                {
                    string _characterName = s.Substring(3);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.ImageRightCharacter.gameObject.SetActive(false);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;
                    Character c;

                    if (System.Char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        c = CurrentChapter.Characters[_characterName.TrimEnd(_characterName[_characterName.Length - 1])];
                    }
                    else
                    {
                        c = CurrentChapter.Characters[_characterName];
                    }

                    if (c.characterSprites.Count > 0)
                    {
                        PassageDisplayer.ImageRightCharacter.sprite = c.characterSprites[_poseInt];
                        PassageDisplayer.ImageRightCharacter.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassageDisplayer.ImageRightCharacter.gameObject.SetActive(false);
                    }
                    PassageDisplayer.NameRightCharacter.text = c.characterName;
                }
                else if (s.Contains("c3:"))
                {
                    string _characterName = s.Substring(3);

                    if (_characterName == "none")
                    {
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(false);
                        continue;
                    }

                    char _poseChar = _characterName.Last();
                    int _poseInt = 0;
                    Character c;

                    if (System.Char.IsDigit(_poseChar))
                    {
                        _poseInt = int.Parse(_poseChar.ToString());
                        c = CurrentChapter.Characters[_characterName.TrimEnd(_characterName[_characterName.Length - 1])];
                    }
                    else
                    {
                        c = CurrentChapter.Characters[_characterName];
                    }

                    if (c.characterSprites.Count > 0)
                    {
                        PassageDisplayer.ImageLeftCharacter.sprite = c.characterSprites[_poseInt];
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassageDisplayer.ImageLeftCharacter.gameObject.SetActive(false);
                    }
                }
                else if (s.Contains("s:l"))
                {
                    PassageDisplayer.NameLeftCharacter.gameObject.SetActive(true);
                    PassageDisplayer.NameRightCharacter.gameObject.SetActive(false);
                }
                else if (s.Contains("s:r"))
                {
                    PassageDisplayer.NameLeftCharacter.gameObject.SetActive(false);
                    PassageDisplayer.NameRightCharacter.gameObject.SetActive(true);
                }
                else if (s.Contains("l:"))
                {
                    string _locationName = s.Substring(2);
                    if (CurrentChapter.Backgrounds.ContainsKey(_locationName))
                    {
                        PassageDisplayer.Background.sprite = CurrentChapter.Backgrounds[_locationName];
                    }
                }
                else if (s.Contains("e:Choice"))
                {
                    CurrentPassageIsChoice = true;
                }
                else if (s.Contains("e:Battle"))
                {
                    if (NarrationData.BattleResult.Result == EBattleResult.DEFEAT)
                    {
                        NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        if (!string.IsNullOrEmpty(NarrationData.BattleResult.DefeatPassageID))
                        {
                            ReadPassage(NarrationData.BattleResult.DefeatPassageID);
                        }
                        else
                        {
                            UnityEngine.Debug.LogWarning("[NarrationManager] DefeatPassageID is empty. Falling back to start passage.");
                            ReadPassage(GetStartPassage());
                        }
                    }
                    else if (NarrationData.BattleResult.Result == EBattleResult.VICTORY)
                    {
                        NarrationData.BattleResult.Result = EBattleResult.NOT_STARTED;
                        if (!string.IsNullOrEmpty(NarrationData.BattleResult.VictoryPassageID))
                        {
                            ReadPassage(NarrationData.BattleResult.VictoryPassageID);
                        }
                        else
                        {
                            UnityEngine.Debug.LogWarning("[NarrationManager] VictoryPassageID is empty. Falling back to start passage.");
                            ReadPassage(GetStartPassage());
                        }
                    }
                    else
                    {
                        CurrentPassageIsChoice = true;
                        ReadLinks(CurrentPassage.body);
                        SceneManager.LoadScene(2); // Open Battle Scene    
                    }
                }
                else if (s.Contains("e:End"))
                {
                    if(CurrentChapter.Scenes.ContainsKey(CurrentPassage.PassageID))
                    {
                        ReadStory(CurrentPassage.PassageID);
                    }
                }
            }
        }
        private void ReadLinks(string passageBody)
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
            CurrentPassage.body = _buffer.ToString();
            if (CurrentPassage.tags.Contains("e:Battle"))
            {
                if (_links.Count >= 2)
                {
                    NarrationData.BattleResult.VictoryPassageID = _links.First().Value;
                    NarrationData.BattleResult.DefeatPassageID = _links.Last().Value;
                }
                else
                {
                    UnityEngine.Debug.LogWarning($"[NarrationManager] Battle passage requires at least 2 links (victory and defeat), but found {_links.Count}. Passage ID: {CurrentPassage.PassageID}");
                }
            }
            if (_links.Count == 1)
            {
                CurrentPassageIsChoice = false;
                NextPassageID = _links.First().Value;
                PassageDisplayer.ResetChoices();
            }
            else if (_links.Count > 1)
            {
                PassageDisplayer.SetChoices(_links);
            }
            else
            {
                // No links found - this might be an ending passage
                UnityEngine.Debug.LogWarning($"[NarrationManager] No links found in passage '{CurrentPassage.PassageID}'. This might be an ending passage.");
                CurrentPassageIsChoice = false;
                NextPassageID = null;
                PassageDisplayer.ResetChoices();
            }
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
                    if(!NarrationData.Choices.ContainsKey(conditionParams[0]))
                    {
                        return false;
                    }
                    if (NarrationData.Choices[conditionParams[0]].Equals(conditionParams[1]))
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
