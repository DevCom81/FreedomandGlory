using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class IslandButton : MonoBehaviour
    {
        #region Fields

        private CanvasGroup canvasGroup;
        private Button button;
        private Image backgroundImage;
        private TextMeshProUGUI buttonText;

        #endregion

        #region Properties

        public Button Button { get { return button; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        // Start is called before the first frame update
        void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            button = GetComponent<Button>();
            backgroundImage = GetComponent<Image>();
            buttonText = GetComponentInChildren<TextMeshProUGUI>();

            if (canvasGroup == null)
            {
                Debug.LogError("Canvas Group required!");
            }
            else
            {
                canvasGroup.alpha = 0f;
            }

            if(button == null)
            {
                Debug.LogError("Button required!");
            }
            else
            {
                DisableClick();
            }

  
        }

        #endregion

        #region Appear / Disappear

        public void AppearButton(float _timer = 1f)
        {
            StartCoroutine(AppearAnimation(_timer));
        }

        private IEnumerator AppearAnimation(float _timer)
        {

            float time = 0;

            while (time < _timer)
            {
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / _timer);

                time += Time.deltaTime;

                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        public void DisappearButton(float _timer = 1f)
        {
            StartCoroutine(DisappearAnimation(_timer));
        }

        private IEnumerator DisappearAnimation(float _timer)
        {

            float time = 0;

            while (time < _timer)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, time / _timer);

                time += Time.deltaTime;

                yield return null;
            }
            canvasGroup.alpha = 0f;
        }

        #endregion

        #region Enable / Disable Click

        public void EnableClick()
        {
            button.enabled = true;
        }

        public void DisableClick()
        {
            button.enabled = false;
        }

        #endregion

#endregion
    }
}
