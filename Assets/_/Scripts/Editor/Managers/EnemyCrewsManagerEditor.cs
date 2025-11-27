using UnityEditor;
using UnityEngine;
using Fight;

#if UNITY_EDITOR
[CustomEditor(typeof(EnemyCrewsManager))]
public class EnemyCrewsManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Dessiner l'inspecteur par défaut
        DrawDefaultInspector();
        
        // Espace
        EditorGUILayout.Space(10);
        
        // Ligne de séparation
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        
        // Titre pour les boutons
        EditorGUILayout.LabelField("Debug Actions", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);
        
        // Récupérer la référence au script
        EnemyCrewsManager manager = (EnemyCrewsManager)target;
        
        // Bouton Force Initialize
        if (GUILayout.Button("Force Initialize", GUILayout.Height(30)))
        {
            manager.ForceInitialize();
            EditorUtility.SetDirty(manager);
        }
        
        EditorGUILayout.Space(5);
        
        // Bouton Force Check Tasks
        if (GUILayout.Button("Force Check Tasks", GUILayout.Height(30)))
        {
            manager.ForceCheckTasks();
            EditorUtility.SetDirty(manager);
        }
        
        EditorGUILayout.Space(5);
        
        // Bouton Find All Enemy Cannons
        if (GUILayout.Button("Find All Enemy Cannons", GUILayout.Height(30)))
        {
            manager.FindAllEnemyCannons();
            EditorUtility.SetDirty(manager);
        }
        
        EditorGUILayout.Space(5);
        
        // Bouton Disable All Enemy Crew Selection
        if (GUILayout.Button("Disable All Enemy Crew Selection", GUILayout.Height(30)))
        {
            manager.DisableAllEnemyCrewSelection();
            EditorUtility.SetDirty(manager);
        }
        
        EditorGUILayout.Space(10);
        
        // Avertissement si le script n'est pas initialisé
        if (Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Le jeu est en cours d'exécution. Les boutons fonctionnent en mode Play.", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("Ces boutons fonctionnent en mode Edit et Play. Utilisez-les pour tester et configurer le système.", MessageType.Info);
        }
    }
}
#endif

