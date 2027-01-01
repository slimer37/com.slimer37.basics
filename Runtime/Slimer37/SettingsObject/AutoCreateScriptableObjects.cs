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
        private const string MainResourcePath = "Assets/Resources/" + MainSettingsObject.MainResourcePath + ".asset";

        [MenuItem("Assets/Slimer37/Recreate Settings Objects", false, 212)]
        [InitializeOnLoadMethod]
        private static void AutoCreateAll()
        {
            MainSettingsObject obj = AssetDatabase.LoadAssetAtPath<MainSettingsObject>(MainResourcePath);

            if (!obj)
            {
                obj = ScriptableObject.CreateInstance<MainSettingsObject>();
                Directory.CreateDirectory(Path.GetDirectoryName(MainResourcePath));
                AssetDatabase.CreateAsset(obj, MainResourcePath);
            }

            foreach (Type scriptableObjectType in TypeCache.GetTypesDerivedFrom(typeof(ScriptableSingleton<>)))
            {
                CreateIfDoesntExist(scriptableObjectType, obj);
            }
        }

        private static void CreateIfDoesntExist(Type type, MainSettingsObject mainObject)
        {
            CreateResourceAttribute attribute = type.GetCustomAttribute<CreateResourceAttribute>();

            if (attribute == null)
            {
                Debug.LogError($"{type.Name} requires {nameof(CreateResourceAttribute)}.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath(MainResourcePath, type)) return;

            ScriptableObject newObject = ScriptableObject.CreateInstance(type);
            newObject.name = attribute.GetResourceName();
            
            AssetDatabase.AddObjectToAsset(newObject, mainObject);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(MainResourcePath);
        }
    }
}
#endif