using Dialogue;
using MainMenu;
using Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dialogue
{
    public enum EBattleStatus
    {
        NOT_IN_BATTLE,
        VICTORY,
        DEFEAT
    }
    [Serializable]
    public class DialogueManagerData
    {
        public bool returnToText = false;
        [SerializeField] public List<string> happenedEvents = new List<string>();
        [SerializeField] public List<string> unlockedScenesTitle = new List<string>();
    }

    [CreateAssetMenu(fileName = "DialogueInfo", menuName = "Dialogue/DialogueInfo", order = 3)]
    public class SO_Dialogue : ScriptableObject
    {
        #region Fields
        public DialogueManagerData data;
        public List<Adventure> adventures;
        public EBattleStatus battleStatus = EBattleStatus.NOT_IN_BATTLE;

        public Adventure CurrentAdventure;
        public DialogueChapter CurrentChapter;
        #endregion

        #region Methods
        public void OnLoad()
        {
            foreach(Adventure a in adventures)
            {
                foreach(DialogueChapter c in a.chapters)
                {
                    foreach(DialogueScene s in c.scenes)
                    {
                        if (data.unlockedScenesTitle.Contains(s.data.title))
                            s.SetUnlocked(true);
                    }
                }
            }
        }
        public void SetCurrent()
        {
            CurrentAdventure = GetAdventureById(ProfileManager.Instance.CurrentProfile.data.currentAdventureId);
            CurrentChapter = CurrentAdventure.GetChapterById(ProfileManager.Instance.CurrentProfile.data.currentChapterId);
        }
        public void SetChapterState(SO_ProfileData profil = null)
        {
            if (!profil)
            {
                foreach(Adventure a in adventures)
                {
                    foreach(DialogueChapter c in a.chapters)
                    {
                        if (c.state != EDialogueChapterState.IN_WRITTING && c.state != EDialogueChapterState.AVAILABLE)
                        {
                            c.state = EDialogueChapterState.UNLOCKED;
                        }
                    }
                }
            }
            else
            {
                if (profil.data.chapterStates.Count == 0)
                {
                    return;
                }
                
                foreach(Adventure a in adventures)
                {
                    string adventureId = a.adventureId.ToString();
                    foreach(DialogueChapter c in a.chapters)
                    {
                        string chapterId = adventureId + c.chapterId.ToString();
                        if (profil.data.chapterStates.ContainsKey(int.Parse(chapterId)))
                        {

                            c.state = profil.data.chapterStates[int.Parse(chapterId)];
                        }
                        else if (c.state != EDialogueChapterState.IN_WRITTING && c.state != EDialogueChapterState.AVAILABLE)
                        {
                            c.state = EDialogueChapterState.UNLOCKED;
                        }
                    }
                }
            }
        }
        public void GetChapterState(SO_ProfileData profil)
        {
            profil.data.chapterStates.Clear();
            foreach(Adventure a in adventures)
            {
                string adventureId = a.adventureId.ToString();
                foreach(DialogueChapter c in a.chapters)
                {
                    string chapterId = adventureId + c.chapterId.ToString();
                    profil.data.chapterStates.Add(int.Parse(chapterId), c.state);
                }
            }
        }
        public void NewGame()
        {
            data.returnToText = false;
        }

        public void Victory()
        {
            battleStatus = EBattleStatus.VICTORY;
            data.returnToText = true;
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.DIALOGUE);
        }
        public void Defeat()
        {
            battleStatus = EBattleStatus.DEFEAT;
            data.returnToText = true;
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.DIALOGUE);
        }
        #region Accessors
        public Adventure GetAdventureById(int _adventureId)
        {
            foreach(Adventure adventure in adventures)
            {
                if(adventure.adventureId == _adventureId)
                    return adventure;
            }
            return null;
        }
        #endregion
        #endregion
    }
}
