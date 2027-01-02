using Slimer37.UI;

namespace Slimer37.Pausing
{
    public interface IPauseMenuItem
    {
        int Order => 0;

        string Label { get; }
        void OnClick(MenuStack pauseMenuStack);
    }
}