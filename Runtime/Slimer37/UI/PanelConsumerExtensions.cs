using UnityEngine.UIElements;

namespace Slimer37.Basics.UI
{
    public static class PanelConsumerExtensions
    {
        public static void SetVisible(this PanelConsumer menu, bool value) =>
            SetVisible(menu.currentRootElement, value);

        public static void SetVisible(this VisualElement root, bool value)
        {
            if (value) root.visible = true;
            else root.style.visibility = StyleKeyword.Null;
        }

        public static bool IsVisible(this PanelConsumer menu) => menu.currentRootElement.visible;
    }
}