using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using OneLineDraw.Progression;
using OneLineDraw.Core;

namespace OneLineDraw.UI
{
    public class UIBuilder : MonoBehaviour
    {
        public UIRouter router;
        public MainMenuPanel mainMenu;
        public WorldSelectPanel worldSelect;
        public LevelSelectPanel levelSelect;
        public HUDPanel hud;
        public ResultPanel results;

        private Font _font;

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            EnsureEventSystem();

            var canvas = CreateCanvas();
            router = canvas.gameObject.AddComponent<UIRouter>();

            mainMenu = CreatePanel<MainMenuPanel>(canvas.transform, "MainMenu");
            worldSelect = CreatePanel<WorldSelectPanel>(canvas.transform, "WorldSelect");
            levelSelect = CreatePanel<LevelSelectPanel>(canvas.transform, "LevelSelect");
            hud = CreatePanel<HUDPanel>(canvas.transform, "HUD");
            results = CreatePanel<ResultPanel>(canvas.transform, "Results");

            router.mainMenu = mainMenu.gameObject;
            router.worldSelect = worldSelect.gameObject;
            router.levelSelect = levelSelect.gameObject;
            router.hud = hud.gameObject;
            router.results = results.gameObject;

            router.ShowMainMenu();

            mainMenu.Build(this);
            worldSelect.Build(this);
            levelSelect.Build(this);
            hud.Build(this);
            results.Build(this);
        }

        public Font Font => _font;

        private Canvas CreateCanvas()
        {
            var go = new GameObject("Canvas");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
                return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private T CreatePanel<T>(Transform parent, string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.4f);

            return go.AddComponent<T>();
        }

        public Button CreateButton(Transform parent, string label, Vector2 size)
        {
            var go = new GameObject("Button");
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.25f, 0.9f);

            var btn = go.AddComponent<Button>();

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textGo.AddComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = _font;
            text.color = Color.white;
            text.resizeTextForBestFit = true;

            return btn;
        }

        public Text CreateText(Transform parent, string content, int size, TextAnchor anchor)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(600, 100);

            var text = go.AddComponent<Text>();
            text.text = content;
            text.font = _font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            return text;
        }
    }
}
