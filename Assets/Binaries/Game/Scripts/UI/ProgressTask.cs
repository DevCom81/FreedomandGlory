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
        [SerializeField] private float timerTaskDone = 1f;
        [SerializeField] private Color progressColor = Color.red;
        [SerializeField] private Color progressDoneColor = Color.green;

        private ProgressBar progressBar;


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
            Debug.Log("Start Progress");
            timerTask = _timer;
            progressBar.StartProgress(1f, _timer);
        }

        public void StopProgressTask()
        {
            progressBar.StopProgress();
            progressBar.ResetProgress();
            ResetProgressTask();
        }

        public void TaskCompleted()
        {
            StartCoroutine(AnimationTaskCompleted());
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
            StopProgressTask();
        }

        #endregion

        #endregion
    }
}