using Slimer37.SettingsObject;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Slimer37.LoadingScreen
{
    [CreateResource("Loading Screen Config")]
    internal class LoadingScreenConfig : SettingsObject.ScriptableSingleton<LoadingScreenConfig>
    {
        [field: SerializeField] public VisualTreeAsset Document { get; private set; }
        [field: SerializeField] public PanelSettings Panel { get; private set; }
        [field: SerializeField] public float MinimumDuration { get; set; } = 0.25f;
        [field: SerializeField] public float OutTransitionDuration { get; set; } = 0.25f;
        [field: SerializeField] public string ProgressFormat { get; set; } = "{0:N0}%";

        private bool Require(Object value, string label)
        {
            if (value) return true;

            Debug.LogError($"{label} is not assigned.", this);

            return false;
        }

        public bool CheckValid()
        {
            return Require(Document, nameof(Document)) &
                   Require(Panel, nameof(Panel));
        }

#if UNITY_EDITOR
        private const string DefaultLoadingScreenDocumentPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen.uxml";
        private const string DefaultLoadingScreenPanelPath =
            "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen Panel.asset";

        private void Reset()
        {
            Document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultLoadingScreenDocumentPath);
            Panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultLoadingScreenPanelPath);
            AssetDatabase.SaveAssetIfDirty(this);
        }
#endif
    }
}