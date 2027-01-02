using Slimer37.UI;

namespace Slimer37.Pausing
{
    public interface IPauseMenuButton
    {
        int Order => 0;

        string Label { get; }

        bool ShouldInclude() => true;
        bool IsEnabled() => true;

        void OnClick(MenuStack pauseMenuStack);
    }
}