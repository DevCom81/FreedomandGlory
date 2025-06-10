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
    private static string[] _scenePaths;
    
    private const string ORIGINAL_SCENE_PREF_KEY = "OriginalScenePathEditor";

    static ToolbarScenePlayer()
    {
        ToolbarExtender.LeftToolbarGUI.Add(OnToolbarGUI);
        RefreshSceneList();
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void RefreshSceneList()
    {
        var sceneGuids = AssetDatabase.FindAssets("t:Scene");
        _scenePaths = sceneGuids.Select(AssetDatabase.GUIDToAssetPath).ToArray();
        var sceneNames = _scenePaths.Select(p => System.IO.Path.GetFileNameWithoutExtension(p)).ToArray();
        _sceneNames = sceneNames.Length > 0 ? sceneNames : new[] { "No Scenes" };
    }
    
    private static void RefreshSceneListBuildIndexOnly()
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

            if (_selectedSceneIndex >= 0 && _selectedSceneIndex < _scenePaths.Length)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                EditorSceneManager.OpenScene(_scenePaths[_selectedSceneIndex]);
            }
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            var originalScenePath = EditorPrefs.GetString(ORIGINAL_SCENE_PREF_KEY);
            EditorSceneManager.OpenScene(originalScenePath);
        }
    }
}