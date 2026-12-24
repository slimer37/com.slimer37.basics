using UnityEngine;

#if UNITY_ADDRESSABLES
using UnityEngine.ResourceManagement.AsyncOperations;
#endif

namespace Slimer37.Basics.SceneLoading
{
    public interface ILoadOperation
    {
        bool IsDone { get; }
        float PercentComplete { get; }
    }

    public partial class SceneLoader
    {
#if UNITY_ADDRESSABLES
        private class AsyncOperationHandleWrapper : ILoadOperation
        {
            private readonly AsyncOperationHandle _handle;

            public AsyncOperationHandleWrapper(AsyncOperationHandle handle)
            {
                _handle = handle;
            }

            public bool IsDone => _handle.IsDone;
            public float PercentComplete => _handle.PercentComplete;
        }
#endif

        private class AsyncOperationWrapper : ILoadOperation
        {
            private readonly AsyncOperation _op;

            public AsyncOperationWrapper(AsyncOperation op)
            {
                _op = op;
            }

            public bool IsDone => _op.isDone;
            public float PercentComplete => Mathf.Clamp01(_op.progress / 0.9f);
        }
    }
}