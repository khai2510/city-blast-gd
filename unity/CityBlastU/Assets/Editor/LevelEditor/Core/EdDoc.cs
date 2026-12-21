// U-130a level editor, data core: one level (Resources/Levels/Lxx.json, format cityblast-level/1) as an editable document.
// Coordinates here are the FILE's (three.js frame); Unity shows them with z mirrored (LevelData does the same).
using System;
using System.Collections.Generic;
using System.Linq;

namespace CityBlast.LevelEd
{
    public class EdDecor   // one decor piece riding on a block (blocks[].kd)
    {
        public string g, color; public double[] o, q, s;
        public static EdDecor Read(JV a)
        {
            var x = a.arr; Func<int, int, double[]> f = (i, n) => Enumerable.Range(i, n).Select(k => x[k].Num()).ToArray();
            return new EdDecor { g = x[0].Str(), color = x[1].Str(), o = f(2, 3), q = f(5, 4), s = f(9, 3) };
        }
        public JV Write()
        {
            var r = JV.Arr(); r.arr.Add(JV.S(g)); r.arr.Add(JV.S(color));
            foreach (var v in o.Concat(q).Concat(s)) r.arr.Add(JV.N(v));
            return r;
        }
    }

    public class EdBlock
    {
        public int uid, floor;
        public string key, bid, color;
        public bool keep, prop, anchor, weak, hard7, cyl;
        public double[] spawn, p, q, h;
        public double hp, mass;
        public List<EdDecor> kd;   // never changed in place
        public JV src;             // the block as read: unknown fields survive

        public double Bottom { get { return spawn[1] - h[1]; } }
        public double Top { get { return spawn[1] + h[1]; } }
        public double Lo(int a) { return spawn[a] - h[a]; }
        public double Hi(int a) { return spawn[a] + h[a]; }

        public EdBlock Clone()
        {
            var b = (EdBlock)MemberwiseClone();
            b.spawn = (double[])spawn.Clone(); b.p = (double[])p.Clone(); b.q = (double[])q.Clone(); b.h = (double[])h.Clone();
            return b;
        }

        public static EdBlock Read(JV o)
        {
            var b = new EdBlock
            {
                src = o, key = o.St("key"), bid = o.St("bid"), floor = o.I("floor"), keep = o.Bo("keep"), prop = o.Bo("prop"), anchor = o.Bo("anchor"),
                weak = o.Bo("weak"), hard7 = o.Bo("hard7"), cyl = o.Bo("cyl"), spawn = o.Ds("spawn"), p = o.Ds("p"), q = o.Ds("q"), h = o.Ds("h"),
                hp = o.D("hp"), mass = o.D("mass"), color = o.St("color")
            };
            if (b.p == null) b.p = (double[])b.spawn.Clone();
            if (b.q == null) b.q = new double[] { 0, 0, 0, 1 };
            var k = o["kd"]; if (k != null && k.arr != null) b.kd = k.arr.Select(EdDecor.Read).ToList();
            return b;
        }

        public JV Write(int i)
        {
            var o = src != null ? src.Shallow() : JV.Obj();
            o.Put("i", JV.N(i)); o.Put("key", JV.S(key)); o.Put("bid", JV.S(bid)); o.Put("floor", JV.N(floor)); o.Put("keep", JV.B(keep)); o.Put("prop", JV.B(prop));
            o.Put("anchor", JV.B(anchor)); o.Put("weak", JV.B(weak)); o.Put("hard7", JV.B(hard7)); o.Put("cyl", JV.B(cyl));
            o.Put("spawn", JV.Nums(spawn)); o.Put("p", JV.Nums(p)); o.Put("q", JV.Nums(q)); o.Put("h", JV.Nums(h));
            o.Put("hp", JV.N(hp)); o.Put("mass", JV.N(mass)); o.Put("color", JV.S(color));
            if (kd != null && kd.Count > 0) { var a = JV.Arr(); foreach (var d in kd) a.arr.Add(d.Write()); o.Put("kd", a); }
            else o = o.Without("kd");
            return o;
        }
    }

    public class EdLink { public int a, b, n, sign; public double[] a1, a2; public double k, t, s, m, c, area; public string type; }   // a, b = uid

    public class EdGroup   // the base rule of one building ("kiểu đế")
    {
        public JV src; public string bid; public bool shoveAll;
        public string Rule { get { return src.St("rule"); } }
        public int N { get { return src.I("n", 2); } }
    }

    public struct PlanPt { public int uid; public double[] p; }

