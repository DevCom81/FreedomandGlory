using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CrewManagement;
using Dialogue;
using Managers;
using Unity.VisualScripting;
using UnityEngine;

namespace MainMenu
{
    [Serializable]
    public class ProfileManagerData
    {
        public List<ProfileData> profilesData = new List<ProfileData>();
    }
    public class ProfileManager : Manager<ProfileManager>
    {
        [SerializeField] public Crew crew;
        [SerializeField] private SO_Dialogue dialogue;
        [SerializeField] public List<SO_ProfileData> profiles = new List<SO_ProfileData>();
        public int currentProfileId;

        public SO_ProfileData CurrentProfile 
        { 
            get 
            { 
                if (profiles == null || profiles.Count == 0) return null;
                if (currentProfileId < 0 || currentProfileId >= profiles.Count) return null;
                return profiles[currentProfileId]; 
            } 
            set 
            { 
                if (profiles == null || profiles.Count == 0) return;
                if (currentProfileId < 0 || currentProfileId >= profiles.Count) return;
                profiles[currentProfileId] = value; 
            } 
        }

        #region Fields
        [SerializeField] public ProfileManagerData data;

        #endregion
        #region Unity Life Cycle
        private void OnValidate()
        {
            if (data == null) return;
            if (profiles == null || profiles.Count == 0) return;
            
            // Filtrer les profils null avant de sélectionner leurs données
            data.profilesData = profiles
                .Where(profile => profile != null)
                .Select(profile => profile.data)
                .ToList();
        }
        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();
            SaveManager.Instance.LoadProfiles();
        }
        #endregion
        #region Accessor
        public Adventure CurrentAdventure()
        {
            if (CurrentProfile == null || dialogue == null || dialogue.adventures == null || dialogue.adventures.Count == 0)
            {
                return null;
            }
            
            foreach (Adventure adventure in dialogue.adventures)
            {
                if (adventure != null && adventure.adventureId == CurrentProfile.data.currentAdventureId)
                {
                    return adventure;
                }
            }
            return dialogue.adventures[0];
        }
        public DialogueChapter CurrentChapter()
        {
            Adventure currentAdventure = CurrentAdventure();
            if (currentAdventure == null || currentAdventure.chapters == null || currentAdventure.chapters.Count == 0)
            {
                return null;
            }
            
            if (CurrentProfile == null) return currentAdventure.chapters[0];
            
            foreach (DialogueChapter chap in currentAdventure.chapters)
            {
                if (chap != null && chap.chapterId == CurrentProfile.data.currentChapterId)
                {
                    return chap;
                }
            }
            return currentAdventure.chapters[0];
        }
        #endregion
        #region ProfileManagement
        public void CreateNewProfile(SO_ProfileData selectedProfile)
        {
            selectedProfile.data.isUsed = true;
            selectedProfile.data.captainName = "Capitaine";
            selectedProfile.data.shipName = "Navire";
            selectedProfile.data.currentAdventureId = 0;
            selectedProfile.data.currentChapterId = 0;
            selectedProfile.data.currentSceneTitle = "";
            selectedProfile.data.currentPassageTitle = "";
            currentProfileId = selectedProfile.data.profileId;
            dialogue.SetChapterState();
        }
        public void SelectProfile(SO_ProfileData selectedProfile)
        {
            currentProfileId = selectedProfile.data.profileId;
            dialogue.SetChapterState(selectedProfile);
        }
        public void UpdateCurrentProfile()
        {
            if (profiles == null || profiles.Count == 0) return;
            if (currentProfileId < 0 || currentProfileId >= profiles.Count) return;
            
            SO_ProfileData current = profiles[currentProfileId];
            if (current == null) return;
            
            if (crew != null && crew.captain != null)
            {
                current.data.captainName = crew.captain.GetName();
            }
            if (crew != null && crew.data != null)
            {
                current.data.shipName = crew.data.shipName;
            }
            if (dialogue != null)
            {
                dialogue.GetChapterState(current);
            }
        }
        public void UpdateProfiles()
        {
            if (data == null || data.profilesData == null) return;
            if (profiles == null) return;
            
            for (int i = 0; i < data.profilesData.Count && i < profiles.Count; i++)
            {
                if (profiles[i] != null)
                {
                    profiles[i].data = data.profilesData[i];
                }
            }
        }
        #endregion

        public void QuickPlay()
        {
            if (dialogue == null || CurrentProfile == null) return;
            
            dialogue.data.returnToText = true;
            if (dialogue.CurrentChapter != null)
            {
                dialogue.CurrentChapter.state = EDialogueChapterState.CURRENT;
            }
            dialogue.GetChapterState(ProfileManager.Instance.CurrentProfile);
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.Parse(dialogue.CurrentChapter);
                DialogueManager.Instance.Initialize();
            }
        }
    }
}
