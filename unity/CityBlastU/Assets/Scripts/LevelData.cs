// Level files written by unity/tools/export-levels.js (format cityblast-level/1), loaded from Resources/Levels/Lxx.json.
// Coordinates: three.js is right-handed, Unity is left-handed. Every position is mirrored on z (x, y, -z); a rotation
// (x, y, z, w) becomes (-x, -y, z, w). A bond on the z axis (n == 2) flips its sign. Nothing else changes.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class MatDef
    {
        public string key, bond;
        public float hp, density, fric, rest, dmg, armor, shatter;
        public Color color;
        public bool glass, isVolatile, prop;
        public bool hide;   // U-32: the web hides this member's own box and draws only its decor
    }

    // U-32: one visual decor piece riding on a member (web l6KdAdd: no body, no collider). Pose in the member's frame:
    // world = member pose x (o, q, s), as the web's l6KdWrite. Hidden with the member when it dies (unless rubble).
    public class KdPiece
    {
        public string g;
        public Color c;
        public Vector3 o, s;
        public Quaternion q;
    }

    // U-32: a decor shape, the page's own geometry (three.js frame in the file; mirrored on z when the mesh is built)
    public class KdGeo
    {
        public Vector3[] v, n;   // n null: recompute
        public int[] i;
        public bool basic, transparent, shadow;   // basic = unlit (lit windows)
        public float opacity = 1f;
    }

    public class BlockData
    {
        public int i, floor;
        public string key, bid;
        public bool keep, prop, anchor, weak, hard7, cyl;
        public Vector3 spawn, p, h;
        public Quaternion q;
        public float hp, mass;
        public Color color;
        public List<KdPiece> kd;   // U-32 decor, null when none
    }

    public class LinkData
    {
        public int a, b, n, sign;
        public Vector3 a1, a2;
        public float k, t, s, m, c;   // stiffness (N/m, N·m/rad) and capacities: tension, shear, moment, compression
    }

    public class GroupData   // web BASE v15: per-building base rule (tip / ring)
    {
        public string bid, rule;
        public int n;
        public float reach, hold, shove, gap;
        public bool sag, via;
        public int[] piers, skin, decks;
        public Vector2 c, hh;   // ground storey centre (x, z) and half extents, Unity frame
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class LevelData
    {
        public int slot, tnt, maxWaves;
        public string name, hint, ftip, keepName;
        public float target, keepMax, yawDeg, padX, padZ, padR;
        public Color palette;
        public bool hard7, hard, boss, dbl;
        public string tier;
        // g7 hit7 (members that shrug off TNT and break from impacts of another part landing on them)
        public HashSet<string> hit7Keys; public float hit7Armor = 0.97f, hit7F = 3f, hit7Reach = 0.6f; public bool hit7Self, hit7Drums;
        // g7 layer7 (U-19, L18): a member of these keys loses at most 1/n of its hp per BLAST, however many TNT hit it; the damage stays
        public HashSet<string> layer7Keys; public int layer7N = 3;
        // constants
        public float gravity, dt, crushN, tiltMaxDeg, standDrop, groundY, impactMin, impactBase, impactMul;
        public int solverIt, pgsIt, maxFrag;
        // TNT
        public float tntDmg, tntRadius, tntImp;
        public Dictionary<string, MatDef> mats = new Dictionary<string, MatDef>();
        public List<BlockData> blocks = new List<BlockData>();
        public List<LinkData> links = new List<LinkData>();
        public List<GroupData> groups = new List<GroupData>();
        public Dictionary<string, KdGeo> kdGeo = new Dictionary<string, KdGeo>();   // U-32 decor shapes by name
        public List<KeyValuePair<int, Vector3>> plan = new List<KeyValuePair<int, Vector3>>();   // the level's own solution: host body, point
        public string webResult = "";   // what the web build scored with that plan (export time)

        // U-277: the level has a blue building (same count as Sim.keepCount: keep blocks that are not anchors). No blue
        // building = no Safety Net on the HUD, on the pre-level pick card or in the level's offers.
        public bool HasKeep
        {
            get
            {
                for (int i = 0; i < blocks.Count; i++) if (blocks[i].keep && !blocks[i].anchor) return true;
                return false;
            }
        }

        // U-258: play order. Position k (1-based, what the player sees as "Level k") plays file L{Order[k-1]}.json; the file number
        // is the level's slot (L.slot): CityBackdrop / Fx / keep sprite / best scores / analytics "slot" follow it, never the position.
        // null = every exported file in number order (the order of build 105). A listed slot without a file is skipped (U-301
        // lô 2, 02/01/2027: it used to end the path there; now a level's own commit can be taken out by a REJECT and the levels
        // after it just move up one, instead of the path stopping at it). Never rename the JSON files.
        // U-318 (Khai 01/01/2027: "theo đúng curve" of the two competitors, run/rd-competitors/play-emu/*/kb.md): no Hard before 20;
        // Hard at 20, 24, 27, 34, 37, 44, 47; Super Hard at 30, 40, 50; from 51 on tails 4 and 7 Hard, round tens Super Hard; tail 9
        // very easy. The Hard slots 28, 35, 38 trade places with the level before them (27 <-> 28, 34 <-> 35, 37 <-> 38). No position
        // with a card moves: every material still opens before its first use (brick 4, blue building 15, concrete 21, barrels 25,
        // steel 36) and the boosters open where they did (Ball 9, +3 TNT 12, Net 19, Strike 31). Old saves keep their count of
        // levels beaten (Save.D.level is a position).
        // Files not in the list come after it in number order (a new export shows at the end until it is placed here).
        // Workshop plan for 48-60 (unity/.loop/run/plan-3010/levels/thu-tu-48-60.md): 48 L54, 49 L49, 50 L50, 51 L51, 52 L52, 53 L53, 54 L48, 55 L58, 56 L56, 57 L57, 58 L59, 59 L55, 60 L60; a slot goes in here with its file
        // (until L54 is in the game, 48 = L49 and 49 = L51 as in build 106).
        // From position 48 on: one slot per line.
        // U-301 lô 2 (Lead 02/01/2027 14:15, san-sang.md): 50 on placed by the curve above with the levels there are (only one
        // Hard, no Super Hard yet): L94 (Khó) at 54, the Hard slot L57 left; tail 9 very easy (L69 at 59, L78 at 69); the
        // look-alike yards (L62 L64 L67 L83 L92 L93 L99: 5-6 even blocks round a square, L92 L93 L99 one lesson "brick 2, stone
        // 3") never next to each other, a level of another kind between (L65 L66 L71 L73 L75 L76 L79 L95 L96); L54 / L66 (one
        // kind) apart; L64 / L67 (now Thường) not on 64 / 67. One commit for the whole list, taken out on its own (number order
        // again); a level REJECTed out of it is skipped (above).
        // U-301 lô 3 (build 02/01/2027 18:07-22:1x, Lead 14:15-21:4x, san-sang.md; unity/tools/levelgen/order48.py): 48 on
        // searched with the Lead's placements fixed (Hard 54 57 64 67 74 84 87 97, Super Hard 70 80 90, tail 9 very easy; L102
        // Long Mill at 87). 97 levels: no position 100 yet, so L100 Crown Court (Super Hard) takes the free round ten 60, and the
        // Super Hard 50 / Hard 77 slots whose levels the Editor took out (The Cascade, Crate Tower) hold a Thường level for now.
        static readonly int[] Order =
        {
             1,  2,  3,  4,  5,  6,  7,  8,  9, 10,
            11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
            21, 22, 23, 24, 25, 26, 28, 27, 29, 30,
            31, 32, 33, 35, 34, 36, 38, 37, 39, 40,
            41, 42, 43, 44, 45, 46, 47,
            49,     // 48 L49 Spiral Row (rest)
            51,     // 49 L51 Lantern Street
            53,     // 50 L53 Mill Court
            54,     // 51 L54 Twin Banks
            55,     // 52 L55 Garden Flats (rest)
            56,     // 53 L56 Opera Steps
            94,     // 54 L94 Steel Lattice (Khó)
            62,     // 55 L62 Ribbon House (yard)
            61,     // 56 L61 Morning Market
            48,     // 57 L48 Steel Exchange (Khó)
            64,     // 58 L64 Six Cores (yard)
            69,     // 59 L69 Harbour Lodgings (rest)
            100,    // 60 L100 Crown Court (Siêu khó)
            71,     // 61 L71 Tailor Street
            66,     // 62 L66 Stair Hotel
            59,     // 63 L59 Red Cellar
            57,     // 64 L57 Clay Beacon (Khó)
            65,     // 65 L65 Painter's Row
            67,     // 66 L67 Steel Veil (yard)
            87,     // 67 L87 Copper Avenue (Khó)
            73,     // 68 L73 Fuse Alley
            78,     // 69 L78 Copper Quarter (rest)
            70,     // 70 L70 Archway Tower (Siêu khó)
            75,     // 71 L75 Student Yards
            83,     // 72 L83 Long Gallery (yard)
            85,     // 73 L85 Weaver Blocks
            74,     // 74 L74 Marble Steps (Khó)
            95,     // 75 L95 Festival Blocks
            92,     // 76 L92 Split Tower (yard)
            81,     // 77 L81 Lamp Square
            96,     // 78 L96 Hanging Gardens
            89,     // 79 L89 Riverside Flats (rest)
            80,     // 80 L80 Iron Parliament (Siêu khó)
            76,     // 81 L76 Ledger Court
            93,     // 82 L93 Court of Bricks (yard)
            88,     // 83 L88 Safe Harbour
            101,    // 84 L101 Abbey Green (Khó)
            86,     // 85 L86 Clock Arcade (yard)
            79,     // 86 L79 Press Row
            102,    // 87 L102 Long Mill (Khó)
            63,     // 88 L63 Quiet School (yard)
            91,     // 89 L91 Confetti Row (rest)
            90,     // 90 L90 Grand Terminal (Siêu khó)
            99,     // 91 L99 The Overture (yard)
            52,     // 92 L52 Corner Bakery
            72,     // 93 L72 Observatory Hall
            58,     // 94 L58 Paper District (yard)
            68,     // 95 L68 Archive Block
            82,     // 96 L82 Terrace Ministry
            97,     // 97 L97 Bridge House (Khó)
        };

        // every exported level in Resources/Levels (Lxx.json), in number order: adding a level = exporting it (and placing its slot
        // in Order above; unplaced it plays after the listed ones)
        static int[] slots, fileSlots;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { slots = null; fileSlots = null; }
        public static int[] FileSlots
        {
            get
            {
                if (fileSlots != null) return fileSlots;
                var l = new List<int>();
                foreach (var t in Resources.LoadAll<TextAsset>("Levels"))
                    if (t.name.Length > 1 && t.name[0] == 'L' && int.TryParse(t.name.Substring(1), out var n)) l.Add(n);
                l.Sort(); fileSlots = l.ToArray(); return fileSlots;
            }
        }
        // the levels in play order (index = position - 1)
        public static int[] Slots
        {
            get
            {
                if (slots != null) return slots;
                var files = FileSlots;
                if (Order == null) { slots = (int[])files.Clone(); return slots; }
                var have = new HashSet<int>(files); var l = new List<int>();
                foreach (var s in Order) if (have.Contains(s) && !l.Contains(s)) l.Add(s);   // a listed slot without a file is skipped
                foreach (var s in files) if (!l.Contains(s)) l.Add(s);   // U-318: an unplaced export still gets played, at the end
                slots = l.ToArray(); return slots;
            }
        }
        // slot played at 1-based position levelN (levelN itself when out of range: old callers keep working). U-343: with
        // LevelLoop.On the loop answers first (past the last level, or a level kept from the first try of the position)
        public static int SlotAt(int levelN)
        {
            int ls = LevelLoop.SlotAt(levelN); if (ls > 0) return ls;
            var s = Slots; return levelN >= 1 && levelN <= s.Length ? s[levelN - 1] : levelN;
        }
        // 0-based index of a slot in play order, -1 if not on the path
        public static int IndexOfSlot(int slot) { return System.Array.IndexOf(Slots, slot); }

        static Vector3 V(object o) { var a = o as List<object>; return new Vector3((float)(double)a[0], (float)(double)a[1], -(float)(double)a[2]); }
        static Quaternion Q(object o) { var a = o as List<object>; return new Quaternion(-(float)(double)a[0], -(float)(double)a[1], (float)(double)a[2], (float)(double)a[3]); }
        static Vector3 H(object o) { var a = o as List<object>; return new Vector3((float)(double)a[0], (float)(double)a[1], (float)(double)a[2]); }
        static Color Col(string hex) { return ColorUtility.TryParseHtmlString(hex ?? "#cccccc", out var c) ? c : Color.gray; }
        static int[] Ints(List<object> a) { if (a == null) return new int[0]; var r = new int[a.Count]; for (int i = 0; i < a.Count; i++) r[i] = (int)(double)a[i]; return r; }
        static float Fl(List<object> a, int k) { return (float)(double)a[k]; }

        // U-32 decor piece: [g, colour, ox, oy, oz, qx, qy, qz, qw, sx, sy, sz] in the web member frame -> Unity (z mirrored)
        static List<KdPiece> Kd(List<object> a)
        {
            if (a == null || a.Count == 0) return null;
            var r = new List<KdPiece>(a.Count);
            foreach (var e in a)
            {
                var p = e as List<object>; if (p == null || p.Count < 12) continue;
                r.Add(new KdPiece
                {
                    g = p[0] as string, c = Col(p[1] as string),
                    o = new Vector3(Fl(p, 2), Fl(p, 3), -Fl(p, 4)),
                    q = new Quaternion(-Fl(p, 5), -Fl(p, 6), Fl(p, 7), Fl(p, 8)),
                    s = new Vector3(Fl(p, 9), Fl(p, 10), Fl(p, 11))
                });
            }
            return r.Count > 0 ? r : null;
        }

        static Vector3[] Vecs(List<object> a)
        {
            if (a == null) return null;
            var r = new Vector3[a.Count / 3];
            for (int k = 0; k < r.Length; k++) r[k] = new Vector3(Fl(a, 3 * k), Fl(a, 3 * k + 1), Fl(a, 3 * k + 2));
            return r;
        }

        public static LevelData Load(int slot) { return LoadRes("Levels/L" + slot.ToString("00")); }

        // U-112: any level file by its Resources path, e.g. a trial variant "Levels/L14b" (not in Slots: "14b" is not a number), so a
        // bench can play it in its slot without replacing Lxx.json
        public static LevelData LoadRes(string path)
        {
#if UNITY_EDITOR
            // U-130a: the Level Editor's "Chơi thử" / "Kiểm nhanh" play a draft in its slot without touching Resources (null = the real file)
            var draft = EditorDraft != null ? EditorDraft(path) : null;
            if (draft != null) return FromJson(draft);
#endif
            var ta = Resources.Load<TextAsset>(path);
            if (ta == null) { Debug.LogError("CityBlast: no level file Resources/" + path + ".json"); return null; }
            return FromJson(ta.text);
        }
#if UNITY_EDITOR
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // set before Play starts, must still be there when App reads the levels
        public static System.Func<string, string> EditorDraft;
#endif

        public static LevelData FromJson(string text)
        {
            var j = MiniJson.Parse(text);
            var L = new LevelData
            {
                slot = j.I("slot"), name = j.S("name"), hint = j.S("hint"), ftip = j.S("ftip"), keepName = j.S("keepName"),
                target = j.F("target", 0.85f), keepMax = j.F("keepMax", 0.05f), maxWaves = j.I("maxWaves", 99),
                yawDeg = -j.F("yaw") * Mathf.Rad2Deg, palette = Col(j.S("palette")), tnt = j.O("stock").I("tnt"),
                hard7 = j.O("rules") != null && j.O("rules").Has("hard7"),
                tier = j.S("tier"), hard = j.B("hard"), boss = j.B("boss"), dbl = j.B("dbl")
            };
            var h7 = j.O("rules") != null ? j.O("rules").O("hit7") : null;
            if (h7 != null)
            {
                L.hit7Keys = new HashSet<string>(); foreach (var k7 in h7.A("keys")) L.hit7Keys.Add(k7 as string);
                if (h7.F("armor") > 0) L.hit7Armor = h7.F("armor"); if (h7.F("f") > 0) L.hit7F = h7.F("f"); if (h7.F("reach") > 0) L.hit7Reach = h7.F("reach");
                L.hit7Self = h7.B("self"); L.hit7Drums = h7.B("drums");
            }
            var l7 = j.O("rules") != null ? j.O("rules").O("layer7") : null;
            if (l7 != null)
            {   // web g7 block (index.html, "layer7 = {keys, n}"): n defaults to 3 (`Y.n || 3`)
                L.layer7Keys = new HashSet<string>(); foreach (var k7 in l7.A("keys")) L.layer7Keys.Add(k7 as string);
                if (l7.I("n") > 0) L.layer7N = l7.I("n");
            }
            var pad = j.O("pad");
            if (pad != null) { L.padX = pad.F("dx"); L.padZ = -pad.F("dz"); L.padR = pad.F("r", 12f); } else L.padR = 14f;
            var k = j.O("constants");
            L.gravity = k.F("gravity", 9.81f); L.dt = k.F("dt", 1f / 60f); L.crushN = k.F("crushN", 3e6f); L.tiltMaxDeg = k.F("tiltMaxDeg", 25f);
            L.standDrop = k.F("standDrop", 1.2f); L.groundY = k.F("groundY", 1.5f); L.impactMin = k.F("impactMin", 2.6f);
            L.impactBase = k.F("impactBase", 3.5f); L.impactMul = k.F("impactMul", 10f);
            L.solverIt = k.I("solverIterations", 12); L.pgsIt = k.I("pgsIterations", 4); L.maxFrag = k.I("maxFrag", 60);
            var t = j.O("tnt"); L.tntDmg = t.F("dmg", 260f); L.tntRadius = t.F("radius", 3.8f); L.tntImp = t.F("imp", 8000f);
            foreach (var kv in j.O("materials"))
            {
                var m = kv.Value;
                L.mats[kv.Key] = new MatDef
                {
                    key = kv.Key, bond = m.S("bond"), hp = m.F("hp"), density = m.F("density"), fric = m.F("fric"), rest = m.F("rest"),
                    dmg = m.F("dmg"), armor = m.F("armor"), shatter = m.F("shatter"), color = Col(m.S("color")),
                    glass = m.B("glass"), isVolatile = m.B("volatile"), prop = m.B("prop"), hide = m.B("hide")
                };
            }
            foreach (var o in j.A("blocks"))
                L.blocks.Add(new BlockData
                {
                    i = o.I("i"), key = o.S("key"), bid = o.S("bid"), floor = o.I("floor"), keep = o.B("keep"), prop = o.B("prop"),
                    anchor = o.B("anchor"), weak = o.B("weak"), hard7 = o.B("hard7"), cyl = o.B("cyl"),
                    spawn = V(o.A("spawn")), p = V(o.A("p")), q = Q(o.A("q")), h = H(o.A("h")),
                    hp = (float)o.D("hp"), mass = o.F("mass"), color = Col(o.S("color")), kd = Kd(o.A("kd"))
                });
            var kg = j.O("kdGeo");   // U-32: absent in files exported before the decor export
            if (kg != null)
                foreach (var kv in kg)
                {
                    var g = kv.Value;
                    var gd = new KdGeo { v = Vecs(g.A("v")), n = Vecs(g.A("n")), i = Ints(g.A("i")), basic = g.S("mat") == "basic",
                        transparent = g.B("transparent"), shadow = g.B("shadow"), opacity = g.F("opacity", 1f) };
                    if (gd.v != null && gd.v.Length > 0) L.kdGeo[kv.Key] = gd;
                }
            foreach (var o in j.A("links"))
            {
                int n = o.I("n"), sign = o.I("sign");
                var cap = o.O("cap");
                L.links.Add(new LinkData
                {
                    a = o.I("a"), b = o.I("b"), n = n, sign = n == 2 ? -sign : sign, a1 = V(o.A("a1")), a2 = V(o.A("a2")),
                    k = o.F("k"), t = cap.F("t"), s = cap.F("s"), m = cap.F("m"), c = cap.F("c")
                });
            }
            var gs = j.A("groups");
            if (gs != null)
                foreach (var o in gs)
                {
                    var c = o.A("c"); var hh = o.A("hh");
                    L.groups.Add(new GroupData
                    {
                        bid = o.S("bid"), rule = o.S("rule"), n = o.I("n", 2), reach = o.F("reach", 1.6f), hold = o.F("hold"), shove = o.F("shove"),
                        gap = o.F("gap", 1f), sag = o.B("sag"), via = o.B("via"),
                        piers = Ints(o.A("piers")), skin = Ints(o.A("skin")), decks = Ints(o.A("decks")),
                        c = new Vector2((float)(double)c[0], -(float)(double)c[1]), hh = new Vector2((float)(double)hh[0], (float)(double)hh[1])
                    });
                }
            var pl = j.A("plan");
            if (pl != null) foreach (var o in pl) L.plan.Add(new KeyValuePair<int, Vector3>(o.I("i"), V(o.A("p"))));
            var web = j.O("web");
            if (web != null) { var fin = web.D("final", -1); var res = web.O("result"); L.webResult = "web plan: " + fin.ToString("0.0") + "%" + (res != null ? (res.B("ok") ? " WIN" : " lose") : " (wave 1, more TNT left)"); }
            return L;
        }
    }
}
