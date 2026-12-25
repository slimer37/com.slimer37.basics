using System.Collections;
using System.Linq;
using Slimer37.Basics.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.Basics.SceneLoading
{
    internal class LoadingScreen : PanelConsumer
    {
        private ProgressBar _loadingBar;
        private Label _label;

        private ILoadOperation[] _trackedOperations;

        protected override void SetupUI(VisualElement root)
        {
            _loadingBar = root.Q<ProgressBar>("loading-bar");
            _label = root.Q<Label>("progress-label");

            _loadingBar.lowValue = 0;
            _loadingBar.highValue = 1;

            root.style.opacity = 0f;
        }

        public IEnumerator Show(ILoadOperation[] operations)
        {
            _trackedOperations = operations;

            yield return Show(true);

            yield return new WaitUntil(() => _trackedOperations.All(op => op.IsDone));

            _trackedOperations = null;

            yield return Show(false);
        }

        private void Update()
        {
            if (_trackedOperations == null) return;

            int total = _trackedOperations.Length;

            if (total == 0)
            {
                SetProgress(0f);
                return;
            }

            float progress = _trackedOperations.Sum(op => op.PercentComplete) / total;
            SetProgress(progress);
        }

        private void SetProgress(float progress)
        {
            _loadingBar.value = progress;
            _label.text = string.Format(SceneLoaderSettings.Instance.ProgressFormat, progress * 100f);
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
            VisualElement root = currentRootElement;
            float start = root.style.opacity.value;

            float t = 0;
            while (t < 1)
            {
                root.style.opacity = Mathf.Lerp(start, to, t);
                t += Time.unscaledDeltaTime / SceneLoaderSettings.Instance.FadeTime;
                yield return null;
            }

            root.style.opacity = to;
        }
    }
}