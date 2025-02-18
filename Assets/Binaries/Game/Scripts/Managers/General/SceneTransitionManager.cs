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
            INIT_GAME,
            MAIN_MENU,
            DIALOGUE,
            FIGHT,

        }

        public SceneKeyTag tag = SceneKeyTag.NONE;

        public string sceneName = "None";

        public SceneKey(SceneKeyTag _tag, string _sceneName)
        {
            tag = _tag;
            sceneName = _sceneName;
        }
    }
    public class SceneTransitionManager : Manager<SceneTransitionManager>
    {
        // Scene Manager Already Exist, just use its static Methods

        [Header("Settings")]
        [SerializeField, Tooltip("False : Fill automatically the scene key list.\nTrue : Let the user fill the scene key list.")] private bool manualSceneKeyList = false;

        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField] private float fadeDuration = 1f;
        private SceneKeyTag _currentSceneKeyTag;


        [Header("List Scene Keys")]
        public List<SceneKey> sceneKeys = new List<SceneKey>();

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

        #region Unity Life Cycle

        public override void AwakeInitialize()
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

        public override void StartInitialize()
        {
            base.StartInitialize();

            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 1;
                StartCoroutine(FadeOut());
            }
        }

        #endregion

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

        public string GetSceneNameByTag(SceneKeyTag _tag)
        {
            foreach (SceneKey scene_key in sceneKeys)
            {
                if (scene_key.tag == _tag)
                    return scene_key.sceneName;
            }
            return null;
        }

        public void StartScene(SceneKeyTag _tag)
        {
            string scene_name = GetSceneNameByTag(_tag);
            if(scene_name != null)
            {
                _currentSceneKeyTag = _tag;
                TransitionToScene(scene_name);
            }
            else
            {
                Debug.LogError("No Scene Name Linked to this tag.");
            }
        }

        public void RestartScene()
        {
            TransitionToScene(SceneManager.GetActiveScene().buildIndex);
        }

        #region Transition

        #region Scene Name

        public void TransitionToScene(string _sceneName)
        {
            StartCoroutine(LoadScene(_sceneName));
        }

        private IEnumerator LoadScene(string _sceneName)
        {
            // Début du fondu vers noir
            yield return StartCoroutine(FadeIn());

            // Chargement de la nouvelle scène
            SceneManager.LoadScene(_sceneName);

            // Attendre la fin du chargement de la scène
            yield return null;

            // Fondu depuis le noir
            yield return StartCoroutine(FadeOut());
        }

        #endregion

        #region Scene Index
        public void TransitionToScene(int _sceneIndex)
        {
            StartCoroutine(LoadScene(_sceneIndex));
        }

        private IEnumerator LoadScene(int _sceneIndex)
        {
            // Début du fondu vers noir
            yield return StartCoroutine(FadeIn());

            // Chargement de la nouvelle scène
            SceneManager.LoadScene(_sceneIndex);

            // Attendre la fin du chargement de la scène
            yield return null;

            // Fondu depuis le noir
            yield return StartCoroutine(FadeOut());
        }

        #endregion

        #endregion

        #region Animation Fade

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




    }
}
