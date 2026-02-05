using UnityEngine;

namespace OneLineDraw.Core
{
    public class DotView : MonoBehaviour
    {
        public int dotId;
        public DotType type;

        private SpriteRenderer _renderer;

        public void Init(int id, DotType dotType, Sprite sprite, Color color, float size)
        {
            dotId = id;
            type = dotType;
            if (_renderer == null)
                _renderer = gameObject.AddComponent<SpriteRenderer>();

            _renderer.sprite = sprite;
            _renderer.color = color;
            transform.localScale = Vector3.one * size;
        }
    }
}
