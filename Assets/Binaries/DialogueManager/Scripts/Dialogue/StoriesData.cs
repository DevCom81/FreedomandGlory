using System;
using System.Collections.Generic;
using Quests;
using TwineParser;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace StoryManager
{
    [CreateAssetMenu(fileName = "StoriesData", menuName = "Story/StoriesData", order = 1)]
    public class StoriesData : ScriptableObject
    {
        #region Champs
        //INSPECTOR
        [SerializeField] public List<Story> _stories;
        [SerializeField] public List<Story> _sideStories;
        [SerializeField] public List<string> _unlockedLocations;
        [HideInInspector] public float time = 0f;
        //PRIVATE
        public bool _hasSeenIntro = false;
        [SerializeField] private List<string> _happenedEvents = new List<string>();
        private Story _currentStory = null;
        [SerializeField] private TweePassage _currentPassage = null;
        private Story _bookmarkStory = null;
        private string _bookmarkPassageName = null;

        //PUBLIC
        public bool _returnToText = false;
        public bool HasSeenIntro { get => _hasSeenIntro; set => _hasSeenIntro = value; }
        public List<string> HappenedEvents { get => _happenedEvents; set => _happenedEvents = value; }
        public bool _fullyOpenShop = false;

        #endregion

        #region Accesseurs
        public Story GetCurrentStory()
        {
            if (_currentStory == null)
                throw new Exception("Current story couldn't be find");
                
            return _currentStory;
        }
        public TweePassage GetCurrentPassage() {return _currentPassage;}
        public void SetCurrentPassage(TweePassage currentPassage) {_currentPassage = currentPassage;}
        public List<Story> GetSideStories() {return _sideStories;}
        public void ResetHappenedEvent() {_happenedEvents.Clear();}
        //Bookmark
        public string GetBookmarkPassageName() {return _bookmarkPassageName;}
        public void SetBookmarkPassageName(string passage) {_bookmarkPassageName = passage;}
        public void ResetBookmarkPassageName() {_bookmarkPassageName = null;}
        public Story GetBookmarkStory() {return _bookmarkStory;}
        public void SetBookmarkStory(Story passage) {_bookmarkStory = passage;}
        public void ResetBookmarkStory() {_bookmarkStory = null;}
        #endregion

        #region Methods
        public void Parse() {
            if (_stories.Count == 0)
            {
                throw new Exception("No story found");
            }
            ParseStories();
            if (_currentStory == null)
                _currentStory = _stories[0]; // TODO Load current story from save file
            
            if (_currentPassage._title.Equals("")) 
            {
                _currentPassage = _currentStory.GetPassages()[_currentStory.GetFirstPassage()]; // TODO Load current passage from save file
            }
        }
        private void ParseStories()
        {
            Dictionary<string, TweePassage> passages;
            string firstPassage;
            foreach(Story story in _stories)
            {
                if (story.GetPassages().Count == 0)
                {
                    passages = new Dictionary<string, TweePassage>();
                    firstPassage = null;
                    StoryParser.Parse(story.GetSourceText(), ref passages, ref firstPassage);

                    story.SetPassages(passages);
                    story.SetFirstPassage(firstPassage);
                }
            }
            foreach(Story story in _sideStories)
            {
                if (story.GetPassages().Count == 0)
                {
                    passages = new Dictionary<string, TweePassage>();
                    firstPassage = null;
                    StoryParser.Parse(story.GetSourceText(), ref passages, ref firstPassage);

                    story.SetPassages(passages);
                    story.SetFirstPassage(firstPassage);
                }
            }
        }
        public void Victory()
        {
            if (_currentPassage._ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)_currentPassage;
            _currentPassage = _currentStory.GetPassages()[battlePassage.GetVictoryLink()._passageName];
            SceneManager.LoadScene("DialogueScene");
        }
        public void Defeat()
        {
            if (_currentPassage._ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)_currentPassage;
            _currentPassage = _currentStory.GetPassages()[battlePassage.GetDefeatLink()._passageName];
            SceneManager.LoadScene("DialogueScene");
        }
        public void UnlockStory(string storyName, bool isUnlocked = true)
        {
            foreach (Story s in _stories)
            {
                if (s.GetTitle().Equals(storyName))
                {
                    s.SetUnlocked(isUnlocked);
                    return;
                }
            }
            throw new Exception("ERROR - Story : "+storyName+" was not found");
        }
        public void GoToStory(string storyTitle, string passageName = null)
        {
            foreach (Story s in _stories)
            {
                if (s.GetTitle().Equals(storyTitle))
                {
                    _currentStory = s;
                    if (passageName == null)
                    {
                        _currentPassage = s.GetPassages()[s.GetFirstPassage()];
                    }
                    else
                    {
                        if (s.GetPassages().ContainsKey(passageName))
                            _currentPassage = s.GetPassages()[passageName];
                        else
                            throw new Exception("ERROR - Passage : "+passageName+" in story "+storyTitle+" was not found");
                    }
                    return;
                }
            }
            foreach(Story s in _sideStories)
            {
                if(s.GetTitle().Equals(storyTitle))
                {
                    GoToSideStory(s, passageName);
                    return;
                }
            }
            throw new Exception("ERROR - Story : "+storyTitle+" was not found");
        }
        public void GoToSideStory(Story sideStory, string passageName = null)
        {
            _currentStory = sideStory;
            if (passageName == null)
            {
                _currentPassage = sideStory.GetPassages()[sideStory.GetFirstPassage()];
            }
            else
            {
                if(sideStory.GetPassages().ContainsKey(passageName))
                    _currentPassage = sideStory.GetPassages()[passageName];
                else
                    throw new Exception("ERROR - Passage : "+passageName+" in story "+sideStory.GetTitle()+" was not found");
            }
        }
        public void Happens(string eventName)
        {
            if (eventName.Equals("FullyOpenShop"))
            {
                _fullyOpenShop = true;
            }
            if (!_happenedEvents.Contains(eventName))
            {
                _happenedEvents.Add(eventName);
                QuestObserver.Instance.OnEventHappens.Invoke(eventName);
            }
        }
        public void RemoveHappened(string eventName)
        {
            _happenedEvents.Remove(eventName);
        }
        #endregion
    }
}
