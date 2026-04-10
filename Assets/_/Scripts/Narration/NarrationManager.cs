using System.Collections;
using System.Collections.Generic;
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
    public class NarrationManager : BaseManager<SO_NarrationData>
    {
        [field: SerializeField] public SO_NarrationData NarrationData { get; private set; }
        [field: SerializeField] public PassageDisplayer PassageDisplayer { get; private set; }
        [field: SerializeField] public PassageReader PassageReader { get; private set; }

        [field: SerializeField] private Dictionary<string, PassageRawData> Passages;
        [field: SerializeField] public SO_ChapterData CurrentChapter;
        [field: SerializeField] public PassageRawData CurrentPassage;
        private Dictionary<string, int> txtVariable = new Dictionary<string, int>();
        public Dictionary<string, int> TxtVariable { get => txtVariable; set => txtVariable = value; }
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

        void Awake()
        {
            var saveManager = SaveManager.Instance;

            if (saveManager != null && saveManager.HasLoadedGame)
            {
                if (!string.IsNullOrEmpty(saveManager.PendingSceneID))
                {
                    NarrationData.CurrentSceneID = saveManager.PendingSceneID;
                    NarrationData.CurrentPassageID = saveManager.PendingPassageID;

                    Debug.Log("[Narration] Data restored from save");

                    saveManager.PendingSceneID = null;
                    saveManager.PendingPassageID = null;
                }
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
                if (!NarrationData.Choices.ContainsKey(CurrentPassage.PassageID))
                    NarrationData.Choices.Add(CurrentPassage.PassageID, nextPassage.PassageID);
                CurrentPassageIsChoice = false;
            }
            CurrentPassage = nextPassage;
            NarrationData.CurrentPassageID = CurrentPassage.PassageID;

            PassageReader.Read(CurrentPassage);
        }

        
        
    }
}
