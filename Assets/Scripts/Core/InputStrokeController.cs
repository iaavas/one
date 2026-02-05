using System.Collections.Generic;
using UnityEngine;

namespace OneLineDraw.Core
{
    public class InputStrokeController : MonoBehaviour
    {
        public float pickRadius = 0.6f;
        public Camera mainCamera;
        public LevelData level;
        public OneLineGameState state;
        public System.Action<List<int>> OnStrokeComplete;
        public System.Action<List<int>> OnPathChanged;

        private Dictionary<int, DotData> _dotMap;

        private void Awake()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        public void SetLevel(LevelData data)
        {
            level = data;
            state = new OneLineGameState();
            _dotMap = new Dictionary<int, DotData>();
            foreach (var d in level.dots)
                _dotMap[d.id] = d;
        }

        private void Update()
        {
            if (level == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                state.Reset();
                TryAddDotAt(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0))
            {
                TryAddDotAt(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                OnStrokeComplete?.Invoke(new List<int>(state.Path));
            }
        }

        private void TryAddDotAt(Vector2 screenPos)
        {
            Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
            int nearestId = -1;
            float best = float.MaxValue;

            foreach (var d in level.dots)
            {
                float dist = Vector2.Distance(worldPos, d.Position);
                if (dist < pickRadius && dist < best)
                {
                    best = dist;
                    nearestId = d.id;
                }
            }

            if (nearestId == -1)
                return;

            if (state.Path.Count == 0 || state.Path[state.Path.Count - 1] != nearestId)
            {
                state.Path.Add(nearestId);
                OnPathChanged?.Invoke(new List<int>(state.Path));
            }
        }
    }
}
