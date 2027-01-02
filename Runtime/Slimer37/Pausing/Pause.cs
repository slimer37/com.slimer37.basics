using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slimer37.Pausing
{
    public static class Pause
    {
        public static event Action<bool> Paused;

        private static bool s_isPaused;
        private static bool s_canPause;

        public static bool IsPaused
        {
            get => s_isPaused;
            set => SetPaused(value);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            Paused = null;
            s_isPaused = false;
            s_canPause = true;
            
            SceneManager.sceneLoaded -= OnSceneLoad;
            SceneManager.sceneLoaded += OnSceneLoad;
        }

        private static void OnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            if (PauseConfig.Instance.FreezeTime && mode == LoadSceneMode.Single) Time.timeScale = 1f;
        }

        public static void SetEnabled(bool enable) => s_canPause = enable;

        private static void SetPaused(bool pause)
        {
            if (s_isPaused == pause) return;

            if (pause && !s_canPause) return;

            s_isPaused = pause;

            if (PauseConfig.Instance.FreezeTime) Time.timeScale = pause ? 0 : 1;

            Paused?.Invoke(pause);
        }
    }
}