using System.Collections;
using System.Linq;
using Slimer37.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slimer37.LoadingScreen
{
    internal class LoadingScreenAnimator : PanelConsumer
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

            root.SetCheckedPseudoState(true);

            this.SetVisible(false);
        }

        public IEnumerator Show(ILoadOperation[] operations)
        {
            _trackedOperations = operations;

            this.SetVisible(true);
            currentRootElement.SetCheckedPseudoState(false);

            SetProgress(0f);

            yield return new WaitForSeconds(LoadingScreenSettings.Instance.MinimumDuration);
            yield return new WaitUntil(() => _trackedOperations.All(op => op.IsDone));

            SetProgress(1f);

            _trackedOperations = null;

            currentRootElement.SetCheckedPseudoState(true);

            yield return new WaitForSeconds(LoadingScreenSettings.Instance.OutTransitionDuration);

            this.SetVisible(false);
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
            _label.text = string.Format(LoadingScreenSettings.Instance.ProgressFormat, progress * 100f);
        }
    }
}