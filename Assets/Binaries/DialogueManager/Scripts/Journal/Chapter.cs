using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace CrewManagement
{
    public abstract class Chapter : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        static public UnityEvent _nextChapterEvent = new UnityEvent();
        static public UnityEvent _prevChapterEvent = new UnityEvent();

        //PROTECTED
        protected int _currentPage = 0;
        protected int _pageCount = 1;
        protected bool _isReadFromStart = true;

        //PRIVATE
        #endregion

        #region Methods
        public abstract void StartChapter(bool readFromStart = true);
        public abstract void EndChapter();
        public virtual void PageLeft()
        {
            if (_currentPage == 0) // Chapter's first page
            {
                _prevChapterEvent.Invoke();
            }
            else
            {
                _currentPage--;
            }
        }
        public virtual void PageRight()
        {
            if (_currentPage == _pageCount-1) // Chapter's last page
            {
                _nextChapterEvent.Invoke();
            }
            else
            {
                _currentPage++;
            }
        }
        #endregion
    }
}
