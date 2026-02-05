using System.Collections.Generic;
using UnityEngine;

namespace OneLineDraw.Core
{
    [RequireComponent(typeof(LineRenderer))]
    public class LinePathRenderer : MonoBehaviour
    {
        public float lineWidth = 0.12f;
        public Color lineColor = new Color(0.9f, 0.9f, 0.95f);

        private LineRenderer _line;
        private LevelData _level;
        private Dictionary<int, DotData> _dotMap;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.material = new Material(Shader.Find("Sprites/Default"));
            _line.positionCount = 0;
            _line.startWidth = lineWidth;
            _line.endWidth = lineWidth;
            _line.startColor = lineColor;
            _line.endColor = lineColor;
        }

        public void SetLevel(LevelData level)
        {
            _level = level;
            _dotMap = new Dictionary<int, DotData>();
            foreach (var d in level.dots)
                _dotMap[d.id] = d;
            _line.positionCount = 0;
        }

        public void UpdatePath(List<int> path)
        {
            if (_level == null || path == null)
                return;

            _line.positionCount = path.Count;
            for (int i = 0; i < path.Count; i++)
            {
                if (_dotMap.TryGetValue(path[i], out var d))
                    _line.SetPosition(i, new Vector3(d.x, d.y, 0f));
            }
        }
    }
}
