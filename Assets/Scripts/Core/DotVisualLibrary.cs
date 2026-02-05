using System.Collections.Generic;
using UnityEngine;

namespace OneLineDraw.Core
{
    public static class DotVisualLibrary
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetSprite(DotType type)
        {
            switch (type)
            {
                case DotType.Start:
                case DotType.End:
                    return GetFilledCircle();
                case DotType.Junction:
                    return GetSquare();
                default:
                    return GetRingCircle();
            }
        }

        public static Color GetColor(DotType type)
        {
            switch (type)
            {
                case DotType.Start: return new Color(0.2f, 0.9f, 0.4f);
                case DotType.End: return new Color(0.9f, 0.2f, 0.2f);
                case DotType.Junction: return new Color(0.2f, 0.7f, 0.9f);
                case DotType.Bonus: return new Color(1.0f, 0.85f, 0.2f);
                case DotType.Locked: return new Color(0.6f, 0.6f, 1.0f);
                default: return new Color(0.95f, 0.95f, 0.95f);
            }
        }

        private static Sprite GetFilledCircle()
        {
            return GetOrCreate("filled_circle", () => CreateCircleSprite(64, 0.0f));
        }

        private static Sprite GetRingCircle()
        {
            return GetOrCreate("ring_circle", () => CreateCircleSprite(64, 0.65f));
        }

        private static Sprite GetSquare()
        {
            return GetOrCreate("square", () => CreateSquareSprite(64));
        }

        private static Sprite GetOrCreate(string key, System.Func<Sprite> create)
        {
            if (Cache.TryGetValue(key, out var sprite))
                return sprite;
            sprite = create();
            Cache[key] = sprite;
            return sprite;
        }

        private static Sprite CreateCircleSprite(int size, float innerRatio)
        {
            var tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            float r = (size - 2) / 2f;
            float inner = r * innerRatio;
            float cx = (size - 1) / 2f;
            float cy = (size - 1) / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist <= r && dist >= inner)
                        tex.SetPixel(x, y, Color.white);
                    else
                        tex.SetPixel(x, y, Color.clear);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateSquareSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    tex.SetPixel(x, y, Color.white);
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
