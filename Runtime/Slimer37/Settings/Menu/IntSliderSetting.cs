using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Settings.Menu
{
    public sealed class IntSliderSetting : SliderSetting<SliderInt, int>
    {
        public IntSliderSetting(SettingsConfig.Setting setting) : base(setting) { }

        protected override void OnPrefChanged(int value)
        {
            PrefManager.SetInt(Setting.Key, value);
        }

        protected override void OnPrefChangedDelayed(int value)
        {
            PrefManager.SetInt(Setting.Key, value, true);
        }

        protected override int GetPrefValue() => PlayerPrefs.GetInt(Setting.Key, (int)Setting.DefaultValue);
    }
}