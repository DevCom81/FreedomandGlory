using UnityEditor;
using UnityEngine;
using Fight;

[CustomPropertyDrawer(typeof(BoundedValue))]
public class BoundedValueDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var valueProp = property.FindPropertyRelative("<Value>k__BackingField");
        if (valueProp != null)
        {
            float labelWidth = position.width * 0.25f;
            float fieldWidth = position.width - labelWidth;

            Rect labelRect = new Rect(position.x, position.y, labelWidth, position.height);
            Rect fieldRect = new Rect(position.x + labelWidth, position.y, fieldWidth, position.height);

            EditorGUI.LabelField(labelRect, label);
            EditorGUI.PropertyField(fieldRect, valueProp, GUIContent.none);
        }

        EditorGUI.EndProperty();
    }
}