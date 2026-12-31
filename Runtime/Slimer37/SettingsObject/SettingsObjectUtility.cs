using System.IO;
using UnityEditor;
using UnityEngine;

namespace Slimer37.SettingsObject
{
    public class SettingsObjectUtility
    {
        public static TObject GetOrCreate<TObject>(string assetPath) where TObject : ScriptableObject
        {
            TObject obj = AssetDatabase.LoadAssetAtPath<TObject>(assetPath);

            if (obj) return obj;

            obj = ScriptableObject.CreateInstance<TObject>();

            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));
            AssetDatabase.CreateAsset(obj, assetPath);
            AssetDatabase.SaveAssets();

            return AssetDatabase.LoadAssetAtPath<TObject>(assetPath);
        }
    }
}