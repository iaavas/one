using UnityEngine;

namespace OneLineDraw.Core
{
    public struct PathSegment
    {
        public Vector2 a;
        public Vector2 b;
        public int fromDotId;
        public int toDotId;

        public PathSegment(Vector2 a, Vector2 b, int fromDotId, int toDotId)
        {
            this.a = a;
            this.b = b;
            this.fromDotId = fromDotId;
            this.toDotId = toDotId;
        }
    }
}
