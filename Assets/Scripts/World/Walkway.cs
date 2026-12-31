using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // Click-to-walk around houses, beds of rock and furniture: A* on a coarse grid made from the scene's own colliders.
    public sealed class Walkway
    {
        const float Step = .3f, Body = .25f;
        const int Columns = 95, Rows = 54;
        static readonly Vector2 Origin = new Vector2(-Columns * Step / 2, -Rows * Step / 2);
        static readonly Vector2Int[] Moves =
        {
            Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down, new Vector2Int(1, 1), new Vector2Int(-1, 1),
            new Vector2Int(-1, -1), new Vector2Int(1, -1)
        };
        readonly bool[] blocked = new bool[Columns * Rows];
        readonly float[] cost = new float[Columns * Rows];
        readonly int[] from = new int[Columns * Rows];
        readonly List<int> open = new List<int>();

        public Walkway()
        {
            foreach (var wall in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
            {
                if (wall.isTrigger || wall.attachedRigidbody) continue;
                var box = wall.bounds;
                box.Expand(new Vector3(Body * 2, Body * 2, 0));
                for (int i = 0; i < blocked.Length; i++)
                {
                    var p = Center(i);
                    if (p.x > box.min.x && p.x < box.max.x && p.y > box.min.y && p.y < box.max.y) blocked[i] = true;
                }
            }
        }

        static Vector2 Center(int i) => Origin + new Vector2((i % Columns + .5f) * Step, (i / Columns + .5f) * Step);

        static int Index(Vector2 point)
        {
            int x = Mathf.Clamp(Mathf.FloorToInt((point.x - Origin.x) / Step), 0, Columns - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt((point.y - Origin.y) / Step), 0, Rows - 1);
            return y * Columns + x;
        }

        public bool Free(Vector2 point) => !blocked[Index(point)];

        int Nearest(Vector2 point)
        {
            int start = Index(point);
            if (!blocked[start]) return start;
            int best = -1;
            float distance = float.MaxValue;
            for (int i = 0; i < blocked.Length; i++)
            {
                float d = blocked[i] ? float.MaxValue : (Center(i) - point).sqrMagnitude;
                if (d < distance) { distance = d; best = i; }
            }
            return best;
        }

        // Corner points from start to goal, or null when there is no way.
        public List<Vector2> Find(Vector2 start, Vector2 goal)
        {
            bool exact = Free(goal);
            int first = Nearest(start), last = Nearest(goal);
            if (first < 0 || last < 0) return null;
            if (Clear(start, exact ? goal : Center(last))) return new List<Vector2> { exact ? goal : Center(last) };
            for (int i = 0; i < cost.Length; i++) cost[i] = float.MaxValue;
            cost[first] = 0;
            from[first] = first;
            open.Clear();
            open.Add(first);
            var target = Center(last);
            while (open.Count > 0)
            {
                int pick = 0;
                float least = float.MaxValue;
                for (int i = 0; i < open.Count; i++)
                {
                    float estimate = cost[open[i]] + Vector2.Distance(Center(open[i]), target);
                    if (estimate < least) { least = estimate; pick = i; }
                }
                int cell = open[pick];
                open[pick] = open[open.Count - 1];
                open.RemoveAt(open.Count - 1);
                if (cell == last) return Trace(first, last, start, exact ? goal : target);
                int x = cell % Columns, y = cell / Columns;
                foreach (var move in Moves)
                {
                    int nx = x + move.x, ny = y + move.y;
                    if (nx < 0 || ny < 0 || nx >= Columns || ny >= Rows || blocked[ny * Columns + nx]) continue;
                    if (move.x != 0 && move.y != 0 && (blocked[y * Columns + nx] || blocked[ny * Columns + x])) continue;
                    int next = ny * Columns + nx;
                    float total = cost[cell] + (move.x != 0 && move.y != 0 ? 1.414f : 1) * Step;
                    if (total >= cost[next] - 1e-4f) continue;
                    if (cost[next] == float.MaxValue) open.Add(next);
                    else if (!open.Contains(next)) open.Add(next);
                    cost[next] = total;
                    from[next] = cell;
                }
            }
            return null;
        }

        List<Vector2> Trace(int first, int last, Vector2 start, Vector2 goal)
        {
            var cells = new List<Vector2> { goal };
            for (int i = last; i != first; i = from[i]) cells.Add(Center(i));
            cells.Reverse();
            // Straighten: from every point go as far along the path as the eye can see.
            var path = new List<Vector2>();
            var at = start;
            for (int i = 0; i < cells.Count;)
            {
                int far = i;
                for (int k = cells.Count - 1; k > i; k--)
                    if (Clear(at, cells[k])) { far = k; break; }
                at = cells[far];
                path.Add(at);
                i = far + 1;
            }
            return path;
        }

        bool Clear(Vector2 a, Vector2 b)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) / (Step * .4f)) + 1;
            for (int i = 1; i <= steps; i++)
                if (!Free(Vector2.Lerp(a, b, (float)i / steps))) return false;
            return true;
        }
    }
}
