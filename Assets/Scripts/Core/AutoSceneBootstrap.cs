using UnityEngine;
using OneLineDraw.Levels;
using OneLineDraw.Progression;
using OneLineDraw.Economy;
using OneLineDraw.Ads;
using OneLineDraw.Analytics;
using OneLineDraw.UI;

namespace OneLineDraw.Core
{
    public class AutoSceneBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            EnsureCamera();

            var levelDb = FindOrCreate<LevelDatabase>("LevelDatabase");
            var progression = FindOrCreate<ProgressionService>("ProgressionService");
            var currency = FindOrCreate<CurrencyService>("CurrencyService");
            var hints = FindOrCreate<HintService>("HintService");
            var analytics = FindOrCreate<AnalyticsServiceStub>("AnalyticsService");
            var adService = FindOrCreate<AdServiceStub>("AdServiceStub");
            var adPolicy = FindOrCreate<AdPlacementPolicy>("AdPlacementPolicy");
            adPolicy.adService = adService;

            var input = FindOrCreate<InputStrokeController>("InputStrokeController");
            var levelRenderer = FindOrCreate<LevelRenderer>("LevelRenderer");
            var lineRendererGo = FindOrCreate<LinePathRenderer>("LinePathRenderer");
            var ui = FindOrCreate<UIBuilder>("UIBuilder");

            var controller = FindOrCreate<OneLineGameController>("OneLineGameController");
            controller.levelDatabase = levelDb;
            controller.progression = progression;
            controller.currency = currency;
            controller.hints = hints;
            controller.ads = adPolicy;
            controller.analytics = analytics;
            controller.input = input;
            controller.levelRenderer = levelRenderer;
            controller.lineRenderer = lineRendererGo;
        }

        private void EnsureCamera()
        {
            if (Camera.main != null)
                return;

            var camGo = new GameObject("MainCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
            cam.tag = "MainCamera";
        }

        private T FindOrCreate<T>(string name) where T : Component
        {
            var existing = GameObject.FindObjectOfType<T>();
            if (existing != null)
                return existing;

            var go = new GameObject(name);
            return go.AddComponent<T>();
        }
    }
}