    public class LevelDoc
    {
        public JV root;                       // everything except blocks / links / groups / plan is read and written here
        public List<EdBlock> blocks = new List<EdBlock>();
        public List<EdGroup> groups = new List<EdGroup>();
        public List<PlanPt> plan = new List<PlanPt>();
        public int nextUid;
        // pairs that touch but have no link in the file on purpose (a crown that only rests on its core...): they stay unlinked
        public HashSet<long> cuts = new HashSet<long>();
        public Dictionary<long, JV> rawLinks = new Dictionary<long, JV>();   // the links as read (shared, never changed)
        public HashSet<string> crossBids = new HashSet<string>();   // buildings that are tied together in the file (a bridge between towers)
        // what was already so when the level was opened: not reported as a mistake
        public HashSet<long> okOverlap = new HashSet<long>();
        public HashSet<int> okLoose = new HashSet<int>();
        public bool shapeEdited;   // blocks changed since the export: the stored web result no longer applies

        public static long Pair(int a, int b) { return a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a; }
        public static string BidPair(string a, string b) { a = a ?? ""; b = b ?? ""; return string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; }

        public int Slot { get { return root.I("slot"); } }
        public string Name { get { return root.St("name") ?? ""; } }
        public int Tnt { get { var s = root["stock"]; return s == null ? 0 : s.I("tnt"); } }
        public string Tier { get { return root.St("tier"); } }
        public JV Mat(string key) { var m = root["materials"]; return m == null ? null : m[key]; }
        public EdBlock ByUid(int uid) { foreach (var b in blocks) if (b.uid == uid) return b; return null; }
        public Dictionary<int, EdBlock> Map() { return blocks.ToDictionary(b => b.uid); }
        public void Set(string k, JV v) { root = root.With(k, v); }

        public LevelDoc Clone()
        {
            var d = (LevelDoc)MemberwiseClone();
            d.blocks = blocks.Select(b => b.Clone()).ToList();
            d.groups = groups.Select(g => new EdGroup { src = g.src, bid = g.bid, shoveAll = g.shoveAll }).ToList();
            d.plan = new List<PlanPt>(plan);
            d.cuts = new HashSet<long>(cuts); d.crossBids = new HashSet<string>(crossBids);
            d.okOverlap = new HashSet<long>(okOverlap); d.okLoose = new HashSet<int>(okLoose);
            return d;
        }

        // ------------------------------------------------------------------ read
        public static LevelDoc Load(string text)
        {
            var r = JV.Parse(text);
            if (r["blocks"] == null || r["materials"] == null || r["constants"] == null) throw new FormatException("Không phải file màn City Blast");
            var d = new LevelDoc { root = r };
            foreach (var o in r["blocks"].arr) { var b = EdBlock.Read(o); b.uid = d.nextUid++; d.blocks.Add(b); }
            foreach (var l in r["links"].arr)
            {
                int a = l.I("a"), b = l.I("b"); d.rawLinks[Pair(a, b)] = l;
                if (!d.blocks[a].anchor && !d.blocks[b].anchor && d.blocks[a].bid != d.blocks[b].bid) d.crossBids.Add(BidPair(d.blocks[a].bid, d.blocks[b].bid));
            }
            // touching pairs without a link: cut on purpose
            foreach (var l in EdPhysics.Links(d)) if (!d.rawLinks.ContainsKey(Pair(l.a, l.b))) d.cuts.Add(Pair(l.a, l.b));
            if (r["groups"] != null && r["groups"].arr != null)
                foreach (var g in r["groups"].arr)
                {
                    var G = new EdGroup { src = g, bid = g.St("bid") };
                    var c = EdPhysics.Base(d, G);
                    if (c != null)
                    {
                        var want = g["decks"].arr.Select(x => (int)x.Num()).ToList();
                        if (!want.SequenceEqual(c.decks)) { G.shoveAll = true; var c2 = EdPhysics.Base(d, G); if (!want.SequenceEqual(c2.decks)) G.shoveAll = want.Count > c.decks.Count; }
                    }
                    d.groups.Add(G);
                }
            if (r["plan"] != null && r["plan"].arr != null) foreach (var e in r["plan"].arr) d.plan.Add(new PlanPt { uid = e.I("i"), p = e.Ds("p") });
            var ed = r["_editor"];
            if (ed != null)
            {   // a draft: what counts as "already so" was fixed when the level was first opened
                foreach (var e in ed["okOverlap"].arr) d.okOverlap.Add(Pair((int)e.arr[0].Num(), (int)e.arr[1].Num()));
                foreach (var e in ed["okLoose"].arr) d.okLoose.Add((int)e.Num());
                d.shapeEdited = ed.Bo("shapeEdited"); d.root = r.Without("_editor");
            }
            else foreach (var i in EdCheck.Run(d)) { if (i.kind == Issue.K.Overlap) d.okOverlap.Add(Pair(i.a, i.b)); else d.okLoose.Add(i.a); }
            return d;
        }

