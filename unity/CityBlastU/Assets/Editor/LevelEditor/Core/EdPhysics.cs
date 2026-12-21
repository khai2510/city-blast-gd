// U-130a level editor, data core: mass, links and base groups with the web game's formulas, the ones export-levels.js dumps
// (web build: overlapInfo / bondType / bondCaps / bondStiff / linkAll, levels6 v15 BASE setup(); tables come from the level file).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CityBlast.LevelEd
{
    public static class EdPhysics
    {
        public static double R4(double v) { return Math.Floor(v * 1e4 + 0.5) / 1e4; }
        public const double LinkTol = 0.03 - 1e-6, LinkMinArea = 0.01;   // web: 0.03; gaps of exactly 3 cm (L24, L30) are not links there

        // the box volume x density; the fuel tank is a cylinder (x pi / 4)
        public static double Mass(EdBlock b, JV mat) { return R4(8 * b.h[0] * b.h[1] * b.h[2] * mat.D("density") * (b.cyl ? Math.PI / 4 : 1)); }

        public static string BondType(string a, string b)
        {
            if (a == "anchor") a = b; if (b == "anchor") b = a;
            if (a == "glass" || b == "glass") return "glass";
            if (a == "panel" || b == "panel") return "panel";
            if (a == "steel" && b == "steel") return "steel";
            if (a == "steel" || b == "steel" || a == "core" || b == "core") return "core";
            if (a == "masonry" || b == "masonry") return "masonry";
            return "concrete";
        }

        // contact of two boxes: axis n of the smallest overlap, centre, patch area; null when they are more than tol apart
        public static bool Touch(EdBlock a, EdBlock b, double tol, out int n, out double[] mid, out double area, out double depth)
        {
            n = -1; mid = null; area = 0; depth = 1e9; var m = new double[3]; var ov = new double[3];
            for (int i = 0; i < 3; i++)
            {
                double lo = Math.Max(a.Lo(i), b.Lo(i)), hi = Math.Min(a.Hi(i), b.Hi(i));
                ov[i] = hi - lo; if (ov[i] < -tol) return false;
                m[i] = (lo + hi) / 2; if (ov[i] < depth) { depth = ov[i]; n = i; }
            }
            mid = m; area = 1; for (int k = 0; k < 3; k++) if (k != n) area *= Math.Max(0, ov[k]);
            return true;
        }

        // every link of the level, in the exporter's order; pairs cut on purpose (doc.cuts) are left out
        public static List<EdLink> Links(LevelDoc d)
        {
            var r = new List<EdLink>(); var B = d.blocks; var bonds = d.root["bonds"]; var K = d.root["constants"]["bondK"]; double A0 = d.root["constants"].D("bondA0", 0.384);
            var bond = new string[B.Count]; for (int i = 0; i < bond.Length; i++) { var m = d.Mat(B[i].key); bond[i] = m == null ? "concrete" : m.St("bond"); }
            for (int i = 0; i < B.Count; i++)
                for (int j = i + 1; j < B.Count; j++)
                {
                    var a = B[i]; var b = B[j];
                    if (a.prop || b.prop || (a.anchor && b.anchor) || a.keep != b.keep) continue;
                    int n; double[] mid; double area, depth;
                    if (!Touch(a, b, LinkTol, out n, out mid, out area, out depth) || area < LinkMinArea) continue;
                    long pk = LevelDoc.Pair(a.uid, b.uid);
                    if (d.cuts.Contains(pk)) continue;
                    // two buildings side by side are not one structure (the web's `bg`), unless the level ties them together (a bridge)
                    if (!a.anchor && !b.anchor && a.bid != b.bid && !d.rawLinks.ContainsKey(pk) && !d.crossBids.Contains(LevelDoc.BidPair(a.bid, b.bid))) continue;
                    var ty = BondType(bond[i], bond[j]); var cap = bonds[ty]; if (cap == null) continue;
                    double ar = area / A0, w = (a.weak || b.weak ? 0.6 : 1) * ar;
                    var l = new EdLink { a = a.uid, b = b.uid, n = n, sign = b.spawn[n] > a.spawn[n] ? 1 : -1, area = area, type = ty, a1 = new double[3], a2 = new double[3],
                        k = K.D(ty) * ar, t = cap.D("t") * w, s = cap.D("s") * w, m = cap.D("m") * w, c = cap.D("c") * w };
                    for (int x = 0; x < 3; x++) { l.a1[x] = R4(mid[x] - a.spawn[x]); l.a2[x] = R4(mid[x] - b.spawn[x]); }
                    r.Add(l);
                }
            return r;
        }

        // the computed link equals the exported one (positions are rounded to 0.1 mm in the file, so the area differs a little)
        public static bool Same(EdLink l, JV raw)
        {
            if (raw.I("n") != l.n || raw.I("sign") != l.sign) return false;
            bool flip = false; var a1 = raw.Ds("a1"); var a2 = raw.Ds("a2");
            for (int x = 0; x < 3; x++) if (Math.Abs(a1[x] - l.a1[x]) > 3e-4 || Math.Abs(a2[x] - l.a2[x]) > 3e-4) flip = true;
            if (flip) return false;
            var c = raw["cap"]; Func<double, double, bool> eq = (p, q) => Math.Abs(p - q) <= 5e-3 * Math.Max(Math.Abs(p), Math.Abs(q));
            return eq(raw.D("k"), l.k) && eq(c.D("t"), l.t) && eq(c.D("s"), l.s) && eq(c.D("m"), l.m) && eq(c.D("c"), l.c);
        }

        // ------------------------------------------------------------------ base rule groups (web BASE setup)
        static readonly Regex WALLK = new Regex("glass|pan|wall|bkw|wwall|cpan|door|sign|tank|roof");
        public static bool Upright(EdBlock b) { return !b.anchor && !b.prop && !b.keep && b.h[1] > 0.8 && b.h[1] > 1.4 * Math.Max(b.h[0], b.h[2]) && !WALLK.IsMatch(b.key); }

        public class BaseInfo { public List<int> piers, skin, decks; public double[] c, hh; public double gap; public int floor; }

        public static BaseInfo Base(LevelDoc d, EdGroup g)
        {
            var mine = d.blocks.Where(b => b.bid == g.bid && !b.anchor && !b.prop && !b.keep).ToList(); var up = mine.Where(Upright).ToList();
            if (up.Count == 0) return null;
            int f0 = up.Min(b => b.floor); var P = up.Where(b => b.floor == f0).ToList();
            double cx = P.Sum(b => b.spawn[0]) / P.Count, cz = P.Sum(b => b.spawn[2]) / P.Count, hx = 0.01, hz = 0.01, gap = 1e9;
            foreach (var b in P) { hx = Math.Max(hx, Math.Abs(b.spawn[0] - cx)); hz = Math.Max(hz, Math.Abs(b.spawn[2] - cz)); }
            foreach (var a in P) foreach (var b in P) if (a != b) gap = Math.Min(gap, Math.Sqrt((a.spawn[0] - b.spawn[0]) * (a.spawn[0] - b.spawn[0]) + (a.spawn[2] - b.spawn[2]) * (a.spawn[2] - b.spawn[2])));
            var decks = mine.Where(b => b.floor == f0 && b.h[1] < 0.6 && b.spawn[1] > P[0].spawn[1]).ToList();
            if (g.shoveAll) { double y0 = Math.Max(0, decks.Count > 0 ? decks.Max(b => b.spawn[1]) : 0); decks = decks.Concat(mine.Where(b => b.spawn[1] > y0 + 0.5 && !decks.Contains(b)).ToList()).ToList(); }
            return new BaseInfo { floor = f0, piers = P.Select(b => b.uid).ToList(), skin = mine.Where(b => b.floor == f0 && !Upright(b) && b.h[1] > 0.8).Select(b => b.uid).ToList(),
                decks = decks.Select(b => b.uid).ToList(), c = new[] { R4(cx), R4(cz) }, hh = new[] { R4(hx), R4(hz) }, gap = R4(gap) };
        }
    }
}
