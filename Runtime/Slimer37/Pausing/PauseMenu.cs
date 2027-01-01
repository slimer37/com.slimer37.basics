using System;
using Slimer37.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

namespace Slimer37.Pausing
{
    internal class PauseMenu : PanelConsumer
    {
        [Serializable]
        private class SubMenu
        {
            public string Label;
            public PanelRenderer Renderer;
        }

        [Serializable]
        private struct ExtraButton
        {
            public string Label;
            public UnityEvent Click;
        }

        [SerializeField] private SubMenu[] _subMenus;
        [SerializeField] private ExtraButton[] _extraButtons;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Create()
        {
            GameObject obj = new("Pause Menu");

            PanelRenderer rend = obj.AddComponent<PanelRenderer>();
            rend.visualTreeAsset = PauseConfig.Instance.Document;
            rend.panelSettings = PauseConfig.Instance.PanelSettings;

            obj.AddComponent<PauseMenu>();

            DontDestroyOnLoad(obj);
        }

        private bool _cursorVisible;
        private CursorLockMode _cursorLockState;

        private SubMenu _activeSubMenu;

        protected override void OnEnable()
        {
            base.OnEnable();
            Pause.Paused += OnPause;
            PauseConfig.Instance.PauseAction.performed += OnPauseAction;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Pause.Paused -= OnPause;
            PauseConfig.Instance.PauseAction.performed -= OnPauseAction;
        }

        private void OnPauseAction(InputAction.CallbackContext ctx)
        {
            if (Pause.IsPaused)
            {
                if (CloseMenuOrSubMenu())
                {
                    Pause.IsPaused = false;
                }
            }
            else
            {
                Pause.IsPaused = true;
            }
        }

        private void OnPause(bool paused)
        {
            this.SetVisible(paused);

            if (paused) FreeCursor();
            else RestoreCursor();
        }

        private bool CloseMenuOrSubMenu()
        {
            if (_activeSubMenu != null && _activeSubMenu.Renderer.enabled)
            {
                _activeSubMenu.Renderer.enabled = false;
                _activeSubMenu = null;

                return false;
            }

            return true;
        }

        private void Resume()
        {
            Pause.IsPaused = false;
        }

        protected override void SetupUI(VisualElement root)
        {
            VisualElement buttonContainer = root.Q("button-container");

            // foreach (SubMenu subMenu in _subMenus)
            // {
            //     Button menuButton = new() { text = subMenu.Label };
            //     
            //     menuButton.AddToClassList("menu-button");
            //
            //     menuButton.clicked += () =>
            //     {
            //         subMenu.Renderer.enabled = true;
            //         _activeSubMenu = subMenu;
            //     };
            //     
            //     buttonContainer.Add(menuButton);
            // }
            //
            // foreach (ExtraButton extraButton in _extraButtons)
            // {
            //     Button menuButton = new() { text = extraButton.Label };
            //     
            //     menuButton.AddToClassList("menu-button");
            //
            //     menuButton.clicked += () => extraButton.Click?.Invoke();
            //     
            //     buttonContainer.Add(menuButton);
            // }

            Button resumeButton = new() { text = "Resume" };

            resumeButton.AddToClassList("resume-button");

            resumeButton.clicked += Resume;

            buttonContainer.Add(resumeButton);

            root.visible = false;
        }

        private void FreeCursor()
        {
            _cursorVisible = Cursor.visible;
            _cursorLockState = Cursor.lockState;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private void RestoreCursor()
        {
            Cursor.visible = _cursorVisible;
            Cursor.lockState = _cursorLockState;
        }
    }
}