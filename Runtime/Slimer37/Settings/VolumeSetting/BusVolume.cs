using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace Slimer37.Settings.VolumeSetting
{
    public class BusVolume : MonoBehaviour
    {
        private EventReference _soundUpdateEvent;
        private string _volumePrefKey;

        private Bus _bus;

        public void Initialize(string busPath, string volumePrefKey, EventReference updateSfx, float defaultVolume = 1f)
        {
            _volumePrefKey = volumePrefKey;
            
            _bus = RuntimeManager.GetBus(busPath);
            _bus.setVolume(PlayerPrefs.GetFloat(volumePrefKey, defaultVolume));

            PrefManager.OnFloatPrefChanged += OnFloatPrefChanged;
            PrefManager.OnFloatPrefChangedDelayed += PlaySfx;

            _soundUpdateEvent = updateSfx;
        }

        private void PlaySfx(string pref, float value)
        {
            if (pref != _volumePrefKey) return;

            if (_soundUpdateEvent.IsNull) return;

            RuntimeManager.PlayOneShot(_soundUpdateEvent);
        }

        void OnFloatPrefChanged(string pref, float value)
        {
            if (pref != _volumePrefKey) return;

            _bus.setVolume(value);
        }
    }
}
