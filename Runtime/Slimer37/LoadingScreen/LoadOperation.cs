using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Slimer37.LoadingScreen
{
    public interface ILoadOperation
    {
        bool IsDone { get; }
        float PercentComplete { get; }
    }

    public static partial class LoadingScreen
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