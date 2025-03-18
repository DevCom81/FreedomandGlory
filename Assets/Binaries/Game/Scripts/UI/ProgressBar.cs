using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
    public class ProgressBar : MonoBehaviour
    {
        #region Fields

        [Header("Components")]
        [SerializeField] private Image progressImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI textProgress;

        [Header("Settings")]
        [SerializeField] private float defaultSpeed = 1f;
        [SerializeField] private bool showTextProgress = true;
        private float progress = 0f;
        private Coroutine animationCoroutine;

        #endregion

        #region Properties

        public float Progress { get { return progress; } }  

        public float Speed {  get { return defaultSpeed; } set { defaultSpeed = value; } }

        public Image ProgressImage { get { return progressImage; } }

        #endregion

        #region Events

        [Header("Events")]

        public UnityEvent<float> OnProgress = new UnityEvent<float>();

        public UnityEvent OnProgressCompleted = new UnityEvent();


        #endregion

        #region Unity Life Cycle

        // Start is called before the first frame update
        private void Awake()
        {
            if(progressImage == null)
            {
                Debug.LogError("progressImage is null, please add an Image." +
                    "Disabling this Progress Bar.");
                enabled = false;
            }
            else
            {
                Initialize();
            }

            if (textProgress == null && showTextProgress)
            {
                Debug.LogWarning("textProgress is null, please add an TextMeshProUGUI in a Child." +
                    "Disabling this Progress Bar.");
                enabled = false;
            }

            if (progressImage.type != Image.Type.Filled)
            {
                Debug.LogError($"{name}'s progressImage is not of type \"FILLED\" so it cannot be used" +
                    $" as a progress bar. Disabling this Progress Bar.");
                enabled = false;
            }


            if (textProgress)
            {
                textProgress.enabled = showTextProgress;
            }

            //DisplayProgressBar(false);
        }


        private void OnValidate()
        {
            if (textProgress != null)
            {
                textProgress.enabled = showTextProgress;
            }
        }

        #endregion


        #region Progress

        public void Initialize()
        {
            if (progressImage != null)
            {
                progressImage.fillAmount = 0;
            }
        }

        public void DisplayProgressBar(bool _state)
        {
            progressImage.enabled = _state;
            backgroundImage.enabled = _state;
        }

        #region Start & Stop

        public void StartProgress(float _progress = 1f)
        {
            SetProgress(_progress);
        }

        public void StartProgress(float _progress, float _timer)
        {
            SetProgress(_progress, _timer);
        }

        public void StopProgress()
        {
            if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        }

        #endregion

        public void ResetProgress()
        {
            //DisplayProgressBar(false);
            progressImage.fillAmount = 0f;
            progress = 0f;
        }

        #region Set Progress

        public void SetFixedProgress(float _progress)
        {
            if (_progress < 0f || _progress > 1f)
            {
                Debug.LogWarning($"Invalid progress passed, excepted value is between 0 and 1. Got {_progress}. Clamping");
                _progress = Mathf.Clamp01(_progress);
            }

            if (_progress != progressImage.fillAmount)
            {
                StopProgress();

                progressImage.fillAmount = _progress;
                progress = _progress;

                OnProgress?.Invoke(_progress);
                if(progress == 1f)OnProgressCompleted?.Invoke();
            }
        }

        public void SetProgress(float _progress)
        {
            if (_progress < 0f || _progress > 1f)
            {
                Debug.LogWarning($"Invalid progress passed, excepted value is between 0 and 1. Got {_progress}. Clamping");
                _progress = Mathf.Clamp01( _progress );
            }

            if(_progress != progressImage.fillAmount)
            {
                StopProgress();

                animationCoroutine = StartCoroutine(AnimateProgress(_progress));
            }
        }


        public void SetProgress(float _progress, float _timer)
        {
            if (_progress < 0f || _progress > 1f)
            {
                Debug.LogWarning($"Invalid progress passed, excepted value is between 0 and 1. Got {_progress}. Clamping");
                _progress = Mathf.Clamp01(_progress);
            }

            if (_progress != progressImage.fillAmount)
            {
                StopProgress();

                animationCoroutine = StartCoroutine(AnimateProgress(_progress, _timer));
            }
        }

        #endregion

        #endregion

        #region Color

        public void SetColor(Color _color)
        {
            progressImage.color = _color;
        }

        #endregion

        #region Animations

        private IEnumerator AnimateProgress(float _progress)
        {
            DisplayProgressBar(true);
            float time = 0;
            float initialProgress = progressImage.fillAmount;

            while (time < 1f)
            {
                progressImage.fillAmount = Mathf.Lerp(initialProgress, _progress, time);
                progress = progressImage.fillAmount;
                time += Time.deltaTime * defaultSpeed;

                OnProgress?.Invoke(progressImage.fillAmount);

                yield return null;
            }

            progressImage.fillAmount = _progress;
            progress = progressImage.fillAmount;

            OnProgress?.Invoke(_progress);
            OnProgressCompleted?.Invoke();
        }

        private IEnumerator AnimateProgress(float _progress, float _timer)
        {
            DisplayProgressBar(true);
            float time = 0;
            float initialProgress = progressImage.fillAmount;

            while (time < _timer)
            {
                progressImage.fillAmount = Mathf.Lerp(initialProgress, _progress, time / _timer);
                progress = progressImage.fillAmount;
                time += Time.deltaTime;

                OnProgress?.Invoke(progressImage.fillAmount);

                yield return null;
            }

            progressImage.fillAmount = _progress;
            progress = progressImage.fillAmount;

            OnProgress?.Invoke(_progress);
            OnProgressCompleted?.Invoke();
        }

        #endregion
    }
}
