using Slimer37.LoadingScreen;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LoadGUI : MonoBehaviour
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

    private void OnGUI()
    {
        if (LoadingScreen.Current.IsLoading) return;

        GUILayout.BeginArea(new Rect(20, 20, 200, 200));

        if (GUILayout.Button("Test"))
        {
            if (!float.TryParse(_durationString, out float duration))
            {
                Debug.LogWarning("Enter a valid duration in seconds.");
                return;
            }

            GUI.FocusControl(null);

            _currentLoad = new FakeLoadOperation(duration);
            LoadingScreen.Current.LoadWithLoadingScreen(new ILoadOperation[] { _currentLoad });
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label("Duration");
        _durationString = GUILayout.TextField(_durationString);
        GUILayout.EndHorizontal();

        GUILayout.Label("Press space while loading screen is showing to instantly complete");

        GUILayout.EndArea();
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _currentLoad.Cancel();
        }
#elif ENABLE_INPUT_SYSTEM
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _currentLoad.Cancel();
        }
#endif
    }
}