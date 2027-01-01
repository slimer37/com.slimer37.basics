using UnityEngine;

namespace Slimer37.Pausing
{
    internal class ApplicationPauseHandler : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Create()
        {
            GameObject obj = new("Application Pause Handler");

            obj.AddComponent<ApplicationPauseHandler>();

            DontDestroyOnLoad(obj);
        }

        private void OnApplicationPause(bool pause)
        {
            Pause.IsPaused = pause;
        }
    }
}