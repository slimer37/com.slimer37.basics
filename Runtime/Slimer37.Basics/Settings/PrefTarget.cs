using System;
using UnityEngine;
using UnityEngine.Events;

namespace Slimer37.Settings
{
    [Serializable]
    public class PrefTarget : IPrefListener
    {
        public enum PrefType
        {
            String,
            Int,
            Float,
            Bool
        }

        [SerializeField] private PrefType _type;
        [SerializeField] private string _key;
        
        [SerializeField] private string _defaultString;
        [SerializeField] private UnityEvent<string> _stringChange;

        [SerializeField] private int _defaultInt;
        [SerializeField] private UnityEvent<int> _intChange;

        [SerializeField] private bool _defaultBool;
        [SerializeField] private UnityEvent<bool> _boolChange;

        [SerializeField] private float _defaultFloat;
        [SerializeField] private UnityEvent<float> _floatChange;

        private bool GetBool() => PlayerPrefs.GetInt(_key, _defaultBool ? 1 : 0) > 0;

        /// <summary>
        /// Notifies listeners of the current value of this pref.
        /// </summary>
        public void NotifyCurrent()
        {
            switch (_type)
            {
                case PrefType.String:
                    _stringChange?.Invoke(PlayerPrefs.GetString(_key, _defaultString));
                    break;
                case PrefType.Int:
                    _intChange?.Invoke(PlayerPrefs.GetInt(_key, _defaultInt));
                    _boolChange?.Invoke(GetBool());
                    break;
                case PrefType.Float:
                    _floatChange?.Invoke(PlayerPrefs.GetFloat(_key, _defaultFloat));
                    break;
                case PrefType.Bool:
                    _boolChange?.Invoke(GetBool());
                    break;
            }
        }

        public void OnStringPrefChanged(string key, string value)
        {
            if (_type != PrefType.String || _key != key) return;
            _stringChange?.Invoke(value);
        }

        public void OnIntPrefChanged(string key, int value)
        {
            if (_key != key) return;
            
            switch (_type)
            {
                case PrefType.Int:
                    _intChange?.Invoke(value);
                    break;
                case PrefType.Bool:
                    _boolChange?.Invoke(GetBool());
                    break;
            }
        }

        public void OnFloatPrefChanged(string key, float value)
        {
            if (_type != PrefType.Float || _key != key) return;
            _floatChange?.Invoke(value);
        }
    }
}