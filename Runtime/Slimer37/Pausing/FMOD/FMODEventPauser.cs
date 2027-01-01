#if FMOD_UNITY
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;

namespace Slimer37.Pausing.FMOD
{
    public static class FMODEventPauser
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            Pause.Paused += OnPause;

            SceneManager.sceneLoaded += ResetOnSceneLoad;
        }

        private static void ResetOnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single) OnPause(false);
        }

        private static void OnPause(bool paused)
        {
            if (RuntimeManager.StudioSystem.getBus("bus:/Gameplay", out FMOD.Studio.Bus bus) == FMOD.RESULT.OK)
            {
                bus.setPaused(paused);
            }
        }
    }
}
#endif
