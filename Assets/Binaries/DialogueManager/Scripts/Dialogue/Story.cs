using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TwineParser;

namespace StoryManager
{
    [CreateAssetMenu(fileName = "Story", menuName = "Story/Story", order = 0)]
    [System.Serializable]
    public class Story : ScriptableObject
    {
        #region Champs
        //INSPECTOR
        [SerializeField] private TextAsset _sourceText;
        [SerializeField] private string _title;
        [SerializeField] private List<string> _conditions;
        [SerializeField] private bool _isUnlocked = false;
        [SerializeField] private bool _isMainStory = false;
        //PRIVATE
        private Dictionary<string, TweePassage> _passages = new Dictionary<string, TweePassage>();
        private string _firstPassage = null;

        public bool IsMainStory { get => _isMainStory; set => _isMainStory = value; }
        #endregion

        #region Accesseur
        public string GetSourceText() {return _sourceText.text;}
        public string GetTitle() {return _title;}
        public Dictionary<string, TweePassage> GetPassages() {return _passages;}
        public void SetPassages(Dictionary<string,TweePassage> passages) {_passages = passages;}
        public string GetFirstPassage() {return _firstPassage;}
        public void SetFirstPassage(string firstPassage) {_firstPassage = firstPassage;}
        public List<string> GetConditions() {return _conditions;}
        public bool IsUnlocked() {return _isUnlocked;}
        public void SetUnlocked(bool isUnlocked) {_isUnlocked = isUnlocked;}
        
        #endregion
    }
}
