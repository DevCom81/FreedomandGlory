using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TwineParser;
using CrewManagement;
using System.Linq;
using UnityEngine.SceneManagement;
using Quests;
using Menu;
using Unity.Mathematics;
using Stat;

namespace StoryManager
{
    public class DialogueViewer : MonoBehaviour
    {
        #region Champs
	    //INSPECTOR

        [Header("DialogueObjects")]
        [SerializeField] private Crew _crew;
        [SerializeField] private StoriesData _storiesData;
        [Serializable] public class CharacterDictionary : SerializableDictionary<string, DialogueCharacter>{}
        [SerializeField] private CharacterDictionary _characters;
        
        [Header("Dialogue UI")]
        [SerializeField] private TMP_Text _mainDialogueText;
        [SerializeField] private TMP_Text _characterName;
        [SerializeField] private Image _characterArtIllu;
        [SerializeField] private Button _optionButton0;
        [SerializeField] private Button _optionButton1;
        [SerializeField] private Button _optionButton2;
        [SerializeField] private Button _optionButton3;
        [SerializeField] private TMP_Text _gradeText;
        [SerializeField] private Button _endButton;
        [SerializeField] private TMP_Text _effectText;

        [Header("Summary")]
        [SerializeField] private Canvas _summaryCanvas;
        [SerializeField] private Canvas _changesCanvas;
        [SerializeField] private TMP_Text _treasureText;
        [SerializeField] private TMP_Text _foodText;
        [SerializeField] private Canvas _resultsCanvas;
        [SerializeField] private TMP_Text _currentRessourcesText;

        [Header("Canvases")]
        [SerializeField] private Canvas _dialogueCanvas;
        [SerializeField] public SerializableDictionary<string, Location> _locationsCanvases;
        [Header("Other")]
        [SerializeField] private QuestManager _questManager;

	    
        //PRIVATES
        private Dictionary<int,int> _sailorsInStory = new Dictionary<int,int>(); 
        private System.Random _random = new System.Random();
        private Button[] _optionButtons = new Button[4];
        private TweePassage _nextPassage;
        private List<string> _seenPassages;
        private int _buttonNumber = 0;
        
        private Dictionary<string, int> _txtVariable = new Dictionary<string, int>();

	    //PUBLICS
        #endregion

        #region Unity Life Cycle
            private void Start() 
            {
                QuestManager.Instance.OnLocationUpdate.AddListener((i)=>{UnlockLocation(i);});
                UnlockLocation(_storiesData._unlockedLocations);
                _storiesData.Parse();
                _optionButtons = new Button[4]{_optionButton0,_optionButton1, _optionButton2, _optionButton3};
                SaveManager.Instance._OnLoadToText.AddListener(StartDialogue);

                if (LoadType.Instance != null)
                {
                    if (LoadType.Instance._loadFromMenu)
                    {
                        LoadType.Instance._loadFromMenu = false;
                        if (LoadType.Instance._isNewGame)
                        {
                            SaveManager.Instance.LoadStart();
                        }
                        else
                        {
                            SaveManager.Instance.LoadGame();
                            return;
                        }
                    }
                }
                if (!_storiesData.HasSeenIntro)
                {
                    _storiesData.HasSeenIntro = true;
                    _storiesData.ResetHappenedEvent();
                    _storiesData.GoToStory("Intro");
                    StartDialogue();
                }

                if (_storiesData._returnToText)
                {
                    _storiesData._returnToText = false;
                    StartDialogue();
                }
            }
            private void Update() 
            {
                if (_storiesData.GetCurrentPassage() != null && !(_storiesData.GetCurrentPassage()._ePassageType == EPassageType.End))
                    _storiesData.time += Time.deltaTime;
            }
        #endregion

        #region Methods
            public void StartStory()
            {
                StartDialogue();
            }
            private void StartDialogue()
            {
                _seenPassages = new List<string>();
                _seenPassages.Add(_storiesData.GetCurrentPassage()._title);

                UpdateDialogue();

                UpdateButtons();
                
                _storiesData.time = 0f;
            }

