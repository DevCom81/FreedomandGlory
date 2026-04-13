using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private const bool UseLoadingScene = false;
    private static bool isLoading;
    public static AsyncOperation asyncOperation { get; private set; }

    public enum Scene
    {
        Main,
        MainMenu,
        Narration,
        Tutorial,
        PlaceObject,
        BattleTest,
        Battlestorm,
        Loading,
        Palos,
        Shop
    }

    private static Action onLoaderCallback;

    public static void Load(Scene scene)
    {
        if (isLoading)
            return;

        if (!UseLoadingScene)
        {
            SceneManager.LoadSceneAsync(scene.ToString());
            return;
        }

        isLoading = true;

        onLoaderCallback = () =>
        {
            asyncOperation = SceneManager.LoadSceneAsync(scene.ToString());
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(scene.ToString()));
        };

        SceneManager.LoadScene(Scene.Loading.ToString());
    }

    public static void Load(Scene scene, BattleTag battleTag)
    {
        BattleRuntimeContext.SetPendingBattleTag(battleTag);
        Load(scene);
    }

    public static void LoaderCallback()
    {
        if (onLoaderCallback != null)
        {
            onLoaderCallback();
            onLoaderCallback = null;
            isLoading = false;
        }
    }
}
