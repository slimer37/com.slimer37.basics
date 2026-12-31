using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.LoadingScreen
{
    internal class LoadingScreenSettings : ScriptableObject
    {
        public static LoadingScreenSettings Instance
        {
            get
            {
                if (s_loadedInstance) return s_loadedInstance;

                return s_loadedInstance = Resources.Load<LoadingScreenSettings>("Loading Screen Settings");
            }
        }

        [field: SerializeField] public VisualTreeAsset Document { get; private set; }
        [field: SerializeField] public PanelSettings Panel { get; private set; }
        [field: SerializeField] public float MinimumDuration { get; set; } = 0.25f;
        [field: SerializeField] public float OutTransitionDuration { get; set; } = 0.25f;
        [field: SerializeField] public string ProgressFormat { get; set; } = "{0:N0}%";

        private static LoadingScreenSettings s_loadedInstance;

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
        private const string SettingsAssetPath = "Assets/Resources/Loading Screen Settings.asset";
        private const string DefaultLoadingScreenDocumentPath = "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen.uxml";
        private const string DefaultLoadingScreenPanelPath = "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen Panel.asset";

        [InitializeOnLoadMethod]
        private static void CreateIfDoesntExist()
        {
            if (AssetDatabase.LoadAssetAtPath<LoadingScreenSettings>(SettingsAssetPath)) return;

            LoadingScreenSettings settingsObject = CreateInstance<LoadingScreenSettings>();
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsAssetPath));
            AssetDatabase.CreateAsset(settingsObject, SettingsAssetPath);
            AssetDatabase.SaveAssets();
        }

        private void Reset()
        {
            Document = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultLoadingScreenDocumentPath);
            Panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultLoadingScreenPanelPath);
        }
#endif
    }
}