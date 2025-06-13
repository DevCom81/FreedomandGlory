using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(DynamicMinMaxSliderAttribute))]
public class DynamicMinMaxSliderDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var attr = (DynamicMinMaxSliderAttribute)attribute;
        string path = property.propertyPath;
        int lastDot = path.LastIndexOf('.');
        string basePath = lastDot >= 0 ? path.Substring(0, lastDot + 1) : "";
        var minProp = property.serializedObject.FindProperty(basePath + attr.MinFieldName);
        var maxProp = property.serializedObject.FindProperty(basePath + attr.MaxFieldName);

        float min = minProp?.floatValue ?? 0f;
        float max = maxProp?.floatValue ?? 1f;
        
        bool isReadOnly = false;
        var field = fieldInfo;
        if (field != null)
        {
            foreach (var attrObj in field.GetCustomAttributes(true))
            {
                if (attrObj is ReadOnlyAttribute)
                {
                    isReadOnly = true;
                    break;
                }
            }
        }

        EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginDisabledGroup(isReadOnly);
        EditorGUI.Slider(position, property, min, max, label);
        EditorGUI.EndDisabledGroup();
        EditorGUI.EndProperty();
    }
}