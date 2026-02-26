using System;
using System.Collections.Generic;
using UnityEngine;

namespace Slimer37.Settings
{
    public static class PrefManager
    {
#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearCallbacks()
        {
            OnStringPrefChanged = null;
            OnIntPrefChanged = null;
            OnFloatPrefChanged = null;
        }
#endif

        public delegate void PrefCallback<T>(string pref, T value);

        public static event PrefCallback<string> OnStringPrefChanged;
        public static event PrefCallback<int> OnIntPrefChanged;
        public static event PrefCallback<int> OnIntPrefChangedDelayed;
        public static event PrefCallback<float> OnFloatPrefChanged;
        public static event PrefCallback<float> OnFloatPrefChangedDelayed;

        public delegate object SettingProcessor(in object value, out string representation);
        public static readonly Dictionary<string, SettingProcessor> CustomProcessors = new();

        public static void SetString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            OnStringPrefChanged?.Invoke(key, value);
        }

        public static void SetInt(string key, int value, bool delayed = false)
        {
            PlayerPrefs.SetInt(key, value);

            if (delayed)
            {
                OnIntPrefChangedDelayed?.Invoke(key, value);
            }

            OnIntPrefChanged?.Invoke(key, value);
        }

        public static void SetFloat(string key, float value, bool delayed = false)
        {
            PlayerPrefs.SetFloat(key, value);

            if (delayed)
            {
                OnFloatPrefChangedDelayed?.Invoke(key, value);
            }

            OnFloatPrefChanged?.Invoke(key, value);
        }

        public static void SetCallbacks(IPrefListener listener)
        {
            OnStringPrefChanged += listener.OnStringPrefChanged;
            OnIntPrefChanged += listener.OnIntPrefChanged;
            OnFloatPrefChanged += listener.OnFloatPrefChanged;
        }

        public static void RemoveCallbacks(IPrefListener listener)
        {
            OnStringPrefChanged -= listener.OnStringPrefChanged;
            OnIntPrefChanged -= listener.OnIntPrefChanged;
            OnFloatPrefChanged -= listener.OnFloatPrefChanged;
        }
    }

    public interface IPrefListener
    {
        public void OnStringPrefChanged(string key, string value);
        public void OnIntPrefChanged(string key, int value);
        public void OnFloatPrefChanged(string key, float value);
    }
}