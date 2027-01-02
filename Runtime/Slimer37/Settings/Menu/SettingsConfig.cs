using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Slimer37.SettingsObject;
using Slimer37.UI;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Slimer37.Settings.Menu
{
    [CreateResource("Settings Config")]
    public class SettingsConfig : SettingsObject.ScriptableSingleton<SettingsConfig>, IPanelRendererSettings
    {
        [field: SerializeField] public bool Enabled { get; private set; } = true;
        [SerializeField] private Category[] _column1;
        [SerializeField] private Category[] _column2;

        [field: Header("Panel Renderer")]
        [field: SerializeField] public VisualTreeAsset Document { get; private set; }
        [field: SerializeField] public int SortingOrder { get; private set; } = 1;
        [field: SerializeField] public PanelSettings PanelSettings { get; private set; }

        public IEnumerable<Category> CategoriesColumn1 => _column1;
        public IEnumerable<Category> CategoriesColumn2 => _column2;

        [Serializable]
        public class Category
        {
            // [AllowNesting] [Label("Category Name")]
            public string Header;
            public Setting[] Settings;
        }

        [Serializable]
        public class Setting
        {
            public string Label;
            public string Key;
            public SettingType Type;
            public bool DefaultToggleValue;
            public float DefaultValue;
            public float Min;
            public float Max;
            public string Format = "0.0";
        }

        public enum SettingType
        {
            Toggle,
            FloatSlider,
            IntSlider
        }

#if UNITY_EDITOR
        private const string DefaultDocumentPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Settings Menu.uxml";
        private const string DefaultPanelSettingsPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Panel.asset";

        private void Reset()
        {
            Document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultDocumentPath);
            PanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultPanelSettingsPath);
            AssetDatabase.SaveAssetIfDirty(this);
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void SetDefaults()
        {
            foreach (Category category in Instance._column1.Concat(Instance._column2))
            {
                foreach (Setting setting in category.Settings)
                {
                    // Skip if key is invalid
                    if (string.IsNullOrEmpty(setting.Key))
                    {
                        Debug.LogWarning($"\"{setting.Label}\" has no key assigned.");
                        continue;
                    }

                    // Only set default if nothing stored yet
                    if (PlayerPrefs.HasKey(setting.Key))
                        continue;

                    switch (setting.Type)
                    {
                        case SettingType.Toggle:
                            PlayerPrefs.SetInt(setting.Key, setting.DefaultToggleValue ? 1 : 0);
                            break;

                        case SettingType.FloatSlider:
                            PlayerPrefs.SetFloat(setting.Key, setting.DefaultValue);
                            break;

                        case SettingType.IntSlider:
                            PlayerPrefs.SetInt(setting.Key, Mathf.RoundToInt(setting.DefaultValue));
                            break;
                    }
                }
            }
        }
    }
}