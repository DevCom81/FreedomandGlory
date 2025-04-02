using Dialogue;
using MyNameSpace;
using Quests;
using StoryManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TwineParser;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
     public class DialogueManager : Manager<DialogueManager>
    {
        #region Field
        //SERIALIZED
        [Header("Data")]
        [SerializeField] public SO_Dialogue dialogueScriptableObject;
        [SerializeField] private DialogueViewer dialogueViewer;
        [Header("Stories")]
        [SerializeField, ReadOnly(true)] public Story currentStory = null;
        [SerializeField, ReadOnly(true)] public TweePassage currentPassage = null;
        [SerializeField, ReadOnly(true)] public Story bookmarkStory = null;
        [SerializeField, ReadOnly(true)] public string bookmarkPassageName;
        [SerializeField] public List<Story> stories;
        [SerializeField] public List<Story> sideStories;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;

        private System.Random random = new System.Random();

        #endregion


        #region Properties

        public bool IsSideStory { get { return bookmarkStory != null; } }

        #endregion

        #region Unity Life Cycle
        private void Start()
        {
            Parse();
            dialogueViewer.SetupButton();
            if (dialogueScriptableObject.data.battleStatus == EBattleStatus.VICTORY)
            {
                dialogueScriptableObject.data.battleStatus = EBattleStatus.NOT_IN_BATTLE;
                Victory();
            }
            else if (dialogueScriptableObject.data.battleStatus == EBattleStatus.DEFEAT)
            {
                dialogueScriptableObject.data.battleStatus = EBattleStatus.NOT_IN_BATTLE;
                Defeat();
            }
            else if (!dialogueScriptableObject.data.hasSeenIntro)
            {
                dialogueScriptableObject.data.hasSeenIntro = true;
                dialogueScriptableObject.data.happenedEvents.Clear();
                GoToStory("Intro");
                StartDialogue();
            }

            else if (dialogueScriptableObject.data.returnToText)
            {
                dialogueScriptableObject.data.returnToText = false;
                StartDialogue();
            }
        }
        #endregion
        #region Parsing
        public void Parse()
        {
            if (stories.Count == 0)
            {
                throw new Exception("No story found");
            }
            ParseStories();
            if (currentStory == null)
            {
                currentStory = stories[0]; // TODO Load current story from save file
            }

            dialogueScriptableObject.data.currentStoryData = currentStory.data;

            if (currentPassage.title.Equals(""))
            {
                currentPassage = currentStory.GetPassages()[currentStory.GetFirstPassage()]; // TODO Load current passage from save file
            }
        }
        private void ParseStories()
        {
            Dictionary<string, TweePassage> passages;
            string firstPassage;
            foreach (Story story in stories)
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
            foreach (Story story in sideStories)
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
            foreach (string eventName in currentPassage.events)
            {
                if (eventName.Contains("dayPassed"))
                {
                    dialogueViewer.DayPassedChanges();
                }
            }
            switch (currentPassage.ePassageType)
            {
                case EPassageType.End:
                    StoryEnd(currentPassage);
                    break;
                case EPassageType.Battle:
                    dialogueScriptableObject.data.returnToText = true;
                    SceneManager.LoadScene("FightScene");
                    break;
                case EPassageType.Narration:
                    dialogueViewer.DisplayNarration(currentPassage);
                    break;
                case EPassageType.SideStory:
                    ChooseSideStory();
                    break;
            }
        }
        private void StoryEnd(TweePassage _currentPassage)
        {
            foreach (Story s in stories)
            {
                if (s.GetTitle() == _currentPassage.title)
                {
                    GoToStory(_currentPassage.title);
                    return;
                }
            }
            if (bookmarkStory != null)
            {
                GoToStory(bookmarkStory.GetTitle(), bookmarkPassageName);
 ResetBookmark();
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
                    currentStory = s;
                    if (passageName == null)
                    {
                        currentPassage = s.GetPassages()[s.GetFirstPassage()];
                    }
                    else
                    {
                        if (s.GetPassages().ContainsKey(passageName))
                            currentPassage = s.GetPassages()[passageName];
                        else
                            throw new Exception("ERROR - Passage : " + passageName + " in story " + storyTitle + " was not found");
                    }
                    return;
                }
            }
            foreach (Story s in sideStories)
            {
                if (s.GetTitle().Equals(storyTitle))
                {
                    GoToSideStory(s, passageName);
                    return;
                }
            }
            throw new Exception("ERROR - Story : " + storyTitle + " was not found");
        }
        public void GoToSideStory(Story sideStory, string passageName = null)
        {

            currentStory = sideStory;
            if (passageName == null)
            {
                currentPassage = sideStory.GetPassages()[sideStory.GetFirstPassage()];
            }
            else
            {
                if (sideStory.GetPassages().ContainsKey(passageName))
                    currentPassage = sideStory.GetPassages()[passageName];
                else
                    throw new Exception("ERROR - Passage : " + passageName + " in story " + sideStory.GetTitle() + " was not found");
            }
        }
        #endregion
        public void Happens(string eventName)
        {
            if (eventName.Equals("FullyOpenShop"))
            {
                LocationManager.Instance.data.marketFullyOpen = true;
            }
            if (!dialogueScriptableObject.data.happenedEvents.Contains(eventName))
            {
                dialogueScriptableObject.data.happenedEvents.Add(eventName);
                QuestObserver.Instance.OnEventHappens.Invoke(eventName);
            }
        }
        public void RemoveHappened(string eventName)
        {
            dialogueScriptableObject.data.happenedEvents.Remove(eventName);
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
            throw new Exception("ERROR - Story : " + storyName + " was not found");
        }

        private void ChooseSideStory()
        {
            List<Story> possibleSideStories = new List<Story>();
            foreach (Story story in DialogueManager.Instance.sideStories)
            {
                if (story.GetTitle() == currentPassage.title)
                {
                    possibleSideStories.Clear();
                    possibleSideStories.Add(story);
                    break;
                }
                else if (story.IsUnlocked() && dialogueViewer.PassageParser.TestConditions(story.GetConditions()))
                    possibleSideStories.Add(story);
            }
            if (possibleSideStories.Count == 0)
            {
                ResetBookmark();
                GoToPassage();
            }
            else
            {
                GoToSideStory(possibleSideStories[random.Next(possibleSideStories.Count - 1)]);
            }
            UpdateDialogue();
        }


        private void GoToPassage()
        {
            currentPassage = currentStory.GetPassages()[currentPassage.links[0].passageName];
            dialogueViewer.GoToPassage(currentPassage);
            UpdateDialogue();
        }
        /**
         * Use this function in order to switch dialogueScriptableObject.data in DialogueManagerData
         */
        public void SetCurrentStory(Story _story)
        {
            currentStory = _story;
            dialogueScriptableObject.data.currentStoryData = _story.data;
        }

        public void SetSideStory(Story _sideStory)
        {
            bookmarkStory = currentStory;
            bookmarkPassageName = currentPassage.links[0].passageName;

            currentStory = _sideStory;
            dialogueScriptableObject.data.currentStoryData = _sideStory.data;
        }

        public void ResetBookmark()
        {
            bookmarkStory = null;
            bookmarkPassageName = null;
            dialogueScriptableObject.data.bookmarkStoryData = null;
        }
         public void Victory()
        {
            if (currentPassage.ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)currentPassage;
            currentPassage = currentStory.GetPassages()[battlePassage.GetVictoryLink().passageName];
            
        }
        public void Defeat()
        {
            if (currentPassage.ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)currentPassage;
            currentPassage = currentStory.GetPassages()[battlePassage.GetDefeatLink().passageName];
            SceneManager.LoadScene("DialogueScene");
        }
    }
}
