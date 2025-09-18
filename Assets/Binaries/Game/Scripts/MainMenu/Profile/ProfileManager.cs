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

        public SO_ProfileData CurrentProfile { get => profiles[currentProfileId]; set => profiles[currentProfileId] = value; }

        #region Fields
        [SerializeField] public ProfileManagerData data;

        #endregion
        #region Unity Life Cycle
        private void OnValidate()
        {
            data.profilesData = profiles.Select(profile => profile.data).ToList();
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
            foreach (Adventure adventure in dialogue.adventures)
            {
                if (adventure.adventureId == CurrentProfile.data.currentAdventureId)
                {
                    return adventure;
                }
            }
            return dialogue.adventures[0];
        }
        public DialogueChapter CurrentChapter()
        {
            Adventure currentAdventure = CurrentAdventure();
            foreach (DialogueChapter chap in currentAdventure.chapters)
            {
                if (chap.chapterId == CurrentProfile.data.currentChapterId)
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
            SO_ProfileData current = profiles[currentProfileId];
            current.data.captainName = crew.captain.GetName();
            current.data.shipName = crew.data.shipName;
            dialogue.GetChapterState(current);
        }
        public void UpdateProfiles()
        {
            for (int i = 0; i < data.profilesData.Count; i++)
            {
                profiles[i].data = data.profilesData[i];
            }
        }
        #endregion

        public void QuickPlay()
        {
            dialogue.data.returnToText = true;
            dialogue.CurrentChapter.state = EDialogueChapterState.CURRENT;
            dialogue.GetChapterState(ProfileManager.Instance.CurrentProfile);
            DialogueManager.Instance.Parse(dialogue.CurrentChapter);
            DialogueManager.Instance.Initialize();
        }
    }
}
