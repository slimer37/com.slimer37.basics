using System;
using UnityEngine;

namespace Slimer37.Settings
{
    public class PrefReceiver : MonoBehaviour
    {
        [SerializeField] private PrefTarget[] _prefTargets;

        void OnEnable()
        {
            foreach (PrefTarget prefTarget in _prefTargets)
            {
                PrefManager.SetCallbacks(prefTarget);
            }
        }

        void OnDisable()
        {
            foreach (PrefTarget prefTarget in _prefTargets)
            {
                PrefManager.RemoveCallbacks(prefTarget);
            }
        }

        void Awake()
        {
            foreach (PrefTarget prefTarget in _prefTargets)
            {
                prefTarget.NotifyCurrent();
            }
        }
    }
}
