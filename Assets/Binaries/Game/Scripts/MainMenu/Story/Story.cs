using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MainMenu
{
    public class Story : MonoBehaviour
    {
        #region Fields

        public ChapterInfo chapterInfo;
        [SerializeField] private List<Chapter> chapters = new List<Chapter>();
        [SerializeField] private Chapter currentClickedChapter;

        #endregion

        #region Properties

        public Chapter CurrentClickedChapter { get { return currentClickedChapter; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            currentClickedChapter = chapters[0];
        }

        private void Start()
        {
            foreach (Chapter chapter in chapters)
            {
                chapter.chapterInfo = chapterInfo;
            }
        }

        private void OnValidate()
        {
            chapters = GetComponentsInChildren<Chapter>().ToList();
            currentClickedChapter = chapters[0];
        }

        #endregion

        #endregion
    }
}
