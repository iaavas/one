using UnityEngine;
using UnityEngine.UI;
using OneLineDraw.Core;
using OneLineDraw.Economy;

namespace OneLineDraw.UI
{
    public class HUDPanel : MonoBehaviour
    {
        private Text _levelText;
        private Text _coinText;
        private Button _hintBtn;
        private Button _retryBtn;

        public void Build(UIBuilder ui)
        {
            _levelText = ui.CreateText(transform, "Level 1", 28, TextAnchor.UpperLeft);
            _levelText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-250, 220);

            _coinText = ui.CreateText(transform, "Coins: 0", 24, TextAnchor.UpperRight);
            _coinText.GetComponent<RectTransform>().anchoredPosition = new Vector2(250, 220);

            _hintBtn = ui.CreateButton(transform, "Hint", new Vector2(140, 60));
            _hintBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, -220);

            _retryBtn = ui.CreateButton(transform, "Retry", new Vector2(140, 60));
            _retryBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, -220);

            _hintBtn.onClick.AddListener(UseHint);
            _retryBtn.onClick.AddListener(Retry);
        }

        private void Update()
        {
            var prog = FindObjectOfType<Progression.ProgressionService>();
            var currency = FindObjectOfType<CurrencyService>();
            if (prog != null)
                _levelText.text = $"Level {prog.CurrentLevelId}";
            if (currency != null)
                _coinText.text = $"Coins: {currency.Coins}";
        }

        private void UseHint()
        {
            // Hook with HintService and UI prompt
            Debug.Log("Hint requested");
        }

        private void Retry()
        {
            var game = FindObjectOfType<OneLineGameController>();
            var prog = FindObjectOfType<Progression.ProgressionService>();
            if (game != null && prog != null)
                game.LoadLevel(prog.CurrentLevelId);
        }
    }
}
