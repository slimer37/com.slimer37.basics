using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Settings.Menu
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private SettingList _settingList;
        [SerializeField] private string _title = "Settings";

        private Action _onResetPrefs;

        private void Awake()
        {
            Generate(GetComponent<UIDocument>());
        }

        private void AddCategory(VisualElement container, SettingList.Category category)
        {
            Label header = new(category.Header);

            header.AddToClassList("category-header");

            container.Add(header);

            foreach (SettingList.Setting setting in category.Settings)
            {
                SettingControl control = setting.Type switch
                {
                    SettingList.SettingType.Toggle => new ToggleSetting(setting),
                    SettingList.SettingType.FloatSlider => new FloatSliderSetting(setting),
                    SettingList.SettingType.IntSlider => new IntSliderSetting(setting),
                    _ => throw new Exception("Unrecognized setting type.")
                };

                _onResetPrefs += control.ResetToDefault;
                container.Add(control.CreateElement());
            }
        }

        private void Generate(UIDocument document)
        {
            VisualElement root = document.rootVisualElement;

            VisualElement settingsBox = root.Q("settings-box");

            VisualElement column1Container = new() { name = "column-1" };

            foreach (SettingList.Category category in _settingList.CategoriesColumn1)
            {
                AddCategory(column1Container, category);
            }

            VisualElement column2Container = new() { name = "column-2" };

            foreach (SettingList.Category category in _settingList.CategoriesColumn2)
            {
                AddCategory(column2Container, category);
            }

            settingsBox.Add(column1Container);
            settingsBox.Add(column2Container);

            Button resetPrefsButton = root.Q<Button>("reset-prefs-button");

            Button doneButton = root.Q<Button>("done-button");

            resetPrefsButton.clicked += _onResetPrefs;

            doneButton.clicked += () => root.visible = false;

            FillSliders(document);
        }

        private void FillSliders(UIDocument document)
        {
            document.rootVisualElement.Query(className: "unity-base-slider").ForEach(e =>
            {
                if (e.GetFirstOfType<Scroller>() != null) return;
                
                if (e is SliderInt sliderInt)
                {
                    SliderSettingHelper.SkinSlider(sliderInt);
                }
                else if (e is Slider slider)
                {
                    SliderSettingHelper.SkinSlider(slider);
                }
            });
        }
    }
}