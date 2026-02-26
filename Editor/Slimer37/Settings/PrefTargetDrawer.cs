using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Settings
{
    [CustomPropertyDrawer(typeof(PrefTarget))]
    public class PrefTargetDrawer : PropertyDrawer
    {
        private Dictionary<PrefTarget.PrefType, VisualElement[]> _typeElements = new();

        private void ShowControlsFor(PrefTarget.PrefType type)
        {
            foreach (VisualElement[] veSet in _typeElements.Values)
            {
                foreach (VisualElement ve in veSet)
                {
                    ve.style.display = DisplayStyle.None;
                }
            }
            
            foreach (VisualElement ve in _typeElements[type])
            {
                ve.style.display = DisplayStyle.Flex;
            }
        }
        
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new();

            VisualElement row = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row
                }
            };

            EnumField typeField = new()
            {
                value = PrefTarget.PrefType.String
            };
            
            typeField.BindProperty(property.FindPropertyRelative("_type"));

            TextField keyField = new();
            keyField.BindProperty(property.FindPropertyRelative("_key"));

            typeField.style.width = 60;
            keyField.style.minWidth = 100;
            
            root.Add(row);
            
            row.Add(typeField);
            row.Add(keyField);
            
            row.Add(new Label("Default =")
            {
                style =
                {
                    marginLeft = 5,
                    unityTextAlign = TextAnchor.MiddleCenter
                }
            });

            foreach (string type in Enum.GetNames(typeof(PrefTarget.PrefType)))
            {
                string defaultFieldKey = $"_default{type}";
                string eventFieldKey = $"_{type.ToLowerInvariant()}Change";

                VisualElement defaultField;

                if (type == "Bool")
                {
                    Toggle toggle = new();
                    toggle.BindProperty(property.FindPropertyRelative(defaultFieldKey));
                    defaultField = toggle;
                }
                else
                {
                    defaultField = new PropertyField(property.FindPropertyRelative(defaultFieldKey), string.Empty);
                    defaultField.style.flexGrow = 1;
                    defaultField.style.marginRight = 5;
                }
                
                row.Add(defaultField);
                
                PropertyField eventField = new(property.FindPropertyRelative(eventFieldKey), string.Empty);
                
                root.Add(eventField);

                _typeElements[Enum.Parse<PrefTarget.PrefType>(type)] = new VisualElement[] { defaultField, eventField };
            }
            
            typeField.RegisterCallback<ChangeEvent<Enum>>(e => ShowControlsFor((PrefTarget.PrefType)e.newValue));

            return root;
        }
    }
}