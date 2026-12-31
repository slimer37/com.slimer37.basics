using System;
using System.Globalization;
using Slimer37.Settings;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Settings.Menu
{
    public abstract class SliderSetting<TSlider, TValueType> : SettingControl
        where TSlider : BaseSlider<TValueType>, new()
        where TValueType : IComparable<TValueType>, IFormattable
    {
        protected SliderSetting(SettingList.Setting setting) : base(setting)
        {
            if (typeof(TSlider) != typeof(Slider) && typeof(TSlider) != typeof(SliderInt))
            {
                throw new Exception($"{nameof(SliderSetting<TSlider, TValueType>)} only supports {nameof(Slider)} and {nameof(SliderInt)}.");
            }
        }

        private TSlider _slider;
        private Label _label;

        private TValueType DefaultValue => ConvertToTargetType(Setting.DefaultValue);

        private TValueType ConvertToTargetType(object value) => (TValueType)Convert.ChangeType(value, typeof(TValueType));

        protected sealed override void FormControl(VisualElement group)
        {
            base.FormControl(group);
            
            _slider = new TSlider
            {
                lowValue = (TValueType)Convert.ChangeType(Setting.Min, typeof(TValueType)),
                highValue = (TValueType)Convert.ChangeType(Setting.Max, typeof(TValueType))
            };

            group.Add(_slider);

            _slider.RegisterCallback<PointerCaptureOutEvent>(_ => OnPrefChangedDelayed(_slider.value));
            _slider.RegisterValueChangedCallback(OnValueChanged);

            group.Add(
                _label = SliderSettingHelper.CreateSliderLabel()
            );

            TValueType currentValue = ConvertToTargetType(GetPrefValue());
            _slider.SetValueWithoutNotify(ProcessValue(currentValue, out string label));
            _label.text = label;
        }

        private TValueType ProcessValue(TValueType value, out string label)
        {
            if (PrefManager.CustomProcessors.TryGetValue(Setting.Key, out PrefManager.SettingProcessor processor))
            {
                value = (TValueType)processor(value, out label);
            }
            else
            {
                label = value.ToString(Setting.Format, CultureInfo.InvariantCulture);
            }

            return value;
        }

        private void OnValueChanged(ChangeEvent<TValueType> evt)
        {
            TValueType processedValue = ProcessValue(evt.newValue, out string labelText);

            _label.text = labelText;

            if (!processedValue.Equals(evt.newValue) || !processedValue.Equals(evt.previousValue))
            {
                _slider.SetValueWithoutNotify(processedValue);
                OnPrefChanged(processedValue);
            }
        }

        protected abstract void OnPrefChanged(TValueType value);
        protected abstract void OnPrefChangedDelayed(TValueType value);

        protected abstract TValueType GetPrefValue();

        public sealed override void ResetToDefault()
        {
            _slider.value = DefaultValue;
        }
    }
}