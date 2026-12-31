using System;
using FMODUnity;
using UnityEngine;

namespace Slimer37.Settings.VolumeSetting
{
    [CreateAssetMenu(fileName = "Bus Volume Relay", menuName = "Game/Bus Volume Relay", order = 0)]
    public class BusVolumeRelay : ScriptableObject
    {
        [Serializable]
        private class BusVolumePair
        {
            [SerializeField] string key;
            [SerializeField] string bus = "bus:/";
            [SerializeField] EventReference updateSfx;
            [SerializeField] float defaultVolume = 1f;

            public void ApplyTo(BusVolume v)
            {
                v.Initialize(bus, key, updateSfx, defaultVolume);
            }
        }

        [SerializeField] private BusVolumePair[] _volumePairs;

        private void CreateRelay()
        {
            GameObject relay = new("Bus Volume Relay");
            
            DontDestroyOnLoad(relay);

            foreach (BusVolumePair busVolumePair in _volumePairs)
            {
                BusVolume busVolume = relay.AddComponent<BusVolume>();
                busVolumePair.ApplyTo(busVolume);
            }
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Resources.Load<BusVolumeRelay>("Bus Volume Relay").CreateRelay();
        }
    }
}