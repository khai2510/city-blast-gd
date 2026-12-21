// U-130a level editor, data core: every edit. Each one changes the document it is given (the window clones first, for Undo).
using System;
using System.Collections.Generic;
using System.Linq;

namespace CityBlast.LevelEd
{
    public static class EdOps
    {
        static double R4(double v) { return EdPhysics.R4(v); }

        // ------------------------------------------------------------------ buildings
        // id shown to the user: the file's bid; blocks without one (the blue houses, loose drums) are grouped by contact
        public static Dictionary<int, string> Buildings(LevelDoc d)
        {
            var r = new Dictionary<int, string>(); var free = d.blocks.Where(b => b.bid == null).ToList(); int nk = 0, nf = 0;
            foreach (var b in d.blocks) if (b.bid != null) r[b.uid] = b.bid;
            foreach (var b in free)
            {
                if (r.ContainsKey(b.uid)) continue;
                var id = b.keep ? "Nhà xanh " + (++nk) : "Đồ rời " + (++nf); var q = new Queue<EdBlock>(); q.Enqueue(b); r[b.uid] = id;
                while (q.Count > 0)
                {
                    var x = q.Dequeue(); int n; double[] mid; double ar, dp;
                    foreach (var y in free) if (!r.ContainsKey(y.uid) && y.keep == x.keep && EdPhysics.Touch(x, y, 0.1, out n, out mid, out ar, out dp)) { r[y.uid] = id; q.Enqueue(y); }
                }
            }
            return r;
        }

        public static List<int> Building(LevelDoc d, string id) { return Buildings(d).Where(e => e.Value == id).Select(e => e.Key).ToList(); }

        public static string NewBid(LevelDoc d)
        {
            var used = new HashSet<string>(d.blocks.Select(b => b.bid).Where(x => x != null).Concat(d.groups.Select(g => g.bid)));
            for (char c = 'A'; c <= 'Z'; c++) if (!used.Contains(c.ToString())) return c.ToString();
            for (int i = 1; ; i++) if (!used.Contains("N" + i)) return "N" + i;
        }

        public static void Bounds(IEnumerable<EdBlock> bs, out double[] lo, out double[] hi)
        {
            lo = new[] { 1e9, 1e9, 1e9 }; hi = new[] { -1e9, -1e9, -1e9 };
            foreach (var b in bs) for (int a = 0; a < 3; a++) { lo[a] = Math.Min(lo[a], b.Lo(a)); hi[a] = Math.Max(hi[a], b.Hi(a)); }
        }

        // ------------------------------------------------------------------ move / rotate / size
        public static void Move(LevelDoc d, ICollection<int> sel, double dx, double dy, double dz)
        {
            var v = new[] { dx, dy, dz }; if (dx == 0 && dy == 0 && dz == 0) return;
            foreach (var b in d.blocks) if (sel.Contains(b.uid)) for (int a = 0; a < 3; a++) { b.spawn[a] = R4(b.spawn[a] + v[a]); b.p[a] = R4(b.p[a] + v[a]); }
            for (int i = 0; i < d.plan.Count; i++) if (sel.Contains(d.plan[i].uid)) { var e = d.plan[i]; e.p = new[] { R4(e.p[0] + dx), R4(e.p[1] + dy), R4(e.p[2] + dz) }; d.plan[i] = e; }
            d.shapeEdited = true;
        }

        static double[] RotV(double[] v, int ax) { return ax == 1 ? new[] { v[2], v[1], -v[0] } : ax == 0 ? new[] { v[0], -v[2], v[1] } : new[] { -v[1], v[0], v[2] }; }   // +90 deg about x / y / z
        static double[] MulQ(double[] a, double[] b)
        {
            return new[] { a[3] * b[0] + a[0] * b[3] + a[1] * b[2] - a[2] * b[1], a[3] * b[1] - a[0] * b[2] + a[1] * b[3] + a[2] * b[0], a[3] * b[2] + a[0] * b[1] - a[1] * b[0] + a[2] * b[3], a[3] * b[3] - a[0] * b[0] - a[1] * b[1] - a[2] * b[2] };
        }
        static double[] RQ(double[] q) { return q.Select(R4).ToArray(); }

        // a quarter turn about axis ax (1 = upright) round the selection's centre. Links are computed on upright boxes (as the exporter
        // does), so a turned block stays an axis-aligned box: its sizes swap and its decor turns with it. Returns null or the reason.
        // a round piece standing straight looks the same turned; the game stands arch discs up against the wall only while their q is untouched (CityBackdrop.FixWallArchDiscs)
        static bool Upright(EdDecor k) { return (k.g == "cyl" || k.g == "icyl") && Math.Abs(k.s[0] - k.s[2]) < 1e-4 && Math.Abs(k.q[3]) > 0.99999; }

