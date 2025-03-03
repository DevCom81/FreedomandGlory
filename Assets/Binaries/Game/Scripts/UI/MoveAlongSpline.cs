using Attributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Splines;

namespace Utils
{
    public class MoveAlongSpline : MonoBehaviour
    {
        public enum ENavigation
        {
            MAIN_MENU = 0,
            CONTINUE = 1,
            NEW_GAME,
            OPTIONS,
            CREDITS,
            QUIT
        }

        [SerializeField] private ENavigation  navigation = ENavigation.MAIN_MENU;
        [SerializeField] private SplineContainer splineContainer;
        [SerializeField] private float speed = 1f;

        private Spline currentSpline;
        private float distancePercentage = 0f;

        public UnityEvent OnStop = new UnityEvent();

        // Start is called before the first frame update
        void Start()
        {
            FollowPath();
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        [Button("Play Path")]
        public void FollowPath()
        {
            currentSpline = splineContainer.Splines[(int)navigation];

            Debug.Log("Length : " + currentSpline.Count);
            StartCoroutine(FollowPathAnimation());
        }

        private IEnumerator FollowPathAnimation()
        {

            while(distancePercentage != 1)
            {
                distancePercentage += speed * Time.deltaTime / currentSpline.GetLength();
                if(distancePercentage > 1f)
                {
                    distancePercentage = 1f;
                }

                Vector3 current_position = currentSpline.EvaluatePosition(distancePercentage);
                transform.position = current_position;
                Vector3 next_position = currentSpline.EvaluatePosition(distancePercentage + 0.05f);
                Vector3 direction = next_position - current_position;
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

                yield return null;
            }

            OnStop?.Invoke();
        }
    }
}
