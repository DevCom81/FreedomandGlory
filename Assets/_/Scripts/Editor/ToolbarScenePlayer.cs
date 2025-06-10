using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityToolbarExtender;
using System.Linq;

[InitializeOnLoad]
public static class ToolbarScenePlayer
{
    private static int _selectedSceneIndex = 0;
    private static string[] _sceneNames;
    
    private const string ORIGINAL_SCENE_PREF_KEY = "OriginalScenePathEditor";

    static ToolbarScenePlayer()
    {
        ToolbarExtender.LeftToolbarGUI.Add(OnToolbarGUI);
        RefreshSceneList();
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void RefreshSceneList()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))
            .ToArray();
        _sceneNames = scenes.Length > 0 ? scenes : new[] { "No Scenes" };
    }

    private static void OnToolbarGUI()
    {
        GUILayout.FlexibleSpace();
        EditorGUI.BeginChangeCheck();
        _selectedSceneIndex = EditorGUILayout.Popup(_selectedSceneIndex, _sceneNames, GUILayout.Width(150));
        if (EditorGUI.EndChangeCheck())
        {
            
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode && _sceneNames.Length > 0)
        {
            EditorPrefs.SetString(ORIGINAL_SCENE_PREF_KEY, EditorSceneManager.GetActiveScene().path);

            string[] scenePaths = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (_selectedSceneIndex >= 0 && _selectedSceneIndex < scenePaths.Length)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                EditorSceneManager.OpenScene(scenePaths[_selectedSceneIndex]);
            }
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            var originalScenePath = EditorPrefs.GetString(ORIGINAL_SCENE_PREF_KEY);
            EditorSceneManager.OpenScene(originalScenePath);
        }
    }
}