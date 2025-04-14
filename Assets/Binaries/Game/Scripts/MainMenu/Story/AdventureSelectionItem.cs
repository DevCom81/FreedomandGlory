using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dialogue;
using UnityEngine;

namespace MainMenu
{
    public class AdventureSelectionItem : MonoBehaviour
    {
        #region Fields

        public ChapterInfoUI chapterInfoUI;
        [SerializeField] public Adventure adventure;
        [SerializeField] private GameObject chapSelectItemPrefab;
        [SerializeField] private Transform chapterListContent;
        [SerializeField] public List<ChapterSelectionItem> chapterItems = new List<ChapterSelectionItem>();
        #endregion

        #region Properties
        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            
        }

        private void Start()
        {
        }

        private void OnValidate()
        {
        }

        #endregion
        #region Accessors
        public ChapterSelectionItem GetCurrentChapSelectItem()
        {
            if (chapterItems.Count == 0)
            {
                Debug.LogError("No chapters item in adventure item");
            }
            foreach (ChapterSelectionItem chap in chapterItems)
            {
                if (chap.chapterData.chapterId == ProfileManager.Instance.CurrentChapter().chapterId)
                {
                    return chap;
                }
            }
            return chapterItems[0];
        }
        #endregion

        #region UpdateView
        public void SetChapterItems()
        {
            chapterItems.Clear();
            foreach (DialogueChapter chap in adventure.chapters)
            {
                ChapterSelectionItem newChapterItem = Instantiate(chapSelectItemPrefab, chapterListContent).GetComponent<ChapterSelectionItem>();
                newChapterItem.chapterData = chap;
                newChapterItem.chapterInfoUI = chapterInfoUI;
                chapterItems.Add(newChapterItem);
            }
        }
        #endregion
        #endregion
    }
}
