using System.Collections.Generic;
using UnityEngine;

namespace OneLineDraw.Progression
{
    public class ProgressionService : MonoBehaviour
    {
        private const string SaveKey = "one_line_draw_save";

        public int CurrentLevelId => _save.currentLevelId;

        private SaveData _save;

        private void Awake()
        {
            Load();
        }

        public void CompleteLevel(int levelId, int stars)
        {
            if (!_save.levelStars.ContainsKey(levelId))
                _save.levelStars[levelId] = stars;
            else
                _save.levelStars[levelId] = Mathf.Max(_save.levelStars[levelId], stars);

            if (levelId >= _save.currentLevelId)
                _save.currentLevelId = levelId + 1;

            Save();
        }

        public void RegisterFailure(int levelId)
        {
            if (!_save.levelFails.ContainsKey(levelId))
                _save.levelFails[levelId] = 0;
            _save.levelFails[levelId]++;
            Save();
        }

        public int FailCountForLevel(int levelId)
        {
            if (_save.levelFails.TryGetValue(levelId, out var c))
                return c;
            return 0;
        }

        public static int CoinsForStars(int stars)
        {
            if (stars >= 3) return 30;
            if (stars == 2) return 20;
            return 10;
        }

        public static int WorldStart(int worldId)
        {
            switch (worldId)
            {
                case 1: return 1;
                case 2: return 21;
                case 3: return 51;
                case 4: return 101;
                case 5: return 151;
                default: return 1;
            }
        }

        public static int WorldEnd(int worldId)
        {
            switch (worldId)
            {
                case 1: return 20;
                case 2: return 50;
                case 3: return 100;
                case 4: return 150;
                case 5: return 200;
                default: return 20;
            }
        }

        private void Load()
        {
            var json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json))
                _save = SaveData.New();
            else
                _save = SaveData.FromJson(json);
        }

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, _save.ToJson());
            PlayerPrefs.Save();
        }

        [System.Serializable]
        private class SaveData
        {
            public int currentLevelId;
            public List<int> levelIds = new List<int>();
            public List<int> levelStars = new List<int>();
            public List<int> failLevelIds = new List<int>();
            public List<int> failCounts = new List<int>();

            public Dictionary<int, int> levelStarsMap;
            public Dictionary<int, int> levelFailsMap;

            public static SaveData New()
            {
                return new SaveData
                {
                    currentLevelId = 1,
                    levelStarsMap = new Dictionary<int, int>(),
                    levelFailsMap = new Dictionary<int, int>()
                };
            }

            public Dictionary<int, int> levelStars => levelStarsMap;
            public Dictionary<int, int> levelFails => levelFailsMap;

            public string ToJson()
            {
                levelIds.Clear();
                levelStars.Clear();
                foreach (var kv in levelStarsMap)
                {
                    levelIds.Add(kv.Key);
                    levelStars.Add(kv.Value);
                }

                failLevelIds.Clear();
                failCounts.Clear();
                foreach (var kv in levelFailsMap)
                {
                    failLevelIds.Add(kv.Key);
                    failCounts.Add(kv.Value);
                }

                return JsonUtility.ToJson(this);
            }

            public static SaveData FromJson(string json)
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                data.levelStarsMap = new Dictionary<int, int>();
                for (int i = 0; i < data.levelIds.Count; i++)
                    data.levelStarsMap[data.levelIds[i]] = data.levelStars[i];

                data.levelFailsMap = new Dictionary<int, int>();
                for (int i = 0; i < data.failLevelIds.Count; i++)
                    data.levelFailsMap[data.failLevelIds[i]] = data.failCounts[i];

                return data;
            }
        }
    }
}