        public static string Rotate90(LevelDoc d, ICollection<int> sel, int ax)
        {
            var bs = d.blocks.Where(b => sel.Contains(b.uid)).ToList(); if (bs.Count == 0) return "Chưa chọn khối nào";
            if (ax != 1 && bs.Any(b => b.cyl)) return "Thùng xăng chỉ xoay quanh trục đứng";
            double[] lo, hi; Bounds(bs, out lo, out hi); var c = new double[3]; for (int a = 0; a < 3; a++) c[a] = Math.Round((lo[a] + hi[a]) / 2 * 20) / 20;
            double s = Math.Sqrt(0.5); var Q = new double[] { 0, 0, 0, s }; Q[ax] = s; var Qi = new double[] { -Q[0], -Q[1], -Q[2], s };
            Func<double[], double[]> rot = v => { var r = RotV(new[] { v[0] - c[0], v[1] - c[1], v[2] - c[2] }, ax); return new[] { R4(r[0] + c[0]), R4(r[1] + c[1]), R4(r[2] + c[2]) }; };
            foreach (var b in bs)
            {
                b.spawn = rot(b.spawn); b.p = rot(b.p); b.h = RotV(b.h, ax).Select(Math.Abs).ToArray();
                b.q = RQ(MulQ(MulQ(Q, b.q), Qi));   // the file's q is the settled pose, a hair off upright
                if (b.kd != null) b.kd = b.kd.Select(k => new EdDecor { g = k.g, color = k.color, s = k.s, o = RotV(k.o, ax).Select(R4).ToArray(), q = ax == 1 && Upright(k) ? k.q : RQ(MulQ(Q, k.q)) }).ToList();
            }
            for (int i = 0; i < d.plan.Count; i++) if (sel.Contains(d.plan[i].uid)) { var e = d.plan[i]; e.p = rot(e.p); d.plan[i] = e; }
            if (ax != 1) { double[] l2, h2; Bounds(bs, out l2, out h2); Move(d, sel, 0, lo[1] - l2[1], 0); }   // laid down: back onto the same floor
            d.shapeEdited = true; return null;
        }

        // full size in metres; the bottom stays where it is; the decor stretches with the block
        public static void Resize(LevelDoc d, EdBlock b, double[] size)
        {
            var h = size.Select(v => R4(Math.Max(0.1, v) / 2)).ToArray(); var k = new double[3]; for (int a = 0; a < 3; a++) k[a] = h[a] / b.h[a];
            double dy = h[1] - b.h[1]; b.h = h; b.spawn[1] = R4(b.spawn[1] + dy); b.p[1] = R4(b.p[1] + dy);
            if (b.kd != null) b.kd = b.kd.Select(p =>
            {
                var s = new double[3];
                for (int i = 0; i < 3; i++) { var e = new double[3]; e[i] = 1; var w = QV(p.q, e); s[i] = R4(p.s[i] * Math.Sqrt(w[0] * w[0] * k[0] * k[0] + w[1] * w[1] * k[1] * k[1] + w[2] * w[2] * k[2] * k[2])); }
                return new EdDecor { g = p.g, color = p.color, q = p.q, s = s, o = new[] { R4(p.o[0] * k[0]), R4(p.o[1] * k[1]), R4(p.o[2] * k[2]) } };
            }).ToList();
            for (int i = 0; i < d.plan.Count; i++) if (d.plan[i].uid == b.uid)
                { var e = d.plan[i]; e.p = new[] { R4(b.p[0] + (e.p[0] - b.p[0]) * k[0]), R4(b.p[1] + (e.p[1] - (b.p[1] - dy)) * k[1]), R4(b.p[2] + (e.p[2] - b.p[2]) * k[2]) }; d.plan[i] = e; }
            b.mass = EdPhysics.Mass(b, d.Mat(b.key)); d.shapeEdited = true;
        }

        static double[] QV(double[] q, double[] v)
        {
            double tx = 2 * (q[1] * v[2] - q[2] * v[1]), ty = 2 * (q[2] * v[0] - q[0] * v[2]), tz = 2 * (q[0] * v[1] - q[1] * v[0]);
            return new[] { v[0] + q[3] * tx + q[1] * tz - q[2] * ty, v[1] + q[3] * ty + q[2] * tx - q[0] * tz, v[2] + q[3] * tz + q[0] * ty - q[1] * tx };
        }

        // ------------------------------------------------------------------ material / colour / protected
        static void NeedMat(LevelDoc d, EdLib lib, string key) { if (d.Mat(key) == null) d.Set("materials", d.root["materials"].With(key, lib.mats[key])); }
        static void NeedGeo(LevelDoc d, EdLib lib, string g) { var kg = d.root["kdGeo"] ?? JV.Obj(); if (kg[g] == null && lib.geos.ContainsKey(g)) d.Set("kdGeo", kg.With(g, lib.geos[g])); }

