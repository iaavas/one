using System.Collections.Generic;

namespace OneLineDraw.Core
{
    public class OneLineGameState
    {
        public List<int> Path = new List<int>();
        public bool IsComplete;

        public void Reset()
        {
            Path.Clear();
            IsComplete = false;
        }
    }
}
