using System;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

#if UNITY_ADDRESSABLES
using UnityEngine.AddressableAssets;
#endif

namespace Slimer37.Basics.SceneLoading
{
    [AutoStaticsCleanup]
    public partial class SceneLoader : MonoBehaviour
    {
        private LoadingScreen _loadingScreen;

        public bool IsLoading { get; private set; }

        public static SceneLoader Current { get; private set; }

        public event Action LoadingScreenShown;
        public event Action LoadingScreenHidden;

        [RuntimeInitializeOnLoadMethod]
        private static void Init()
        {
            SceneLoaderSettings settings = SceneLoaderSettings.Instance;

            bool settingsValid = true;

            if (!settings.LoadingScreenDocument)
            {
                Debug.LogError("No loading screen document specified.", settings);
                settingsValid = false;
            }

            if (!settings.LoadingScreenPanel)
            {
                Debug.LogError("No loading screen panel settings specified.", settings);
                settingsValid = false;
            }

            if (!settingsValid) return;

            GameObject loadingScreenHostObject = new("Loading Screen");

            DontDestroyOnLoad(loadingScreenHostObject);

            PanelRenderer renderer = loadingScreenHostObject.AddComponent<PanelRenderer>();

            renderer.visualTreeAsset = settings.LoadingScreenDocument;
            renderer.panelSettings = settings.LoadingScreenPanel;

            Current = loadingScreenHostObject.AddComponent<SceneLoader>();

            LoadingScreen loadingScreen = loadingScreenHostObject.AddComponent<LoadingScreen>();
            loadingScreen.FadeTime = settings.FadeTime;

            Current._loadingScreen = loadingScreen;
        }

#if UNITY_ADDRESSABLES
        public void LoadAddressableScenes(params object[] addressableSceneKeys)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(addressableSceneKeys,
                (key, mode) =>
                    new AsyncOperationHandleWrapper(Addressables.LoadSceneAsync(key, mode)));

            LoadWithLoadingScreen(loadOperations);
        }
#endif

        public void LoadScenesByIndices(params int[] sceneIndices)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(sceneIndices,
                (sceneIndex, mode) => new AsyncOperationWrapper(SceneManager.LoadSceneAsync(sceneIndex, mode)));

            LoadWithLoadingScreen(loadOperations);
        }

        public void LoadScenesByNames(params string[] sceneNames)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(sceneNames,
                (sceneName, mode) => new AsyncOperationWrapper(SceneManager.LoadSceneAsync(sceneName, mode)));

            LoadWithLoadingScreen(loadOperations);
        }

        private ILoadOperation[] GetLoadOperations<T>(T[] keys, Func<T, LoadSceneMode, ILoadOperation> loader)
        {
            var operations = new ILoadOperation[keys.Length];

            for (int i = 0; i < keys.Length; i++)
            {
                LoadSceneMode mode = i == 0 ? LoadSceneMode.Single : LoadSceneMode.Additive;

                operations[i] = loader(keys[i], mode);
            }

            return operations;
        }

        public void LoadWithLoadingScreen(ILoadOperation[] loadOperations)
        {
            if (IsLoading) throw new InvalidOperationException("Cannot start new load operations while loading screen is still showing.");

            StartCoroutine(ShowLoadingScreen(loadOperations));
        }

        private IEnumerator ShowLoadingScreen(ILoadOperation[] loadOperations)
        {
            IsLoading = true;

            LoadingScreenShown?.Invoke();

            Time.timeScale = 1;

            yield return _loadingScreen.Show(true);

            yield return _loadingScreen.DisplayProgress(loadOperations);
            yield return _loadingScreen.Show(false);

            LoadingScreenHidden?.Invoke();

            IsLoading = false;
        }
    }
}