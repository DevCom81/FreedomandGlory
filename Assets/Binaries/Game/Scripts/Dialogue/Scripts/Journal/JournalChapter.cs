using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace CrewManagement
{
    public abstract class JournalChapter : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        static public UnityEvent nextChapterEvent = new UnityEvent();
        static public UnityEvent prevChapterEvent = new UnityEvent();

        //PROTECTED
        protected int currentPage = 0;
        protected int pageCount = 1;
        protected bool isReadFromStart = true;

        //PRIVATE
        #endregion

        #region Methods
        public abstract void StartChapter(bool _readFromStart = true);
        public abstract void EndChapter();
        public virtual void PageLeft()
        {
            if (currentPage == 0) // Chapter's first page
            {
                prevChapterEvent.Invoke();
            }
            else
            {
                currentPage--;
            }
        }
        public virtual void PageRight()
        {
            if (currentPage == pageCount-1) // Chapter's last page
            {
                nextChapterEvent.Invoke();
            }
            else
            {
                currentPage++;
            }
        }
        #endregion
    }
}
