using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

namespace Slimer37.Basics.SceneLoading
{
    internal class SceneLoaderSettings : ScriptableObject
    {
        public static SceneLoaderSettings Instance
        {
            get
            {
                if (s_loadedInstance) return s_loadedInstance;

                return s_loadedInstance = Resources.Load<SceneLoaderSettings>("Loading Screen Settings");
            }
        }

        [field: SerializeField] public VisualTreeAsset LoadingScreenDocument { get; private set; }
        [field: SerializeField] public PanelSettings LoadingScreenPanel { get; private set; }
        [field: SerializeField] public float MinimumDuration { get; set; } = 0.25f;
        [field: SerializeField] public float OutTransitionDuration { get; set; } = 0.25f;
        [field: SerializeField] public string ProgressFormat { get; set; } = "{0:N0}%";

        private static SceneLoaderSettings s_loadedInstance;

        private bool Require(Object value, string label)
        {
            if (value) return true;

            Debug.LogError($"{label} is not assigned.", this);

            return false;
        }

        public bool CheckValid()
        {
            return Require(LoadingScreenDocument, nameof(LoadingScreenDocument)) &
                   Require(LoadingScreenPanel, nameof(LoadingScreenPanel));
        }

#if UNITY_EDITOR
        private const string SettingsAssetPath = "Assets/Resources/Loading Screen Settings.asset";
        private const string DefaultLoadingScreenDocumentPath = "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen.uxml";
        private const string DefaultLoadingScreenPanelPath = "Packages/com.slimer37.basics/Runtime/UI/Default Loading Screen Panel.asset";

        [InitializeOnLoadMethod]
        private static void CreateIfDoesntExist()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneLoaderSettings>(SettingsAssetPath)) return;

            SceneLoaderSettings settingsObject = CreateInstance<SceneLoaderSettings>();
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsAssetPath));
            AssetDatabase.CreateAsset(settingsObject, SettingsAssetPath);
            AssetDatabase.SaveAssets();
        }

        private void Reset()
        {
            LoadingScreenDocument = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DefaultLoadingScreenDocumentPath);
            LoadingScreenPanel = AssetDatabase.LoadAssetAtPath<PanelSettings>(DefaultLoadingScreenPanelPath);
        }
#endif
    }
}