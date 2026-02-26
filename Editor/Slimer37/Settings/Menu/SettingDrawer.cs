using Slimer37.Basics.Settings.Menu;
using UnityEditor;
using UnityEngine;

namespace Editor.Slimer37.Settings.Menu
{
    [CustomPropertyDrawer(typeof(SettingList.Setting))]
    public class SettingDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Draw the foldout header yourself with the custom label
            Rect headerRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(headerRect, property.isExpanded, label, true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                DrawPropertyGUI(property);
                EditorGUI.indentLevel--;
            }
        }

        private void DrawPropertyGUI(SerializedProperty property)
        {
            SerializedProperty labelProp = property.FindPropertyRelative("Label");
            SerializedProperty keyProp = property.FindPropertyRelative("Key");
            SerializedProperty typeProp = property.FindPropertyRelative("Type");
            SerializedProperty defaultToggleValueProp = property.FindPropertyRelative("DefaultToggleValue");
            SerializedProperty defaultFloatValueProp = property.FindPropertyRelative("DefaultValue");
            SerializedProperty minValueProp = property.FindPropertyRelative("Min");
            SerializedProperty maxValueProp = property.FindPropertyRelative("Max");
            SerializedProperty numFormatProp = property.FindPropertyRelative("Format");

            EditorGUILayout.PropertyField(labelProp);
            EditorGUILayout.PropertyField(keyProp);
            EditorGUILayout.PropertyField(typeProp);

            SettingList.SettingType type = (SettingList.SettingType)typeProp.enumValueIndex;

            if (type == SettingList.SettingType.Toggle)
            {
                EditorGUILayout.PropertyField(defaultToggleValueProp);
            }
            else
            {
                if (type == SettingList.SettingType.IntSlider)
                {
                    int currentValue = Mathf.RoundToInt(defaultFloatValueProp.floatValue);
                    defaultFloatValueProp.floatValue = EditorGUILayout.IntField(defaultFloatValueProp.displayName, currentValue);
                }
                else
                {
                    EditorGUILayout.PropertyField(defaultFloatValueProp);
                }

                using (new GUILayout.HorizontalScope())
                {
                    EditorGUILayout.PropertyField(minValueProp);
                    EditorGUILayout.PropertyField(maxValueProp);
                }

                EditorGUILayout.PropertyField(numFormatProp);

                maxValueProp.floatValue = Mathf.Max(maxValueProp.floatValue, minValueProp.floatValue);

                defaultFloatValueProp.floatValue = Mathf.Clamp(defaultFloatValueProp.floatValue,
                    minValueProp.floatValue,
                    maxValueProp.floatValue);
            }
        }
    }
}