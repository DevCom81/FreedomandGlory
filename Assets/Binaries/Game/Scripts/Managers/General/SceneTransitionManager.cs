using Attributes;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Managers.SceneKey;

namespace Managers
{
    [System.Serializable]
    public class SceneKey
    {
        // Don't forget to add a key tag when you add a scene in the build settings
        public enum SceneKeyTag
        {
            NONE = 0,
            BOOTSTRAP,
            INIT_GAME,
            MAIN_MENU,
            DIALOGUE,
            FIGHT,

        }

        #region Fields

        public SceneKeyTag tag = SceneKeyTag.NONE;

        public string sceneName = "None";

        #endregion

        #region Constructor

        public SceneKey(SceneKeyTag _tag, string _sceneName)
        {
            tag = _tag;
            sceneName = _sceneName;
        }

        #endregion
    }
    public class SceneTransitionManager : Manager<SceneTransitionManager>
    {
        #region Fields

        // Scene Manager Already Exist, just use its static Methods

        [Header("Settings")]

        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField] private float fadeDuration = 1f;
        private SceneKeyTag currentSceneKeyTag;


        [Header("List Scene Keys")]
        public List<SceneKey> sceneKeys = new List<SceneKey>();

        #endregion

        #region Properties

        public SceneKeyTag CurrentSceneKeyTag { get { return currentSceneKeyTag; } }

        #endregion

        #region Methods

        #region Lists

        [Button("Clear List!"), Tooltip("Clear the scene key list")]
        public void ClearList()
        {
            sceneKeys.Clear();
        }

        [Button("Reset List!"), Tooltip("Reset the scene key list")]
        public void ResetList()
        {
            ClearList();
            FillAutomaticlyList();
        }
        private void FillAutomaticlyList()
        {
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scene_path = SceneUtility.GetScenePathByBuildIndex(i);
                string scene_name = Path.GetFileNameWithoutExtension(scene_path);
                SceneKeyTag tag = (i + 1 < System.Enum.GetValues(typeof(SceneKeyTag)).Length)
                 ? (SceneKeyTag)(i + 1)
                 : SceneKeyTag.NONE;

                sceneKeys.Add(new SceneKey(tag, scene_name));
            }
        }

        #endregion

        #region Unity Life Cycle

        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();

            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scene_path = SceneUtility.GetScenePathByBuildIndex(i);
                string scene_name = Path.GetFileNameWithoutExtension(scene_path);
                SceneKeyTag tag = (i + 1 < System.Enum.GetValues(typeof(SceneKeyTag)).Length)
                 ? (SceneKeyTag)(i + 1)
                 : SceneKeyTag.NONE;

                sceneKeys.Add(new SceneKey(tag, scene_name));
            }
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();

            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 1;
                StartCoroutine(FadeOut());
            }
        }

        #endregion

        #region Scene Methods

        public string GetSceneNameByTag(SceneKeyTag _tag)
        {
            foreach (SceneKey scene_key in sceneKeys)
            {
                if (scene_key.tag == _tag)
                    return scene_key.sceneName;
            }
            return null;
        }

        public void StartScene(SceneKeyTag _tag, LoadSceneMode _loadSceneMode = LoadSceneMode.Single)
        {
            string scene_name = GetSceneNameByTag(_tag);
            //Debug.Log(scene_name);
            if (scene_name != null)
            {
                currentSceneKeyTag = _tag;
                TransitionToScene(scene_name, _loadSceneMode);
            }
            else
            {
                Debug.LogError("No Scene Name Linked to this tag.");
            }
        }

        public void RestartScene()
        {
            TransitionToScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
        }

        #region Transition

        private void TransitionToScene(string _sceneName, LoadSceneMode _loadSceneMode)
        {
            if (fadeCanvasGroup != null)
                StartCoroutine(LoadScene(_sceneName, _loadSceneMode));
            else
                SceneManager.LoadScene(_sceneName, _loadSceneMode);
        }
        private void TransitionToScene(int _sceneIndex, LoadSceneMode _loadSceneMode)
        {
            StartCoroutine(LoadScene(_sceneIndex, _loadSceneMode));
        }


        #endregion

        public void ApplyFadeOut()
        {
            StartCoroutine(FadeOut());  
        }

        public void ApplyFadeIn()
        {
            StartCoroutine(FadeIn());
        }

        #endregion

        #region Animations

        private IEnumerator LoadScene(string _sceneName, LoadSceneMode _loadSceneMode)
        {
            // D�but du fondu vers noir
            yield return StartCoroutine(FadeIn());

            // Chargement de la nouvelle sc�ne
            SceneManager.LoadScene(_sceneName, _loadSceneMode);

            // Attendre la fin du chargement de la sc�ne
            yield return null;

            // Fondu depuis le noir
            yield return StartCoroutine(FadeOut());
        }

        private IEnumerator LoadScene(int _sceneIndex, LoadSceneMode _loadSceneMode)
        {
            // D�but du fondu vers noir
            yield return StartCoroutine(FadeIn());

            // Chargement de la nouvelle sc�ne
            SceneManager.LoadScene(_sceneIndex, _loadSceneMode);

            // Attendre la fin du chargement de la sc�ne
            yield return null;

            // Fondu depuis le noir
            yield return StartCoroutine(FadeOut());
        }
        private IEnumerator FadeIn()
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            float t = 0;

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
                yield return null;
            }

            fadeCanvasGroup.alpha = 1;
        }
        private IEnumerator FadeOut()
        {
            float t = 0;

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(1, 0, t / fadeDuration);
                yield return null;
            }

            fadeCanvasGroup.alpha = 0;
            fadeCanvasGroup.gameObject.SetActive(false);
        }

        #endregion

        #endregion
    }
}