        // strength follows the material you see: hp = the material's own hp, no hidden multiplier
        public static void SetMaterial(LevelDoc d, EdLib lib, EdBlock b, string key)
        {
            NeedMat(d, lib, key); var m = d.Mat(key); var old = d.Mat(b.key);
            if (old != null && old.Bo("hide") && !m.Bo("hide")) b.kd = null;   // that look was a shell drawn over a hidden core
            b.key = key; b.hp = m.D("hp"); b.color = m.St("color"); b.prop = m.Bo("prop"); b.cyl = key == "tank"; b.anchor = m.St("bond") == "anchor"; b.hard7 = false;
            b.mass = EdPhysics.Mass(b, m); d.shapeEdited = true;
        }
        public static double HpMul(LevelDoc d, EdBlock b) { var m = d.Mat(b.key); double h = m == null ? 0 : m.D("hp"); return h <= 0 || h >= 1e8 ? 1 : b.hp / h; }
        public static void PlainHp(LevelDoc d, ICollection<int> sel) { foreach (var b in d.blocks) if (sel.Contains(b.uid) && !b.anchor) b.hp = d.Mat(b.key).D("hp"); d.shapeEdited = true; }

        public static void SetKeep(LevelDoc d, ICollection<int> sel, bool on, string name)
        {
            string nb = null;   // a blue house has no letter in the file; once it is a target it needs one (score per building, bots)
            foreach (var b in d.blocks) if (sel.Contains(b.uid) && !b.prop) { b.keep = on; if (!on && b.bid == null) b.bid = nb ?? (nb = NewBid(d)); }
            bool any = d.blocks.Any(b => b.keep && !b.anchor);
            d.Set("keepName", any ? JV.S(string.IsNullOrEmpty(name) ? (d.root.St("keepName") ?? "the house") : name) : JV.Null); d.shapeEdited = true;
        }

        public static void AddDecor(LevelDoc d, EdLib lib, EdBlock b, int kind, int ax, int sign)
        {
            var o = new double[3]; var s = new double[3]; int u = ax == 0 ? 2 : 0;
            string g = "box", col = "#5a86a8";
            if (kind == 3) { g = "cone"; col = "#c85c40"; double w = 2 * Math.Min(b.h[0], b.h[2]); o[1] = b.h[1] + w / 2; s = new[] { w, w, w }; }
            else
            {
                if (ax == 1) { ax = 2; u = 0; }
                if (kind == 1) { g = lib.geos.ContainsKey("lit") ? "lit" : "box"; col = "#ffe08a"; }
                if (kind == 2) { col = "#f2ebdc"; s[u] = 2 * b.h[u] + 0.1; s[1] = 0.2; o[1] = b.h[1] - 0.1; } else { s[u] = Math.Min(1.2, 1.2 * b.h[u]); s[1] = Math.Min(1.5, 1.2 * b.h[1]); }
                s[ax] = 0.08; o[ax] = sign * (b.h[ax] + 0.03);
            }
            NeedGeo(d, lib, g); b.kd = new List<EdDecor>(b.kd ?? new List<EdDecor>()) { new EdDecor { g = g, color = col, o = o.Select(R4).ToArray(), q = new double[] { 0, 0, 0, 1 }, s = s.Select(R4).ToArray() } };
        }

        // ------------------------------------------------------------------ add / copy / delete
        public static EdBlock Add(LevelDoc d, EdLib lib, PaletteItem it, double[] centre, string bid, int floor)
        {
            NeedMat(d, lib, it.key); var m = d.Mat(it.key);
            var b = new EdBlock { uid = d.nextUid++, key = it.key, bid = bid, floor = floor, prop = it.prop, anchor = it.anchor, cyl = it.cyl, spawn = centre.Select(R4).ToArray(), h = (double[])it.h.Clone(), q = new double[] { 0, 0, 0, 1 }, hp = m.D("hp"), color = m.St("color") };
            b.p = (double[])b.spawn.Clone(); b.mass = EdPhysics.Mass(b, m);
            var near = d.blocks.FirstOrDefault(x => x.bid == bid && x.keep); if (bid != null && near != null && !it.prop) b.keep = true;   // part of a protected building
            d.blocks.Add(b); d.shapeEdited = true; return b;
        }

        // floor number of a new block of building bid at height y: the one of the nearest block by height
        public static int FloorAt(LevelDoc d, string bid, double y)
        {
            EdBlock best = null; double bd = 1e9; foreach (var b in d.blocks) if (b.bid == bid && !b.anchor) { double e = Math.Abs(b.spawn[1] - y) - (b.h[1] > 0.6 ? b.h[1] : 0); if (e < bd) { bd = e; best = b; } }
            return best == null ? 0 : best.floor;
        }

