using Slimer37.Pausing;
using Slimer37.Settings.Menu;
using Slimer37.UI;
using UnityEngine.Scripting;

namespace Slimer37.Settings.PauseMenuSettings
{
    [Preserve]
    public class PauseMenuSettingsButton : IPauseMenuButton
    {
        public string Label => "Settings";

        public PauseMenuSettingsButton()
        {
            GetMenu()?.Close();
        }

        public bool ShouldInclude() => GetMenu();

        public void OnClick(MenuStack pauseMenuStack) => GetMenu().Open(pauseMenuStack);

        private static SettingsMenu GetMenu() => PersistentMenuUtility.FindPersistentMenu<SettingsMenu>();
    }
}