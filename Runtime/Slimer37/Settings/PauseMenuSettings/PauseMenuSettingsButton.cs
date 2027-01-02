using Slimer37.Pausing;
using Slimer37.Settings.Menu;
using Slimer37.UI;
using UnityEngine.Scripting;

namespace Slimer37.Settings.PauseMenuSettings
{
    [Preserve]
    public class PauseMenuSettingsButton : IPauseMenuItem
    {
        private SettingsMenu _menu;

        public string Label => "Settings";

        public PauseMenuSettingsButton()
        {
            PersistentMenuUtility.FindPersistentMenu<SettingsMenu>().Close();
        }

        public void OnClick(MenuStack pauseMenuStack)
        {
            PersistentMenuUtility.FindPersistentMenu<SettingsMenu>().Open(pauseMenuStack);
        }
    }
}