using UnityEngine;
using UnityEngine.UI;
using OneLineDraw.Core;
using OneLineDraw.Progression;

namespace OneLineDraw.UI
{
    public class ResultPanel : MonoBehaviour
    {
        private Text _title;
        private Text _stars;
        private Button _next;
        private Button _retry;
        private Button _back;

        public void Build(UIBuilder ui)
        {
            _title = ui.CreateText(transform, "Level Complete", 36, TextAnchor.UpperCenter);
            _title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 180);

            _stars = ui.CreateText(transform, "Stars: 0", 28, TextAnchor.MiddleCenter);
            _stars.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);

            _next = ui.CreateButton(transform, "Next", new Vector2(180, 70));
            _next.GetComponent<RectTransform>().anchoredPosition = new Vector2(-140, -120);

            _retry = ui.CreateButton(transform, "Retry", new Vector2(180, 70));
            _retry.GetComponent<RectTransform>().anchoredPosition = new Vector2(140, -120);

            _back = ui.CreateButton(transform, "Levels", new Vector2(180, 70));
            _back.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -210);

            _next.onClick.AddListener(NextLevel);
            _retry.onClick.AddListener(RetryLevel);
            _back.onClick.AddListener(() => FindObjectOfType<UIBuilder>().router.ShowLevelSelect());
        }

        public void Show(int stars)
        {
            _title.text = "Level Complete";
            _stars.text = $"Stars: {stars}";
        }

        public void ShowFailed(string reason)
        {
            _title.text = "Try Again";
            _stars.text = reason;
        }

        private void NextLevel()
        {
            var prog = FindObjectOfType<ProgressionService>();
            var game = FindObjectOfType<OneLineGameController>();
            if (prog != null && game != null)
            {
                game.LoadLevel(prog.CurrentLevelId);
                FindObjectOfType<UIBuilder>().router.ShowHUD();
            }
        }

        private void RetryLevel()
        {
            var prog = FindObjectOfType<ProgressionService>();
            var game = FindObjectOfType<OneLineGameController>();
            if (prog != null && game != null)
            {
                int levelId = prog.CurrentLevelId;
                game.LoadLevel(levelId);
                FindObjectOfType<UIBuilder>().router.ShowHUD();
            }
        }
    }
}
