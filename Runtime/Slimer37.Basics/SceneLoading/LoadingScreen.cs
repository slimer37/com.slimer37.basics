using System.Collections;
using System.Linq;
using Slimer37.Basics.UIToolkitUtility;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UIElements;

namespace Slimer37.Basics.SceneLoading
{
    [RequireComponent(typeof(UIDocument))]
    internal class LoadingScreen : MonoBehaviour, IUIDocumentMenu
    {
        [SerializeField] private float _fadeTime;
        
        private ProgressBar _loadingBar;
        private Label _label;

        public UIDocument Document { get; private set; }

        private void Awake()
        {
            Document = GetComponent<UIDocument>();

            VisualElement root = Document.rootVisualElement;

            _loadingBar = root.Q<ProgressBar>("loading-bar");
            _label = root.Q<Label>("progress-label");
            
            _loadingBar.lowValue = 0;
            _loadingBar.highValue = 1;

            root.style.opacity = 0f;
        }

        public IEnumerator WaitToShow() => Show(true);

        public void Activate(AsyncOperationHandle[] ops) => StartCoroutine(DisplayProgress(ops));

        private IEnumerator DisplayProgress(AsyncOperationHandle[] operations)
        {
            int total = operations.Length;

            while (operations.Any(op => !op.IsDone))
            {
                float progress = operations.Sum(op => op.PercentComplete) / total;
                SetProgress(progress);
                yield return null;
            }

            yield return Show(false);
        }

        private void SetProgress(float progress)
        {
            _loadingBar.value = progress;
            _label.text = progress.ToString("P0");
        }

        private IEnumerator Show(bool show)
        {
            this.SetVisible(true);
            
            SetProgress(show ? 0 : 1);
            yield return Fade(show ? 1 : 0);

            if (!show) this.SetVisible(false);
        }

        private IEnumerator Fade(float to)
        {
            VisualElement root = Document.rootVisualElement;
            float start = root.style.opacity.value;

            float t = 0;
            while (t < 1)
            {
                root.style.opacity = Mathf.Lerp(start, to, t);
                t += Time.unscaledDeltaTime / _fadeTime;
                yield return null;
            }

            root.style.opacity = to;
        }
    }
}