using System;
using UnityEngine;

namespace OneLineDraw.Core
{
    [Serializable]
    public class DotData
    {
        public int id;
        public float x;
        public float y;
        public DotType type;
        public int lockedIndex; // 1..N for sequence, 0 if not locked
        public int junctionDirMask; // bitmask: 1=N,2=E,4=S,8=W (for Junction)
        public int portalId; // 0 if none

        public Vector2 Position => new Vector2(x, y);
    }
}
