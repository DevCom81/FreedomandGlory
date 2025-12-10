using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private const bool UseLoadingScene = false;
    private static bool isLoading;

    public enum Scene
    {
        Main,
        MainMenu,
        Narration,
        Tutorial,
        PlaceObject,
        BattleTest,
        Battlestorm,
        Loading
    }

    private static Action onLoaderCallback;

    public static void Load(Scene scene)
    {
        if (isLoading)
            return;

        if (!UseLoadingScene)
        {
            SceneManager.LoadScene(scene.ToString());
            return;
        }

        //isLoading = true;

        //onLoaderCallback = () =>
        //{
        //    SceneManager.LoadScene(scene.ToString());
        //};

        //SceneManager.LoadScene(Scene.Loading.ToString());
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
