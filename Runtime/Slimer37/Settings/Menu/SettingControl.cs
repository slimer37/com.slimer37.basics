using UnityEngine.UIElements;

namespace Slimer37.Settings.Menu
{
    public abstract class SettingControl
    {
        public SettingsConfig.Setting Setting { get; }

        public SettingControl(SettingsConfig.Setting setting)
        {
            Setting = setting;
        }

        public VisualElement CreateElement()
        {
            VisualElement controlGroup = new();

            FormControl(controlGroup);

            return controlGroup;
        }

        protected virtual void FormControl(VisualElement group)
        {
            group.AddToClassList("control-group");
                    
            Label label = new(Setting.Label);
                    
            label.AddToClassList("setting-label");
            
            group.Add(label);
        }
        
        public abstract void ResetToDefault();
    }
}