using System;
using System.Reflection;
using UnityEngine;

namespace Slimer37.SettingsObject
{
    public class AutoCreateResourceAttribute : Attribute
    {
        private readonly string _resourceName;

        public string GetAssetPath() => $"Assets/Resources/{_resourceName}.asset";
        public string GetResourcesPath() => _resourceName;

        public AutoCreateResourceAttribute(string resourceName)
        {
            _resourceName = resourceName;
        }
    }

    public abstract class AutoScriptableObject<TSelf> : ScriptableObject where TSelf : AutoScriptableObject<TSelf>
    {
        private static TSelf s_loadedInstance;

        public static TSelf Instance
        {
            get
            {
                if (s_loadedInstance) return s_loadedInstance;

                return s_loadedInstance =
                    Resources.Load<TSelf>(typeof(TSelf).GetCustomAttribute<AutoCreateResourceAttribute>().GetResourcesPath());
            }
        }
    }
}