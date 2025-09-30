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
        public SerializableDictionary<string, Sprite> locationBackgrounds;
        [SerializeField] public SerializableDictionary<string, DialogueCharacter> characters;
        #endregion
        #region Methods
        public DialogueScene GetScene(string _sceneTitle)
        {
            foreach(DialogueChapter chap in chapters)
            {
                foreach(DialogueScene s in chap.scenes)
                {
                    if (s.GetTitle().Equals(_sceneTitle))
                        return s;
                }
            }
            return null;
        }
        public DialogueChapter GetChapterById(int _chapterId)
        {
            foreach(DialogueChapter chapter in chapters)
            {
                if(chapter.chapterId == _chapterId)
                    return chapter;
            }
            return null;
        }
        #endregion
    }
}
