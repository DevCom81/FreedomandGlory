using System;
using System.Collections;
using System.Collections.Generic;
using Dialogue;
using UnityEngine;

namespace MainMenu
{
    [Serializable]
    public class ProfileData
    {
        public int profileId;
        public bool isUsed = false;
        public string captainName;
        public string shipName;
        public int currentAdventureId;
        public int currentChapterId;
        public string currentSceneTitle;
        public string currentPassageTitle;
        public SerializableDictionary<int, EDialogueChapterState> chapterStates;
    }
    [CreateAssetMenu(fileName = "SO_ProfilData", menuName = "Menu/SO_ProfilData", order = 2)]
    public class SO_ProfileData : ScriptableObject
    {
        public ProfileData data;
    }
}
