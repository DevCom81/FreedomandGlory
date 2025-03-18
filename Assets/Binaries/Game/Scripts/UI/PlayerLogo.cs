using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
    public class PlayerLogo : MonoBehaviour
    {
        [Header("Logo")]
        [SerializeField] private CanvasSwitcher switcher; // 0 => empty; 1 => Object; 2 => Task
        [SerializeField] private Image logoTaskImage;
        [SerializeField] private Image logoObjectImage;

        [SerializeField] private Sprite currentLogoTask;
        [SerializeField] private Sprite currentLogoObject;

        [Header("Settings")]
        [SerializeField] private float durationTaskDone = 2f;
        [SerializeField] private float durationTaskInterrupted = 2f;

        [Header("Progress Bar")]
        [SerializeField] private ProgressBar progressBar;
        [SerializeField] private ProgressTask progressTask;

        public ProgressTask ProgressTask { get { return progressTask; } }
        public ProgressBar ProgressBar { get { return progressBar; } }

        private Coroutine currentAnimation;

        private void Start()
        {
        }

        private void OnValidate()
        {
            switcher = GetComponentInChildren<CanvasSwitcher>();
            progressBar = GetComponent<ProgressBar>();
            progressTask = GetComponent<ProgressTask>();
        }

        public void SetObjectLogo(Sprite _sprite)
        {
            currentLogoObject = _sprite;
        }

        public void DeleteObjectLogo()
        {
            currentLogoObject = null;
        }

        public void OnTaskInitialized(Sprite _spriteTask)
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }

            currentLogoTask = _spriteTask;
            logoTaskImage.enabled = true;
            logoTaskImage.sprite = currentLogoTask;
            switcher.SwitchCanva(2);
        }

        public void OnTaskInterrupted()
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }
            currentAnimation = StartCoroutine(TaskDoneAnimation());
        }


        public void OnTaskDone()
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }
            currentAnimation = StartCoroutine(TaskDoneAnimation());
        }

        private IEnumerator TaskInterruptedAnimation()
        {
            yield return new WaitForSeconds(durationTaskInterrupted);

            currentLogoTask = null;
            logoTaskImage.sprite = null;
            logoTaskImage.enabled = false;

            if (currentLogoObject != null)
            {
                logoObjectImage.sprite = currentLogoObject;
                switcher.SwitchCanva(1);
            }
            else
            {
                switcher.SwitchCanva(0);
            }
        }

        private IEnumerator TaskDoneAnimation()
        {
            yield return new WaitForSeconds(durationTaskDone);

            currentLogoTask = null;
            logoTaskImage.sprite = null;
            logoTaskImage.enabled = false;

            if (currentLogoObject != null)
            {
                logoObjectImage.sprite = currentLogoObject;
                switcher.SwitchCanva(1);
            }
            else
            {
                switcher.SwitchCanva(0);
            }
        }
    }
}
