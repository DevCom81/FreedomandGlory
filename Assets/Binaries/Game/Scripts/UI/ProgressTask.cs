using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;



namespace UI
{
    public class ProgressTask : MonoBehaviour
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] private float timerTask = 3f;
        [SerializeField] private float timerTaskDone = 2f;
        [SerializeField] private Color progressColor = Color.red;
        [SerializeField] private Color progressDoneColor = Color.green;

        private ProgressBar progressBar;

        private Coroutine currentAnimation;

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void Awake()
        {
            progressBar = GetComponent<ProgressBar>();
            progressBar.OnProgressCompleted.AddListener(TaskCompleted);
        }

        private void OnDisable()
        {
            StopProgressTask();
        }

        #endregion

        #region Task

        public void StartProgressTask(float _timer)
        {
            //Debug.Log("Start Progress");
            timerTask = _timer;
            progressBar.StartProgress(1f, _timer);
        }

        public void StopProgressTask()
        {
            if(currentAnimation == null)
            {
                progressBar.StopProgress();
                progressBar.ResetProgress();
                ResetProgressTask();
            }
        }

        public void TaskCompleted()
        {
            currentAnimation = StartCoroutine(AnimationTaskCompleted());
        }

        private void ResetProgressTask()
        {
            progressBar.SetColor(progressColor);
        }

        #endregion

        #region Animation

        private IEnumerator AnimationTaskCompleted()
        {
            progressBar.SetColor(progressDoneColor);
            yield return new WaitForSeconds(timerTaskDone);
            progressBar.StopProgress();
            progressBar.ResetProgress();
            ResetProgressTask();
        }

        #endregion

        #endregion
    }
}