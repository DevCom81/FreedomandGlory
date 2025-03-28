using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TwineParser;

namespace StoryManager
{
    [System.Serializable]
    public class StoryData
    {
        public string title;
    }

    [CreateAssetMenu(fileName = "Story", menuName = "Story/Story", order = 0)]
    public class Story : ScriptableObject
    {
        #region Champs
        //INSPECTOR
        [SerializeField] public StoryData data;
        [SerializeField] private TextAsset sourceText;
        [SerializeField] private string title;
        [SerializeField] private List<string> conditions;
        [SerializeField] private bool isUnlocked = false;
        [SerializeField] private bool isMainStory = false;
        //PRIVATE
        private Dictionary<string, TweePassage> passages = new Dictionary<string, TweePassage>();
        private string firstPassage = null;

        public bool IsMainStory { get => isMainStory; set => isMainStory = value; }
        #endregion

        #region Accesseur
        public string GetSourceText() {return sourceText.text;}
        public string GetTitle() {return title;}
        public Dictionary<string, TweePassage> GetPassages() {return passages;}
        public void SetPassages(Dictionary<string,TweePassage> _passages) { passages = _passages;}
        public string GetFirstPassage() {return firstPassage;}
        public void SetFirstPassage(string _firstPassage) { firstPassage = _firstPassage;}
        public List<string> GetConditions() {return conditions;}
        public bool IsUnlocked() {return isUnlocked;}
        public void SetUnlocked(bool _isUnlocked) { isUnlocked = _isUnlocked;}
        
        #endregion
    }
}
