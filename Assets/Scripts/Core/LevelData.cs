using System;

namespace OneLineDraw.Core
{
    [Serializable]
    public class LevelData
    {
        public int levelId;
        public int worldId;
        public int minMoves;
        public DotData[] dots;
        public int[] solutionPath; // dot ids in order (optional)
    }
}
