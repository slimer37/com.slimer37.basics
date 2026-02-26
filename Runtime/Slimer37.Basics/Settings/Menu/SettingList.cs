using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Slimer37.Basics.Settings.Menu
{
    [CreateAssetMenu(fileName = "New Setting List", menuName = "Settings/Setting List")]
    public class SettingList : ScriptableObject
    {
        [SerializeField, FormerlySerializedAs("_categories")] private Category[] _column1;
        [SerializeField] private Category[] _column2;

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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void SetDefaults()
        {
            foreach (Category category in Resources.Load<SettingList>("Settings List")._column1)
            {
                foreach (Setting setting in category.Settings)
                {
                    // Skip if key is invalid
                    if (string.IsNullOrEmpty(setting.Key))
                        continue;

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
