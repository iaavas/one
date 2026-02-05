using System.Collections.Generic;
using UnityEngine;
using OneLineDraw.Core;

namespace OneLineDraw.Levels
{
    public class LevelDatabase : MonoBehaviour
    {
        private Dictionary<int, LevelData> _levels = new Dictionary<int, LevelData>();

        private void Awake()
        {
            LoadAll();
        }

        public void LoadAll()
        {
            _levels.Clear();
            var assets = Resources.LoadAll<TextAsset>("Levels");
            foreach (var asset in assets)
            {
                var level = JsonUtility.FromJson<LevelData>(asset.text);
                if (level != null)
                    _levels[level.levelId] = level;
            }
        }

        public LevelData GetLevel(int levelId)
        {
            if (_levels.TryGetValue(levelId, out var level))
                return level;

            return null;
        }
    }
}