            #region Dialogue Update
                private void UpdateDialogue()
                {
                    TweePassage currentPassage = _storiesData.GetCurrentPassage();
                    foreach (string eventName in currentPassage._events)
                    {
                        if (eventName.Contains("dayPassed"))
                        {
                            DayPassedChanges();
                        }
                    }
                    // Check if we see this passage for the first time
                    if (!_seenPassages.Contains(currentPassage._title))
                    {
                        _seenPassages.Add(currentPassage._title);
                    }
                    switch(currentPassage._ePassageType)
                    {
                        case EPassageType.End: 
                            StoryEnd(currentPassage); 
                            break;
                        case EPassageType.Battle:
                            _storiesData._returnToText = true;
                            SceneManager.LoadScene("FightScene");
                            break;
                        case EPassageType.Narration : 
                            Narration(currentPassage);
                            break;
                        case EPassageType.SideStory:
                            SideStory(currentPassage);
                            break;
                    }
                }
                private void Narration(TweePassage currentPassage)
                {
                    //Change Canvas
                    _dialogueCanvas.gameObject.SetActive(true);

                    //Update Main Text
                    _mainDialogueText.text = ApplyTextTags(currentPassage._body);

                    // Update Character
                    DialogueCharacter character = _characters[currentPassage._character];
                    if (character._characterName == "cap")
                    {
                        _characterName.text = _crew.GetCaptainName();
                    }
                    else
                    {
                        _characterName.text = character._characterName;
                    }
                    _characterName.color = character._characterColor;
                    _characterArtIllu.sprite = character._characterSprite;

                    //Update Buttons
                    int buttonId = 0;
                    _buttonNumber = 0;
                    for (int i = 0; i < currentPassage._links.Count(); i++)
                    {
                        if (buttonId > 3)
                            break;

                        string nextPassage = currentPassage._links[i]._passageName;
                        if (TestConditions(currentPassage._links[i]._conditions))
                        {
                            if (nextPassage.Equals("END"))
                            {
                                _optionButtons[buttonId].onClick.AddListener(() => { StartCoroutine("CGoToEnd"); });
                            }
                            else
                            {
                                _optionButtons[buttonId].onClick.AddListener(() => { GoToPassage(nextPassage); });
                            }

                            _optionButtons[buttonId].GetComponentInChildren<TMP_Text>().text = currentPassage._links[i]._linkText;
                            _buttonNumber++;
                            buttonId++;
                        }
                    };
                    UpdateButtons();
                }
                private void SideStory(TweePassage currentPassage)
                {
                    _storiesData.SetBookmarkStory(_storiesData.GetCurrentStory());
                    _storiesData.SetBookmarkPassageName(currentPassage._links[0]._passageName);
                    List<Story> possibleSideStories = new List<Story>();
                    foreach (Story story in _storiesData.GetSideStories())
                    {
                        if (story.GetTitle()==currentPassage._title)
                        {
                            possibleSideStories.Clear();
                            possibleSideStories.Add(story);
                            break;
                        }
                        else if (story.IsUnlocked() && TestConditions(story.GetConditions()))
                            possibleSideStories.Add(story);
                    }
                    if (possibleSideStories.Count == 0)
                    {
                        _storiesData.ResetBookmarkPassageName();
                        _storiesData.ResetBookmarkStory();
                        GoToPassage(currentPassage._links[0]._passageName);
                    }
                    else
                    {
                        _storiesData.GoToSideStory(possibleSideStories[_random.Next(possibleSideStories.Count-1)]);
                    }
                    UpdateDialogue();
                }
                private void StoryEnd(TweePassage currentPassage)
                {
                    ApplyTextTags(currentPassage._body);
                    if (_locationsCanvases.ContainsKey(currentPassage._title))
                    {
                        _dialogueCanvas.gameObject.SetActive(false);
                        _locationsCanvases[currentPassage._title].OpenLocation();
                    }
                    foreach (Story s in _storiesData._stories)
                    {
                        if (s.GetTitle() == currentPassage._title)
                        {
                            _storiesData.GoToStory(currentPassage._title);
                            return;
                        }
                    }
                    if (_storiesData.GetBookmarkStory() != null)
                    {
                        _storiesData.GoToStory(_storiesData.GetBookmarkStory().GetTitle(), _storiesData.GetBookmarkPassageName());
                        _storiesData.ResetBookmarkPassageName();
                        _storiesData.ResetBookmarkStory();
                        UpdateDialogue();
                        return;
                    } 
                    
                    ResetSailorInStory();

                }
                private void GoToPassage(string nextPassage)
                {
                    _optionButtons[0].onClick.RemoveAllListeners();
                    _optionButtons[1].onClick.RemoveAllListeners();
                    _optionButtons[2].onClick.RemoveAllListeners();
                    _optionButtons[3].onClick.RemoveAllListeners();
                    
                    _nextPassage = _storiesData.GetCurrentStory().GetPassages()[nextPassage];
                    _storiesData.SetCurrentPassage(_nextPassage);
                    UpdateButtons();
                    UpdateDialogue();
                }
                private void UpdateButtons()
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (i < _buttonNumber)
                        {
                            _optionButtons[i].gameObject.SetActive(true);
                        }
                        else
                        {
                            _optionButtons[i].gameObject.SetActive(false);
                        }
                    }
                }
            #endregion

            #region Coroutines
                private IEnumerator CGoToEnd()
                {
                    // Hide the current buttons
                    UpdateButtons();
                    
                    yield return null;
                }
            #endregion
            
            #region Passage body Tags
                private string ApplyTextTags(string passageBody)
                {
                    string[] passageWords = passageBody.Trim().Split(' ', '.', '\n');
                    string buffer = passageBody.Trim();

                    if(buffer.Contains("[Cap]"))
                    {
                    buffer = buffer.Replace("[Cap]", _crew.GetCaptainName());
                    }
                    if(buffer.Contains("[Ship]"))
                    {
                        buffer = buffer.Replace("[Ship]", _crew._shipName);
                    }
                    if(buffer.Contains("[Location]"))
                    {
                        buffer = buffer.Replace("[Location]", _crew._location);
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
                                    buffer = buffer.Replace("[Sailor|"+sailorArgs+"]", sailor.name);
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
                private Second GetSailor(string sailorArgs)
                {
                    int sailorInStoryId = -1;
                    if (!int.TryParse(sailorArgs.Substring(0,1), out sailorInStoryId))
                    {
                        throw new Exception("[Sailor] arguments must begin by a number");
                    }
                    if (_sailorsInStory.ContainsKey(sailorInStoryId))
                    {
                        return _crew.GetSeconds()[_sailorsInStory[sailorInStoryId]];
                    }

                    IEnumerable<int> validValuesEnumerable = Enumerable
                        .Range(0,_crew.SecondCount());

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
                                    .Where(i => !_crew.GetSeconds()[i].GetRole().name.Contains(roleName));
                            }
                            else
                            {
                            validValuesEnumerable = validValuesEnumerable
                                    .Where(i => _crew.GetSeconds()[i].GetRole().name.Contains(roleName));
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
                                            .Where(i => _crew.GetSeconds()[i].GetHealth()>=value);
                                        break;
                                    case "HealthUnder" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetHealth()<=value);
                                        break;
                                    case "HealthEqual" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetHealth() == value);
                                        break;
                                    //Happiness
                                    case "HappinessOver" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetHappiness()>=value);
                                        break;
                                    case "HappinessUnder" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetHappiness()<=value);
                                        break;
                                    case "HappinessEqual" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetHappiness() == value);
                                        break;
                                    //Trust
                                    case "TrustOver" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetTrust()>=value);
                                        break;
                                    case "TrustUnder" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetTrust()<=value);
                                        break;
                                    case "TrustEqual" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetTrust() == value);
                                        break;
                                    //Desired Pay
                                    case "DesiredPayOver" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetDesiredPay()>=value);
                                        break;
                                    case "DesiredPayUnder" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetDesiredPay()<=value);
                                        break;
                                    case "DesiredPayEqual" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetDesiredPay() == value);
                                        break;
                                    //Mutiny
                                    case "MutinyOver" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetMutiny()>=value);
                                        break;
                                    case "MutinyUnder" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetMutiny()<=value);
                                        break;
                                    case "MutinyEqual" : 
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetMutiny() == value);
                                        break;
                                    case "HasInterestIn" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetSeconds()[i].GetInterestsString().Contains(args[1]));
                                        break;
                                    //Crewmate
                                    case "PayDifferenceOver" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetPayDifference() >= value);
                                        break;
                                    case "PayDifferenceUnder" :
                                        validValuesEnumerable = validValuesEnumerable
                                            .Where(i => _crew.GetPayDifference() < value);
                                        break;
                                }
                            }
                        }
                    }
                    IEnumerable<int> uniqueValidValue = validValuesEnumerable
                        .Where(i => !_sailorsInStory.Keys.Contains(i));
                    
                    if (uniqueValidValue.Count() != 0)
                        validValuesEnumerable = uniqueValidValue;

                    int [] validValues = validValuesEnumerable.ToArray();

                    if (validValues.Length == 0)
                    {
                        return _crew.GetSeconds()[_random.Next(_crew.SecondCount())];
                    }

                    int sailorId = validValues[_random.Next(validValues.Length)];
                    _sailorsInStory.Add(sailorInStoryId, sailorId);
                    return _crew.GetSeconds()[sailorId];

                }                
                private void ApplyEffect(string effectArgs)
                {
                    int pipeId = effectArgs.IndexOf(':');
                    if (pipeId == -1)
                    {
                        throw new Exception("Effect '"+effectArgs+"' is missing parameter");
                    }
                    else 
                    {
                        //-- Parse given effect arguments --
                        string effectName = effectArgs.Substring(0, pipeId);
                        string effectParams = effectArgs.Substring(pipeId+1).Trim();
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
                                    affectedSailor = _crew._captain;
                                    Debug.Log("Affected Captain");
                                }
                                else
                                {
                                    if (!_sailorsInStory.ContainsKey(affectedSailorId))
                                    {
                                        throw new Exception("Sailor n°"+affectedSailorId+" doesn't exist");
                                    }
                                    affectedSailor = _crew.GetSeconds()[_sailorsInStory[affectedSailorId]];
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

                        //-- Apply effect --
                        string effectPopUpText = "[Sailor] [Effect] [Value]";

                        //Sailor Stats
                            int intValue;
                            switch (effectName)
                            {
                                //Health
                                case "SetHealth" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.SetSecondHealth(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.SetHealth(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Health set to");
                                break;
                                case "AddHealth" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.AddSecondHealth(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.AddHealth(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect] [Value]","[Value] Health");
                                break;
                                //Happiness
                                case "SetHappiness" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.SetSecondHappiness(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.SetHappiness(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Happiness set to");
                                break;
                                case "AddHappiness" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.AddSecondHappiness(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.AddHappiness(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect] [Value]","[Value] Happiness");
                                break;
                                //Trust
                                case "SetTrust" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.SetSecondTrust(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.SetTrust(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Trust set to");
                                break;
                                case "AddTrust" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.AddSecondTrust(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.AddTrust(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect] [Value]","[Value] Trust"); 
                                break;
                                //Pay
                                case "SetPay" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.SetSecondPay(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.SetSecondPay(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Pay set to");
                                break;
                                case "AddSecondPay" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        if(affectedSailor != null)
                                            _crew.AddSecondPay(affectedSailor.GetName(), intValue);
                                        else
                                            _crew.AddSecondPay(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Pay");
                                break;
                                case "AddCrewmatePay" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.AddCrewmatePay(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Pay");
                                break;
                                //Interest 
                                case "AddInterest" :
                                    if(affectedSailor != null)
                                        _crew.AddSecondInterest(affectedSailor.GetName(), effectValue);
                                    else
                                        throw new Exception("Effect '"+effectArgs+"' : must must be apply to a specific Sailor");
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Gain Interest in");
                                break;
                                //Skills
                                case "AddSkill" :
                                    if(affectedSailor != null)
                                        _crew.AddSkillLevel(affectedSailor.GetName(), effectValue);
                                    else
                                        throw new Exception("Effect '"+effectArgs+"' : must must be apply to a specific Sailor");
                                    effectPopUpText = effectPopUpText.Replace("[Effect]","Improved in");
                                break;
                                //Money
                                case "AddMoney" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.AddMoney(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect] [Value]"," added money [Value]");
                                break;
                                case "SetMoney" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.SetMoney(intValue);
                                    }
                                    else
                                    {
                                        throw new Exception("Effect '"+effectArgs+"' : value is not a number");
                                    }
                                    effectPopUpText = effectPopUpText.Replace("[Effect] [Value]"," set money to [Value]");
                                break;
                                // Add Crew Member
                                case "AddSecond" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.AddSecond(intValue);
                                    }
                                break;
                                case "AddCrewmate" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.AddCrewmate(intValue);
                                    }
                                break;
                                case "RemoveCrewmate" :
                                    if (int.TryParse(effectValue, out intValue))
                                    {
                                        _crew.RemoveCrewmate(intValue);
                                    }
                                break;
                                // General Statistique
                                case "AddReputation" :
                                    string[] reputationParams = effectValue.Split(',');
                                    _crew.GetCaptain().AddReputation(reputationParams[0],int.Parse(reputationParams[1]));
                                break;
                                case "AddShipHealth" :
                                    _crew.ShipStat.AddHealth(int.Parse(effectValue));
                                break;
                                // Dialogue
                                case "Happens" :
                                    _storiesData.Happens(effectValue);
                                    QuestObserver.Instance.OnEventHappens.Invoke(effectValue);
                                break;
                                case "RemoveHappened" :
                                    _storiesData.RemoveHappened(effectValue);
                                break;
                                case "Unlock" :
                                    _storiesData.UnlockStory(effectValue);
                                break;
                                case "Lock" :
                                    _storiesData.UnlockStory(effectValue, false);
                                break;
                                case "AddEffect" :
                                    if (affectedSailor != null)
                                        affectedSailor.AddEffect(effectValue);
                                    else
                                        throw new Exception("Effect '"+effectArgs+"' : must must be apply to a specific Sailor");
                                break;
                                case "UseItem" :
                                    _crew.UseItem(effectValue);
                                break;
                                case "AddItem" :
                                    string[] itemParams = effectValue.Split(',');
                                    _crew.AddItemToInventory(itemParams[0],int.Parse(itemParams[1]));
                                break;
                                case "Save" :
                                    SaveManager.Instance.SaveGame(true);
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
                            }
                    
                        if (affectedSailor != null)
                            effectPopUpText = effectPopUpText.Replace("[Sailor]", affectedSailor.GetName());
                        else
                            effectPopUpText = effectPopUpText.Replace("[Sailor]", "Crew");

                        effectPopUpText = effectPopUpText.Replace("[Value]", effectValue);
                        AddEffectPopUp(effectPopUpText);
                    }
                }
                private void ApplyVar(string varString)
                {
                    string[] varArgs = varString.Split(':');
                    if (varArgs.Count() < 2)
                        throw new Exception("ERROR : not enough parameters for var "+varString);
                    
                    int newVar = _random.Next(int.Parse(varArgs[1]));
                    _txtVariable.Add(varArgs[0],newVar);
                }
                private string GetSailorData(Second sailor, string dataName)
                {
                    if (dataName.Contains("Interest"))
                    {
                        return sailor.GetInterestsString();
                    }
                    return "";
                }
                private bool TestConditions(List<string> conditions)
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
                private bool TestCondition(string condition)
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
                                if (!_txtVariable.ContainsKey(varName))
                                    throw new Exception("ERROR : No variable found with name " + varName);
                                return _txtVariable[varName] == int.Parse(varValue);
                            }
                            if (conditionName.Equals("varBetween"))
                            {
                                string varName = conditionParams.Substring(0, pipe2Id);
                                string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                                if (!_txtVariable.ContainsKey(varName))
                                    throw new Exception("ERROR : No variable found with name " + varName);
                                string[] range = varValue.Split('-');
                                return (_txtVariable[varName] >= int.Parse(range[0]))&&(_txtVariable[varName] < int.Parse(range[1]));
                            }
                            if (conditionName.Equals("ReputationOver"))
                            {
                                string varName = conditionParams.Substring(0, pipe2Id);
                                string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                                return _crew.GetCaptain().GetReputation(varName) >= int.Parse(varValue);
                            }
                            if (conditionName.Equals("ReputationUnder"))
                            {
                                string varName = conditionParams.Substring(0, pipe2Id);
                                string varValue = conditionParams.Substring(pipe2Id+1).Trim();
                                return _crew.GetCaptain().GetReputation(varName) < int.Parse(varValue);
                            }
                            string affectedSailorTag = conditionParams.Substring(1, 1);
                            int affectedSailorId;
                            if (int.TryParse(affectedSailorTag, out affectedSailorId))
                            {
                                if (!_sailorsInStory.ContainsKey(affectedSailorId))
                                {
                                    throw new Exception("Sailor n°"+affectedSailorId+" doesn't exist");
                                }
                                affectedSailor = _crew.GetSeconds()[_sailorsInStory[affectedSailorId]];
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
                                    return _crew.SecondHealthUnder(conditionValueInt);
                                case "SailorHappinessUnder":
                                    return _crew.SecondHappinessUnder(conditionValueInt);
                                case "SailorTrustUnder":
                                    return _crew.SecondTrustUnder(conditionValueInt);
                                case "SailorDesiredPayUnder":
                                    return _crew.SecondDesiredPayUnder(conditionValueInt);
                                case "SailorMutinyUnder":
                                    return _crew.SecondMutinyUnder(conditionValueInt);
                                case "PayDifferenceOver" :
                                    return _crew.GetPayDifference() >= conditionValueInt;
                                case "PayDifferenceUnder" :
                                    return _crew.GetPayDifference() < conditionValueInt;
                                case "HasEnoughCrewmate" :
                                    return _crew.GetCrewmateTotal() >= conditionValueInt;
                                case "HasNotEnoughCrewmate" :
                                    return _crew.GetCrewmateTotal() < conditionValueInt;
                            }
                        }
                        else 
                        {
                            switch (conditionName)
                            {
                                
                                case "HasHappened":
                                    return _storiesData.HappenedEvents.Contains(conditionValueString) == true;
                                case "HasntHappened":
                                    return _storiesData.HappenedEvents.Contains(conditionValueString) == false;
                                case "Inventory":
                                    return _crew.HasInventoryItem(conditionValueString);
                                case "HasRole":
                                    switch(conditionValueString)
                                    {
                                        case "Navigator" : return _crew.HasCrewCharacterWithRole(ERoleId.NAVIGATOR);
                                        case "Gunner" : return _crew.HasCrewCharacterWithRole(ERoleId.GUNNER);
                                        case "Crewmate" : return _crew.HasCrewCharacterWithRole(ERoleId.CREWMATE);
                                        default : return false;
                                    }
                                case "HasntRole":
                                    switch(conditionValueString)
                                    {
                                        case "Navigator" : return !_crew.HasCrewCharacterWithRole(ERoleId.NAVIGATOR);
                                        case "Gunner" : return !_crew.HasCrewCharacterWithRole(ERoleId.GUNNER);
                                        case "Crewmate" : return !_crew.HasCrewCharacterWithRole(ERoleId.CREWMATE);
                                        default : return false;
                                    }
                                case "HasCrewmateWithRole" :
                                    return _crew.GetCrewmatesByRole(_crew.GetRole(conditionValueString)._id) > 0;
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
                                case "AvgHappinessOver":
                                    return _crew.GetHappinessAverage() >= intValue;
                                case "OneMutinyOver":
                                    return _crew.SecondMutinyUnder(intValue);
                            }
                        }
                        else
                        {
                            switch (conditionName)
                            {
                                case "HasHappened":
                                    return _storiesData.HappenedEvents.Contains(conditionValue) == true;
                                case "HasntHappened":
                                    return _storiesData.HappenedEvents.Contains(conditionValue) == false;
                                case "HasRole":
                                    switch(conditionValue)
                                    {
                                        case "Navigator" : return _crew.HasCrewCharacterWithRole(ERoleId.NAVIGATOR);
                                        case "Gunner" : return _crew.HasCrewCharacterWithRole(ERoleId.GUNNER);
                                        case "Crewmate" : return _crew.HasCrewCharacterWithRole(ERoleId.CREWMATE);
                                        default : return false;
                                    }
                                case "HasntRole":
                                    switch(conditionValue)
                                    {
                                        case "Navigator" : return !_crew.HasCrewCharacterWithRole(ERoleId.NAVIGATOR);
                                        case "Gunner" : return !_crew.HasCrewCharacterWithRole(ERoleId.GUNNER);
                                        case "Crewmate" : return !_crew.HasCrewCharacterWithRole(ERoleId.CREWMATE);
                                        default : return false;
                                    }
                                case "HasCrewmateWithRole" :
                                    return _crew.GetCrewmatesByRole(_crew.GetRole(conditionValue)._id) > 0;
                            }
                        }
                    }
                    return false;
                }
            #endregion

            #region Other Methods
                private void ResetSailorInStory()
                {
                    _sailorsInStory.Clear();
                }
                private void AddEffectPopUp(string effectPopUpText)
                {
                    if(_effectText.text.Length <= 0)
                        _effectText.text = effectPopUpText;
                    else
                        _effectText.text += "\n"+effectPopUpText;
                }
                private void DayPassedChanges()
                {
                    _summaryCanvas.gameObject.SetActive(true);
                    _changesCanvas.gameObject.SetActive(true);
                    _treasureText.text = _crew.GetMoney()+" + 0"+"- "+_crew.GetCrewPay();
                    _foodText.text = _crew.GetItemNumber("Food")+" + 0"+"- "+(_crew.TotalCount()+1).ToString();
                }
                public void DayPassedResult()
                {
                    _crew.DayPassed();
                    _changesCanvas.gameObject.SetActive(false);
                    _resultsCanvas.gameObject.SetActive(true);
                    _currentRessourcesText.text = _crew.GetMoney()+"\n"+_crew.GetItemNumber("Food");
                }
                public void DayPassedClose()
                {
                    _resultsCanvas.gameObject.SetActive(false);
                    _summaryCanvas.gameObject.SetActive(false);
                }
                public bool HasHappened(string eventName)
                {
                    return _storiesData.HappenedEvents.Contains(eventName) == true;
                }
                public void UnlockLocation(string locationTitle)
                {
                    foreach(KeyValuePair<string, Location> l in _locationsCanvases)
                    {
                        if (l.Key == locationTitle)
                        {
                            l.Value.IsUnlocked = true;
                            if (!_storiesData._unlockedLocations.Contains(l.Key))
                                _storiesData._unlockedLocations.Add(l.Key);
                        }
                    }
                }
                public void UnlockLocation(List<string> locationTitles)
                {
                    foreach(KeyValuePair<string, Location> l in _locationsCanvases)
                    {
                        if (locationTitles.Contains(l.Key))
                        {
                            l.Value.IsUnlocked = true;
                            if (!_storiesData._unlockedLocations.Contains(l.Key))
                                _storiesData._unlockedLocations.Add(l.Key);
                        }
                    }
                }
            #endregion
        #endregion
        #region SpecificEvents
            private void ShareRum(int sharePercentage)
            {

                _crew.UseItem("Rum", (int)(sharePercentage/100f * _crew.GetItemNumber("Rum")));
            }
        #endregion
    }
}
