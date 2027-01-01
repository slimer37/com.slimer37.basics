using System.Linq;
using Slimer37.SettingsObject;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Slimer37.Pausing
{
    [CreateResource("Pause Menu Config")]
    public class PauseConfig : SettingsObject.ScriptableSingleton<PauseConfig>
    {
        [SerializeField] private VisualTreeAsset _document;
        [SerializeField] private PanelSettings _panelSettings;
        [SerializeField] private InputActionProperty _pauseAction;
        [SerializeField, InputControl] private string _editorPauseControl;

        public VisualTreeAsset Document => _document;
        public PanelSettings PanelSettings => _panelSettings;
        public InputAction PauseAction => _pauseAction.action;

        private void OverridePauseButton()
        {
            _pauseAction.action.ApplyBindingOverride(new InputBinding(_editorPauseControl));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            if (Application.isEditor)
            {
                Instance.OverridePauseButton();
            }

            Instance.PauseAction.Enable();
        }

#if UNITY_EDITOR
        private const string DefaultDocumentPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Pause Menu.uxml";
        private const string DefaultPanelSettingsPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Pause Menu Panel.asset";

        private void Reset()
        {
            if (InputSystem.actions)
            {
                string path = AssetDatabase.GetAssetPath(InputSystem.actions);

                InputActionReference defaultPauseAction = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<InputActionReference>()
                    .FirstOrDefault(r => r.name == "UI/Cancel");

                if (defaultPauseAction != null)
                {
                    _pauseAction = new InputActionProperty(defaultPauseAction);
                }
            }

            _editorPauseControl = "<Keyboard>/backquote";

            _document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultDocumentPath);
            _panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultPanelSettingsPath);

            AssetDatabase.SaveAssetIfDirty(this);
        }
#endif
    }
}