using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Managers
{
    public class GameInitMAnager : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] string _menuSceneName = "Menu";
        [SerializeField] float _loadDuration;
        [SerializeField] private float transitionDuration; // Time to transision for images
        [SerializeField] Slider _progressBar;
        [SerializeField] Image _firstImage;
        [SerializeField] Image _secondImage;
        //PRIVATES
        //PUBLICS
        #endregion
        #region Default Informations
        void Reset()
        {
            _menuSceneName = "Menu";
            _loadDuration = 15f;
            transitionDuration = 2f;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
    
        void Awake()
        {
            
        }
        void Start()
        {
            StartCoroutine(ShowProgressBar());
        }

        // Update is called once per frame
        void Update()
        {
        
        }

	    // Fi
	    void FixedUpdate()
        {
        
        }
        void LateUpdate()
        {
        
        }
        #endregion
        #region Methods
        void SetImageAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
        #endregion
        #region Coroutines
        IEnumerator ShowProgressBar()
        {
            float elapsedTime = 0f;
            _progressBar.gameObject.SetActive(true);
            _firstImage.gameObject.SetActive(true);
            _secondImage.gameObject.SetActive(false);

            // Waiting for scene to finish loading
            while (elapsedTime < _loadDuration)
            {
                // You can add a progress bar or other logic here if needed
                _progressBar.value = Mathf.Clamp01(elapsedTime / _loadDuration);

                if (elapsedTime >= _loadDuration / 2)
                {
                    // Faire disparaître la première image et apparaître la seconde
                    float transitionElapsedTime = elapsedTime - _loadDuration / 2;
                    float alpha1 = Mathf.Lerp(1f, 0f, transitionElapsedTime / transitionDuration);
                    SetImageAlpha(_firstImage, alpha1);

                    if (alpha1 < 0.3f)
                    {
                        _secondImage.gameObject.SetActive(true);
                        var alpha2 = Mathf.Lerp(0f, 1f, transitionElapsedTime / transitionDuration);
                        SetImageAlpha(_secondImage, alpha2);
                        SfxPlayer.instance.PlaySfx(0);

                        if (alpha2 >= 1f)
                        {
                            // Assurez-vous que la première image est complètement transparente
                            SetImageAlpha(_firstImage, 0f);
                            _firstImage.gameObject.SetActive(false);
                            _secondImage.gameObject.SetActive(true);
                        }
                    }   
                }
                    elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Loading is complete, you can perform additional actions here if necessary
            //Debug.Log("Menu scene loaded");
            SceneManager.LoadScene(_menuSceneName);
        }
        #endregion
    }
}