        // copies keep the pairs that are unlinked on purpose; newBid: per old bid, or null = same building
        public static Dictionary<int, int> Copy(LevelDoc d, ICollection<int> sel, double dx, double dy, double dz, Dictionary<string, string> newBid)
        {
            var map = new Dictionary<int, int>();
            foreach (var b in d.blocks.Where(b => sel.Contains(b.uid)).ToList())
            {
                var c = b.Clone(); c.uid = d.nextUid++; map[b.uid] = c.uid; string nb; if (newBid != null && b.bid != null && newBid.TryGetValue(b.bid, out nb)) c.bid = nb;
                var v = new[] { dx, dy, dz }; for (int a = 0; a < 3; a++) { c.spawn[a] = R4(c.spawn[a] + v[a]); c.p[a] = R4(c.p[a] + v[a]); }
                d.blocks.Add(c); if (d.okLoose.Contains(b.uid)) d.okLoose.Add(c.uid);
            }
            CopyPairs(d.cuts, map); CopyPairs(d.okOverlap, map);
            if (newBid != null)
            {
                foreach (var g in d.groups.ToList()) { string nb; if (newBid.TryGetValue(g.bid, out nb)) d.groups.Add(new EdGroup { bid = nb, src = g.src, shoveAll = g.shoveAll }); }
                foreach (var a in newBid) foreach (var b in newBid) if (d.crossBids.Contains(LevelDoc.BidPair(a.Key, b.Key))) d.crossBids.Add(LevelDoc.BidPair(a.Value, b.Value));
            }
            d.shapeEdited = true; return map;
        }
        static void CopyPairs(HashSet<long> set, Dictionary<int, int> map)
        {
            foreach (var k in set.ToList()) { int a, b; if (map.TryGetValue((int)(k >> 32), out a) && map.TryGetValue((int)(k & 0xffffffff), out b)) set.Add(LevelDoc.Pair(a, b)); }
        }

        public static Dictionary<int, int> CopyBuilding(LevelDoc d, ICollection<int> sel, double dx, double dz)
        {
            var nb = new Dictionary<string, string>();
            foreach (var bid in d.blocks.Where(b => sel.Contains(b.uid) && b.bid != null).Select(b => b.bid).Distinct().ToList())
            { var n = NewBid(d); nb[bid] = n; d.groups.Add(new EdGroup { bid = n, src = JV.Obj() }); }   // hold the letter
            d.groups.RemoveAll(g => nb.ContainsValue(g.bid));
            return Copy(d, sel, dx, 0, dz, nb);
        }

        public static void Delete(LevelDoc d, ICollection<int> sel)
        {
            d.blocks.RemoveAll(b => sel.Contains(b.uid)); d.plan.RemoveAll(e => sel.Contains(e.uid));
            var bids = new HashSet<string>(d.blocks.Where(b => b.bid != null).Select(b => b.bid)); d.groups.RemoveAll(g => !bids.Contains(g.bid));
            if (!d.blocks.Any(b => b.keep && !b.anchor)) d.Set("keepName", JV.Null);
            d.shapeEdited = true;
        }

        // ------------------------------------------------------------------ storeys
        static int NewIssues(LevelDoc d) { return EdCheck.New(d).Count; }
        static double FloorBottom(List<EdBlock> mine, int f) { return mine.Where(b => b.floor == f).Min(b => b.Bottom); }

        // Adds one storey: some storey is copied and everything above it goes up. The storeys are tried from the middle out until one
        // gives no geometry mistake. Returns the result, or null when no storey repeats cleanly.
        public static LevelDoc AddStorey(LevelDoc d0, string bid, out string what)
        {
            int before = NewIssues(d0);
            foreach (int f in Order(d0, bid, true))
            {
                var d = d0.Clone(); var mine = d.blocks.Where(b => b.bid == bid && !b.anchor).ToList(); double H = StoreyH(mine, f); if (H < 0.5) continue;
                var fl = new HashSet<int>(mine.Where(b => b.floor == f).Select(b => b.uid)); var up = new HashSet<int>(mine.Where(b => b.floor > f).Select(b => b.uid));
                var cutsUp = d.cuts.Where(k => fl.Contains((int)(k >> 32)) && up.Contains((int)(k & 0xffffffff)) || up.Contains((int)(k >> 32)) && fl.Contains((int)(k & 0xffffffff))).ToList();
                Move(d, up, 0, H, 0); foreach (var b in d.blocks) if (up.Contains(b.uid)) b.floor++;
                var map = Copy(d, fl, 0, H, 0, null); foreach (var b in d.blocks) if (map.ContainsValue(b.uid)) b.floor = f + 1;
                foreach (var k in cutsUp) { int a = (int)(k >> 32), b = (int)(k & 0xffffffff); d.cuts.Add(LevelDoc.Pair(map.ContainsKey(a) ? map[a] : a, map.ContainsKey(b) ? map[b] : b)); }
                if (NewIssues(d) > before) continue;
                what = "Thêm 1 tầng cao " + H.ToString("0.0") + " m (chép tầng " + (f + 1) + ") cho nhà " + bid; return d;
            }
            what = "Nhà " + bid + " không có tầng nào lặp lại khít được. Hãy chọn các khối của một tầng rồi nhân bản lên trên."; return null;
        }

