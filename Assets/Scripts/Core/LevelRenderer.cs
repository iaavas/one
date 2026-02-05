using System.Collections.Generic;
using UnityEngine;

namespace OneLineDraw.Core
{
    public class LevelRenderer : MonoBehaviour
    {
        public float dotSize = 0.5f;
        public Transform dotRoot;

        private readonly List<GameObject> _spawned = new List<GameObject>();

        public void Render(LevelData level)
        {
            Clear();
            if (dotRoot == null) dotRoot = transform;

            foreach (var d in level.dots)
            {
                var go = new GameObject($"Dot_{d.id}");
                go.transform.SetParent(dotRoot, false);
                go.transform.position = new Vector3(d.x, d.y, 0f);

                var view = go.AddComponent<DotView>();
                var sprite = DotVisualLibrary.GetSprite(d.type);
                var color = DotVisualLibrary.GetColor(d.type);
                view.Init(d.id, d.type, sprite, color, dotSize);

                _spawned.Add(go);
            }
        }

        private void Clear()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null)
                    Destroy(_spawned[i]);
            }
            _spawned.Clear();
        }
    }
}
