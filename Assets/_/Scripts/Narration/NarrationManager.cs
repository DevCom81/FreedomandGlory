using System.Collections.Generic;
using Dialogue;
using SaveSystem;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Narration
{
    public class NarrationManager : BaseManager<SO_NarrationData>, ISaveable
    {
        [Header("Chapter Identity")]
        [SerializeField] private string currentChapterID = "";

        [field: SerializeField] public SO_NarrationData NarrationData { get; private set; }
        [field: SerializeField] public PassageDisplayer PassageDisplayer { get; private set; }
        [field: SerializeField] public PassageReader PassageReader { get; private set; }
        [field: SerializeField] private Dictionary<string, PassageRawData> Passages;
        [field: SerializeField] public SO_ChapterData CurrentChapter;
        [field: SerializeField] public PassageRawData CurrentPassage;

        public bool CurrentPassageIsChoice = false;
        public string NextPassageID = null;

        private List<Locale> availableLocales;

        [System.Serializable]
        private struct PassageUnlockRule
        {
            public string passageID;
            public List<string> unlockChapterIDs;
        }

        [SerializeField] private List<PassageUnlockRule> unlockRules = new List<PassageUnlockRule>();

        public override void Initialize(SO_NarrationData narrationData)
        {
            if (narrationData != null)
                NarrationData = narrationData;

            if (NarrationData == null)
                throw new PillowException($"{nameof(NarrationManager)} No {nameof(NarrationData)} refered. The {nameof(NarrationManager)} need a {nameof(NarrationData)}");

            PassageDisplayer.NarrationManager = this;
            PassageDisplayer.NextPassagButton.onClick.AddListener(OnNextPassageClicked);

            PassageReader.NarrationManager = this;
            PassageReader.PassageDisplayer = PassageDisplayer;

            availableLocales = LocalizationSettings.AvailableLocales.Locales;
            int currentLanguageID = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);

            string currentSceneText = CurrentChapter.Scenes[NarrationData.CurrentSceneID][currentLanguageID].text;
            Passages = TwineParser.Parse(currentSceneText);

            if (!string.IsNullOrEmpty(NarrationData.CurrentPassageID) && Passages.ContainsKey(NarrationData.CurrentPassageID))
                ReadPassage(Passages[NarrationData.CurrentPassageID]);
            else
                ReadPassage(GetStartPassage());
        }

        private void Update()
        {
            if (Input.GetKeyUp("space"))
            {
                if (!CurrentPassageIsChoice && NextPassageID != null && Passages != null && Passages.ContainsKey(NextPassageID))
                    ReadPassage(Passages[NextPassageID]);
            }
        }

        private void OnNextPassageClicked()
        {
            if (!CurrentPassageIsChoice && NextPassageID != null && Passages != null && Passages.ContainsKey(NextPassageID))
                ReadPassage(Passages[NextPassageID]);
        }

        private PassageRawData GetStartPassage()
        {
            if (Passages == null) return null;

            foreach (KeyValuePair<string, PassageRawData> passage in Passages)
            {
                if (!string.IsNullOrEmpty(passage.Value.tags) && passage.Value.tags.Contains("e:Start"))
                    return passage.Value;
            }

            foreach (var passage in Passages.Values)
                return passage;

            return null;
        }

        private void TryApplyUnlockRules(string passageID)
        {
            if (string.IsNullOrEmpty(passageID)) return;

            var unlockManager = FindFirstObjectByType<ChapterUnlockManager>();
            if (unlockManager == null) return;

            foreach (var rule in unlockRules)
            {
                if (rule.passageID == passageID && rule.unlockChapterIDs != null)
                {
                    foreach (var chapter in rule.unlockChapterIDs)
                        unlockManager.Unlock(chapter);

                    SaveManager.Instance?.Save();
                }
            }
        }

        private string ResolveChapterID()
        {
            if (!string.IsNullOrEmpty(currentChapterID))
                return currentChapterID;

            return CurrentChapter != null ? CurrentChapter.name : string.Empty;
        }

        public void SaveData(SaveData data)
        {
            if (data == null || NarrationData == null) return;

            data.CaptureNarrativeState(
                ResolveChapterID(),
                NarrationData.CurrentSceneID,
                NarrationData.CurrentPassageID
            );
        }

        public void LoadData(SaveData data)
        {
            if (data == null || NarrationData == null) return;

            data.ExtractNarrativeState(out var chapterID, out var sceneID, out var passageID);

            if (!string.IsNullOrEmpty(chapterID) && chapterID != ResolveChapterID())
                return;

            NarrationData.CurrentSceneID = sceneID;
            NarrationData.CurrentPassageID = passageID;

            if (Passages == null)
                Passages = new Dictionary<string, PassageRawData>();

            if (!string.IsNullOrEmpty(sceneID) && CurrentChapter != null && CurrentChapter.Scenes != null && CurrentChapter.Scenes.ContainsKey(sceneID))
            {
                availableLocales = LocalizationSettings.AvailableLocales.Locales;
                int currentLanguageID = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);

                var localizedScenes = CurrentChapter.Scenes[sceneID];
                if (localizedScenes != null && localizedScenes.ContainsKey(currentLanguageID) && localizedScenes[currentLanguageID] != null)
                {
                    Passages = TwineParser.Parse(localizedScenes[currentLanguageID].text);
                }
            }

            if (!string.IsNullOrEmpty(passageID) && Passages.ContainsKey(passageID))
                ReadPassage(Passages[passageID]);
            else
                ReadPassage(GetStartPassage());
        }

        public void ReadPassage(string passageID)
        {
            if (string.IsNullOrEmpty(passageID)) return;
            if (Passages == null) return;

            if (!Passages.ContainsKey(passageID))
            {
                Debug.LogWarning($"[{nameof(NarrationManager)}] Passage introuvable: '{passageID}' (scene='{NarrationData?.CurrentSceneID}')");
                return;
            }

            ReadPassage(Passages[passageID]);
        }

        public void ReadPassage(PassageRawData nextPassage)
        {
            if (nextPassage == null) return;

            if (CurrentPassageIsChoice)
            {
                NarrationData.Choices.Add(CurrentPassage.PassageID, nextPassage.PassageID);
                CurrentPassageIsChoice = false;
            }

            CurrentPassage = nextPassage;
            NarrationData.CurrentPassageID = CurrentPassage.PassageID;

            PassageReader.Read(CurrentPassage);

            TryApplyUnlockRules(CurrentPassage.PassageID);
        }
    }
}