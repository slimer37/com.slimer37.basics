using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Slimer37.Basics.SceneLoading
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private LoadingScreen _loadingScreen;

        private const string BaseSceneKey = "Base Scene";

        public static SceneLoader Current { get; private set; }

        public static event Action ExitingGameplayScene;
        public static event Action LoadedGameplayScene;

        [RuntimeInitializeOnLoadMethod]
        private static void Init()
        {
            GameObject prefab = Resources.Load<GameObject>("SceneLoader");

            GameObject instance = Instantiate(prefab);

            instance.name = "Loading Screen";

            DontDestroyOnLoad(instance);

            Current = instance.GetComponent<SceneLoader>();
        }

        /// <summary>
        /// Load a collection of scenes, optionally with the base gameplay scene.
        /// </summary>
        /// <param name="isGameplayScene">True if the base scene should load also.</param>
        /// <param name="sceneKeys">The scene key(s) to be loaded.</param>
        public void Load(bool isGameplayScene, params object[] sceneKeys) =>
            StartCoroutine(LoadScenes(isGameplayScene, sceneKeys));

        private IEnumerator LoadScenes(bool isGameplayScene, params object[] sceneKeys)
        {
            if (!isGameplayScene) ExitingGameplayScene?.Invoke();
            
            Time.timeScale = 1;

            // Wait for loading screen to show.
            yield return _loadingScreen.WaitToShow();

            if (isGameplayScene)
            {
                object[] copy = new object[sceneKeys.Length + 1];

                copy[0] = BaseSceneKey;

                sceneKeys.CopyTo(copy, 1);

                sceneKeys = copy;
            }

            var operations = new AsyncOperationHandle[sceneKeys.Length];

            for (int i = 0; i < sceneKeys.Length; i++)
            {
                object key = sceneKeys[i];
                LoadSceneMode mode = i > 0 ? LoadSceneMode.Additive : LoadSceneMode.Single;

                operations[i] = Addressables.LoadSceneAsync(key, mode);
            }

            _loadingScreen.Activate(operations);

            if (!isGameplayScene) yield break;

            // Wait for base scene and primary scene to be loaded in.
            yield return new WaitUntil(() => operations[0].IsDone && operations[1].IsDone);

            Scene primaryScene = ((SceneInstance)operations[1].Result).Scene;

            SceneManager.SetActiveScene(primaryScene);

            LoadedGameplayScene?.Invoke();
        }
    }
}