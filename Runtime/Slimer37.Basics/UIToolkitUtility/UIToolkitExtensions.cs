using UnityEngine.UIElements;

namespace Slimer37.Basics.UIToolkitUtility
{
    public static class UIToolkitExtensions
    {
        public static void SetVisible(this IUIDocumentMenu menu, bool value) =>
            SetVisible(menu.Document.rootVisualElement, value);

        public static void SetVisible(this VisualElement root, bool value)
        {
            if (value) root.visible = true;
            else root.style.visibility = StyleKeyword.Null;
        }

        public static bool IsShowing(this IUIDocumentMenu menu) => menu.Document.rootVisualElement.visible;
    }

    public interface IUIDocumentMenu
    {
        public UIDocument Document { get; }
    }
}