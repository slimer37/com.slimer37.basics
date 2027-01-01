namespace Slimer37.UI
{
    public static class PanelConsumerExtensions
    {
        public static void SetVisible(this PanelConsumer menu, bool value) => menu.currentRootElement.visible = value;

        public static bool IsVisible(this PanelConsumer menu) => menu.currentRootElement.visible;
    }
}