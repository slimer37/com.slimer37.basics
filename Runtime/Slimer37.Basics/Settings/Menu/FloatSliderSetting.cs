using Slimer37.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Settings.Menu
{
    public sealed class FloatSliderSetting : SliderSetting<Slider, float>
    {
        public FloatSliderSetting(SettingList.Setting setting) : base(setting) { }
        
        protected override void OnPrefChanged(float value)
        {
            PrefManager.SetFloat(Setting.Key, value);
        }

        protected override void OnPrefChangedDelayed(float value)
        {
            PrefManager.SetFloat(Setting.Key, value, true);
        }

        protected override float GetPrefValue() => PlayerPrefs.GetFloat(Setting.Key, Setting.DefaultValue);

    }
}