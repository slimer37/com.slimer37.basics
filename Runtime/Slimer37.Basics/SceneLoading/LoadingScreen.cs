using System.Collections;
using System.Linq;
using Slimer37.Basics.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.SceneLoading
{
    internal class LoadingScreen : PanelConsumer
    {
        public float FadeTime { get; set; }

        private ProgressBar _loadingBar;
        private Label _label;

        protected override void SetupUI(VisualElement root)
        {
            _loadingBar = root.Q<ProgressBar>("loading-bar");
            _label = root.Q<Label>("progress-label");
            
            _loadingBar.lowValue = 0;
            _loadingBar.highValue = 1;

            root.style.opacity = 0f;
        }

        public IEnumerator DisplayProgress(ILoadOperation[] operations)
        {
            int total = operations.Length;

            while (operations.Any(op => !op.IsDone))
            {
                float progress = operations.Sum(op => op.PercentComplete) / total;
                SetProgress(progress);
                yield return null;
            }
        }

        private void SetProgress(float progress)
        {
            _loadingBar.value = progress;
            _label.text = progress.ToString("P0");
        }

        public IEnumerator Show(bool show)
        {
            this.SetVisible(true);
            
            SetProgress(show ? 0 : 1);
            yield return Fade(show ? 1 : 0);

            if (!show) this.SetVisible(false);
        }

        private IEnumerator Fade(float to)
        {
            VisualElement root = currentRootElement;
            float start = root.style.opacity.value;

            float t = 0;
            while (t < 1)
            {
                root.style.opacity = Mathf.Lerp(start, to, t);
                t += Time.unscaledDeltaTime / FadeTime;
                yield return null;
            }

            root.style.opacity = to;
        }
    }
}