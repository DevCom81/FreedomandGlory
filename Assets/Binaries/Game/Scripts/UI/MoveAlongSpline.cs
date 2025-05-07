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
        public enum EAxis
        {
            FORWARD = 0,
            BACKWARD,
            LEFT,
            RIGHT,
            UP,
            DOWN
        }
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

        [Header("Settings")]
        [SerializeField] private EAxis upAxis = EAxis.UP;
        [SerializeField] private EAxis forwardAxis = EAxis.FORWARD;
        [SerializeField] private float speed = 1f;

        private Spline currentSpline;
        private float distancePercentage = 0f;

        private Vector3 upVector = Vector3.up;
        private Vector3 forwardVector = Vector3.forward;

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

        private void OnValidate()
        {
            switch (upAxis)
            {
                case EAxis.UP:
                    upVector = Vector3.up;
                    break;
                case EAxis.DOWN:
                    upVector = Vector3.down;
                    break;
                case EAxis.FORWARD:
                    upVector = Vector3.forward;
                    break;
                case EAxis.BACKWARD:
                    upVector = Vector3.back;
                    break;
                case EAxis.LEFT:
                    upVector = Vector3.left;
                    break;
                case EAxis.RIGHT:
                    upVector = Vector3.right;
                    break;
            }

            switch (forwardAxis)
            {
                case EAxis.UP:
                    forwardVector = Vector3.up;
                    break;
                case EAxis.DOWN:
                    forwardVector = Vector3.down;
                    break;
                case EAxis.FORWARD:
                    forwardVector = Vector3.forward;
                    break;
                case EAxis.BACKWARD:
                    forwardVector = Vector3.back;
                    break;
                case EAxis.LEFT:
                    forwardVector = Vector3.left;
                    break;
                case EAxis.RIGHT:
                    forwardVector = Vector3.right;
                    break;
            }


            transform.localRotation = Quaternion.LookRotation(forwardVector, upVector);
        }

        [Button("Play Path")]
        public void FollowPath()
        {
            currentSpline = splineContainer.Splines[(int)navigation];

            //Debug.Log("Length : " + currentSpline.Count);
            StartCoroutine(FollowPathAnimation());
        }

        private IEnumerator FollowPathAnimation()
        {
            Vector3 current_position = currentSpline[0].Position;
            //Debug.Log("Position : " + current_position);
            transform.position = current_position;
            Quaternion quaternion = Quaternion.Inverse(Quaternion.LookRotation(forwardVector, upVector));
            while (distancePercentage != 1)
            {
                distancePercentage += speed * Time.deltaTime / currentSpline.GetLength();
                if(distancePercentage > 1f)
                {
                    distancePercentage = 1f;
                }

                current_position = currentSpline.EvaluatePosition(distancePercentage);
                transform.position = current_position;
                Vector3 next_position = currentSpline.EvaluatePosition(distancePercentage + 0.05f);
                Vector3 direction = next_position - current_position;
                transform.rotation = Quaternion.LookRotation(direction, upVector) * quaternion;
                yield return null;
            }

            OnStop?.Invoke();
        }
    }
}
