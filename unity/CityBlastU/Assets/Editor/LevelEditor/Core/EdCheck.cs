// U-130a level editor, data core: geometry mistakes (blocks inside each other, floating, cut off from the ground).
using System;
using System.Collections.Generic;
using System.Linq;

namespace CityBlast.LevelEd
{
    public class Issue
    {
        public enum K { Overlap, Floating, NoLink }
        public K kind; public int a, b = -1;   // uid
        public string text;
    }

    public static class EdCheck
    {
        public const double OverlapTol = 0.02, RestTol = 0.03;

        // only what the author added: pairs / blocks that were already so when the level was opened are not listed
        public static List<Issue> New(LevelDoc d) { return Run(d).Where(i => i.kind == Issue.K.Overlap ? !d.okOverlap.Contains(LevelDoc.Pair(i.a, i.b)) : !d.okLoose.Contains(i.a)).ToList(); }

        public static List<Issue> Run(LevelDoc d)
        {
            var r = new List<Issue>(); var B = d.blocks; int N = B.Count;
            var at = new Dictionary<int, int>(); for (int i = 0; i < N; i++) at[B[i].uid] = i;
            var adj = new List<int>[N]; for (int i = 0; i < N; i++) adj[i] = new List<int>();
            var nl = new int[N];
            foreach (var l in EdPhysics.Links(d)) { int a = at[l.a], b = at[l.b]; adj[a].Add(b); adj[b].Add(a); nl[a]++; nl[b]++; }
            for (int i = 0; i < N; i++)
                for (int j = i + 1; j < N; j++)
                {
                    int n; double[] mid; double area, depth;
                    if (!EdPhysics.Touch(B[i], B[j], RestTol, out n, out mid, out area, out depth)) continue;
                    if (depth > OverlapTol && !(B[i].anchor && B[j].anchor))
                        r.Add(new Issue { kind = Issue.K.Overlap, a = B[i].uid, b = B[j].uid, text = Label(d, B[i]) + " chồng vào " + Label(d, B[j]) + " " + depth.ToString("0.00") + " m" });
                    // resting on top of the other: carried even without a link
                    if (n == 1 && area > EdPhysics.LinkMinArea) { if (B[i].spawn[1] > B[j].spawn[1]) adj[j].Add(i); else adj[i].Add(j); }
                }
            var ok = new bool[N]; var q = new Queue<int>();
            for (int i = 0; i < N; i++) if (B[i].anchor || B[i].Bottom < RestTol) { ok[i] = true; q.Enqueue(i); }
            while (q.Count > 0) { int i = q.Dequeue(); foreach (var j in adj[i]) if (!ok[j]) { ok[j] = true; q.Enqueue(j); } }
            for (int i = 0; i < N; i++)
            {
                if (B[i].anchor) continue;
                if (!ok[i]) r.Add(new Issue { kind = Issue.K.Floating, a = B[i].uid, text = Label(d, B[i]) + " lơ lửng, không nối xuống đất" });
                else if (nl[i] == 0 && !B[i].prop) r.Add(new Issue { kind = Issue.K.NoLink, a = B[i].uid, text = Label(d, B[i]) + " chỉ đặt lên, không dính vào khối nào" });
            }
            return r;
        }

        public static string Label(LevelDoc d, EdBlock b) { return EdNames.Mat(b.key) + " (nhà " + (b.bid ?? (b.keep ? "xanh" : "rời")) + ", tầng " + (b.floor + 1) + ")"; }
    }
}
