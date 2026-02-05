using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using OneLineDraw.Progression;
using OneLineDraw.Core;

namespace OneLineDraw.UI
{
    public class LevelSelectPanel : MonoBehaviour
    {
        private int _worldId = 1;
        private List<Button> _buttons = new List<Button>();

        public void SetWorld(int worldId)
        {
            _worldId = worldId;
            Refresh();
        }

        public void Build(UIBuilder ui)
        {
            var title = ui.CreateText(transform, "Select Level", 36, TextAnchor.UpperCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 220);

            var back = ui.CreateButton(transform, "Back", new Vector2(200, 60));
            var backRect = back.GetComponent<RectTransform>();
            backRect.anchoredPosition = new Vector2(0, -220);
            back.onClick.AddListener(() => ui.router.ShowWorldSelect());

            var grid = new GameObject("Grid");
            grid.transform.SetParent(transform, false);
            var gridRect = grid.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.5f, 0.5f);
            gridRect.anchorMax = new Vector2(0.5f, 0.5f);
            gridRect.sizeDelta = new Vector2(600, 360);
            gridRect.anchoredPosition = new Vector2(0, 0);

            var layout = grid.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(90, 60);
            layout.spacing = new Vector2(10, 10);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 5;

            for (int i = 0; i < 20; i++)
            {
                var btn = ui.CreateButton(grid.transform, (i + 1).ToString(), new Vector2(90, 60));
                _buttons.Add(btn);
            }

            Refresh();
        }

        private void Refresh()
        {
            var progression = FindObjectOfType<ProgressionService>();
            var game = FindObjectOfType<OneLineGameController>();
            int start = ProgressionService.WorldStart(_worldId);
            int end = ProgressionService.WorldEnd(_worldId);

            for (int i = 0; i < _buttons.Count; i++)
            {
                int levelId = start + i;
                var btn = _buttons[i];
                var txt = btn.GetComponentInChildren<Text>();
                txt.text = levelId.ToString();

                bool unlocked = levelId <= progression.CurrentLevelId;
                btn.interactable = unlocked && levelId <= end;

                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    game.LoadLevel(levelId);
                    FindObjectOfType<UIBuilder>().router.ShowHUD();
                });
            }
        }
    }
}
