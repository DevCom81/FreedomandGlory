using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace UI
{
    public class Parchment : MonoBehaviour
    {
        #region Fields

        [SerializeField] private string nameValue = "_RollingAnim";
        private Material material;
        private float currentValue = -1f;
        private Coroutine coroutine;

        #endregion

        #region Events

        public UnityEvent<float> OnProgress = new UnityEvent<float>();
        public UnityEvent OnProgressCompleted = new UnityEvent();

        #endregion

        #region Methods

        #region Unity Life Cycle

        void Start()
        {
            material = GetComponent<MeshRenderer>().material;
            material.SetFloat(nameValue, currentValue);
        }

        #endregion

        #region Open / Close

        public void Open(float _timer)
        {
            coroutine = StartCoroutine(OpenAnimation(_timer));
        }

        private IEnumerator OpenAnimation(float _timer)
        {
            float time = 0;

            while (time < _timer)
            {
                currentValue = Mathf.Lerp(-1f, 0f, time / _timer);
                material.SetFloat(nameValue, currentValue);
                time += Time.deltaTime;

                OnProgress?.Invoke(currentValue);

                yield return null;
            }

            OnProgressCompleted?.Invoke();
        }

        public void Close(float _timer)
        {
            coroutine = StartCoroutine(CloseAnimation(_timer));
        }

        private IEnumerator CloseAnimation(float _timer)
        {
            float time = 0;

            while (time < _timer)
            {
                currentValue = Mathf.Lerp(0f, -1f, time / _timer);
                material.SetFloat(nameValue, currentValue);
                time += Time.deltaTime;

                OnProgress?.Invoke(currentValue);

                yield return null;
            }

            OnProgressCompleted?.Invoke();
        }

        #endregion

        #endregion
    }
}
