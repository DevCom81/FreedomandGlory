using Dialogue;
using MainMenu;
using MyNameSpace;
using Quests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TwineParser;
using Unity.VisualScripting;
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
        [SerializeField, ReadOnly(true)] public DialogueViewer dialogueViewer;
        [Header("Stories")]
        [SerializeField, ReadOnly(true)] public DialogueChapter currentChapter = null;
        [SerializeField, ReadOnly(true)] public DialogueScene currentScene = null;
        [SerializeField, ReadOnly(true)] public TweePassage currentPassage = null;
        [SerializeField, ReadOnly(true)] public DialogueScene bookmarkScene = null;
        [SerializeField, ReadOnly(true)] public string bookmarkPassageName;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;

        private System.Random random = new System.Random();

        #endregion


        #region Properties

        public bool IsInSideStory { get { return bookmarkScene != null; } }

        #endregion

        #region Initialisation
        public void Initialize()
        {
            currentChapter = dialogueScriptableObject.CurrentChapter;

            string sceneTitleInProfile = ProfileManager.Instance.CurrentProfile.data.currentSceneTitle;
            currentScene = currentChapter.GetScene(sceneTitleInProfile);
            if (!currentScene)
            {
                currentScene = currentChapter.scenes[0];
                ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = currentScene.data.title;
            }

            string passageTitleInProfile = ProfileManager.Instance.CurrentProfile.data.currentPassageTitle;
            if (currentScene.GetPassages().ContainsKey(passageTitleInProfile))
            {
                currentPassage = currentScene.GetPassages()[passageTitleInProfile];
            }
            else
            {
                currentPassage = currentScene.GetPassages()[currentScene.GetFirstPassage()];
            }
            ProfileManager.Instance.CurrentProfile.data.currentPassageTitle = currentPassage.title;

            characters = dialogueScriptableObject.CurrentAdventure.characters;
        }
        public void OnDialogueSceneLoaded()
        {
            if (dialogueScriptableObject.data.returnToText)
            {
                dialogueScriptableObject.data.returnToText = false;
                if (dialogueScriptableObject.battleStatus == EBattleStatus.VICTORY)
                {
                    dialogueScriptableObject.battleStatus = EBattleStatus.NOT_IN_BATTLE;
                    Victory();
                }
                else if (dialogueScriptableObject.battleStatus == EBattleStatus.DEFEAT)
                {
                    dialogueScriptableObject.battleStatus = EBattleStatus.NOT_IN_BATTLE;
                    Defeat();
                }

                StartDialogue();
            }
            else
            {
                //dialogueViewer.locations["MainIsland"].OpenLocation();
            }
        }
        #endregion
        #region Parsing
        public void Parse(DialogueChapter chapter)
        {
            currentChapter = chapter;
            if (currentChapter.scenes.Count == 0)
            {
                throw new Exception("No scene to parse");
            }
            ParseScenes();
            // if (currentScene == null)
            // {
            //     currentScene = dialogueScriptableObject.CurrentChapter.scenes[0];
            // }

            // ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = currentScene.data.title;

            // if (currentPassage.title.Equals(""))
            // {
            //     currentPassage = currentScene.GetPassages()[currentScene.GetFirstPassage()];
            // }
        }
        private void ParseScenes()
        {
            Dictionary<string, TweePassage> passages;
            string firstPassage;
            foreach (DialogueScene _scene in currentChapter.scenes)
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
            foreach (DialogueScene _sideScene in currentChapter.sideScenes)
            {
                if (_sideScene.GetPassages().Count == 0)
                {
                    passages = new Dictionary<string, TweePassage>();
                    firstPassage = null;
                    StoryParser.Parse(_sideScene.GetSourceText(), ref passages, ref firstPassage);

                    _sideScene.SetPassages(passages);
                    _sideScene.SetFirstPassage(firstPassage);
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
            foreach (DialogueScene s in currentChapter.scenes)
            {
                if (s.GetTitle() == _currentPassage.title)
                {
                    GoToScene(_currentPassage.title);
                    return;
                }
            }
            if (bookmarkScene != null)
            {
                GoToScene(bookmarkScene.GetTitle(), bookmarkPassageName);
                ResetBookmark();
                UpdateDialogue();
                return;
            }
            dialogueViewer.DisplayStoryEnd(_currentPassage);
        }
        #endregion
        #region Story Navigation
        public void GoToScene(string _sceneTitle, string _passageName = null)
        {
            foreach (DialogueScene s in currentChapter.scenes)
            {
                if (s.GetTitle().Equals(_sceneTitle))
                {
                    currentScene = s;
                    ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = s.data.title;
                    if (_passageName == null)
                    {
                        currentPassage = s.GetPassages()[s.GetFirstPassage()];
                    }
                    else
                    {
                        if (s.GetPassages().ContainsKey(_passageName))
                            currentPassage = s.GetPassages()[_passageName];
                        else
                            throw new Exception("ERROR - Passage : " + _passageName + " in story " + _sceneTitle + " was not found");
                    }
                    return;
                }
            }
            foreach (DialogueScene s in currentChapter.sideScenes)
            {
                if (s.GetTitle().Equals(_sceneTitle))
                {
                    GoToSideStory(s, _passageName);
                    return;
                }
            }
            throw new Exception("ERROR - Story : " + _sceneTitle + " was not found");
        }
        public void GoToSideStory(DialogueScene sideStory, string passageName = null)
        {
            currentScene = sideStory;
            ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = sideStory.data.title;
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
            if (eventName.Equals("ChapterEnd"))
            {
                currentChapter.state = EDialogueChapterState.DONE;
                currentChapter.scenes[currentChapter.scenes.Count-1].SetUnlocked(true);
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
        public void UnlockScene(string storyName, bool isUnlocked = true)
        {
            foreach (DialogueScene s in dialogueScriptableObject.CurrentChapter.scenes)
            {
                if (s.GetTitle().Equals(storyName))
                {
                    s.SetUnlocked(isUnlocked);
                    if (isUnlocked)
                    {
                        if (!dialogueScriptableObject.data.unlockedScenesTitle.Contains(s.data.title))
                        dialogueScriptableObject.data.unlockedScenesTitle.Add(s.data.title);
                    }
                    else
                        dialogueScriptableObject.data.unlockedScenesTitle.Remove(s.data.title);
                    return;
                }
            }
            throw new Exception("ERROR - Story : " + storyName + " was not found");
        }

        private void ChooseSideStory()
        {
            List<DialogueScene> possibleSideStories = new List<DialogueScene>();
            foreach (DialogueScene story in currentChapter.sideScenes)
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
        public void SetCurrentScene(DialogueScene _scene)
        {
            currentScene = _scene;
            ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = _scene.data.title;
        }

        public void SetSideStory(DialogueScene _sideStory)
        {
            bookmarkScene = currentScene;
            bookmarkPassageName = currentPassage.links[0].passageName;

            currentScene = _sideStory;
            ProfileManager.Instance.CurrentProfile.data.currentSceneTitle = _sideStory.data.title;
        }

        public void ResetBookmark()
        {
            bookmarkScene = null;
            bookmarkPassageName = null;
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
        }
    }
}
