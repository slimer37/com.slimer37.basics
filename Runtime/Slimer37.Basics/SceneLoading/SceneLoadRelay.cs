#if UNITY_ADDRESSABLES
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Slimer37.Basics.SceneLoading
{
    internal class SceneLoadRelay : MonoBehaviour
    {
        [SerializeField] private bool _withBase;
        [SerializeField] private SceneAssetReference[] _scenes;

        public void Load()
        {
            SceneLoader.Current.LoadAddressableScenes(_withBase, _scenes);
        }

        [System.Serializable]
        private class SceneAssetReference : AssetReference {

            public SceneAssetReference(string guid) : base(guid) {}

            public override bool ValidateAsset(string path) {
                return path.EndsWith(".unity");
            }
        }
    }
}
#endif