        // ------------------------------------------------------------------ write
        // draft = true keeps the editor's notes ("_editor"); handEdited marks the file so export-levels.js refuses to overwrite it
        public string Save(bool draft, string handEdited)
        {
            var idx = new Dictionary<int, int>(); for (int i = 0; i < blocks.Count; i++) idx[blocks[i].uid] = i;
            var o = root.Shallow();
            var B = JV.Arr(); for (int i = 0; i < blocks.Count; i++) B.arr.Add(blocks[i].Write(i)); o.Put("blocks", B);
            var ls = EdPhysics.Links(this); var L = JV.Arr();
            foreach (var l in ls) L.arr.Add(WriteLink(l, idx)); o.Put("links", L);
            var G = JV.Arr(); foreach (var g in groups) { var w = WriteGroup(g, idx); if (w != null) G.arr.Add(w); }
            o.Put("groups", G);
            if (root["plan"] != null || plan.Count > 0)
            {
                var P = JV.Arr();
                foreach (var e in plan) if (idx.ContainsKey(e.uid)) { var x = JV.Obj(); x.Put("i", JV.N(idx[e.uid])); x.Put("p", JV.Nums(e.p)); P.arr.Add(x); }
                o.Put("plan", P);
            }
            if (o["counts"] != null)
            {
                var c = o["counts"].Shallow(); c.Put("blocks", JV.N(blocks.Count)); c.Put("links", JV.N(L.arr.Count)); c.Put("groups", JV.N(G.arr.Count));
                c.Put("kd", JV.N(blocks.Sum(b => b.kd == null ? 0 : b.kd.Count))); o.Put("counts", c);
            }
            if (shapeEdited && o["web"] != null) o.Put("web", JV.Null);
            if (draft)
            {
                var e = JV.Obj(); var ov = JV.Arr();
                foreach (var k in okOverlap) { int a = (int)(k >> 32), b = (int)(k & 0xffffffff); if (idx.ContainsKey(a) && idx.ContainsKey(b)) ov.arr.Add(JV.Ints(new[] { idx[a], idx[b] })); }
                e.Put("okOverlap", ov); e.Put("okLoose", JV.Ints(okLoose.Where(idx.ContainsKey).Select(u => idx[u]))); e.Put("shapeEdited", JV.B(shapeEdited));
                o.Put("_editor", e);
            }
            if (handEdited != null) o.Put("handEdited", JV.S(handEdited));
            return o.Write();
        }

        JV WriteLink(EdLink l, Dictionary<int, int> idx)
        {
            int ia = idx[l.a], ib = idx[l.b]; JV raw;
            if (rawLinks.TryGetValue(Pair(l.a, l.b), out raw) && EdPhysics.Same(l, raw))
            {   // the pair did not change: keep the exported numbers (computed there from unrounded positions)
                if (raw.I("a") == ia && raw.I("b") == ib) return raw;
                var r = raw.Shallow(); r.Put("a", JV.N(ia)); r.Put("b", JV.N(ib)); return r;
            }
            var o = JV.Obj(); o.Put("a", JV.N(ia)); o.Put("b", JV.N(ib)); o.Put("a1", JV.Nums(l.a1)); o.Put("a2", JV.Nums(l.a2)); o.Put("n", JV.N(l.n)); o.Put("sign", JV.N(l.sign));
            o.Put("k", JV.N(l.k)); var c = JV.Obj(); c.Put("t", JV.N(l.t)); c.Put("s", JV.N(l.s)); c.Put("m", JV.N(l.m)); c.Put("c", JV.N(l.c)); o.Put("cap", c);
            return o;
        }

        JV WriteGroup(EdGroup g, Dictionary<int, int> idx)
        {
            var c = EdPhysics.Base(this, g); if (c == null) return null;   // no pillar left on the ground floor: no base rule
            var o = g.src.Shallow(); Func<List<int>, JV> ids = u => JV.Ints(u.Select(x => idx[x]));
            o.Put("bid", JV.S(g.bid)); o.Put("piers", ids(c.piers)); o.Put("skin", ids(c.skin)); o.Put("decks", ids(c.decks));
            // centre / half size / gap: exported from unrounded positions, so keep them while they still agree
            Func<string, double[], bool> same = (k, v) => { var x = g.src.Ds(k); return x != null && x.Length == 2 && Math.Abs(x[0] - v[0]) < 3e-4 && Math.Abs(x[1] - v[1]) < 3e-4; };
            if (!same("c", c.c)) o.Put("c", JV.Nums(c.c)); if (!same("hh", c.hh)) o.Put("hh", JV.Nums(c.hh)); if (Math.Abs(g.src.D("gap") - c.gap) > 3e-4) o.Put("gap", JV.N(c.gap));
            return o;
        }
    }
}
