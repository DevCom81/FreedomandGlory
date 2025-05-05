using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TwineParser;

namespace Dialogue
{
    [System.Serializable]
    public class DialogueSceneData
    {
        public string title;
    }

    [CreateAssetMenu(fileName = "Scene", menuName = "Dialogue/Scene", order = 2)]
    public class DialogueScene : ScriptableObject
    {
        #region Champs
        //INSPECTOR
        [SerializeField] public DialogueSceneData data;
        [SerializeField] public Sprite sceneBackground = null;
        [SerializeField] private TextAsset sourceText;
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
        public string GetTitle() {return data.title;}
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
