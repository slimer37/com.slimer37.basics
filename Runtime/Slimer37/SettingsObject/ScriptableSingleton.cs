using System;
using System.Reflection;
using UnityEngine;

namespace Slimer37.SettingsObject
{
    public class CreateResourceAttribute : Attribute
    {
        private readonly string _resourceName;

        public string GetAssetPath() => $"Assets/Resources/{_resourceName}.asset";
        public string GetResourcesPath() => _resourceName;

        public CreateResourceAttribute(string resourceName)
        {
            _resourceName = resourceName;
        }
    }

    public abstract class ScriptableSingleton<TSelf> : ScriptableObject where TSelf : ScriptableSingleton<TSelf>
    {
        private static TSelf s_loadedInstance;

        public static TSelf Instance
        {
            get
            {
                if (s_loadedInstance) return s_loadedInstance;

                return s_loadedInstance =
                    Resources.Load<TSelf>(typeof(TSelf).GetCustomAttribute<CreateResourceAttribute>().GetResourcesPath());
            }
        }
    }
}