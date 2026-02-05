using UnityEngine;

namespace OneLineDraw.UI
{
    public class WorldSelectPanel : MonoBehaviour
    {
        public void Build(UIBuilder ui)
        {
            var title = ui.CreateText(transform, "Select World", 40, TextAnchor.UpperCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 220);

            float startY = 120;
            for (int i = 1; i <= 5; i++)
            {
                int worldId = i;
                var btn = ui.CreateButton(transform, $"World {i}", new Vector2(320, 70));
                var rect = btn.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(0, startY - (i - 1) * 90);

                btn.onClick.AddListener(() =>
                {
                    ui.levelSelect.SetWorld(worldId);
                    ui.router.ShowLevelSelect();
                });
            }

            var back = ui.CreateButton(transform, "Back", new Vector2(200, 60));
            var backRect = back.GetComponent<RectTransform>();
            backRect.anchoredPosition = new Vector2(0, -220);
            back.onClick.AddListener(() => ui.router.ShowMainMenu());
        }
    }
}
