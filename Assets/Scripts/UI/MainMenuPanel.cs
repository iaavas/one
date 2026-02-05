using UnityEngine;
using UnityEngine.UI;

namespace OneLineDraw.UI
{
    public class MainMenuPanel : MonoBehaviour
    {
        public void Build(UIBuilder ui)
        {
            var title = ui.CreateText(transform, "One Line Draw", 48, TextAnchor.UpperCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 200);

            var playBtn = ui.CreateButton(transform, "Play", new Vector2(300, 80));
            var playRect = playBtn.GetComponent<RectTransform>();
            playRect.anchoredPosition = new Vector2(0, 40);

            playBtn.onClick.AddListener(() => ui.router.ShowWorldSelect());
        }
    }
}
