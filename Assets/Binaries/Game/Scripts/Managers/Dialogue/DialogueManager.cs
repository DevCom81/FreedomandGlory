using Dialogue;
using MyNameSpace;
using Quests;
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
        [SerializeField, ReadOnly(true)] public DialogueScene currentScene = null;
        [SerializeField, ReadOnly(true)] public TweePassage currentPassage = null;
        [SerializeField, ReadOnly(true)] public DialogueScene bookmarkScene = null;
        [SerializeField, ReadOnly(true)] public string bookmarkPassageName;
        [SerializeField] public List<DialogueScene> sideScenes;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;

        private System.Random random = new System.Random();

        #endregion


        #region Properties

        public bool IsInSideStory { get { return bookmarkScene != null; } }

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
            if (dialogueScriptableObject.data.currentSceneData.title.Equals(""))
            {
                DialogueSceneData data = dialogueScriptableObject.CurrentChapter.scenes[0].data;
                dialogueScriptableObject.data.currentSceneData = data;
            }
            characters = dialogueScriptableObject.CurrentAdventure.characters;
            GoToStory(dialogueScriptableObject.data.currentSceneData.title);
            StartDialogue();
        }
        #endregion
        #region Parsing
        public void Parse()
        {
            if (dialogueScriptableObject.CurrentChapter.scenes.Count == 0)
            {
                throw new Exception("No story found");
            }
            ParseStories();
            if (currentScene == null)
            {
                currentScene = dialogueScriptableObject.CurrentChapter.scenes[0]; // TODO Load current story from save file
            }

            dialogueScriptableObject.data.currentSceneData = currentScene.data;

            if (currentPassage.title.Equals(""))
            {
                currentPassage = currentScene.GetPassages()[currentScene.GetFirstPassage()]; // TODO Load current passage from save file
            }
        }
        private void ParseStories()
        {
            Dictionary<string, TweePassage> passages;
            string firstPassage;
            foreach (DialogueScene _scene in dialogueScriptableObject.CurrentChapter.scenes)
            {
                if (_scene.GetPassages().Count == 0)
                {
                    passages = new Dictionary<string, TweePassage>();
                    firstPassage = null;
                    StoryParser.Parse(_scene.GetSourceText(), ref passages, ref firstPassage);

                    _scene.SetPassages(passages);
                    _scene.SetFirstPassage(firstPassage);
                }
            }
            foreach (DialogueScene story in sideScenes)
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
            foreach (DialogueScene s in dialogueScriptableObject.CurrentChapter.scenes)
            {
                if (s.GetTitle() == _currentPassage.title)
                {
                    GoToStory(_currentPassage.title);
                    return;
                }
            }
            if (bookmarkScene != null)
            {
                GoToStory(bookmarkScene.GetTitle(), bookmarkPassageName);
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
            foreach (DialogueScene s in dialogueScriptableObject.CurrentChapter.scenes)
            {
                if (s.GetTitle().Equals(storyTitle))
                {
                    currentScene = s;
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
            foreach (DialogueScene s in sideScenes)
            {
                if (s.GetTitle().Equals(storyTitle))
                {
                    GoToSideStory(s, passageName);
                    return;
                }
            }
            throw new Exception("ERROR - Story : " + storyTitle + " was not found");
        }
        public void GoToSideStory(DialogueScene sideStory, string passageName = null)
        {

            currentScene = sideStory;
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
            foreach (DialogueScene s in dialogueScriptableObject.CurrentChapter.scenes)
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
            List<DialogueScene> possibleSideStories = new List<DialogueScene>();
            foreach (DialogueScene story in DialogueManager.Instance.sideScenes)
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
            currentPassage = currentScene.GetPassages()[currentPassage.links[0].passageName];
            dialogueViewer.GoToPassage(currentPassage);
            UpdateDialogue();
        }
        /**
         * Use this function in order to switch dialogueScriptableObject.data in DialogueManagerData
         */
        public void SetCurrentStory(DialogueScene _story)
        {
            currentScene = _story;
            dialogueScriptableObject.data.currentSceneData = _story.data;
        }

        public void SetSideStory(DialogueScene _sideStory)
        {
            bookmarkScene = currentScene;
            bookmarkPassageName = currentPassage.links[0].passageName;

            currentScene = _sideStory;
            dialogueScriptableObject.data.currentSceneData = _sideStory.data;
        }

        public void ResetBookmark()
        {
            bookmarkScene = null;
            bookmarkPassageName = null;
            dialogueScriptableObject.data.bookmarkSceneData = null;
        }
         public void Victory()
        {
            if (currentPassage.ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)currentPassage;
            currentPassage = currentScene.GetPassages()[battlePassage.GetVictoryLink().passageName];
            
        }
        public void Defeat()
        {
            if (currentPassage.ePassageType != EPassageType.Battle)
            {
                throw new Exception("ERROR - The current passage isn't a battle");
            }
            BattlePassage battlePassage = (BattlePassage)currentPassage;
            currentPassage = currentScene.GetPassages()[battlePassage.GetDefeatLink().passageName];
            SceneManager.LoadScene("DialogueScene");
        }
    }
}
