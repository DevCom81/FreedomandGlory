using UnityEditor;
using UnityEngine;
using System.Reflection;
using Attributes;

#if UNITY_EDITOR
[CustomEditor(typeof(MonoBehaviour), true)]
public class ButtonInspectorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI(); // Dessiner l'Inspector de base

        var targetObject = (MonoBehaviour)target;
        var targetType = targetObject.GetType();

        // Parcourir tous les membres de type méthode dans le script attaché
        foreach (var method in targetType.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
            // Vérifier si la méthode est marquée avec l'attribut [Button]
            var buttonAttr = (ButtonAttribute)System.Attribute.GetCustomAttribute(method, typeof(ButtonAttribute));
            if (buttonAttr != null)
            {
                // Afficher un bouton avec le texte de l'attribut
                if (GUILayout.Button(buttonAttr.buttonText))
                {
                    // Appeler la méthode si le bouton est cliqué
                    method.Invoke(targetObject, null);
                }
            }
        }
    }
}
#endif