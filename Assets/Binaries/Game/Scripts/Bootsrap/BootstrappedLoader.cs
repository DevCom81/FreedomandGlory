using Managers;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Bootstrap
{
    public class BootstrappedLoader : MonoBehaviour
    {
        #region Fields

        [SerializeField] private float loadDuration;
        [SerializeField] private float transitionDuration; // Time to transision for images
        [SerializeField] private ProgressBar loadingBar;
        [SerializeField] private Image firstImage;
        [SerializeField] private Image secondImage;

        #endregion

        #region Unity Life Cycle

        void Start()
        {
            StartCoroutine(LoadingBarAnimation());
        }

        #endregion

        #region Methods

        void SetImageAlpha(Image _image, float _alpha)
        {
            Color color = _image.color;
            color.a = _alpha;
            _image.color = color;
        }

        #endregion

        #region Coroutines

        IEnumerator LoadingBarAnimation()
        {
            float elapsedTime = 0f;
            loadingBar.gameObject.SetActive(true);
            firstImage.gameObject.SetActive(true);
            secondImage.gameObject.SetActive(false);

            loadingBar.StartProgress(1, loadDuration);

            // Waiting for scene to finish loading
            while (elapsedTime < loadDuration)
            {

                if (elapsedTime >= loadDuration / 2)
                {
                    // Faire disparaître la première image et apparaître la seconde
                    float transitionElapsedTime = elapsedTime - loadDuration / 2;
                    float alpha1 = Mathf.Lerp(1f, 0f, transitionElapsedTime / transitionDuration);
                    SetImageAlpha(firstImage, alpha1);

                    if (alpha1 < 0.3f)
                    {
                        secondImage.gameObject.SetActive(true);
                        var alpha2 = Mathf.Lerp(0f, 1f, transitionElapsedTime / transitionDuration);
                        SetImageAlpha(secondImage, alpha2);
                        SfxPlayer.instance.PlaySfx(0);

                        if (alpha2 >= 1f)
                        {
                            // Assurez-vous que la première image est complètement transparente
                            SetImageAlpha(firstImage, 0f);
                            firstImage.gameObject.SetActive(false);
                            secondImage.gameObject.SetActive(true);
                        }
                    }
                }
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Loading is complete, you can perform additional actions here if necessary
            Debug.Log("Menu scene loaded");
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.MAIN_MENU);
        }

        #endregion
    }
}
