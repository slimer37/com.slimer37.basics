using System.Linq;
using Slimer37.SettingsObject;
using Slimer37.UI;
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
    public class PauseConfig : SettingsObject.ScriptableSingleton<PauseConfig>, IPanelRendererSettings
    {
        [field: SerializeField] public bool FreezeTime { get; private set; } = true;
#if ENABLE_INPUT_SYSTEM
        [SerializeField] private InputActionProperty _pauseAction;
        [SerializeField, InputControl] private string _editorPauseControl;
#elif ENABLE_LEGACY_INPUT_MANAGER
        [SerializeField] public string PauseInputButtonName { get; private set; } = "Cancel";
#endif

        [field: Header("Panel Renderer")]
        [field: SerializeField] public VisualTreeAsset Document { get; private set; }
        [field: SerializeField] public int SortingOrder { get; private set; }
        [field: SerializeField] public PanelSettings PanelSettings { get; private set; }

        public InputAction PauseAction => _pauseAction.action;

#if ENABLE_INPUT_SYSTEM
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init() => Instance.SetupInput();

        private void SetupInput()
        {
            if (Application.isEditor)
            {
                if (_pauseAction.action == null || string.IsNullOrEmpty(_editorPauseControl)) return;

                _pauseAction.action.ApplyBindingOverride(_editorPauseControl);
            }

            _pauseAction.action?.Enable();
        }
#endif

#if UNITY_EDITOR
        private const string DefaultDocumentPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Pause Menu.uxml";
        private const string DefaultPanelSettingsPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Panel.asset";

        private void Reset()
        {
#if ENABLE_INPUT_SYSTEM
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
#endif

            Document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultDocumentPath);
            PanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultPanelSettingsPath);

            AssetDatabase.SaveAssetIfDirty(this);
        }
#endif
    }
}