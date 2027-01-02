using System;
using System.Linq;
using Slimer37.UI;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

namespace Slimer37.Pausing
{
    internal class PauseMenu : PanelConsumer
    {
        private IPauseMenuButton[] _items;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Create()
        {
            PersistentMenuUtility.CreatePersistentMenuObject<PauseMenu>(
                "Pause Menu",
                PauseConfig.Instance.Document,
                PauseConfig.Instance.PanelSettings);
        }

        private bool _cursorVisible;
        private CursorLockMode _cursorLockState;

        private VisualElement _buttonContainer;

        private readonly MenuStack _submenuStack = new();

        private void Start() => RegisterItems();

        private void RegisterItems()
        {
            _items = CurrentAssemblies.GetLoadedAssemblies()
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => !type.IsInterface && typeof(IPauseMenuButton).IsAssignableFrom(type))
                .Select(type => (IPauseMenuButton)Activator.CreateInstance(type))
                .ToArray();

            Array.Sort(_items, (lItem, rItem) => lItem.Order.CompareTo(rItem.Order));
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Pause.Paused += OnPause;

#if ENABLE_INPUT_SYSTEM
            PauseConfig.Instance.PauseAction.performed += OnPauseAction;
#endif
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Pause.Paused -= OnPause;

#if ENABLE_INPUT_SYSTEM
            PauseConfig.Instance.PauseAction.performed -= OnPauseAction;
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void OnPauseAction(InputAction.CallbackContext ctx)
        {
            OnPauseButtonPressed();
        }
#endif

        private void OnPauseButtonPressed()
        {
            if (Pause.IsPaused)
            {
                // Try to close top menu, if none then unpause
                if (_submenuStack.CloseTop() == null)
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

        private void Resume()
        {
            Pause.IsPaused = false;
        }

        protected override void SetupUI(VisualElement root)
        {
            _buttonContainer = root.Q("button-container");

            foreach (IPauseMenuButton buttonData in _items)
            {
                Button menuButton = new() { text = buttonData.Label };

                menuButton.AddToClassList("menu-button");

                menuButton.userData = buttonData;

                menuButton.clicked += () => buttonData.OnClick(_submenuStack);

                _buttonContainer.Add(menuButton);
            }

            Button resumeButton = new() { text = "Resume" };

            resumeButton.AddToClassList("resume-button");

            resumeButton.clicked += Resume;

            _buttonContainer.Add(resumeButton);

            root.visible = false;
        }

        private void Update()
        {
            if (!IsPanelInitialized || !currentRootElement.visible) return;

            foreach (VisualElement button in _buttonContainer.Children())
            {
                IPauseMenuButton menuButton = (IPauseMenuButton)button.userData;

                if (menuButton == null) continue;

                button.style.display = menuButton.ShouldInclude() ? DisplayStyle.Flex : DisplayStyle.None;
                button.enabledSelf = menuButton.IsEnabled();
            }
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

#if ENABLE_LEGACY_INPUT_MANAGER && !ENABLE_INPUT_SYSTEM
        private void Update()
        {
            if (Input.GetButtonDown(PauseConfig.Instance.PauseInputButtonName))
            {
                OnPauseButtonPressed();
            }
        }
#endif
    }
}