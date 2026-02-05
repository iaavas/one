using System.Collections.Generic;
using UnityEngine;
using OneLineDraw.Levels;
using OneLineDraw.Progression;
using OneLineDraw.Economy;
using OneLineDraw.Ads;
using OneLineDraw.Analytics;
using OneLineDraw.UI;

namespace OneLineDraw.Core
{
    public class OneLineGameController : MonoBehaviour
    {
        public LevelDatabase levelDatabase;
        public ProgressionService progression;
        public CurrencyService currency;
        public HintService hints;
        public AdPlacementPolicy ads;
        public AnalyticsService analytics;
        public InputStrokeController input;
        public LevelRenderer levelRenderer;
        public LinePathRenderer lineRenderer;

        private LevelData _currentLevel;
        private OneLineValidator _validator = new OneLineValidator();

        private void Start()
        {
            LoadLevel(progression.CurrentLevelId);
            input.OnStrokeComplete += HandleStroke;
            input.OnPathChanged += HandlePathChanged;
        }

        public void LoadLevel(int levelId)
        {
            _currentLevel = levelDatabase.GetLevel(levelId);
            input.SetLevel(_currentLevel);
            levelRenderer.Render(_currentLevel);
            lineRenderer.SetLevel(_currentLevel);
            analytics.LevelStart(levelId, _currentLevel.worldId);
        }

        private void HandleStroke(List<int> path)
        {
            var result = _validator.Validate(_currentLevel, path);
            lineRenderer.UpdatePath(path);
            if (result.isValid)
            {
                progression.CompleteLevel(_currentLevel.levelId, result.stars);
                currency.AwardCoins(ProgressionService.CoinsForStars(result.stars));
                analytics.LevelComplete(_currentLevel.levelId, _currentLevel.worldId, result.stars);
                ads.OnLevelComplete(_currentLevel.levelId);
                var results = FindObjectOfType<ResultPanel>();
                if (results != null)
                {
                    results.Show(result.stars);
                    FindObjectOfType<UIBuilder>().router.ShowResults();
                }
            }
            else
            {
                progression.RegisterFailure(_currentLevel.levelId);
                analytics.LevelFail(_currentLevel.levelId, _currentLevel.worldId, result.error);
                ads.OnLevelFailed(_currentLevel.levelId, progression.FailCountForLevel(_currentLevel.levelId));
                var results = FindObjectOfType<ResultPanel>();
                if (results != null)
                {
                    results.ShowFailed(result.error);
                    FindObjectOfType<UIBuilder>().router.ShowResults();
                }
            }
        }

        private void HandlePathChanged(List<int> path)
        {
            lineRenderer.UpdatePath(path);
        }
    }
}
