using Slimer37.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Settings.Menu
{
    public class ToggleSetting : SettingControl
    {
        public ToggleSetting(SettingList.Setting setting) : base(setting) { }

        private Toggle _toggle;

        protected override void FormControl(VisualElement group)
        {
            base.FormControl(group);
            
            _toggle = new Toggle
            {
                value = PlayerPrefs.GetInt(Setting.Key, Setting.DefaultToggleValue ? 1 : 0) > 0
            };

            _toggle.RegisterValueChangedCallback(UpdatePref);

            group.Add(_toggle);
        }

        private void UpdatePref(ChangeEvent<bool> evt) => PrefManager.SetInt(Setting.Key, evt.newValue ? 1 : 0);

        public override void ResetToDefault()
        {
            _toggle.value = Setting.DefaultToggleValue;
        }
    }
}