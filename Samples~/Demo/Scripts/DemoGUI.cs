using Slimer37.LoadingScreen;
using Slimer37.Pausing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Samples.Demo.Scripts
{
    public class DemoGUI : MonoBehaviour
    {
        private class FakeLoadOperation : ILoadOperation
        {
            public bool IsDone => _cancelled || Time.time > _startTime + _duration;
            public float PercentComplete => _cancelled ? 1f : Mathf.Clamp01((Time.time - _startTime) / _duration);

            private readonly float _duration;
            private readonly float _startTime;

            private bool _cancelled;

            public void Cancel() => _cancelled = true;

            public FakeLoadOperation(float duration)
            {
                _startTime = Time.time;
                _duration = duration;
                _cancelled = false;
            }
        }

        private string _durationString = "";
        private FakeLoadOperation _currentLoad;

        private Transform _sphere;

        private void Awake()
        {
            _sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
        }

        private void OnGUI()
        {
            if (Pause.IsPaused) return;

            GUILayout.BeginArea(new Rect(20, 20, 200, 200));

            GUILayout.Label($"Loading Screen Up: {LoadingScreen.IsLoading}");
            GUILayout.Label($"Paused: {Pause.IsPaused}");
            GUILayout.Label($"Time Scale: {Time.timeScale}");

            GUILayout.Space(10);

            if (!LoadingScreen.IsLoading)
            {
                if (GUILayout.Button("Test"))
                {
                    if (!float.TryParse(_durationString, out float duration))
                    {
                        Debug.LogWarning("Enter a valid duration in seconds.");
                        return;
                    }

                    GUI.FocusControl(null);

                    _currentLoad = new FakeLoadOperation(duration);
                    LoadingScreen.LoadWithLoadingScreen(_currentLoad);
                }

                GUILayout.BeginHorizontal();
                GUILayout.Label("Duration");
                _durationString = GUILayout.TextField(_durationString);
                GUILayout.EndHorizontal();
            }
            else
            {
                GUILayout.Label("Press space while loading screen is showing to instantly complete");
            }

            GUILayout.EndArea();
        }

        private void Update()
        {
            _sphere.position = Vector3.right * (Mathf.Sin(Time.time) * 2.5f);

            if (_currentLoad == null) return;

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _currentLoad.Cancel();
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _currentLoad.Cancel();
            }
#endif
        }
    }
}