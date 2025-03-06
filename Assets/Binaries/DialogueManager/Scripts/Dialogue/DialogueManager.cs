using System;
using System.Collections;
using System.Collections.Generic;
using MyNameSpace;
using Quests;
using StoryManager;
using TwineParser;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    [Serializable]
    public class DialogueManagerData
    {
        [HideInInspector] public Story currentStory = null;
        [HideInInspector] public TweePassage currentPassage = null;
        [HideInInspector] public Story bookmarkStory = null;
        [HideInInspector] public string bookmarkPassageName = null;
        public bool hasSeenIntro = false;
        public bool returnToText = false;
        [HideInInspector] public List<string> happenedEvents = new List<string>();
    }
    public class DialogueManager : Manager<DialogueManager>
    {
        #region Field
        //SERIALIZED
        [Header("Data")]
        [SerializeField] public DialogueManagerData data;
        [SerializeField] private DialogueViewer dialogueViewer;
        [Header("Stories")]
        [SerializeField] public List<Story> stories;
        [SerializeField] public List<Story> sideStories;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;
        
        #endregion

        #region Unity Life Cycle
        private void Start() 
        {
            Parse();
            dialogueViewer.SetupButton();
            if (!data.hasSeenIntro)
            {
                data.hasSeenIntro = true;
                data.happenedEvents.Clear();
                GoToStory("Intro");
                StartDialogue();
            }

            if (data.returnToText)
            {
                data.returnToText = false;
                StartDialogue();
            }
        }
        public void Parse() {
        if (stories.Count == 0)
        {
            throw new Exception("No story found");
        }
        ParseStories();
        if (data.currentStory == null)
            data.currentStory = stories[0]; // TODO Load current story from save file
        
        if (data.currentPassage._title.Equals("")) 
        {
            data.currentPassage = data.currentStory.GetPassages()[data.currentStory.GetFirstPassage()]; // TODO Load current passage from save file
        }
        }
        private void ParseStories()
        {
            Dictionary<string, TweePassage> passages;
            string firstPassage;
            foreach(Story story in stories)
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
            foreach(Story story in sideStories)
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
        #endregion
        #region Dialogue
        public void StartStory()
        {
            StartDialogue();
        }
        private void StartDialogue()
        {
            UpdateDialogue();

            dialogueViewer.UpdateButtons();
        }
        public void UpdateDialogue()
        {
            TweePassage currentPassage = data.currentPassage;
            foreach (string eventName in currentPassage._events)
            {
                if (eventName.Contains("dayPassed"))
                {
                    dialogueViewer.DayPassedChanges();
                }
            }
            switch(currentPassage._ePassageType)
            {
                case EPassageType.End: 
                    StoryEnd(currentPassage); 
                    break;
                case EPassageType.Battle:
                    data.returnToText = true;
                    SceneManager.LoadScene("FightScene");
                    break;
                case EPassageType.Narration : 
                    dialogueViewer.DisplayNarration(currentPassage);
                    break;
                case EPassageType.SideStory:
                    dialogueViewer.DisplaySideStory(currentPassage);
                    break;
            }
        }
        private void StoryEnd(TweePassage _currentPassage)
        {
            foreach (Story s in stories)
            {
                if (s.GetTitle() == _currentPassage._title)
                {
                    GoToStory(_currentPassage._title);
                    return;
                }
            }
            if (data.bookmarkStory != null)
            {
                GoToStory(data.bookmarkStory.GetTitle(), data.bookmarkPassageName);
                data.bookmarkStory = null;
                data.bookmarkPassageName = null;
                UpdateDialogue();
                return;
            }
            dialogueViewer.DisplayStoryEnd(_currentPassage);
        }
        #endregion
        #region Story Navigation
        public void GoToStory(string storyTitle, string passageName = null)
        {
            foreach (Story s in stories)
            {
                if (s.GetTitle().Equals(storyTitle))
                {
                    data.currentStory = s;
                    if (passageName == null)
                    {
                        data.currentPassage = s.GetPassages()[s.GetFirstPassage()];
                    }
                    else
                    {
                        if (s.GetPassages().ContainsKey(passageName))
                            data.currentPassage = s.GetPassages()[passageName];
                        else
                            throw new Exception("ERROR - Passage : "+passageName+" in story "+storyTitle+" was not found");
                    }
                    return;
                }
            }
            foreach(Story s in sideStories)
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
        data.currentStory = sideStory;
            if (passageName == null)
            {
            data.currentPassage = sideStory.GetPassages()[sideStory.GetFirstPassage()];
            }
            else
            {
                if(sideStory.GetPassages().ContainsKey(passageName))
                    data.currentPassage = sideStory.GetPassages()[passageName];
                else
                    throw new Exception("ERROR - Passage : "+passageName+" in story "+sideStory.GetTitle()+" was not found");
            }
        }
        #endregion
        public void Happens(string eventName)
        {
            if (eventName.Equals("FullyOpenShop"))
            {
                LocationManager.Instance.data.marketFullyOpen = true;
            }
            if (!data.happenedEvents.Contains(eventName))
            {
                data.happenedEvents.Add(eventName);
                QuestObserver.Instance.OnEventHappens.Invoke(eventName);
            }
        }
        public void RemoveHappened(string eventName)
        {
            data.happenedEvents.Remove(eventName);
        }
        public void UnlockStory(string storyName, bool isUnlocked = true)
        {
            foreach (Story s in stories)
            {
                if (s.GetTitle().Equals(storyName))
                {
                    s.SetUnlocked(isUnlocked);
                    return;
                }
            }
            throw new Exception("ERROR - Story : "+storyName+" was not found");
        }
    }
}
