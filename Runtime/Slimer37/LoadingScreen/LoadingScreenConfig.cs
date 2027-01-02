using Slimer37.SettingsObject;
using Slimer37.UI;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Slimer37.LoadingScreen
{
    [CreateResource("Loading Screen Config")]
    internal class LoadingScreenConfig : SettingsObject.ScriptableSingleton<LoadingScreenConfig>, IPanelRendererSettings
    {
        [field: SerializeField] public float MinimumDuration { get; private set; } = 0.25f;
        [field: SerializeField] public float OutTransitionDuration { get; private set; } = 0.25f;
        [field: SerializeField] public string ProgressFormat { get; private set; } = "{0:N0}%";

        [field: Header("Panel Renderer")]
        [field: SerializeField] public VisualTreeAsset Document { get; private set; }
        [field: SerializeField] public int SortingOrder { get; private set; } = 100;
        [field: SerializeField] public PanelSettings PanelSettings { get; private set; }

#if UNITY_EDITOR
        private const string DefaultDocumentPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen.uxml";
        private const string DefaultPanelSettingsPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Panel.asset";

        private void Reset()
        {
            Document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultDocumentPath);
            PanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultPanelSettingsPath);
            AssetDatabase.SaveAssetIfDirty(this);
        }
#endif
    }
}