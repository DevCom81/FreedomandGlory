using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Dialogue;
using Narration;
using SaveSystem;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace Narration
{
    public class NarrationManager : BaseManager<SO_NarrationData>, ISaveable
    {
        [field: SerializeField] public SO_NarrationData NarrationData { get; private set; }
        [field: SerializeField] public PassageDisplayer PassageDisplayer { get; private set; }
        [field: SerializeField] public PassageReader PassageReader { get; private set; }
        [field: SerializeField] private Dictionary<string, PassageRawData> Passages;
        [field: SerializeField] public SO_ChapterData CurrentChapter;
        [field: SerializeField] public PassageRawData CurrentPassage;
        public bool CurrentPassageIsChoice = false;
        public string NextPassageID = null;
        private List<Locale> availableLocales;

        public override void Initialize(SO_NarrationData narrationData)
        {
            if (narrationData)
                NarrationData = narrationData;

            if (!NarrationData)
                throw new PillowException($"{nameof(NarrationManager)} No {nameof(NarrationData)} refered. The {nameof(NarrationManager)} need a {nameof(NarrationData)}");

            PassageDisplayer.NarrationManager = this;
            PassageDisplayer.NextPassagButton.onClick.AddListener(OnNextPassageClicked);
            PassageReader.NarrationManager = this;
            PassageReader.PassageDisplayer = PassageDisplayer;

            // Get current Scene and parse it
            availableLocales = LocalizationSettings.AvailableLocales.Locales;
            int currentLanguageID = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);
            string _currentScene = CurrentChapter.Scenes[NarrationData.CurrentSceneID][currentLanguageID].text;
            Passages = TwineParser.Parse(_currentScene);

            // Get current passage
            if (!NarrationData.CurrentPassageID.Equals(""))
            {
                if (!Passages.ContainsKey(NarrationData.CurrentPassageID))
                    ReadPassage(GetStartPassage());
                else
                    ReadPassage(Passages[NarrationData.CurrentPassageID]);
            }
            else
            {
                ReadPassage(GetStartPassage());
            }
        }

        void Update()
        {
            if (Input.GetKeyUp("space"))
            {
                if (!CurrentPassageIsChoice && NextPassageID != null)
                    ReadPassage(Passages[NextPassageID]);
            }
        }

        void OnNextPassageClicked()
        {
            if (!CurrentPassageIsChoice && NextPassageID != null)
                ReadPassage(Passages[NextPassageID]);
        }

        private PassageRawData GetStartPassage()
        {
            foreach (KeyValuePair<string, PassageRawData> _passage in Passages)
            {
                if (_passage.Value.tags.Contains("e:Start"))
                {
                    return _passage.Value;
                }
            }
            return null;
        }

        public void ReadStory(string nextSceneID)
        {
            NarrationData.CurrentSceneID = nextSceneID;
            Passages.Clear();
            availableLocales = LocalizationSettings.AvailableLocales.Locales;
            int currentLanguageID = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);
            Passages = TwineParser.Parse(CurrentChapter.Scenes[NarrationData.CurrentSceneID][currentLanguageID].text);
            ReadPassage(GetStartPassage());
        }

        public void ReadPassage(string passageID)
        {
            ReadPassage(Passages[passageID]);
        }

        public void ReadPassage(PassageRawData nextPassage)
        {
            if (CurrentPassageIsChoice)
            {
                NarrationData.Choices.Add(CurrentPassage.PassageID, nextPassage.PassageID);
                CurrentPassageIsChoice = false;
            }
            CurrentPassage = nextPassage;
            NarrationData.CurrentPassageID = CurrentPassage.PassageID;
            PassageReader.Read(CurrentPassage);
        }

        public void SaveData(SaveData data)
        {
            if (data == null || NarrationData == null) return;

            data.CaptureNarrativeState(
                NarrationData.CurrentSceneID,
                NarrationData.CurrentPassageID
            );
        }

        public void LoadData(SaveData data)
        {
            if (data == null || NarrationData == null) return;

            string sceneID = null;
            string passageID = null;

            data.ExtractNarrativeState(out sceneID, out passageID);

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

            if (!string.IsNullOrEmpty(passageID) && Passages != null && Passages.ContainsKey(passageID))
            {
                ReadPassage(Passages[passageID]);
            }
            else
            {
                ReadPassage(GetStartPassage());
            }
        }

        public void SaveNarration()
        {
            if (SaveManager.Instance == null) return;

            SaveManager.Instance.GetCurrentSaveData()?.CaptureNarrativeState(
                NarrationData.CurrentSceneID,
                NarrationData.CurrentPassageID
            );

            SaveManager.Instance.Save();
        }

        public void LoadNarration()
        {
            if (SaveManager.Instance == null) return;

            var data = SaveManager.Instance.GetCurrentSaveData();
            LoadData(data);
        }
    }
}