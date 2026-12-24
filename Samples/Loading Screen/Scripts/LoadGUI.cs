using Slimer37.Basics.SceneLoading;
using UnityEngine;

public class LoadGUI : MonoBehaviour
{
    private class FakeLoadOperation : ILoadOperation
    {
        public bool IsDone => Time.time > _startTime + _duration;
        public float PercentComplete => Mathf.Clamp01((Time.time - _startTime) / _duration);

        private readonly float _duration;
        private readonly float _startTime;

        public FakeLoadOperation(float duration)
        {
            _startTime = Time.time;
            _duration = duration;
        }
    }

    private void OnGUI()
    {
        if (SceneLoader.Current.IsLoading) return;

        if (GUILayout.Button("Test"))
        {
            SceneLoader.Current.LoadWithLoadingScreen(new ILoadOperation[] { new FakeLoadOperation(5f) });
        }
    }
}