        public static LevelDoc RemoveStorey(LevelDoc d0, string bid, out string what)
        {
            int before = NewIssues(d0);
            foreach (int f in Order(d0, bid, false))
            {
                var d = d0.Clone(); var mine = d.blocks.Where(b => b.bid == bid && !b.anchor).ToList(); if (mine.Select(b => b.floor).Distinct().Count() < 2) break;
                double H = StoreyH(mine, f); if (H < 0.5) continue;
                Delete(d, new HashSet<int>(mine.Where(b => b.floor == f).Select(b => b.uid))); var up = new HashSet<int>(mine.Where(b => b.floor > f).Select(b => b.uid));
                Move(d, up, 0, -H, 0); foreach (var b in d.blocks) if (up.Contains(b.uid)) b.floor--;
                if (NewIssues(d) > before) continue;
                what = "Bớt tầng " + (f + 1) + " (" + H.ToString("0.0") + " m) của nhà " + bid; return d;
            }
            what = "Nhà " + bid + " không bớt được tầng nào mà vẫn khít. Hãy chọn và xoá từng khối."; return null;
        }
        static double StoreyH(List<EdBlock> mine, int f)
        {
            double y0 = FloorBottom(mine, f); var above = mine.Where(b => b.floor > f).ToList();
            return R4((above.Count > 0 ? above.Min(b => b.Bottom) : mine.Where(b => b.floor == f).Max(b => b.Top)) - y0);
        }
        static List<int> Order(LevelDoc d, string bid, bool add)
        {
            var fs = d.blocks.Where(b => b.bid == bid && !b.anchor).Select(b => b.floor).Distinct().OrderBy(x => x).ToList();
            if (fs.Count == 0) return fs; double mid = (fs.Count - 1) / 2.0;   // a middle storey repeats best; the ground floor (base rule) goes last
            return fs.OrderBy(f => f == fs[0] ? 1 : 0).ThenBy(f => Math.Abs(fs.IndexOf(f) - mid)).ToList();
        }

        // ------------------------------------------------------------------ base rule ("kiểu đế")
        public static readonly string[] BaseNames = { "Theo vật lý", "Đổ nghiêng khi mất 1 trụ", "Đổ nghiêng khi mất 2 trụ cạnh nhau", "Sụp thẳng khi mất 2 trụ" };
        public static int BaseKind(LevelDoc d, string bid)
        {
            var g = d.groups.FirstOrDefault(x => x.bid == bid); if (g == null || g.Rule == "none") return 0;
            return g.Rule == "ring" ? 3 : g.Rule == "tip" ? (g.N <= 1 ? 1 : 2) : -1;
        }
        public static bool SetBase(LevelDoc d, string bid, int kind)
        {
            var g = d.groups.FirstOrDefault(x => x.bid == bid);
            if (g == null)
            {
                g = new EdGroup { bid = bid, src = JV.Parse("{\"bid\":\"\",\"rule\":\"tip\",\"n\":1,\"reach\":1.6,\"hold\":0,\"sag\":0,\"shove\":0,\"via\":false,\"piers\":[],\"skin\":[],\"decks\":[],\"c\":[],\"hh\":[],\"gap\":0}").With("bid", JV.S(bid)) };
                if (EdPhysics.Base(d, g) == null) return false; if (kind == 0) return true; d.groups.Add(g);
            }
            if (EdPhysics.Base(d, g) == null) return false;
            var s = g.src.With("rule", JV.S(kind == 0 ? "none" : kind == 3 ? "ring" : "tip")).With("n", JV.N(kind == 1 ? 1 : 2));
            if (kind == 2) s = s.With("sag", JV.N(1)); if (kind == 1 || kind == 2) { if (s.D("hold") <= 0) s = s.With("hold", JV.N(2.5)); if (s.D("shove") <= 0) s = s.With("shove", JV.N(2)); }
            g.src = s; d.shapeEdited = true; return true;
        }

        // ------------------------------------------------------------------ level settings
        public static void SetTnt(LevelDoc d, int n) { n = Math.Max(1, Math.Min(99, n)); d.Set("stock", d.root["stock"].With("tnt", JV.N(n))); d.Set("tntStart", JV.N(n)); }
        public static void SetTier(LevelDoc d, string t) { d.Set("tier", JV.S(t)); d.Set("hard", JV.B(t == "H" || t == "SH")); d.Set("boss", JV.B(t == "B")); }

        // ------------------------------------------------------------------ easier / harder: visible things only (never hp)
        // Harder: 1) one more pillar on the ground floor of the biggest building that has room; 2) a building that falls after one pillar
        // needs two; 3) one TNT less. Easier: the same three the other way round. The text says exactly what changed.
        public static LevelDoc Harder(LevelDoc d0, out string what)
        {
            int before = NewIssues(d0);
            foreach (var bid in BySize(d0))
            {
                var d = d0.Clone(); var nb = AddPier(d, bid); if (nb == null || NewIssues(d) > before) continue;
                what = "Thêm 1 trụ (" + EdNames.Mat(nb.key) + ") ở tầng trệt nhà " + bid; return d;
            }
            foreach (var bid in BySize(d0)) if (BaseKind(d0, bid) == 1) { var d = d0.Clone(); if (!SetBase(d, bid, 2)) continue; what = "Nhà " + bid + ": trước mất 1 trụ là đổ, giờ phải mất 2 trụ cạnh nhau"; return d; }
            if (d0.Tnt > 4) { var d = d0.Clone(); SetTnt(d, d0.Tnt - 1); what = "Bớt 1 TNT: " + d0.Tnt + " → " + d.Tnt; return d; }
            what = "Không còn gì để làm khó hơn bằng nút này. Hãy sửa kết cấu bằng tay."; return null;
        }

