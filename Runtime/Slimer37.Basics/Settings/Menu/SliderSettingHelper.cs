using System;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Settings.Menu
{
    public static class SliderSettingHelper
    {
        public static Label CreateSliderLabel()
        {
            Label valueLabel = new();
            
            valueLabel.AddToClassList("value-label");

            return valueLabel;
        }
        
        // THX https://discussions.unity.com/t/slider-fill/861066
        public static void SkinSlider<T>(BaseSlider<T> slider) where T : IComparable<T>
        {
            VisualElement tracker = slider.Q(className: BaseSlider<T>.trackerUssClassName);
            VisualElement dragger = slider.Q(className: BaseSlider<T>.draggerUssClassName);
       
            VisualElement highlightTracker = new()
            {
                name = "fill-tracker"
            };

            tracker.Add(highlightTracker);
            
            highlightTracker.style.width = dragger.transform.position.x;
            highlightTracker.style.height = tracker.layout.height;

            slider.RegisterValueChangedCallback(_ => {
                highlightTracker.style.width = dragger.transform.position.x;
                highlightTracker.style.height = tracker.layout.height;
            });

            slider.RegisterCallback<GeometryChangedEvent>(_ => {
                highlightTracker.style.width = dragger.transform.position.x;
                highlightTracker.style.height = tracker.layout.height;
            });
        }
    }
}