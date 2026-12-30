using System;
using System.Collections.Generic;
using System.IO;
class Verify
{
    class Node
    {
        public World w;
        public string path;
        public double rank;
    }
    static int[] moves = { 0, 2, 1, 16, 18, 17, 34, 38, 36, 22, 70, 69, 66, 33, 37, 42, 10, 50, 54, 4 };
    static Node Find(Node start, int X, int Y, bool win, bool star)
    {
        Random random = new Random(31);
        List<Node> set = new List<Node> { start };
        for (int tick = 0; tick < 36; tick++)
        {
            var next = new List<Node>();
            var seen = new HashSet<long>();
            foreach (Node n in set)
                foreach (int input in moves)
                {
                    World w = n.w.Copy();
                    int j = 0;
                    for (; j < 9; j++)
                    {
                        w.Step(input);
                        if (w.dead)
                            break;
                        if (win ? w.won
                            : star
                                ? w.star
                                : Math.Abs(w.x + 4 - X) < 10 && Math.Abs(w.y + 13 - Y) < 6 && w.ground >= 0)
                            return new Node { w = w, path = n.path + new string((char)input, j + 1) };
                        if (w.won)
                            break;
                    }
                    if (w.dead || w.won || w.y > 209)
                        continue;
                    long key = (int)(w.x / 5) * 10000000 + (int)(w.y / 5) * 100000 +
                               (int)((w.vy + 10) * 2) * 1000 + (int)((w.vx + 10) * 2) * 10 +
                               (w.ready ? 1 : 0) + (w.ground >= 0 ? 2 : 0) + ((input & 16) > 0 ? 4 : 0);
                    if (!seen.Add(key))
                        continue;
                    double rank = Math.Abs(w.x + 4 - X) + Math.Abs(w.y + 13 - Y) * .83 + (w.ready ? 0 : 24) +
                                  (w.ground >= 0 ? -8 : 0) + random.Next(30);
                    next.Add(new Node { w = w, path = n.path + new string((char)input, 9), rank = rank });
                }
            next.Sort((a, b) => a.rank.CompareTo(b.rank));
            if (next.Count > 135)
                next.RemoveRange(135, next.Count - 135);
            set = next;
        }
        return null;
    }
    public static void Main()
    {
        for (int i = 0; i < Room.all.Length; i++)
        {
            Room r = Room.all[i];
            Node first = new Node { w = new World(r), path = "" };
            Node n = first;
            if (i == 2)
                n = Find(n, 123, 87, false, false);
            if (i == 6)
                n = Find(n, 112, 54, false, false);
            if (i == 11)
            {
                n = Find(n, 151, 189, false, false);
                if (n != null)
                    n = Find(n, 209, 62, false, false);
            }
            if (n != null && r.cx > 0)
                n = Find(n, r.cx, r.cy, false, false);
            Node mid = n;
            if (i == 6 && n != null)
                n = Find(n, 278, 91, false, false);
            if (i == 14 && n != null)
                n = Find(n, 194, 201, false, false);
            if (n != null)
                n = Find(n, 374, r.end, true, false);
            Node s = Find(i == 14 && mid != null ? mid : first, r.sx, r.sy + 6, false, true);
            if (r.cx > 0)
            {
                Node restart = new Node { w = new World(r, true), path = "" };
                if (i == 6)
                    restart = Find(restart, 278, 91, false, false);
                if (i == 14)
                    restart = Find(restart, 194, 201, false, false);
                if (restart != null)
                    restart = Find(restart, 374, r.end, true, false);
                Console.Write("restart " + (restart != null) + " ");
            }
            Console.Write("mid " + (mid != null) + " ");
            Console.WriteLine("{0}: {1} star {2}", i + 1, n == null ? "FAIL" : n.path.Length.ToString(),
                              s != null);
            if (n != null)
                File.WriteAllBytes("route" + i + ".bin", System.Text.Encoding.ASCII.GetBytes(n.path));
        }
    }
}