        public static LevelDoc Easier(LevelDoc d0, out string what)
        {
            int before = NewIssues(d0);
            foreach (var bid in BySize(d0)) if (BaseKind(d0, bid) == 2) { var d = d0.Clone(); if (!SetBase(d, bid, 1)) continue; what = "Nhà " + bid + ": trước phải mất 2 trụ cạnh nhau, giờ mất 1 trụ là đổ"; return d; }
            if (d0.Tnt < 30) { var d = d0.Clone(); SetTnt(d, Math.Min(30, d0.Tnt + 2)); what = "Thêm TNT: " + d0.Tnt + " → " + d.Tnt; return d; }
            foreach (var bid in BySize(d0))
            {
                string w; var d = RemoveStorey(d0, bid, out w); if (d != null && NewIssues(d) <= before) { what = w; return d; }
            }
            what = "Không còn gì để làm dễ hơn bằng nút này."; return null;
        }

        static List<string> BySize(LevelDoc d) { return d.blocks.Where(b => b.bid != null && !b.anchor && !b.keep && !b.prop).GroupBy(b => b.bid).OrderByDescending(g => g.Sum(b => b.mass)).Select(g => g.Key).ToList(); }

        // one more ground pillar like the ones there, halfway between two neighbours, where it touches nothing but floor and ceiling
        public static EdBlock AddPier(LevelDoc d, string bid)
        {
            var info = EdPhysics.Base(d, d.groups.FirstOrDefault(g => g.bid == bid) ?? new EdGroup { bid = bid }); if (info == null) return null;
            var at = d.Map(); var P = info.piers.Select(u => at[u]).ToList(); var tries = new List<KeyValuePair<double, EdBlock>>();
            for (int i = 0; i < P.Count; i++) for (int j = i + 1; j < P.Count; j++)
                {
                    var a = P[i]; var b = P[j]; double dx = Math.Abs(a.spawn[0] - b.spawn[0]), dz = Math.Abs(a.spawn[2] - b.spawn[2]);
                    if (Math.Abs(a.spawn[1] - b.spawn[1]) > 0.01 || Math.Min(dx, dz) > 0.3) continue;   // along one face
                    var c = a.Clone(); c.spawn[0] = R4((a.spawn[0] + b.spawn[0]) / 2); c.spawn[2] = R4((a.spawn[2] + b.spawn[2]) / 2); tries.Add(new KeyValuePair<double, EdBlock>(-Math.Max(dx, dz), c));
                }
            foreach (var t in tries.OrderBy(t => t.Key))
            {
                var c = t.Value; bool hit = false, under = false; int n; double[] mid; double ar, dp;
                foreach (var o in d.blocks)
                    if (EdPhysics.Touch(c, o, 0.03, out n, out mid, out ar, out dp))
                    { if (dp > EdCheck.OverlapTol) { hit = true; break; } if (!o.anchor && n == 1 && o.spawn[1] > c.spawn[1] && ar > 0.01) under = true; }
                if (hit || !under) continue;
                c.uid = d.nextUid++; c.p = (double[])c.spawn.Clone(); c.hp = d.Mat(c.key).D("hp"); d.blocks.Add(c); d.shapeEdited = true; return c;
            }
            return null;
        }

        // ------------------------------------------------------------------ snapping
        // Rounds a move to the grid, then lets each axis catch a face of a nearby block (face to face, or flush) within `reach` metres.
        public static double[] Snap(LevelDoc d, ICollection<int> sel, double[] mv, double grid, double reach)
        {
            double[] lo, hi; Bounds(d.blocks.Where(b => sel.Contains(b.uid)), out lo, out hi); return SnapBox(d, sel, lo, hi, mv, grid, reach);
        }

        public static double[] SnapBox(LevelDoc d, ICollection<int> skip, double[] lo, double[] hi, double[] mv, double grid, double reach)
        {
            var r = (double[])mv.Clone();
            for (int a = 0; a < 3; a++) if (mv[a] != 0 && grid > 0) r[a] = Math.Round(mv[a] / grid) * grid;
            if (reach > 0)
                for (int a = 0; a < 3; a++)
                {
                    if (mv[a] == 0) continue; double best = reach, val = r[a];
                    foreach (var b in d.blocks)
                    {
                        if (skip.Contains(b.uid)) continue; bool near = true;
                        for (int o = 0; o < 3; o++) if (o != a && (lo[o] + mv[o] > b.Hi(o) + 0.35 || hi[o] + mv[o] < b.Lo(o) - 0.35)) { near = false; break; }
                        if (!near) continue;
                        foreach (var c in new[] { b.Lo(a) - hi[a], b.Hi(a) - lo[a], b.Lo(a) - lo[a], b.Hi(a) - hi[a] }) if (Math.Abs(c - mv[a]) < best) { best = Math.Abs(c - mv[a]); val = c; }
                    }
                    if (a == 1 && Math.Abs(-lo[1] - mv[1]) < best) val = -lo[1];   // the ground
                    r[a] = val;
                }
            for (int a = 0; a < 3; a++) r[a] = R4(r[a]);
            return r;
        }

