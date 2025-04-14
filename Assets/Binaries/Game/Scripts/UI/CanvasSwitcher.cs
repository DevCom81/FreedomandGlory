using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UI
{
    public class CanvasSwitcher : MonoBehaviour
    {
        [SerializeField] private int currentIndex = 0;
        [SerializeField] private List<RectTransform> rects = new List<RectTransform>();
        
        private RectTransform currentRect;

        private void Start()
        {
            currentRect = rects[0];
            SetActiveRects(false);
            SwitchCanva(currentIndex);
        }

        private void OnValidate()
        {
            currentRect = rects[0];
            GetChildren();
            SetActiveRects(false);
            SwitchCanva(currentIndex);
        }

        private void GetChildren()
        {
            rects.Clear();
            for (int i = 0; i < transform.childCount; i++) {
                rects.Add(transform.GetChild(i).GetComponent<RectTransform>());
            }
        }

        private void SetActiveRects(bool _active)
        {
            foreach (var rect in rects)
            {
                rect.gameObject.SetActive(_active);
            }
        }

        public void SwitchCanva(int _index)
        {
            if(_index >= rects.Count)
            {
                _index = rects.Count - 1;
            }

            if(_index < 0)
            {
                _index = 0;
            }
            currentIndex = _index;
            if (currentRect)
                currentRect.gameObject.SetActive(false);
            currentRect = rects[currentIndex];
            currentRect.gameObject.SetActive(true);
        }


    }
}
