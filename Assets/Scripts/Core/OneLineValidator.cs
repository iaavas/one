using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace OneLineDraw.Core
{
    public class OneLineValidator
    {
        public struct Result
        {
            public bool isValid;
            public string error;
            public int stars;
        }

        public Result Validate(LevelData level, List<int> path)
        {
            if (level == null || level.dots == null || level.dots.Length == 0)
                return Fail("Level data missing");

            if (path == null || path.Count < 2)
                return Fail("Path too short");

            var dotMap = level.dots.ToDictionary(d => d.id, d => d);

            if (!dotMap.ContainsKey(path[0]))
                return Fail("Invalid start dot");

            if (!dotMap.ContainsKey(path[path.Count - 1]))
                return Fail("Invalid end dot");

            if (!IsStartDot(dotMap[path[0]]) && !IsEndDot(dotMap[path[0]]))
                return Fail("Must start on a start/end dot");

            if (!IsStartDot(dotMap[path[path.Count - 1]]) && !IsEndDot(dotMap[path[path.Count - 1]]))
                return Fail("Must end on a start/end dot");

            var visited = new HashSet<int>();
            var segments = new List<PathSegment>();

            for (int i = 0; i < path.Count; i++)
            {
                int id = path[i];
                if (!dotMap.ContainsKey(id))
                    return Fail("Path contains unknown dot");

                if (visited.Contains(id))
                    return Fail("Dot visited more than once");

                visited.Add(id);

                if (i > 0)
                {
                    var prev = dotMap[path[i - 1]];
                    var cur = dotMap[id];

                    if (!ValidateJunction(dotMap, path, i))
                        return Fail("Junction constraint failed");

                    segments.Add(new PathSegment(prev.Position, cur.Position, prev.id, cur.id));
                }
            }

            if (!ValidateLockedSequence(level, path))
                return Fail("Locked sequence violated");

            if (CrossesSelf(segments))
                return Fail("Path crosses itself");

            if (!AllRequiredDotsVisited(level, visited))
                return Fail("Not all dots visited");

            int stars = ComputeStars(level, path);
            return new Result { isValid = true, error = null, stars = stars };
        }

        private bool IsStartDot(DotData d) => d.type == DotType.Start;
        private bool IsEndDot(DotData d) => d.type == DotType.End;

        private bool ValidateJunction(Dictionary<int, DotData> map, List<int> path, int index)
        {
            if (index <= 0 || index >= path.Count - 1)
                return true;

            var cur = map[path[index]];
            if (cur.type != DotType.Junction)
                return true;

            var prev = map[path[index - 1]];
            var next = map[path[index + 1]];

            int inDir = CardinalDir(prev.Position, cur.Position);
            int outDir = CardinalDir(cur.Position, next.Position);

            if (inDir == 0 || outDir == 0)
                return false;

            return ((cur.junctionDirMask & inDir) != 0) && ((cur.junctionDirMask & outDir) != 0);
        }

        private int CardinalDir(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            if (Mathf.Abs(d.x) > Mathf.Abs(d.y))
                return d.x > 0 ? 2 : 8; // E or W
            if (Mathf.Abs(d.y) > Mathf.Abs(d.x))
                return d.y > 0 ? 1 : 4; // N or S
            return 0;
        }

        private bool CrossesSelf(List<PathSegment> segments)
        {
            for (int i = 0; i < segments.Count; i++)
            {
                for (int j = i + 1; j < segments.Count; j++)
                {
                    if (Mathf.Abs(i - j) <= 1)
                        continue;

                    if (GeometryUtil.SegmentsIntersect(segments[i].a, segments[i].b, segments[j].a, segments[j].b))
                        return true;
                }
            }
            return false;
        }

        private bool AllRequiredDotsVisited(LevelData level, HashSet<int> visited)
        {
            foreach (var d in level.dots)
            {
                if (d.type == DotType.Bonus)
                    continue;
                if (!visited.Contains(d.id))
                    return false;
            }
            return true;
        }

        private bool ValidateLockedSequence(LevelData level, List<int> path)
        {
            int expected = 1;
            foreach (var id in path)
            {
                var d = level.dots.First(x => x.id == id);
                if (d.type == DotType.Locked)
                {
                    if (d.lockedIndex != expected)
                        return false;
                    expected++;
                }
            }
            return true;
        }

        private int ComputeStars(LevelData level, List<int> path)
        {
            int stars = 1;
            bool usedHints = false; // hook with HintService

            if (!usedHints)
                stars++;

            if (level.minMoves > 0 && path.Count - 1 <= level.minMoves)
                stars++;

            return Mathf.Clamp(stars, 1, 3);
        }

        private Result Fail(string error)
        {
            return new Result { isValid = false, error = error, stars = 0 };
        }
    }
}
