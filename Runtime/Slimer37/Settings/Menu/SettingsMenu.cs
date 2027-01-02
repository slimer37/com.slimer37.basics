using System;
using Slimer37.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Settings.Menu
{
    public class SettingsMenu : PanelConsumer, ICloseable
    {
        private Action _onResetPrefs;
        
        internal static SettingsMenu Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (!SettingsConfig.Instance || !SettingsConfig.Instance.Enabled) return;

            Instance = PersistentMenuUtility.CreatePersistentMenuObject<SettingsMenu>(
                "Settings Menu",
                SettingsConfig.Instance);
        }

        private void AddCategory(VisualElement container, SettingsConfig.Category category)
        {
            Label header = new(category.Header);

            header.AddToClassList("category-header");

            container.Add(header);

            foreach (SettingsConfig.Setting setting in category.Settings)
            {
                SettingControl control = setting.Type switch
                {
                    SettingsConfig.SettingType.Toggle => new ToggleSetting(setting),
                    SettingsConfig.SettingType.FloatSlider => new FloatSliderSetting(setting),
                    SettingsConfig.SettingType.IntSlider => new IntSliderSetting(setting),
                    _ => throw new Exception("Unrecognized setting type.")
                };

                _onResetPrefs += control.ResetToDefault;
                container.Add(control.CreateElement());
            }
        }

        protected override void SetupUI(VisualElement root)
        {
            VisualElement settingsBox = root.Q("settings-box");

            VisualElement column1Container = new() { name = "column-1" };

            foreach (SettingsConfig.Category category in SettingsConfig.Instance.CategoriesColumn1)
            {
                AddCategory(column1Container, category);
            }

            VisualElement column2Container = new() { name = "column-2" };

            foreach (SettingsConfig.Category category in SettingsConfig.Instance.CategoriesColumn2)
            {
                AddCategory(column2Container, category);
            }

            settingsBox.Add(column1Container);
            settingsBox.Add(column2Container);

            Button resetPrefsButton = root.Q<Button>("reset-prefs-button");

            Button doneButton = root.Q<Button>("done-button");

            resetPrefsButton.clicked += _onResetPrefs;

            doneButton.clicked += Close;

            FillSliders(root);
        }

        private void FillSliders(VisualElement root)
        {
            root.Query(className: "unity-base-slider").ForEach(e =>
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

        private MenuStack _stack;

        public void Open(MenuStack stack)
        {
            _stack = stack;
            _stack.Push(this);
            Panel.enabled = true;
        }

        public void Close()
        {
            _stack?.Closed(this);
            Panel.enabled = false;
        }
    }
}