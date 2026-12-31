#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace Slimer37.SettingsObject
{
    public class AutoCreateScriptableObjects
    {
        [MenuItem("Assets/Slimer37/Recreate Settings Objects", false, 212)]
        [InitializeOnLoadMethod]
        private static void AutoCreateAll()
        {
            foreach (Type scriptableObjectType in TypeCache.GetTypesDerivedFrom(typeof(AutoScriptableObject<>)))
            {
                CreateIfDoesntExist(scriptableObjectType);
            }
        }

        private static void CreateIfDoesntExist(Type type)
        {
            AutoCreateResourceAttribute attribute = type.GetCustomAttribute<AutoCreateResourceAttribute>();

            if (attribute == null)
            {
                Debug.LogError($"{type.Name} requires an {nameof(AutoCreateResourceAttribute)}.");
                return;
            }

            string assetPath = attribute.GetAssetPath();

            if (AssetDatabase.LoadAssetAtPath(assetPath, type)) return;

            ScriptableObject newObject = ScriptableObject.CreateInstance(type);
            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));
            AssetDatabase.CreateAsset(newObject, assetPath);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif