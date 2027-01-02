using System;
using System.Collections;
using Slimer37.UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Slimer37.LoadingScreen
{
    [AutoStaticsCleanup]
    public static partial class LoadingScreen
    {
        public static bool IsLoading { get; private set; }
        public static PanelRenderer Panel { get; private set; }

        public static event Action OnShown;
        public static event Action OnHidden;

        private static LoadingScreenAnimator s_loadingScreenAnimator;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            s_loadingScreenAnimator = PersistentMenuUtility.CreatePersistentMenuObject<LoadingScreenAnimator>(
                "Loading Screen",
                LoadingScreenConfig.Instance);

            Panel = s_loadingScreenAnimator.GetComponent<PanelRenderer>();
        }

#if UNITY_ADDRESSABLES
        public static void LoadAddressableScenes(params object[] addressableSceneKeys)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(addressableSceneKeys,
                (key, mode) =>
                    new AsyncOperationHandleWrapper(Addressables.LoadSceneAsync(key, mode)));

            LoadWithLoadingScreen(loadOperations);
        }
#endif

        public static void LoadScenesByIndices(params int[] sceneIndices)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(sceneIndices,
                (sceneIndex, mode) => new AsyncOperationWrapper(SceneManager.LoadSceneAsync(sceneIndex, mode)));

            LoadWithLoadingScreen(loadOperations);
        }

        public static void LoadScenesByNames(params string[] sceneNames)
        {
            ILoadOperation[] loadOperations = GetLoadOperations(sceneNames,
                (sceneName, mode) => new AsyncOperationWrapper(SceneManager.LoadSceneAsync(sceneName, mode)));

            LoadWithLoadingScreen(loadOperations);
        }

        private static ILoadOperation[] GetLoadOperations<T>(T[] keys, Func<T, LoadSceneMode, ILoadOperation> loader)
        {
            var operations = new ILoadOperation[keys.Length];

            for (int i = 0; i < keys.Length; i++)
            {
                LoadSceneMode mode = i == 0 ? LoadSceneMode.Single : LoadSceneMode.Additive;

                operations[i] = loader(keys[i], mode);
            }

            return operations;
        }

        public static void LoadWithLoadingScreen(params ILoadOperation[] loadOperations)
        {
            if (IsLoading)
                throw new InvalidOperationException(
                    "Cannot start new load operations while loading screen is still showing.");

            s_loadingScreenAnimator.StartCoroutine(ShowLoadingScreen(loadOperations));
        }

        private static IEnumerator ShowLoadingScreen(ILoadOperation[] loadOperations)
        {
            IsLoading = true;

            OnShown?.Invoke();

            yield return s_loadingScreenAnimator.Show(loadOperations);

            OnHidden?.Invoke();

            IsLoading = false;
        }
    }
}