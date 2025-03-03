using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace UI
{
    public class Parchment : MonoBehaviour
    {
        [SerializeField] private string nameValue = "_RollingAnim";
        private Material material;
        private float currentValue = -1f;
        private Coroutine coroutine;

        public UnityEvent<float> OnProgress = new UnityEvent<float>();
        public UnityEvent OnProgressCompleted = new UnityEvent();
        // Start is called before the first frame update
        void Start()
        {
            material = GetComponent<MeshRenderer>().material;
            material.SetFloat(nameValue, currentValue);
        }

        // Update is called once per frame
        void Update()
        {

        }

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
    }
}