        // nearest block hit by a ray (file coordinates)
        public static EdBlock Ray(LevelDoc d, double[] o, double[] v, out double dist, out int ax, out int sign)
        {
            EdBlock hit = null; dist = 1e9; ax = 1; sign = 1;
            foreach (var b in d.blocks)
            {
                double t0 = 0, t1 = 1e9; int a0 = -1, s0 = 0; bool ok = true;
                for (int a = 0; a < 3 && ok; a++)
                {
                    if (Math.Abs(v[a]) < 1e-9) { if (o[a] < b.Lo(a) || o[a] > b.Hi(a)) ok = false; continue; }
                    double u = (b.Lo(a) - o[a]) / v[a], w = (b.Hi(a) - o[a]) / v[a]; int s = -1; if (u > w) { var x = u; u = w; w = x; s = 1; }
                    if (u > t0) { t0 = u; a0 = a; s0 = s; } if (w < t1) t1 = w; if (t0 > t1) ok = false;
                }
                if (ok && a0 >= 0 && t0 < dist) { dist = t0; hit = b; ax = a0; sign = s0; }
            }
            return hit;
        }

        // where a new block of half size h goes when the user points at a face (host null = the ground at `at`)
        public static double[] PlaceOn(LevelDoc d, double[] h, double[] at, EdBlock host, int ax, int sign, double grid)
        {
            var c = new double[3]; for (int a = 0; a < 3; a++) c[a] = grid > 0 ? Math.Round(at[a] / grid) * grid : at[a];
            if (host == null) { c[1] = h[1]; return c.Select(R4).ToArray(); }
            c[ax] = (sign > 0 ? host.Hi(ax) : host.Lo(ax)) + sign * h[ax];
            if (ax != 1) c[1] = host.Bottom + h[1];
            var lo = new double[3]; var hi = new double[3]; for (int a = 0; a < 3; a++) { lo[a] = c[a] - h[a]; hi[a] = c[a] + h[a]; }
            for (int a = 0; a < 3; a++)
            {   // sideways: flush with the host's edges or centred on it when close
                if (a == ax || a == 1) continue; double best = 0.3, v = 0;
                foreach (var e in new[] { host.Lo(a) - lo[a], host.Hi(a) - hi[a], host.spawn[a] - c[a] }) if (Math.Abs(e) < best) { best = Math.Abs(e); v = e; }
                c[a] += v;
            }
            return c.Select(R4).ToArray();
        }

        // ------------------------------------------------------------------ templates
        public static string MakeTemplate(LevelDoc d, ICollection<int> sel, string name)
        {
            var bs = d.blocks.Where(b => sel.Contains(b.uid)).ToList(); double[] lo, hi; Bounds(bs, out lo, out hi); double cx = R4((lo[0] + hi[0]) / 2), cz = R4((lo[2] + hi[2]) / 2);
            var o = JV.Obj(); o.Put("format", JV.S("cityblast-building/1")); o.Put("name", JV.S(name)); var B = JV.Arr(); var idx = new Dictionary<int, int>();
            foreach (var b in bs) { var c = b.Clone(); c.spawn[0] = R4(c.spawn[0] - cx); c.spawn[2] = R4(c.spawn[2] - cz); c.p[0] = R4(c.p[0] - cx); c.p[2] = R4(c.p[2] - cz); idx[b.uid] = B.arr.Count; B.arr.Add(c.Write(B.arr.Count)); }
            o.Put("blocks", B); Func<HashSet<long>, JV> pairs = set => { var a = JV.Arr(); foreach (var k in set) { int x = (int)(k >> 32), y = (int)(k & 0xffffffff); if (idx.ContainsKey(x) && idx.ContainsKey(y)) a.arr.Add(JV.Ints(new[] { idx[x], idx[y] })); } return a; };
            o.Put("cuts", pairs(d.cuts)); o.Put("okOverlap", pairs(d.okOverlap)); o.Put("okLoose", JV.Ints(d.okLoose.Where(idx.ContainsKey).Select(u => idx[u])));
            var bids = new HashSet<string>(bs.Where(b => b.bid != null).Select(b => b.bid)); var G = JV.Arr(); foreach (var g in d.groups) if (bids.Contains(g.bid)) G.arr.Add(g.src.With("shoveAll", JV.B(g.shoveAll))); o.Put("groups", G);
            var X = JV.Arr(); foreach (var c in d.crossBids) { var s = c.Split('|'); if (bids.Contains(s[0]) && bids.Contains(s[1])) { var a = JV.Arr(); a.arr.Add(JV.S(s[0])); a.arr.Add(JV.S(s[1])); X.arr.Add(a); } } o.Put("crossBids", X);
            var M = JV.Obj(); foreach (var k in bs.Select(b => b.key).Distinct()) M.Put(k, d.Mat(k)); o.Put("materials", M);
            var K = JV.Obj(); var kg = d.root["kdGeo"]; foreach (var g in bs.Where(b => b.kd != null).SelectMany(b => b.kd).Select(p => p.g).Distinct()) if (kg != null && kg[g] != null) K.Put(g, kg[g]); o.Put("kdGeo", K);
            if (bs.Any(b => b.keep)) o.Put("keepName", d.root["keepName"] ?? JV.Null);
            return o.Write();
        }

