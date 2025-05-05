using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    public enum EDialogueChapterState
    {
        AVAILABLE,
        UNLOCKED,
        CURRENT,
        DONE,
        IN_WRITTING,
    }
    [CreateAssetMenu(fileName = "Chapter", menuName = "Dialogue/Chapter", order = 1)]
    public class DialogueChapter : ScriptableObject
    {
        #region Fields
        [Header("Content")]
        public int chapterId;
        public string title;
        public string desc;
        public List<DialogueScene> scenes;
        public List<DialogueScene> sideScenes;
        [Header("Selection")]
        public Sprite background;
        public EDialogueChapterState state = EDialogueChapterState.IN_WRITTING;
        #endregion

        #region Methods
        public DialogueScene GetScene(string _sceneTitle)
        {
            foreach(DialogueScene s in scenes)
            {
                if (s.GetTitle().Equals(_sceneTitle))
                    return s;
            }
            return null;
        }
        #endregion
    }
}
