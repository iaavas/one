using UnityEngine;

namespace OneLineDraw.Core
{
    public static class GeometryUtil
    {
        public static bool SegmentsIntersect(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
        {
            if (ShareEndpoint(p1, p2, q1, q2))
                return false;

            float o1 = Orientation(p1, p2, q1);
            float o2 = Orientation(p1, p2, q2);
            float o3 = Orientation(q1, q2, p1);
            float o4 = Orientation(q1, q2, p2);

            if (o1 * o2 < 0f && o3 * o4 < 0f)
                return true;

            return false;
        }

        private static bool ShareEndpoint(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
        {
            return p1 == q1 || p1 == q2 || p2 == q1 || p2 == q2;
        }

        private static float Orientation(Vector2 a, Vector2 b, Vector2 c)
        {
            return (b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y);
        }
    }
}
