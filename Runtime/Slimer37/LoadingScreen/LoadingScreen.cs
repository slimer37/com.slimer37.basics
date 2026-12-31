using System;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Slimer37.LoadingScreen
{
    [AutoStaticsCleanup]
    public partial class LoadingScreen : MonoBehaviour
    {
        public bool IsLoading { get; private set; }

        public static LoadingScreen Current { get; private set; }

        public event Action OnShown;
        public event Action OnHidden;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            LoadingScreenSettings settings = LoadingScreenSettings.Instance;

            if (!settings.CheckValid()) return;

            GameObject loadingScreenHostObject = new("Loading Screen");

            DontDestroyOnLoad(loadingScreenHostObject);

            PanelRenderer renderer = loadingScreenHostObject.AddComponent<PanelRenderer>();

            renderer.visualTreeAsset = settings.Document;
            renderer.panelSettings = settings.Panel;

            Current = loadingScreenHostObject.AddComponent<LoadingScreen>();

            loadingScreenHostObject.AddComponent<LoadingScreenAnimator>();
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

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator ShowLoadingScreen(ILoadOperation[] loadOperations)
        {
            IsLoading = true;

            OnShown?.Invoke();

            Time.timeScale = 1;

            yield return GetComponent<LoadingScreenAnimator>().Show(loadOperations);

            OnHidden?.Invoke();

            IsLoading = false;
        }
    }
}