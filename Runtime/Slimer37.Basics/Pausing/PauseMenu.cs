using System;
using Slimer37.Basics.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace Slimer37.Basics.Pausing
{
    [RequireComponent(typeof(UIDocument))]
    public class PauseMenu : PanelConsumer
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

        [SerializeField] private StyleSheet _styleSheet;
        [SerializeField] private SubMenu[] _subMenus;
        [SerializeField] private ExtraButton[] _extraButtons;

        private SubMenu _activeSubMenu;

        public UIDocument Document { get; private set; }

        internal event Action ResumeClicked;

        public bool CloseMenuOrSubMenu()
        {
            if (_activeSubMenu != null && _activeSubMenu.Renderer.enabled)
            {
                _activeSubMenu.Renderer.enabled = false;
                _activeSubMenu = null;
                
                return false;
            }

            this.SetVisible(false);
            return true;
        }

        protected override void SetupUI(VisualElement root)
        {
            root.Clear();
            
            root.styleSheets.Add(_styleSheet);

            VisualElement container = new() { name = "panel" };
            
            root.Add(container);

            Label title = new("Paused") { name = "title" };
            
            container.Add(title);

            VisualElement buttonContainer = new() { name = "button-container" };
            
            container.Add(buttonContainer);
            
            foreach (SubMenu subMenu in _subMenus)
            {
                Button menuButton = new() { text = subMenu.Label };
                
                menuButton.AddToClassList("menu-button");

                menuButton.clicked += () =>
                {
                    subMenu.Renderer.enabled = true;
                    _activeSubMenu = subMenu;
                };
                
                buttonContainer.Add(menuButton);
            }
            
            foreach (ExtraButton extraButton in _extraButtons)
            {
                Button menuButton = new() { text = extraButton.Label };
                
                menuButton.AddToClassList("menu-button");

                menuButton.clicked += () => extraButton.Click?.Invoke();
                
                buttonContainer.Add(menuButton);
            }

            Button resumeButton = new() { text = "Resume" };
            
            resumeButton.AddToClassList("resume-button");

            resumeButton.clicked += () =>
            {
                this.SetVisible(false);
                ResumeClicked?.Invoke();
            };
            
            buttonContainer.Add(resumeButton);
            
            this.SetVisible(false);
        }
    }
}
