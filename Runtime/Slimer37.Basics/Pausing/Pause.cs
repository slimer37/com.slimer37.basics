using System;
using Slimer37.Basics.UIToolkitUtility;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

#if FMOD_UNITY
using FMODUnity;
#endif

namespace Slimer37.Basics.Pausing
{
    public class Pause : MonoBehaviour
    {
        [SerializeField] private PauseMenu PauseMenu;
        [SerializeField] private InputAction _pauseAction;

        public static event Action<bool> Paused;

        private bool _cursorVisible;
        private CursorLockMode _cursorLockState;

        private bool _pausedByDefocus;

        public static bool IsPaused { get; private set; }

        private static Pause s_instance;

        private void Awake()
        {
            s_instance = this;

            IsPaused = false;

            SceneManager.sceneLoaded += ResetOnSceneLoad;
        }

        private void PauseEvents(bool paused)
        {
#if FMOD_UNITY
            if (RuntimeManager.StudioSystem.getBus("bus:/Gameplay", out FMOD.Studio.Bus bus) == FMOD.RESULT.OK)
            {
                bus.setPaused(paused);
            }
#endif
        }

        private void ResetOnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;

            PauseEvents(false);
        }

        private void Start()
        {
            PauseMenu.SetVisible(false);
            PauseMenu.ResumeClicked += () => SetPaused(false);
        }

        private void OnExit(InputAction.CallbackContext obj)
        {
            if (PauseMenu.CloseMenuOrSubMenu())
            {
                SetPaused(!IsPaused);
            }
        }

        public static void SetEnabled(bool enable) => s_instance.enabled = enable;

        private void OnEnable()
        {
            _pauseAction.performed += OnExit;
            _pauseAction.Enable();
        }

        private void OnDisable()
        {
            _pauseAction.performed -= OnExit;
            _pauseAction.Disable();
        }

        private void OnApplicationPause(bool pause)
        {
            SetPaused(pause, true);
        }

        private void SetPaused(bool pause, bool applicationPause = false)
        {
            var validPause = IsPaused != pause;

            if (validPause && applicationPause)
            {
                validPause &= !pause && !_pausedByDefocus;

                _pausedByDefocus = pause;
            }

            if (validPause)
            {
                IsPaused = pause;
                PauseMenu.SetVisible(pause);

                Time.timeScale = pause ? 0 : 1;

                if (pause)
                {
                    RecordCursor();
                }
                else
                {
                    SetCursor();
                }

                Paused?.Invoke(pause);
            }

            // Always call including when pause state does not change;
            // Counteracts auto-unpause when game is re-focused
            PauseEvents(IsPaused);
        }

        private void RecordCursor()
        {
            _cursorVisible = Cursor.visible;
            _cursorLockState = Cursor.lockState;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private void SetCursor()
        {
            Cursor.visible = _cursorVisible;
            Cursor.lockState = _cursorLockState;
        }
    }
}