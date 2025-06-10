using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityToolbarExtender;
using System.Linq;

[InitializeOnLoad]
public static class ToolbarScenePlayer
{
    private static int _selectedSceneIndex = 0;
    private static Dictionary<string, string> _sceneNameToPath;
    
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
        _sceneNameToPath = sceneGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .ToDictionary(
                path => System.IO.Path.GetFileNameWithoutExtension(path),
                path => path
            );
        // Ajoute l'option "None (current scene)" en haut de la liste
        _sceneNameToPath = (new[] { new KeyValuePair<string, string>("None (current scene)", null) })
            .Concat(_sceneNameToPath)
            .ToDictionary(kv => kv.Key, kv => kv.Value);
    }
    
    private static void RefreshSceneListBuildIndexOnly()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))
            .ToArray();
        _sceneNameToPath = scenes.Length > 0
            ? scenes.ToDictionary(name => name, name => (string)null)
            : new Dictionary<string, string> { { "No Scenes", null } };
    }

    private static void OnToolbarGUI()
    {
        GUILayout.FlexibleSpace();
        var sceneNames = _sceneNameToPath.Keys.ToArray();
        EditorGUI.BeginChangeCheck();
        _selectedSceneIndex = EditorGUILayout.Popup(_selectedSceneIndex, sceneNames, GUILayout.Width(150));
        if (EditorGUI.EndChangeCheck())
        {
            
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        var sceneNames = _sceneNameToPath.Keys.ToArray();
        if (state == PlayModeStateChange.ExitingEditMode && sceneNames.Length > 0)
        {
            EditorPrefs.SetString(ORIGINAL_SCENE_PREF_KEY, EditorSceneManager.GetActiveScene().path);

            if (_selectedSceneIndex == 0)
                return;

            var selectedSceneName = sceneNames[_selectedSceneIndex];
            if (_sceneNameToPath.TryGetValue(selectedSceneName, out var selectedScenePath) && !string.IsNullOrEmpty(selectedScenePath))
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                EditorSceneManager.OpenScene(selectedScenePath);
            }
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            var originalScenePath = EditorPrefs.GetString(ORIGINAL_SCENE_PREF_KEY);
            EditorSceneManager.OpenScene(originalScenePath);
        }
    }
}