using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public abstract class PanelConsumer : MonoBehaviour
    {
        protected PanelRenderer Panel { get; private set; }

        protected bool InitializedPanel => _uiVersion > 0;

        protected internal VisualElement currentRootElement;

        private int _uiVersion;

        protected virtual void OnEnable()
        {
            Panel = GetComponent<PanelRenderer>();
            Panel.RegisterUIReloadCallback(OnReloadUI);
        }

        protected virtual void OnDisable()
        {
            Panel.UnregisterUIReloadCallback(OnReloadUI);
        }

        private void OnReloadUI(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            if (_uiVersion == version) return;

            _uiVersion = version;
            currentRootElement = rootElement;
            SetupUI(rootElement);
        }

        protected abstract void SetupUI(VisualElement root);
    }
}