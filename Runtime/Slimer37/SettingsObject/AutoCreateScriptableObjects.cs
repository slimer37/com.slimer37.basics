#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace Slimer37.SettingsObject
{
    public static class AutoCreateScriptableObjects
    {
        private const string ResourceDirectory = "Assets/Resources/";

        [MenuItem("Assets/Slimer37/Recreate Settings Objects", false, 212)]
        [InitializeOnLoadMethod]
        private static void AutoCreateAll()
        {
            Directory.CreateDirectory(Path.Combine(ResourceDirectory, CreateResourceAttribute.ResourceSubdirectory));

            foreach (Type scriptableObjectType in TypeCache.GetTypesDerivedFrom(typeof(ScriptableSingleton<>)))
            {
                CreateIfDoesntExist(scriptableObjectType);
            }
        }

        private static void CreateIfDoesntExist(Type type)
        {
            CreateResourceAttribute attribute = type.GetCustomAttribute<CreateResourceAttribute>();

            if (attribute == null)
            {
                Debug.LogError($"{type.Name} requires {nameof(CreateResourceAttribute)}.");
                return;
            }

            string resourcesLocation = attribute.GetResourceLocation();

            if (Resources.Load(resourcesLocation, type)) return;

            string defaultAssetPath = Path.Combine(ResourceDirectory, resourcesLocation) + ".asset";

            ScriptableObject newObject = ScriptableObject.CreateInstance(type);

            AssetDatabase.CreateAsset(newObject, defaultAssetPath);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif