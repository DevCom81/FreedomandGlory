using System.Collections;
using System.Collections.Generic;
using MainMenu;
using UnityEngine;

namespace Dialogue
{
    [CreateAssetMenu(fileName = "Adventure", menuName = "Dialogue/Adventure", order = 0)]
    public class Adventure : ScriptableObject
    {
        #region Fields
        public int adventureId;
        public string title;
        public string desc;
        public Sprite background;
        public List<DialogueChapter> chapters;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;
        #endregion
        #region Methods
        
        #endregion
    }
}