        // drops a template with its centre at (x, z); returns the new blocks
        public static List<int> Insert(LevelDoc d, JV t, double x, double z)
        {
            if (t.St("format") != "cityblast-building/1") throw new FormatException("Không phải file mẫu toà nhà");
            var nb = new Dictionary<string, string>(); var added = new List<int>(); int u0 = d.nextUid;
            foreach (var o in t["blocks"].arr)
            {
                var b = EdBlock.Read(o); b.uid = d.nextUid++; b.spawn[0] = R4(b.spawn[0] + x); b.spawn[2] = R4(b.spawn[2] + z); b.p[0] = R4(b.p[0] + x); b.p[2] = R4(b.p[2] + z);
                if (b.bid != null) { string n; if (!nb.TryGetValue(b.bid, out n)) nb[b.bid] = n = NewBid(d); b.bid = n; }
                d.blocks.Add(b); added.Add(b.uid);
                if (d.Mat(b.key) == null) d.Set("materials", d.root["materials"].With(b.key, t["materials"][b.key]));
            }
            foreach (var e in t["kdGeo"].obj) { var kg = d.root["kdGeo"] ?? JV.Obj(); if (kg[e.Key] == null) d.Set("kdGeo", kg.With(e.Key, e.Value)); }
            Action<string, HashSet<long>> pr = (k, set) => { foreach (var e in t[k].arr) set.Add(LevelDoc.Pair(u0 + (int)e.arr[0].Num(), u0 + (int)e.arr[1].Num())); };
            pr("cuts", d.cuts); pr("okOverlap", d.okOverlap); foreach (var e in t["okLoose"].arr) d.okLoose.Add(u0 + (int)e.Num());
            foreach (var g in t["groups"].arr) d.groups.Add(new EdGroup { bid = nb[g.St("bid")], shoveAll = g.Bo("shoveAll"), src = g.Without("shoveAll") });
            foreach (var e in t["crossBids"].arr) d.crossBids.Add(LevelDoc.BidPair(nb[e.arr[0].Str()], nb[e.arr[1].Str()]));
            if (t.Has("keepName") && !d.root.Has("keepName")) d.Set("keepName", t["keepName"]);
            d.shapeEdited = true; return added;
        }

        // an empty level with the same physics tables as `like`
        public static LevelDoc NewLevel(LevelDoc like, int slot, string name)
        {
            var r = like.root; foreach (var k in new[] { "blocks", "links", "groups", "plan" }) r = r.With(k, JV.Arr());
            r = r.With("slot", JV.N(slot)).With("name", JV.S(name)).With("hint", JV.Null).With("ftip", JV.Null).With("yaw", JV.N(0)).With("keepName", JV.Null).With("rules", JV.Obj()).With("dbl", JV.B(false)).With("web", JV.Null)
                .With("target", JV.N(0.85)).With("keepMax", JV.N(0.05)).With("maxWaves", JV.N(99)).With("pad", JV.Parse("{\"dx\":0,\"dz\":0,\"r\":18}")).With("materials", JV.Obj()).With("kdGeo", JV.Obj()).Without("handEdited");
            var d = new LevelDoc { root = r, shapeEdited = true }; SetTier(d, "N"); SetTnt(d, 20); return d;
        }

        // the sand pad: big enough for everything that is not a loose object
        public static void FitPad(LevelDoc d)
        {
            var bs = d.blocks.Where(b => !b.prop).ToList(); if (bs.Count == 0) return; double[] lo, hi; Bounds(bs, out lo, out hi); double x = R4((lo[0] + hi[0]) / 2), z = R4((lo[2] + hi[2]) / 2);
            var p = JV.Obj(); p.Put("dx", JV.N(x)); p.Put("dz", JV.N(z)); p.Put("r", JV.N(Math.Ceiling(PadNeed(bs, x, z) * 2) / 2)); d.Set("pad", p);
        }
        static double PadNeed(List<EdBlock> bs, double x, double z) { return bs.Max(b => Math.Sqrt(Math.Pow(Math.Abs(b.spawn[0] - x) + b.h[0], 2) + Math.Pow(Math.Abs(b.spawn[2] - z) + b.h[2], 2))); }
        public static bool PadOk(LevelDoc d)
        {
            var bs = d.blocks.Where(b => !b.prop).ToList(); if (bs.Count == 0) return true; var p = d.root["pad"]; bool has = p != null && p.kind == JV.K.Obj;
            return PadNeed(bs, has ? p.D("dx") : 0, has ? p.D("dz") : 0) <= (has ? p.D("r", 12) : 14) + 0.5;   // the bench's own rule
        }
    }
}
