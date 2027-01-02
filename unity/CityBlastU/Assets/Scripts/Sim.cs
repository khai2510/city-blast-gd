// City Blast! physics + damage model, ported from the web build (src/checkpoints base + levels6 + g7 engine, runtime state
// exported by unity/tools/export-levels.js). One fixed step = `subSteps` x Physics.Simulate(dt / subSteps) (U-31) driven from
// Update (max 2 steps per frame, the excess time is dropped, as the web build does), so physics ms can be timed exactly.
//
//   bonds    BondMode.Spring (default): ConfigurableJoint, all 6 axes free with a position drive (spring k, critical damper)
//            = the web's Rapier generic joint with ForceBased motors. The load is measured exactly as the web measures it
//            (anchor separation in A's frame x k -> axial / shear, relative angle x k -> moment) against capacities t/s/m/c.
//            BondMode.Rigid: the same joint with every axis locked, load read from Joint.currentForce / currentTorque.
//   damage   blast (hp falloff (1-d/R)^1.1, armor), radial impulse (1-d/R)^2 x exposed area at the nearest point,
//            impact (velocity change per step minus gravity), crush (bond crush on a column; contact force > CRUSH_N),
//            fragments (tiling, 0.6 / 0.85 keep, 60 cap, dust when over budget), base rule tip / ring (v15 BASE).
//   score    the web score(): 60 % mass brought down + 40 % height lost; hard7 variant when the level has it.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public enum BondMode { Spring, Rigid }

    public class Member
    {
        public int i;
        public BlockData d;
        public MatDef def;
        public GameObject go;
        public Rigidbody rb;
        public Vector3 half, spawn;
        public float hp, mass, lastHit = -9f;
        public bool anchor, keep, prop, dead, rubble, frag, sleeping;
        public float born;
        public Color color;
        public bool damagedVis;
        public MeshRenderer mr;
        public List<Bond> links = new List<Bond>();
        public Vector3 vPrev;
        public Group baseG;
        public bool landed;
        public Vector3 refP; public Quaternion refQ = Quaternion.identity;   // U-194: pose after the pre-settle (shared decor)
        public int kg = -1;   // U-185: protected-building group (keep members whose footprints touch), -1 = not protected
        public float l7max = -1f, l7d; public int l7w = -1;   // U-19 layer7: full hp, damage taken this BLAST, the BLAST it was taken in
        public Vector3 P { get { return rb != null ? rb.position : (go != null ? go.transform.position : spawn); } }
        public Quaternion Q { get { return rb != null ? rb.rotation : (go != null ? go.transform.rotation : Quaternion.identity); } }
    }

    public class Bond
    {
        public Member a, b;
        public LinkData d;
        public ConfigurableJoint j;
        public bool alive = true;
        public float peak, capMul = 1f;   // capMul: a booster shock loosens a bond (x0.55, never below x0.4)
        public string why;
        public int over;                  // U-31: consecutive live steps over capacity (see Sim.bondDebounce)
    }

    public class Group
    {
        public GroupData d;
        public List<Member> piers = new List<Member>(), skin = new List<Member>(), decks = new List<Member>(), far;
        public bool done; public float t, firstT = -1f;
        public Vector2 dir;
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // tuning knobs set over MCP; plain statics
    public class Sim : MonoBehaviour
    {
        [System.NonSerialized] public LevelData L;
        public BondMode mode = BondMode.Spring;
        public readonly List<Member> blocks = new List<Member>();
        public readonly List<Member> frags = new List<Member>();
        public readonly List<Bond> links = new List<Bond>();
        readonly List<Group> groups = new List<Group>();
        readonly List<KeyValuePair<float, Action>> timers = new List<KeyValuePair<float, Action>>();
        readonly List<Member> crushQueue = new List<Member>();
        public readonly List<Vector3> firedAt = new List<Vector3>();
        public float gameT, structuralMass, buildingH;
        public int keepCount;
        public float lastStepMs, stepMsAvg;
        public int stepsThisFrame, maxSteps = 2;
        public bool live;   // false while pre-settling: no damage, no bond checks
        public float maxSpeed;
        public const float CalmSpeed = 0.5f;
        public int calmSteps;   // consecutive live steps with maxSpeed < CalmSpeed (0 after any faster step)
        public int alivBonds;
        public Action<Vector3, float> onBoom;   // fx hook (Game draws the flash)
        public Action<Member, string> onFail;   // a member failed (cause): crumbs, dust, break sound
        public Action<Member> onLand;           // a member came down (dropped > 1.3 m, below y 2): landing dust
        public int targetCount;
        public int wave;   // U-19: the BLAST (wave) the damage belongs to; Game sets it when a volley / booster goes off (web `wave`)

        // U-31 knobs (public: the Unity turn tunes them live over MCP, then fixes the defaults here). Defaults = the behaviour
        // before U-31. Why: a bond's load is its anchor separation x k (k 3e8 N/m for concrete), so ~1 mm of solver error is a
        // full concrete tension capacity. The web's Rapier world runs 12 solver substeps per 1/60 s step (TGS-soft,
        // numSolverIterations 12); PhysX here runs one PGS solve per step (ProjectSettings m_SolverType 0), so after a blast
        // the joint error is much larger and nearly every bond fails at once (U-30: 0-12 % bonds alive at +1 s, web 74-93 %).
        // U-31 tuned 17/12 (L1-5, web plan): 4 substeps + debounce 3 / snap 4 gives +1 s bonds 76-94 % (web 74-93 %), same % and
        // collapse times as the web. bondStrength > 1 makes the tip-rule towers stand on their hinge piers (L1 2x: 35 %), keep 1.
        public int subSteps = 4;          // Physics.Simulate(dt / subSteps) this many times per game step; bonds checked once per step, as the web
        public float bondStrength = 1f;   // global multiplier on every bond capacity (Khai 17/12: "chắc hơn bản web cũng được")
        public int bondDebounce = 3;      // a bond fails after this many consecutive steps over capacity (filters the blast's joint-error spike) ...
        public float bondSnap = 4f;       // ... or at once when the load is over bondSnap x capacity
        public static bool landShatter = true;   // U-78: big landed panels break on a hard hit (false = before U-78)
        public static bool fixInsideOutDecor = false;   // U-48 trial (off until Khai approves): turn decor shapes with negative volume (web 'prism') right side out
        public static float landShatterMin = 1.6f, landShatterDv = 3f;   // longest side (m), impact velocity change (m/s)
        public static float landShatterDrop = 2f;   // ... or a panel that has dropped this far and slams onto the pile (roofs resting on rubble above 2 m)
        public int landShatters;                  // U-78 diagnostics: panels broken by landShatter since Build
        // U-185 (Khai 22/12): small rubble does not count for OOPS. A protected building's damage counts only once a big body
        // (longest side >= keepBigEdge, a fragment also >= keepFragMass kg, not a protected piece) has hit it at >= keepHitVel m/s relative speed, or a protected
        // building that was already hit by a big one. Before that, pieces knocked down / moved by small rubble are not "hurt".
        // keepSmallRubble = false: every hurt piece counts (before U-185).
        public static bool keepSmallRubble = true;
        public static float keepBigEdge = 1.2f, keepHitVel = 0.3f;
        public static float keepBlastF = 0.05f;    // a charge whose push falloff on a protected piece is above this marks its building
        public static float keepFragMass = 1200f;   // U-185 build 22/12: L15 fragments 200-1500 kg (median 480), whole members >= 3770 kg
        bool[] keepHit = new bool[0];
        // U-182 (Khai 22/12): Safety Net = a dome over every protected building for the BLAST it was armed for, until the next
        // BLAST. While up, protected members are frozen (kinematic) where they stand, take no damage, never fail, are not pushed
        // and are not marked by hits (Push / KeepContact), so neither rubble nor a falling building can cause an OOPS.
        // Read-only for the art (U-187 dome look): KeepShield.
        bool keepShield;
        readonly List<KeyValuePair<Member, CollisionDetectionMode>> shieldFrozen = new List<KeyValuePair<Member, CollisionDetectionMode>>();
        public bool KeepShield { get { return keepShield; } }
        readonly Dictionary<Rigidbody, Member> byRb = new Dictionary<Rigidbody, Member>();   // rigidbody -> member / fragment
        public int fragCap = 4;          // U-78: max physics fragments per broken member (4 = web; 8 = finer pieces, A/B against Debris chips)
        public float SubDt { get { return (L != null ? L.dt : 1f / 60f) / Mathf.Max(1, subSteps); } }
        // U-31 diagnostics: bond failures by reason, member failures by cause, since Build and within 1 s of the first blast
        public readonly Dictionary<string, int> bondBreaks = new Dictionary<string, int>(), bondBreaks1s = new Dictionary<string, int>();
        public readonly Dictionary<string, int> memberFails = new Dictionary<string, int>(), memberFails1s = new Dictionary<string, int>();
        public float firstBoomT = -1f, peakU;

        GameObject root;
        // U-103: every level gets a new Sim, so what a Sim makes must either be shared or be destroyed with it.
        // Shared for the whole session: materials (their number is capped by the colours in the level files, ~400 for L1-36) and
        // the unit cylinder. They must stay the SAME objects from level to level: CityBackdrop.fragMatCache is keyed by them, a
        // fresh set per level would grow that cache forever. Never change one in place (per-block looks: MaterialPropertyBlock).
        // Per Sim, destroyed in OnDestroy: box meshes, decor meshes, physics materials (friction / bounce are per level).
        // The statics outlive a play session (no domain reload) while their objects do not, hence the != null on every hit.
        static Mesh cube;
        static Material baseMat;
        static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> texCache = new Dictionary<string, Texture2D>();
        readonly Dictionary<Vector3Int, Mesh> boxMeshCache = new Dictionary<Vector3Int, Mesh>();
        readonly Dictionary<string, PhysicsMaterial> pmCache = new Dictionary<string, PhysicsMaterial>();
        readonly Dictionary<string, Mesh> kdMeshes = new Dictionary<string, Mesh>();   // U-32 decor shapes of the current level
        static Mesh cylMesh;
        // U-104: decor pieces (300-1800 per level) are the bulk of a level load. The first piece of a shape is built with
        // AddComponent, the others are clones of it (one native call instead of a GameObject + two components).
        class KdProto { public MeshRenderer r; public string name; }
        readonly Dictionary<string, KdProto> kdProto = new Dictionary<string, KdProto>();   // this Build only
        static readonly Dictionary<long, Material> kdMatCache = new Dictionary<long, Material>();   // U-103: shared, as matCache
        public static bool cloneDecor = true;   // false = the old way (A/B over MCP, unity/tools/bench/load.cs)
        public float msBodies, msDecor, msBonds, msSettle;   // last Build, ms; msDecor is part of msBodies
        readonly System.Diagnostics.Stopwatch swDecor = new System.Diagnostics.Stopwatch();
        float acc;
        Collider groundCol;
        System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        // ------------------------------------------------------------------ build
        public void Build(LevelData level, BondMode bm)
        {
            Clear();
            FreeKdMeshes();   // U-32: decor shapes are per level (a bench reuses one Sim for many levels)
            L = level; mode = bm;
            Physics.simulationMode = SimulationMode.Script;
            Physics.gravity = new Vector3(0, -L.gravity, 0);
            Physics.defaultSolverIterations = L.solverIt;
            Physics.defaultSolverVelocityIterations = L.pgsIt;
            Physics.reuseCollisionCallbacks = true;
            Time.fixedDeltaTime = L.dt;
            root = new GameObject("Level " + L.slot);
            if (cube == null) { var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = tmp.GetComponent<MeshFilter>().sharedMesh; DestroyImmediate(tmp); }
            if (baseMat == null)
            {
                var sh = Shader.Find("CityBlast/HybridCasualToy") ?? Resources.Load<Shader>("Shaders/HybridCasualToy"); // U-233
                baseMat = sh != null ? new Material(sh) { enableInstancing = true } : Resources.Load<Material>("Toy");
                if (baseMat == null) baseMat = new Material(Shader.Find("Standard"));
            }
            // ground: 180 x 2 x 180 box, top at y = 0 (web: cuboid(90, 1, 90) at y = -1)
            var g = new GameObject("Ground"); g.transform.SetParent(root.transform);
            g.transform.position = new Vector3(0, -1, 0);
            var gc = g.AddComponent<BoxCollider>(); gc.size = new Vector3(180, 2, 180);
            gc.sharedMaterial = PM("ground", 0.8f, 0.05f); groundCol = gc;

            structuralMass = 0; buildingH = 0; keepCount = 0; targetCount = 0;
            var swB = System.Diagnostics.Stopwatch.StartNew(); swDecor.Reset();
            foreach (var bd in L.blocks)
            {
                var def = L.mats[bd.key];
                var m = new Member { i = bd.i, d = bd, def = def, half = bd.h, spawn = bd.spawn, hp = bd.hp, mass = bd.mass, anchor = bd.anchor, keep = bd.keep, prop = bd.prop,
                    color = bd.keep ? new Color(0.55f, 0.75f, 1f) : bd.color };
                MakeBody(m, bd.spawn, bd.q, bd.h, bd.anchor, def);
                blocks.Add(m);
                if (m.keep) { if (!m.anchor) keepCount++; }
                else if (!m.anchor && !m.prop) { structuralMass += m.mass; buildingH = Mathf.Max(buildingH, bd.spawn.y + bd.h.y); targetCount++; }
                if (IsColumn(m) && (def.bond == "concrete" || def.bond == "masonry")) m.go.AddComponent<CrushSensor>().Init(this, m, groundCol);
            }
            BuildKeepGroups();
            kdProto.Clear();   // never clone a piece the game has re-skinned since
            msBodies = (float)swB.Elapsed.TotalMilliseconds; msDecor = (float)swDecor.Elapsed.TotalMilliseconds; swB.Restart();
            foreach (var ld in L.links) MakeBond(blocks[ld.a], blocks[ld.b], ld);
            msBonds = (float)swB.Elapsed.TotalMilliseconds;
            foreach (var gd in L.groups)
            {
                var G = new Group { d = gd };
                foreach (var i in gd.piers) { G.piers.Add(blocks[i]); blocks[i].baseG = G; }
                foreach (var i in gd.skin) G.skin.Add(blocks[i]);
                foreach (var i in gd.decks) G.decks.Add(blocks[i]);
                groups.Add(G);
            }
            // pre-settle (the web prebuilds and settles in the background): 1 s, no damage, no bond checks, then everything sleeps
            live = false; swB.Restart();
            for (int s = 0; s < 60; s++) Step();
            msSettle = (float)swB.Elapsed.TotalMilliseconds;
            foreach (var m in blocks) if (m.rb != null && !m.anchor) { m.rb.linearVelocity = Vector3.zero; m.rb.angularVelocity = Vector3.zero; m.rb.Sleep(); }
            foreach (var b in links) { b.peak = 0; b.over = 0; }
            gameT = 0; live = true; acc = 0; calmSteps = 0; peakU = 0;
            FindSharedDecor();
        }

        // ------------------------------------------------------------------ U-194 shared decor
        // The export hangs a whole floor or roof of a building on ONE of its members (L33: tdeck 13, 7 x 8 m, draws the hall's
        // 22.6 x 16.6 m floor plates and its 18.4 x 12.8 m roof 6.6 m above itself; slab 31 draws the shell roof). The web does the
        // same: the piece follows its host, so a host that lands on rubble carries a roof that floats over nothing (Khai 22/12, L33
        // 81 %). Such a piece covers other members of its building; it is hidden for good once its host, or half of the members it
        // covers, has left its place (dead, moved > 0.4 m or turned > 8 deg from the pose after the pre-settle). Visual only: bodies,
        // bonds and score do not change. Hosts whose own box is hidden (web cores that draw a whole tower) are not touched.
        class SharedDecor { public Member host; public MeshRenderer r; public List<Member> under; public bool hidden; }
        readonly List<SharedDecor> sharedDecor = new List<SharedDecor>();
        public static float sharedMinArea = 20f, sharedHostRatio = 2.5f, sharedMove = 0.4f, sharedTurn = 8f;
        public int sharedDecorCount, sharedDecorHidden;   // bench / probe
        int sharedTick;

        void FindSharedDecor()
        {
            sharedDecor.Clear(); sharedDecorHidden = 0;
            foreach (var m in blocks)
            {
                m.refP = m.P; m.refQ = m.Q;
                if (m.anchor || m.d == null || m.d.kd == null || m.def.hide || m.go == null) continue;
                float hostArea = 4f * m.half.x * m.half.z;
                foreach (var r in m.go.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!r.gameObject.name.StartsWith("kd ")) continue;
                    var b = r.bounds; float area = b.size.x * b.size.z;
                    if (area < sharedMinArea || area < sharedHostRatio * hostArea) continue;
                    List<Member> under = null;
                    foreach (var o in blocks)
                    {
                        if (o == m || o.anchor || o.d == null || o.d.bid != m.d.bid) continue;
                        var s = o.spawn;
                        if (s.x < b.min.x || s.x > b.max.x || s.z < b.min.z || s.z > b.max.z || s.y < b.min.y - 3f || s.y > b.max.y + 0.5f) continue;
                        (under ?? (under = new List<Member>())).Add(o);
                    }
                    if (under != null && under.Count >= 2) sharedDecor.Add(new SharedDecor { host = m, r = r, under = under });
                }
            }
            sharedDecorCount = sharedDecor.Count;
        }

        bool LeftPlace(Member o)
        {
            if (o.dead || o.rb == null) return true;
            return (o.P - o.refP).sqrMagnitude > sharedMove * sharedMove || Quaternion.Angle(o.Q, o.refQ) > sharedTurn;
        }

        void CheckSharedDecor()
        {
            foreach (var s in sharedDecor)
            {
                if (s.hidden) continue;
                bool gone = s.r == null || LeftPlace(s.host);
                if (!gone) { int n = 0; foreach (var o in s.under) if (LeftPlace(o)) n++; gone = n * 2 > s.under.Count; }
                if (!gone) continue;
                s.hidden = true; sharedDecorHidden++;
                if (s.r != null) s.r.enabled = false;
            }
        }

        void OnDestroy()
        {
            Clear();
            FreeKdMeshes();
            foreach (var bm in boxMeshCache.Values) if (bm != null) Destroy(bm);   // U-103
            boxMeshCache.Clear();
            foreach (var pm in pmCache.Values) if (pm != null) Destroy(pm);
            pmCache.Clear();
        }

        void FreeKdMeshes()
        {
            foreach (var km in kdMeshes.Values) if (km != null) Destroy(km);
            kdMeshes.Clear(); kdProto.Clear();
        }

        public void Clear()
        {
            if (root != null) { root.SetActive(false); Destroy(root); }   // inactive now: out of the physics scene this frame
            blocks.Clear(); frags.Clear(); links.Clear(); groups.Clear(); timers.Clear(); crushQueue.Clear(); firedAt.Clear();
            byRb.Clear(); keepHit = new bool[0]; sharedDecor.Clear(); sharedDecorCount = sharedDecorHidden = 0;   // U-194
            bondBreaks.Clear(); bondBreaks1s.Clear(); memberFails.Clear(); memberFails1s.Clear(); firstBoomT = -1f; peakU = 0;
            fuelQueue = 0; fuelBooms = 0;   // U-107 (web: fuelQueue = 0 at level start)
        }

        // U-31: count a bond / member failure (all time, and within 1 s of the first blast)
        void Tally(Dictionary<string, int> all, Dictionary<string, int> early, string why)
        {
            if (!live) return;
            if (why == null) why = "?";
            int n; all.TryGetValue(why, out n); all[why] = n + 1;
            if (firstBoomT >= 0 && gameT - firstBoomT <= 1f) { early.TryGetValue(why, out n); early[why] = n + 1; }
        }

        // U-31: {"bond":{why:n},"bond1s":{..},"fail":{cause:n},"fail1s":{..},"peakU":x,"subSteps":n,"bondStrength":x,"stepMs":x}
        public string ProbeBreaks()
        {
            var sb = new System.Text.StringBuilder("{");
            Action<string, Dictionary<string, int>> put = (name, d) =>
            {
                sb.Append('"').Append(name).Append("\":{");
                bool first = true;
                foreach (var kv in d) { if (!first) sb.Append(','); first = false; sb.Append('"').Append(kv.Key).Append("\":").Append(kv.Value); }
                sb.Append("},");
            };
            put("bond", bondBreaks); put("bond1s", bondBreaks1s); put("fail", memberFails); put("fail1s", memberFails1s);
            sb.Append("\"peakU\":").Append(F(peakU)).Append(",\"subSteps\":").Append(subSteps).Append(",\"bondStrength\":").Append(F(bondStrength))
              .Append(",\"bondDebounce\":").Append(bondDebounce).Append(",\"stepMs\":").Append(F(stepMsAvg)).Append('}');
            return sb.ToString();
        }

        PhysicsMaterial PM(string key, float fric, float rest)
        {
            if (pmCache.TryGetValue(key, out var pm)) return pm;
            pm = new PhysicsMaterial(key) { dynamicFriction = fric, staticFriction = fric, bounciness = rest,
                frictionCombine = PhysicsMaterialCombine.Average, bounceCombine = PhysicsMaterialCombine.Average };
            pmCache[key] = pm; return pm;
        }

        Texture2D Tex(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (texCache.TryGetValue(name, out var t)) return t;
            t = Resources.Load<Texture2D>("UI/" + name);
            texCache[name] = t;
            return t;
        }

        static string TexKeyFor(MatDef def, bool anchor, Vector3 half)
        {
            if (def == null) return "tx-concrete";
            if (anchor || def.key == "base") return "tx-concrete";
            if (def.glass) return "tx-glass";
            var k = def.key ?? "";
            var b = def.bond ?? "";
            if (k.Contains("roof") || k.Contains("stone")) return "tx-stone";
            if (k.StartsWith("w") || k.Contains("wood") || k.Contains("timber") || k == "mdW") return "tx-wood";
            if (b == "steel" || k.Contains("steel")) return "tx-steel";
            if (b == "masonry" || k.Contains("brick") || k == "bk" || k == "bkw" || k == "g7bk" || k == "g7bkw" || k == "a1mdB") return "tx-brick";   // U-75b
            if (k.Contains("pier")) return "tx-pier";
            // Give wide upright concrete/facade wall panels crisp recessed architectural windows (no blank grey boxes!)
            if (half.y >= 0.72f && Mathf.Max(half.x, half.z) >= 1.1f) return "tx-target-win";
            return "tx-concrete";
        }

        Material Mat(Color c, MatDef def, bool anchor, bool keep, Vector3 half)
        {
            string tk = TexKeyFor(def, anchor, half);
            string cacheKey = tk + "_" + ColorUtility.ToHtmlStringRGBA(c) + (keep ? "_k" : "");
            if (matCache.TryGetValue(cacheKey, out var m) && m != null) return m;
            var tex = Tex(tk);
            // Keep matte-plastic textures crisp & vivid (do not wash out terracotta brick or window mullions)
            float tintMix = keep ? 0.68f : (tk == "tx-target-win" ? 0.16f : 0.34f);
            Color finalCol = tex != null ? Color.Lerp(Color.white, c, tintMix) : c;
            m = new Material(baseMat) { color = finalCol, enableInstancing = true };
            if (tex != null) m.mainTexture = tex;
            matCache[cacheKey] = m;
            return m;
        }

        // World-scaled UV box mesh so textures never stretch across long beams, thin walls, or tall posts
        Mesh BoxMesh(Vector3 h)
        {
            var q = new Vector3Int(Mathf.RoundToInt(h.x * 20f), Mathf.RoundToInt(h.y * 20f), Mathf.RoundToInt(h.z * 20f));
            if (boxMeshCache.TryGetValue(q, out var cached)) return cached;
            float sx = h.x * 2f, sy = h.y * 2f, sz = h.z * 2f;
            const float tile = 3.2f;
            var m = Instantiate(cube);
            var verts = m.vertices;
            var norms = m.normals;
            var uvs = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                var v = verts[i];
                var n = norms[i];
                float vx = (v.x + 0.5f) * sx, vy = (v.y + 0.5f) * sy, vz = (v.z + 0.5f) * sz;
                if (Mathf.Abs(n.y) > 0.5f) uvs[i] = new Vector2(vx / tile, vz / tile);
                else if (Mathf.Abs(n.x) > 0.5f) uvs[i] = new Vector2(vz / tile, vy / tile);
                else uvs[i] = new Vector2(vx / tile, vy / tile);
            }
            m.uv = uvs;
            boxMeshCache[q] = m;
            return m;
        }

        void MakeBody(Member m, Vector3 pos, Quaternion q, Vector3 h, bool fixedBody, MatDef def)
        {
            var go = new GameObject((m.frag ? "frag " : "") + def.key + " " + m.i);
            go.transform.SetParent(root.transform);
            go.transform.SetPositionAndRotation(pos, q);
            var vis = new GameObject("mesh");
            vis.transform.SetParent(go.transform, false);
            vis.transform.localScale = h * 2f;
            vis.AddComponent<MeshFilter>().sharedMesh = BoxMesh(h);
            var mr = vis.AddComponent<MeshRenderer>(); mr.sharedMaterial = Mat(m.color, def, m.anchor, m.keep, h);
            m.mr = mr;
            if (!m.frag && m.d != null)   // U-32: the member's look as the web draws it (visual only, collider below unchanged)
            {
                if (m.d.cyl) vis.GetComponent<MeshFilter>().sharedMesh = CylMesh();   // web tank: cylinder on y, radius h.x, height 2 h.y
                if (def.hide) mr.enabled = false;   // the web draws only this member's decor
                if (m.d.kd != null) { swDecor.Start(); AddDecor(m.d.kd, go.transform); swDecor.Stop(); }
            }
            var bc = go.AddComponent<BoxCollider>(); bc.size = h * 2f;   // the web's fuel tank is a cylinder: none in slots 1/2/7, a box here
            bc.sharedMaterial = PM(def.key, def.fric, def.rest);
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = fixedBody;
            rb.mass = Mathf.Max(0.01f, m.mass);
            rb.linearDamping = 0; rb.angularDamping = 0;
            rb.interpolation = RigidbodyInterpolation.None;   // Simulate() writes transforms directly
            if (!fixedBody && Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 2f < 0.3f) rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            m.go = go; m.rb = rb;
            byRb[rb] = m;   // U-185
        }

        // ------------------------------------------------------------------ U-32 decor (web l6KdAdd / l6KdWrite)
        // Each piece is a child of its member: world = member pose x (o, q, s), as the web. A member that dies is destroyed
        // (RemoveBody) and its decor goes with it; a rubble member keeps its body and its decor (web: hidden when dead && !rubble).
        // Fragments carry no decor (web: same). No collider: physics is unchanged.
        // U-104: the pieces stay separate objects, NOT one merged mesh per member. They already draw as 13-68 GPU-instanced
        // groups per level (L5 28, L10 19); merging by member and colour would make 101-801 unique meshes that cannot instance
        // (L5 453, L10 694). CityBackdrop also skins, turns and glazes them one by one, by name ("kd box"), colour and size.
        void AddDecor(List<KdPiece> kd, Transform host)
        {
            foreach (var p in kd)
            {
                if (p.s.x == 0f || p.s.y == 0f || p.s.z == 0f) continue;   // staged damage decor (web m14 cracks) starts at size 0: not ported
                KdGeo gd; var mesh = KdMesh(p.g, out gd); if (mesh == null) continue;
                if (gd.transparent && gd.opacity < 1f) continue;   // see-through glass glare (L20/23/31/32): needs a transparent material (art, U-33)
                KdProto pr; MeshRenderer r; Transform t;
                if (cloneDecor && kdProto.TryGetValue(p.g, out pr))
                {
                    r = Instantiate(pr.r, host, false); r.gameObject.name = pr.name;   // same mesh, shadow flag, name; no "(Clone)"
                    t = r.transform;
                }
                else
                {
                    var k = new GameObject("kd " + p.g);
                    t = k.transform; t.SetParent(host, false);
                    k.AddComponent<MeshFilter>().sharedMesh = mesh;
                    r = k.AddComponent<MeshRenderer>();
                    r.shadowCastingMode = gd.shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                    kdProto[p.g] = new KdProto { r = r, name = k.name };
                }
                t.SetLocalPositionAndRotation(p.o, p.q); t.localScale = p.s;
                r.sharedMaterial = KdMat(p.c, gd);
            }
        }

        // the page's geometry in the three.js frame -> Unity: z mirrored, so normals mirrored and every triangle reversed
        Mesh KdMesh(string g, out KdGeo gd)
        {
            gd = null;
            if (g == null || !L.kdGeo.TryGetValue(g, out gd)) return null;
            Mesh mesh;
            if (kdMeshes.TryGetValue(g, out mesh)) return mesh;
            int nv = gd.v.Length; bool ok = gd.i.Length >= 3;
            foreach (var x in gd.i) if (x < 0 || x >= nv) { ok = false; break; }
            if (!ok) { Debug.LogWarning("CityBlast: decor shape '" + g + "' has bad indices, skipped"); kdMeshes[g] = null; return null; }
            var v = new Vector3[nv];
            for (int k = 0; k < nv; k++) v[k] = new Vector3(gd.v[k].x, gd.v[k].y, -gd.v[k].z);
            var tri = new int[gd.i.Length - gd.i.Length % 3];
            // U-48: the web's 'prism' (patch/v10.js) is wound inside out (signed volume -0.5, normals inward); three.js hides
            // it less, Unity culls its outer faces. A clearly negative volume (closed shapes only, flat ones ~0) -> flip back.
            bool flip = false;
            if (fixInsideOutDecor)
            {
                double vol = 0;
                for (int k = 0; k + 2 < tri.Length; k += 3)
                {
                    Vector3 a = gd.v[gd.i[k]], b = gd.v[gd.i[k + 1]], c = gd.v[gd.i[k + 2]];
                    vol += Vector3.Dot(a, Vector3.Cross(b, c)) / 6.0;
                }
                Vector3 mn = gd.v[0], mx = gd.v[0];
                for (int k = 1; k < nv; k++) { mn = Vector3.Min(mn, gd.v[k]); mx = Vector3.Max(mx, gd.v[k]); }
                Vector3 sz = mx - mn;
                flip = vol < -0.01 * sz.x * sz.y * sz.z;
            }
            for (int k = 0; k + 2 < tri.Length; k += 3)
            {
                if (flip) { tri[k] = gd.i[k]; tri[k + 1] = gd.i[k + 1]; tri[k + 2] = gd.i[k + 2]; }   // mirror already reverses it
                else { tri[k] = gd.i[k]; tri[k + 1] = gd.i[k + 2]; tri[k + 2] = gd.i[k + 1]; }
            }
            mesh = new Mesh { name = "kd " + g };
            if (nv > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = v; mesh.triangles = tri;
            if (gd.n != null && gd.n.Length == nv)
            {
                var n = new Vector3[nv];
                float ns = flip ? -1f : 1f;
                for (int k = 0; k < nv; k++) n[k] = new Vector3(gd.n[k].x, gd.n[k].y, -gd.n[k].z) * ns;
                mesh.normals = n;
            }
            else mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            kdMeshes[g] = mesh;
            return mesh;
        }

        // plain colour, no texture (the web's decor is flat Lambert); "basic" (lit windows) is unlit. Transparent shapes are
        // skipped in AddDecor (only "glare" at export time).
        Material KdMat(Color c, KdGeo gd)
        {
            Color32 c8 = c;   // U-104: a number, not a string, as the key: this runs once per decor piece
            long key = ((long)c8.r << 25) | ((long)c8.g << 17) | ((long)c8.b << 9) | ((long)c8.a << 1) | (gd.basic ? 1L : 0L);
            Material m;
            if (kdMatCache.TryGetValue(key, out m) && m != null) return m;
            var ush = gd.basic ? Shader.Find("Unlit/Color") : null;
            m = ush != null ? new Material(ush) : new Material(baseMat);
            if (ush == null && m.HasProperty("_MainTex")) m.mainTexture = null;
            m.color = c; m.enableInstancing = true;
            kdMatCache[key] = m;
            return m;
        }

        // unit cylinder on y (radius 0.5, height 1, 14 sides, as the web's tankGeo), scaled by h * 2 like the box
        Mesh CylMesh()
        {
            if (cylMesh != null) return cylMesh;
            const int S = 14;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int s = 0; s <= S; s++)   // side: a seam column repeated so the uv wraps
            {
                float a = 2f * Mathf.PI * s / S, x = Mathf.Sin(a) * 0.5f, z = Mathf.Cos(a) * 0.5f;
                var nn = new Vector3(x, 0, z).normalized;
                v.Add(new Vector3(x, -0.5f, z)); n.Add(nn); uv.Add(new Vector2((float)s / S, 0));
                v.Add(new Vector3(x, 0.5f, z)); n.Add(nn); uv.Add(new Vector2((float)s / S, 1));
            }
            for (int s = 0; s < S; s++) { int b = 2 * s; t.Add(b); t.Add(b + 3); t.Add(b + 1); t.Add(b); t.Add(b + 2); t.Add(b + 3); }   // Unity front = Cross(B-A, C-A) outward
            for (int cap = 0; cap < 2; cap++)
            {
                float y = cap == 0 ? 0.5f : -0.5f; var nn = new Vector3(0, cap == 0 ? 1 : -1, 0);
                int c0 = v.Count; v.Add(new Vector3(0, y, 0)); n.Add(nn); uv.Add(new Vector2(0.5f, 0.5f));
                for (int s = 0; s <= S; s++)
                {
                    float a = 2f * Mathf.PI * s / S, x = Mathf.Sin(a) * 0.5f, z = Mathf.Cos(a) * 0.5f;
                    v.Add(new Vector3(x, y, z)); n.Add(nn); uv.Add(new Vector2(x + 0.5f, z + 0.5f));
                }
                for (int s = 0; s < S; s++)
                {
                    if (cap == 0) { t.Add(c0); t.Add(c0 + 1 + s); t.Add(c0 + 2 + s); }
                    else { t.Add(c0); t.Add(c0 + 2 + s); t.Add(c0 + 1 + s); }
                }
            }
            cylMesh = new Mesh { name = "tank cylinder" };
            cylMesh.SetVertices(v); cylMesh.SetNormals(n); cylMesh.SetUVs(0, uv); cylMesh.SetTriangles(t, 0);
            cylMesh.RecalculateBounds();
            return cylMesh;
        }

        void MakeBond(Member a, Member b, LinkData ld)
        {
            // the joint lives on a dynamic body (an anchor is kinematic); the load is always measured A -> B as the web does
            bool onB = a.anchor && !b.anchor;
            var host = onB ? b : a; var other = onB ? a : b;
            var j = host.go.AddComponent<ConfigurableJoint>();
            j.connectedBody = other.rb;
            j.autoConfigureConnectedAnchor = false;
            j.anchor = onB ? ld.a2 : ld.a1;
            j.connectedAnchor = onB ? ld.a1 : ld.a2;
            j.axis = Vector3.right; j.secondaryAxis = Vector3.up;
            j.enableCollision = false;            // the bond carries the load; contacts return when it breaks
            j.enablePreprocessing = false;
            if (mode == BondMode.Spring)
            {
                j.xMotion = j.yMotion = j.zMotion = ConfigurableJointMotion.Free;
                j.angularXMotion = j.angularYMotion = j.angularZMotion = ConfigurableJointMotion.Free;
                float me = Mathf.Min(a.anchor ? 1e12f : a.mass, b.anchor ? 1e12f : b.mass);
                float c = 2f * Mathf.Sqrt(ld.k * me);   // critical damping, as the web
                var dr = new JointDrive { positionSpring = ld.k, positionDamper = c, maximumForce = float.MaxValue };
                j.xDrive = dr; j.yDrive = dr; j.zDrive = dr;
                j.rotationDriveMode = RotationDriveMode.XYAndZ;
                j.angularXDrive = dr; j.angularYZDrive = dr;
                j.targetPosition = Vector3.zero; j.targetRotation = Quaternion.identity;
            }
            else
            {
                j.xMotion = j.yMotion = j.zMotion = ConfigurableJointMotion.Locked;
                j.angularXMotion = j.angularYMotion = j.angularZMotion = ConfigurableJointMotion.Locked;
            }
            var bond = new Bond { a = a, b = b, d = ld, j = j };
            links.Add(bond); a.links.Add(bond); b.links.Add(bond);
        }

        // ------------------------------------------------------------------ stepping
        public void Tick(float frameDt)
        {
            stepsThisFrame = 0; float ms = 0;
            acc += frameDt;
            while (acc >= L.dt && stepsThisFrame < maxSteps) { sw.Restart(); Step(); sw.Stop(); ms += (float)sw.Elapsed.TotalMilliseconds; acc -= L.dt; stepsThisFrame++; }
            if (stepsThisFrame == maxSteps && acc >= L.dt) acc = 0;   // a slow device drops the excess: the world slows down, no spiral
            if (stepsThisFrame > 0) { lastStepMs = ms / stepsThisFrame; stepMsAvg = Mathf.Lerp(stepMsAvg, lastStepMs, 0.1f); }
        }

        void Step()
        {
            float dt = L.dt;
            foreach (var o in blocks) if (o.rb != null && !o.anchor) { o.sleeping = o.rb.IsSleeping(); if (!o.sleeping) o.vPrev = o.rb.linearVelocity; }
            foreach (var o in frags) if (o.rb != null) { o.sleeping = o.rb.IsSleeping(); if (!o.sleeping) o.vPrev = o.rb.linearVelocity; }
            crushQueue.Clear();
            int ns = Mathf.Max(1, subSteps); float sdt = dt / ns;   // U-31: substeps (web Rapier: 12 per step)
            for (int s = 0; s < ns; s++) Physics.Simulate(sdt);
            gameT += dt;
            if (!live) return;
            maxSpeed = 0;
            for (int i = 0; i < blocks.Count; i++)
            {
                var o = blocks[i]; if (o.rb == null || o.anchor) continue;
                if (o.sleeping && o.rb.IsSleeping()) continue;
                var v = o.rb.linearVelocity; maxSpeed = Mathf.Max(maxSpeed, v.magnitude);
                var dv = v - o.vPrev; dv.y += L.gravity * dt;   // impulse received this step as a velocity change, gravity removed
                float m = dv.magnitude;
                if (m > L.impactMin) ImpactHit(o, m);
                if (!o.landed && !o.dead && o.spawn.y - o.P.y > 1.3f && o.P.y < 2f) { o.landed = true; onLand?.Invoke(o); }
            }
            foreach (var f in frags) if (f.rb != null && !f.rb.IsSleeping()) maxSpeed = Mathf.Max(maxSpeed, f.rb.linearVelocity.magnitude);
            calmSteps = maxSpeed < CalmSpeed ? Mathf.Min(calmSteps + 1, 1000000) : 0;   // web stableT counts whole steps
            CheckBonds();
            foreach (var c in crushQueue) if (!c.dead) FailMember(c, "crush");
            if (sharedDecor.Count > 0 && (++sharedTick % 6) == 0) CheckSharedDecor();   // U-194, 10 times a second is enough
            // timers (game time)
            for (int i = 0; i < timers.Count; i++)
                if (timers[i].Key <= gameT) { var a = timers[i].Value; timers.RemoveAt(i); i--; a(); }
        }

        public void Later(float s, Action a) { timers.Add(new KeyValuePair<float, Action>(gameT + s, a)); }
        public void QueueCrush(Member m) { if (live && !m.dead) crushQueue.Add(m); }

        // ------------------------------------------------------------------ bonds
        static float Comp(Vector3 v, int n) { return n == 0 ? v.x : n == 1 ? v.y : v.z; }

        float BondLoad(Bond l)
        {
            var A = l.a; var B = l.b; var d = l.d;
            float axial, shear, moment;
            if (mode == BondMode.Spring)
            {
                Quaternion qa = A.Q, qb = B.Q, iq = Quaternion.Inverse(qa);
                Vector3 pa = A.P + qa * d.a1, pb = B.P + qb * d.a2;
                Vector3 e = iq * (pb - pa);                       // anchor separation in A's frame
                axial = Comp(e, d.n) * d.sign * d.k;                // + tension, - compression
                float sh2 = 0; for (int i = 0; i < 3; i++) if (i != d.n) { float x = Comp(e, i); sh2 += x * x; }
                shear = Mathf.Sqrt(sh2) * d.k;
                var r = iq * qb;                                    // relative rotation (bonds start aligned)
                float ang = 2f * Mathf.Asin(Mathf.Min(1f, Mathf.Sqrt(r.x * r.x + r.y * r.y + r.z * r.z)));
                moment = ang * d.k;
            }
            else
            {
                // Joint.currentForce / currentTorque: the force the joint applies, world space. Into A's frame; tension is the
                // force pulling B towards A along the bond normal.
                var iq = Quaternion.Inverse(A.Q);
                Vector3 f = iq * l.j.currentForce, tq = iq * l.j.currentTorque;
                bool onB = l.j.gameObject == B.go;   // the joint's own body is the one the force acts on
                if (onB) f = -f;
                axial = -Comp(f, d.n) * d.sign;
                float sh2 = 0; for (int i = 0; i < 3; i++) if (i != d.n) { float x = Comp(f, i); sh2 += x * x; }
                shear = Mathf.Sqrt(sh2); moment = tq.magnitude;
            }
            float cm = l.capMul * bondStrength;
            float ua = axial > 0 ? axial / (d.t * cm) : -axial / (d.c * cm), us = shear / (d.s * cm), um = moment / (d.m * cm);
            l.why = ua >= us && ua >= um ? (axial > 0 ? "tension" : "crush") : us >= um ? "shear" : "moment";
            return Mathf.Max(ua, Mathf.Max(us, um));
        }

        void CheckBonds()
        {
            alivBonds = 0;
            for (int i = 0; i < links.Count; i++)
            {
                var l = links[i]; if (!l.alive) continue;
                if (l.a.dead || l.b.dead) { BreakLink(l); Tally(bondBreaks, bondBreaks1s, "dead"); continue; }
                alivBonds++;
                bool sa = l.a.anchor || l.a.rb == null || l.a.rb.IsSleeping(), sb = l.b.anchor || l.b.rb == null || l.b.rb.IsSleeping();
                if (sa && sb) { l.over = 0; continue; }
                float u = BondLoad(l);
                if (u > l.peak) l.peak = u;
                if (u > peakU) peakU = u;
                if (u <= 1f) { l.over = 0; continue; }
                l.over++;
                if (l.over >= bondDebounce || u >= bondSnap)
                {
                    BreakLink(l); Tally(bondBreaks, bondBreaks1s, l.why);
                    if (l.why == "crush") { if (IsColumn(l.a)) crushQueue.Add(l.a); if (IsColumn(l.b)) crushQueue.Add(l.b); }
                }
            }
        }

        public void BreakLink(Bond l)
        {
            if (!l.alive) return;
            l.alive = false;
            if (l.a.rb != null && !l.a.anchor) l.a.rb.WakeUp();
            if (l.b.rb != null && !l.b.anchor) l.b.rb.WakeUp();
            if (l.j != null) DestroyImmediate(l.j);   // gone before the next Simulate (Destroy waits for the end of the frame)
            l.j = null;
        }

        public static bool IsColumn(Member b) { return !b.anchor && !b.prop && b.half.y > 0.8f && b.half.x < 0.6f && b.half.z < 0.6f; }

        // ------------------------------------------------------------------ damage
        bool Hit7(Member b) { return L.hit7Keys != null && L.hit7Keys.Contains(b.def.key); }

        void ImpactHit(Member b, float dv)
        {
            // g7 hit7: a member of another part landing hard (dv > 4) within `reach` of a hit7 member damages it: (dv - 3) x t x F
            if (L.hit7Keys != null && dv > 4f && !b.dead && !Hit7(b) && b.mass > 0)
                for (int q = 0; q < blocks.Count; q++)
                {
                    var h = blocks[q]; if (h.dead || h == b || (h.d.bid == b.d.bid && !L.hit7Self) || !Hit7(h)) continue;
                    var hp = h.P; var bp = b.P; float bh = Mathf.Max(b.half.x, b.half.z);
                    float gx = Mathf.Abs(hp.x - bp.x) - h.half.x - bh, gy = Mathf.Abs(hp.y - bp.y) - h.half.y - b.half.y, gz = Mathf.Abs(hp.z - bp.z) - h.half.z - bh;
                    if (Mathf.Max(gx, Mathf.Max(gy, gz)) < L.hit7Reach) Damage(h, (dv - 3f) * b.mass / 1000f * L.hit7F, true, "impact");
                }
            if (b.dead || b.anchor || dv < L.impactMin) return;
            if (gameT - b.lastHit < 0.06f) return;
            b.lastHit = gameT;
            if (dv > b.def.shatter) { FailMember(b, "impact"); return; }
            // U-78 (Khai 18/12 15:3x): a big panel (wall, roof, deck, plank sheet) that has already come down (landed) and slams
            // into the ground / pile breaks into fragments instead of lying there as one whole slab. Only members that have come
            // down (landed, or dropped > landShatterDrop): the score can only go up (a dead member never counts as standing);
            // keep/prop/BASE excluded.
            if (landShatter && (b.landed || b.spawn.y - b.P.y > landShatterDrop) && !b.keep && !b.prop && b.baseG == null && !IsColumn(b) && dv > landShatterDv
                && 2f * Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z)) >= landShatterMin) { landShatters++; FailMember(b, "impact"); return; }
            Damage(b, (dv - L.impactBase) * L.impactMul * b.def.dmg, false, "impact");
        }

        public void Damage(Member b, float amount, bool pierce, string cause)
        {
            if (b.dead || amount <= 0 || b.anchor) return;
            if (keepShield && b.keep) return;   // U-182: under the Safety Net dome
            if (L.layer7Keys != null && L.layer7Keys.Contains(b.def.key))
            {   // g7 layer7 (web g7 block, "damage = function(b, amount, pierce, cause)"): every cause (blast, impact, crush damage)
                // is capped at l7max / n per BLAST; the armour is applied first, then the capped share goes in as pierce.
                // Unity never restores hp at BLAST, so the damage stays between blasts (web: hp0 = hp + RC_KEEP hrc).
                if (b.l7max < 0) b.l7max = b.d != null ? b.d.hp : b.hp;
                if (b.l7w != wave) { b.l7w = wave; b.l7d = 0; }
                float eff = (b.def.armor > 0 && !pierce) ? amount * (1 - b.def.armor) : amount;
                eff = Mathf.Min(eff, Mathf.Max(0f, b.l7max / L.layer7N - b.l7d)); b.l7d += eff;
                if (eff <= 0) return;
                amount = eff; pierce = true;
            }
            else if (cause == "blast" && Hit7(b)) amount *= 1f - L.hit7Armor;   // g7 hit7
            if (b.def.armor > 0 && !pierce) amount *= 1 - b.def.armor;
            b.hp -= amount;
            if (b.hp <= 0) FailMember(b, cause);
            else if (!b.damagedVis && b.d != null && b.hp < b.d.hp * 0.55f)
                b.damagedVis = true;   // U-290: no brown tint any more (the CityBackdrop cracks show the damage); keeps the base colour
        }

        public void FailMember(Member b, string cause)
        {
            if (b.dead) return;
            if (keepShield && b.keep) return;   // U-182: under the Safety Net dome (crush / impact / shatter)
            var G = b.baseG;
            // v15 BASE hinge: the far line holds for `hold` s after the tip started
            if (G != null && G.done && G.d.hold > 0 && (cause == "crush" || cause == "impact") && gameT < G.t + G.d.hold && G.far != null && G.far.Contains(b)) return;
            b.dead = true;
            Tally(memberFails, memberFails1s, cause);
            foreach (var l in b.links) BreakLink(l);
            onFail?.Invoke(b, cause);
            var fp = b.P;   // web: p = b.P.clone() before fragment() (the burst removes the body)
            Fragment(b, cause);
            CookOffLater(b, fp);
            if (G != null && !G.done) BaseRule(G, b);
        }

        // ------------------------------------------------------------------ v15 BASE (tip / ring)
        Vector2 SideOf(Member b, Group G)
        {
            Vector3 best = Vector3.zero; float bd = 2.5f; bool has = false;
            foreach (var c in firedAt) { float d = Vector3.Distance(c, b.P); if (d < bd) { bd = d; best = c; has = true; } }
            var o = new Vector2(b.spawn.x - G.d.c.x, b.spawn.z - G.d.c.y);
            if (has) { var dd = new Vector2(best.x - b.P.x, best.z - b.P.z); if (dd.magnitude > 0.05f) o = dd; }
            return o;
        }

        void BaseRule(Group G, Member b)
        {
            var sp = G.d;
            if (sp.rule == "keep" || sp.rule == "none") return;
            // NOTE: G.d.via (the old v14 8-ring tip of L1-5 heroes) is played with the plain tip rule here.
            if (sp.n <= 1) { Go(G, new List<Member> { b }); return; }
            Member pair = null;
            foreach (var q in G.piers) if (q != b && q.dead && Vector2.Distance(new Vector2(q.spawn.x, q.spawn.z), new Vector2(b.spawn.x, b.spawn.z)) <= sp.reach * sp.gap) { pair = q; break; }
            if (pair != null) { Go(G, new List<Member> { b, pair }); return; }
            if (sp.sag && G.firstT < 0) { G.firstT = gameT; foreach (var w in G.skin) if (!w.dead && Touches(w, b)) FailRaw(w, "crush"); }
        }

        static bool Touches(Member w, Member q)
        {
            return Mathf.Abs(w.spawn.x - q.spawn.x) < w.half.x + q.half.x + 0.3f && Mathf.Abs(w.spawn.z - q.spawn.z) < w.half.z + q.half.z + 0.3f && Mathf.Abs(w.spawn.y - q.spawn.y) < w.half.y + q.half.y;
        }

        void FailRaw(Member b, string cause)   // the web's fm0: fail without the base hook (the hinge check still applies)
        {
            if (b.dead) return;
            b.dead = true; Tally(memberFails, memberFails1s, cause); foreach (var l in b.links) BreakLink(l); onFail?.Invoke(b, cause);
            var fp = b.P; Fragment(b, cause); CookOffLater(b, fp);
        }

        void Go(Group G, List<Member> lost)
        {
            G.done = true; var sp = G.d; float mx = 0, mz = 0;
            foreach (var b in lost) { mx += (b.spawn.x - sp.c.x) / sp.hh.x; mz += (b.spawn.z - sp.c.y) / sp.hh.y; }
            if (lost.Count == 1 && Mathf.Abs(Mathf.Abs(mx) - Mathf.Abs(mz)) < 0.25f) { var o = SideOf(lost[0], G); mx = o.x / sp.hh.x; mz = o.y / sp.hh.y; }
            bool X = Mathf.Abs(mx) >= Mathf.Abs(mz); float sg = Mathf.Sign(X ? mx : mz); if (sg == 0) sg = 1;
            Func<Member, float> u = b => sg * (X ? (b.spawn.x - sp.c.x) / sp.hh.x : (b.spawn.z - sp.c.y) / sp.hh.y);
            G.dir = new Vector2(X ? sg : 0, X ? 0 : sg); G.t = gameT;
            if (sp.rule == "ring")
            {
                var all = new List<Member>(G.piers); all.Sort((a, b) => u(b).CompareTo(u(a)));
                for (int k = 0; k < all.Count; k++) { var q = all[k]; Later(0.1f + 0.08f * k, () => FailRaw(q, "crush")); }
                return;
            }
            var near = G.piers.FindAll(b => u(b) > 0.35f); near.Sort((a, b) => u(b).CompareTo(u(a)));
            var mid = G.piers.FindAll(b => { var v = u(b); return v <= 0.35f && v >= -0.35f; });
            G.far = G.piers.FindAll(b => u(b) < -0.35f);
            for (int k = 0; k < near.Count; k++)
            {
                var q = near[k];
                Later(0.15f + 0.06f * k, () => { if (q.dead) return; FailRaw(q, "crush"); foreach (var w in G.skin) if (!w.dead && Touches(w, q)) FailRaw(w, "crush"); });
            }
            Later(0.4f, () => { foreach (var q in mid) FailRaw(q, "crush"); });
            if (sp.hold <= 0) Later(0.7f, () => { foreach (var q in G.far) FailRaw(q, "crush"); });
            Later(Mathf.Max(sp.hold, 0.7f) + 2.5f, () =>
            {   // no stubs: what stands with no floor over it goes
                foreach (var d in G.decks) if (!d.dead && Standing(d)) return;
                foreach (var q in G.piers) FailRaw(q, "crush");
                foreach (var q in G.skin) FailRaw(q, "crush");
            });
            if (sp.shove > 0) Later(0.2f, () => Shove(G));
        }

        // U-208 (Khai 22/12, TestFlight 103: L26 / L30 "toà trượt ngang khi nổ trụ một bên"). The web's tip shove adds +shove m/s
        // along the tip to every deck (and, with the Unity-only shoveAll, to every member above the decks): a pure translation, so
        // the whole upper building slid off its piers on the ground (L26 H shove 8, L30 T1/T2 shove 20; m6phys S footSlideAt10
        // L26 6.8 m, L28 5.5, L19 7.1). shoveMode 1 hands over the SAME horizontal momentum (deck mass x shove) as a rigid spin of
        // the whole building about its far pier line (the hinge that holds for `hold` s): v = w x (P - hinge), so the top moves
        // along the tip, the near side drops, the foot stays put and no bond is strained by the kick.
        // w = shove * sum(deck mass) / sum(mass * height above the pier tops), capped at shoveWMax rad/s.
        // Build 23/12 04:0x (A/B on m6phys S): the spin only pays off where the decks ARE the building (the Unity-only shoveAll:
        // L17/L19/L26/L28/L30 lose their slide, L30 T1 foot 24.7 m -> 0). Where the decks are a few floor slabs of a big body (the
        // web's own rule, shove 1.5 on side houses, L9 W / L21 P / L1 A), spreading their momentum over the whole body leaves w ~ 0.00:
        // no kick at all, and L9 S went SLIDE 2/2, L21 1/3. So mode 2 (default) spins only when the live deck mass is at least
        // shoveSpinShare of the falling body, and keeps the web's flat deck push otherwise.
        public static int shoveMode = 2;            // 0 = the web's flat push (before U-208), 1 = always spin, 2 = spin for shoveAll bodies only
        public static float shoveSpinShare = 0.5f;  // mode 2: deck mass / body mass at or above this -> spin
        public static float shoveWMax = 1f;         // rad/s; L1-39 need 0.1-0.85 (L28 W 7.5 uncapped: a 0.2 m high shed)
        public static string shoveLog = "";         // last spin, for the bench: "bid w hc nBody mDeck"
        void Shove(Group G)
        {
            var sp = G.d; var d3 = new Vector3(G.dir.x, 0, G.dir.y);
            if (shoveMode == 0)
            {
                foreach (var d in G.decks) if (!d.dead && d.rb != null) d.rb.linearVelocity += d3 * sp.shove;
                return;
            }
            // hinge: the far edge of the ground storey (along -dir), at the top of the piers
            float yh = 0f; foreach (var q in G.piers) yh = Mathf.Max(yh, q.spawn.y + q.half.y);
            float sh = sp.c.x * G.dir.x + sp.c.y * G.dir.y - (Mathf.Abs(G.dir.x) * sp.hh.x + Mathf.Abs(G.dir.y) * sp.hh.y);
            var hinge = d3 * sh + Vector3.up * yh;
            float mDeck = 0f; foreach (var d in G.decks) if (!d.dead && d.rb != null) mDeck += d.mass;
            var body = new List<Member>(); float mh = 0f, M = 0f;
            foreach (var m in blocks)
            {
                if (m.dead || m.anchor || m.prop || m.keep || m.rb == null || m.rb.isKinematic || m.d == null || m.d.bid != sp.bid) continue;
                if (m.baseG == G) continue;   // the piers: the far line is the hinge itself
                float h = m.P.y - yh;
                if (h < -0.5f) continue;      // below the pier tops (ground-storey skin): not part of the falling body
                body.Add(m); mh += m.mass * Mathf.Max(h, 0f); M += m.mass;
            }
            if (body.Count == 0 || mDeck <= 0f) return;
            if (shoveMode == 2 && mDeck < shoveSpinShare * M)
            {
                foreach (var d in G.decks) if (!d.dead && d.rb != null) d.rb.linearVelocity += d3 * sp.shove;
                shoveLog = sp.bid + " flat share " + F(mDeck / M, "0.00") + " v " + F(sp.shove, "0.0");
                return;
            }
            float w = Mathf.Min(sp.shove * mDeck / Mathf.Max(mh, M * 1f), shoveWMax);   // M * 1 m: never divide by a flat slab's ~0 height
            var wv = Vector3.Cross(Vector3.up, d3) * w;   // (up x d) x up = d: the top moves along +dir; (up x d) x d = -up: the near side drops
            foreach (var m in body)
            {
                m.rb.WakeUp();
                m.rb.linearVelocity += Vector3.Cross(wv, m.P - hinge);
                m.rb.angularVelocity += wv;
            }
            shoveLog = sp.bid + " w " + F(w, "0.00") + " hc " + F(M > 0f ? mh / M : 0f, "0.0") + " n " + body.Count + " mDeck " + F(mDeck, "0");
        }

        // ------------------------------------------------------------------ fragments
        void Fragment(Member b, string cause)
        {
            if (b.rb == null) return;
            float keepFrac = cause == "impact" ? 0.85f : 0.6f;
            Vector3 ext = b.half * 2f; float piece = b.def.glass ? 0.8f : 1f;
            int[] n = { 1, 1, 1 };
            for (int i = 0; i < 3; i++) n[i] = Mathf.Max(1, Mathf.Min(fragCap > 4 ? 4 : 3, Mathf.RoundToInt(ext[i] / piece)));
            while (n[0] * n[1] * n[2] > Mathf.Max(2, fragCap)) { int k = n[0] >= n[1] && n[0] >= n[2] ? 0 : n[1] >= n[2] ? 1 : 2; n[k]--; }
            if (n[0] * n[1] * n[2] == 1) { int big = ext[0] >= ext[1] && ext[0] >= ext[2] ? 0 : ext[1] >= ext[2] ? 1 : 2; n[big] = 2; }
            int count = n[0] * n[1] * n[2];
            Vector3 h = new Vector3(ext.x / n[0] / 2, ext.y / n[1] / 2, ext.z / n[2] / 2), hs = h;
            for (int a = 0; a < 3; a++) hs[a] = ext[a] < 0.25f ? h[a] : h[a] * keepFrac;   // thin panes keep their thickness
            Vector3 v = b.rb.linearVelocity, w = b.rb.angularVelocity, P = b.P; Quaternion Q = b.Q;
            if (b.def.isVolatile) { RemoveBody(b); return; }
            if (FreeFragSlots(count) < count)
            {
                // over budget: a pulverised member turns to dust; a member shattered by an impact stays one unbonded body
                if (cause != "impact") { RemoveBody(b); return; }
                b.rubble = true; return;
            }
            RemoveBody(b);
            for (int x = 0; x < n[0]; x++) for (int y = 0; y < n[1]; y++) for (int z = 0; z < n[2]; z++)
            {
                var o = new Vector3(-b.half.x + h.x * (2 * x + 1), -b.half.y + h.y * (2 * y + 1), -b.half.z + h.z * (2 * z + 1));
                var r = Q * o; var pos = P + r;
                var f = new Member { i = -1, d = b.d, def = b.def, frag = true, keep = b.keep, kg = b.kg, half = hs, spawn = pos, born = gameT,
                    mass = b.def.density * 8f * hs.x * hs.y * hs.z, color = b.color };   // U-290: fragments keep the block colour (was * 0.85)
                f.color.a = 1;
                MakeBody(f, pos, Q, hs, false, b.def);
                f.rb.linearVelocity = v + Vector3.Cross(w, r); f.rb.angularVelocity = w;
                frags.Add(f);
            }
        }

        int Room() { return L.maxFrag - frags.Count; }

        // U-364 (PREP 02/01/2027; OFF = 0 until the build turn's A/B, tools/bench/u364.cs): which fragments make room when the
        // budget (L.maxFrag, unchanged) is full. 0 = as before: pieces at rest older than 1 s, the oldest first; then any older than
        // 1 s, glass first, then the oldest. L10's second Ball (QUEUE U-364, notes-gemini 338): the roof pieces of the first swing
        // lay at rest on the steel ceiling a1mdB (y 10.3 m), the oldest, so they went first, and CityBackdrop.HandleEvictedVisual
        // dissolves a taken piece that rests on a live part (case 3, so it can never float); the second roof's pieces went the
        // same way once 1 s old. 1 = the same pieces may go (older than 1 s) and as many, in the order of what the eye loses:
        // a piece with no body, one at rest on the ground (baked into the static rubble: it stays on screen), one still moving (it
        // drops on as a look-only piece, then is baked), and last one at rest up on something; glass first, then the oldest.
        public static int fragEvictMode = 0;

        int FreeFragSlots(int need)
        {
            if (Room() >= need) return Room();
            if (fragEvictMode == 1) return FreeFragSlotsByLook(need);
            var order = new List<Member>(frags); order.Sort((a, b) => a.born.CompareTo(b.born));
            foreach (var f in order) { if (Room() >= need) break; if (f.rb == null || ((f.rb.IsSleeping() || f.rb.linearVelocity.sqrMagnitude < 0.01f) && gameT - f.born > 1f)) RemoveFrag(f); }
            if (Room() < need)
            {
                order = frags.FindAll(f => gameT - f.born > 1f);
                order.Sort((a, b) => (b.def.glass ? 1 : 0).CompareTo(a.def.glass ? 1 : 0) != 0 ? (b.def.glass ? 1 : 0).CompareTo(a.def.glass ? 1 : 0) : a.born.CompareTo(b.born));
                foreach (var f in order) { if (Room() >= need) break; RemoveFrag(f); }
            }
            return Room();
        }

        // U-364 mode 1 (fragEvictMode above): one pass over the pieces mode 0 may take (older than 1 s, or with no body), by rank
        int FreeFragSlotsByLook(int need)
        {
            var order = frags.FindAll(f => f.rb == null || gameT - f.born > 1f);
            var rank = new Dictionary<Member, int>();
            foreach (var f in order) rank[f] = EvictRank(f);
            order.Sort((a, b) =>
            {
                int c = rank[a].CompareTo(rank[b]); if (c != 0) return c;
                c = (b.def.glass ? 1 : 0).CompareTo(a.def.glass ? 1 : 0); if (c != 0) return c;
                return a.born.CompareTo(b.born);
            });
            foreach (var f in order) { if (Room() >= need) break; RemoveFrag(f); }
            return Room();
        }

        // 0 no body; 1 at rest on the ground (its bottom within 0.4 m of L.groundY: CityBackdrop's "resting on ground" case);
        // 2 moving; 3 at rest higher up (on a part, or on other pieces: dissolved when taken)
        int EvictRank(Member f)
        {
            if (f.rb == null) return 0;
            if (!f.rb.IsSleeping() && f.rb.linearVelocity.sqrMagnitude >= 0.01f) return 2;
            var q = f.Q;
            float hy = Mathf.Abs((q * Vector3.right).y) * f.half.x + Mathf.Abs((q * Vector3.up).y) * f.half.y + Mathf.Abs((q * Vector3.forward).y) * f.half.z;
            return f.P.y - hy <= L.groundY + 0.4f ? 1 : 3;
        }

        void RemoveFrag(Member f) { frags.Remove(f); if (f.go != null) { f.go.SetActive(false); Destroy(f.go); } f.go = null; f.rb = null; }

        void RemoveBody(Member b)
        {
            if (b.rb == null) return;
            var P = b.P;
            foreach (var l in b.links) if (l.j != null) { DestroyImmediate(l.j); l.j = null; }
            b.go.SetActive(false); Destroy(b.go); b.go = null; b.rb = null;   // inactive = out of physics at once
            WakeAround(P, b.half, 0.8f);
        }

        // Support loss wakes the island: wake every body whose box comes within `pad` m of this one's.
        void WakeAround(Vector3 P, Vector3 h, float pad)
        {
            foreach (var o in blocks)
            {
                if (o.rb == null || o.anchor) continue;
                var q = o.P;
                if (Mathf.Abs(q.x - P.x) < h.x + o.half.x + pad && Mathf.Abs(q.y - P.y) < h.y + o.half.y + pad && Mathf.Abs(q.z - P.z) < h.z + o.half.z + pad) o.rb.WakeUp();
            }
        }

        // ------------------------------------------------------------------ blast
        static Vector3 NearestPoint(Member o, Vector3 origin)
        {
            var iq = Quaternion.Inverse(o.Q); var lp = iq * (origin - o.P);
            lp.x = Mathf.Clamp(lp.x, -o.half.x, o.half.x); lp.y = Mathf.Clamp(lp.y, -o.half.y, o.half.y); lp.z = Mathf.Clamp(lp.z, -o.half.z, o.half.z);
            return o.Q * lp + o.P;
        }

        public void Blast(Vector3 origin) { Blast(origin, 1); }

        // U-203 (Khai 22/12, on purpose off the web physics): N TNT stacked on ONE spot (Game.Place / BotBench.Place: same block,
        // tapped again within 0.6 m) go off as ONE blast: radius x N^0.34 (x2 1.27, x3 1.45), push x N^0.85 (x2 1.80, x3 2.54),
        // damage x N (inside the old radius never less than the N separate blasts it replaces). N counts up to STACK_MAX.
        public const int STACK_MAX = 6;
        public static float StackR(int n) { return n <= 1 ? 1f : Mathf.Pow(Mathf.Min(n, STACK_MAX), 0.34f); }
        public static float StackI(int n) { return n <= 1 ? 1f : Mathf.Pow(Mathf.Min(n, STACK_MAX), 0.85f); }

        public void Blast(Vector3 origin, int n)
        {   // U-82: no Blast Power upgrade (was powerMul() d / p / r)
            n = Mathf.Clamp(n, 1, STACK_MAX);
            firedAt.Add(origin);
            if (firstBoomT < 0) firstBoomT = gameT;   // U-31 diagnostics
            float R = L.tntRadius * StackR(n);
            Boom(origin, L.tntDmg * n, L.tntImp * StackI(n), R);
            onBoom?.Invoke(origin, R);
        }

        // ------------------------------------------------------------------ U-107 fuel barrels (web failMember + cookOff, base-1811)
        // A volatile member (key "tank", def volatile) that fails bursts (no fragments) and cooks off 0.12 + 0.11 * queue s later:
        // a secondary blast at the barrel's centre, web {dmg 200, radius 3.0, imp 6000}, no upgrade; it can set off the next barrel.
        public const float FuelDmg = 200f, FuelRadius = 3.0f, FuelImp = 6000f;
        public Action<Vector3, float> onFuel;   // Game: the small red cook-off flash, light rumble, sound (no freeze)
        public int fuelBooms;                   // cook-offs this level (bench / probe)
        int fuelQueue;

        void CookOffLater(Member b, Vector3 p)
        {
            if (!b.def.isVolatile || !live) return;
            float dly = 0.12f + 0.11f * (fuelQueue++);
            Later(dly, () => { fuelQueue = Mathf.Max(0, fuelQueue - 1); CookOff(p); });
        }

        void CookOff(Vector3 p)
        {
            fuelBooms++;
            Boom(p, FuelDmg, FuelImp, FuelRadius);
            onFuel?.Invoke(p, FuelRadius);
        }

        // the web's blast(): game damage, then one radial impulse on every body in range
        void Boom(Vector3 origin, float dmg, float I0, float R)
        {
            // 1) game damage (charges never damage the protected building)
            for (int i = blocks.Count - 1; i >= 0; i--)
            {
                var b = blocks[i];
                if (b.dead || b.anchor || b.keep || b.rb == null) continue;
                float dist = Vector3.Distance(NearestPoint(b, origin), origin);
                if (dist > R) continue;
                float fall = Mathf.Pow(Mathf.Max(0, 1 - dist / R), 1.1f);
                Damage(b, dmg * fall * b.def.dmg, false, "blast");
            }
            // 2) physics: one radial impulse on every body in range (members, fragments, rubble)
            foreach (var b in blocks) if (!b.anchor && b.rb != null) Push(b, origin, I0, R);
            foreach (var f in frags) Push(f, origin, I0, R);
        }

        void Push(Member o, Vector3 origin, float I0, float R)
        {
            if (o.rb == null) return;
            if (keepShield && o.keep) return;   // U-182: frozen under the dome, not a hit
            var cp = NearestPoint(o, origin);
            float d = Vector3.Distance(cp, origin);
            if (d > R) return;
            Vector3 u = d < 1e-3f ? o.P - origin : cp - origin;
            if (u.sqrMagnitude < 1e-8f) u = Vector3.up;
            u.Normalize();
            float f = (1 - d / R) * (1 - d / R);
            // U-185 (FAIL 16:44): a charge in range pushes the protected building itself: that is a direct hit, it counts
            if (o.keep && live && f > keepBlastF && o.kg >= 0 && o.kg < keepHit.Length && !keepHit[o.kg])
            {
                keepHit[o.kg] = true;
                if (keepHitLog.Count < 200) keepHitLog.Add("t" + F(gameT, "0.00") + " kg" + o.kg + " by blast d " + F(d, "0.00") + " f " + F(f, "0.00"));
            }
            var ul = Quaternion.Inverse(o.Q) * u;
            float area = 4f * (o.half.y * o.half.z * Mathf.Abs(ul.x) + o.half.x * o.half.z * Mathf.Abs(ul.y) + o.half.x * o.half.y * Mathf.Abs(ul.z));
            o.rb.AddForceAtPosition(u * (I0 * f * area), cp, ForceMode.Impulse);
        }

        // ------------------------------------------------------------------ boosters (boosters2 BPOW / sky.js, spec PORT-NOTES §Boosters)
        static float MatK(Member b)
        {
            var k = b.def.key; var bond = b.def.bond;
            if (b.def.glass) return 2f;
            if (bond == "steel") return 0f;
            if (k.StartsWith("w") || k.Contains("wood") || k.Contains("timber") || k == "g7roofL" || k == "mdW") return 1.5f;   // timber family (wpost, wwall, mdW, roofs)
            if (bond == "masonry" || k.Contains("brick") || k == "bk") return 1.15f;
            return 1f;
        }
        public static bool Breakable(Member b) { return MatK(b) > 0f; }   // U-161: the Ball reticle skips steel (it never breaks)
        static bool IsRC(Member b) { return b.def.bond == "core" || b.def.key == "core" || b.def.key == "rc" || b.def.key.StartsWith("hard7"); }

        // damage along a capsule a -> b (radius falloff f = 1 inside rc, 0 at R, exponent 0.9; vertical distance / ry)
        public int CapsuleHit(Vector3 a, Vector3 b, float dmg, float rc, float R, float ry, int maxKills, float shoveSteel, out bool clang)
        {
            clang = false; int kills = 0;
            var hits = new List<KeyValuePair<float, Member>>();
            foreach (var m in blocks)
            {
                if (m.dead || m.anchor || m.keep || m.rb == null) continue;
                var c = NearestOnSeg(a, b, m.P); var np = NearestPoint(m, c); var d = np - c; d.y /= ry;
                float dist = d.magnitude; if (dist > R) continue;
                hits.Add(new KeyValuePair<float, Member>(Vector3.Distance(a, c), m));
            }
            hits.Sort((x, y) => x.Key.CompareTo(y.Key));
            float scale = 1f;
            foreach (var h in hits)
            {
                var m = h.Value; if (m.dead) continue;
                var c = NearestOnSeg(a, b, m.P); var d = NearestPoint(m, c) - c; d.y /= ry; float dist = d.magnitude;
                float f = dist <= rc ? 1f : Mathf.Pow(Mathf.Clamp01(1f - (dist - rc) / (R - rc)), 0.9f);
                float k = MatK(m);
                if (k == 0f)
                {   // steel never breaks: shoved (and the rest of the hit is blunted if it came first)
                    if (dist < 2.4f && m.rb != null) m.rb.AddForce((m.P - c).normalized * shoveSteel, ForceMode.Impulse);
                    if (!clang && kills == 0) { clang = true; scale = 0.45f; }
                    continue;
                }
                if (IsRC(m) && dist > rc) continue;
                if (kills >= maxKills) break;
                Damage(m, dmg * f * k * scale, true, "blast");
                if (m.dead) kills++;
            }
            return kills;
        }

        // U-224: the full (starting) hp of the hardest breakable target member within r of the segment a -> b (0 = none).
        // Game.Sky reads it to scale the strike to the material it lands on (concrete cores g7uPtCore 1040 > the web's 780).
        public float HardestNear(Vector3 a, Vector3 b, float r)
        {
            float hp = 0f;
            foreach (var m in blocks)
            {
                if (m.dead || m.anchor || m.keep || m.prop || m.rb == null || MatK(m) == 0f) continue;
                var c = NearestOnSeg(a, b, m.P);
                if (Vector3.Distance(NearestPoint(m, c), c) > r) continue;
                hp = Mathf.Max(hp, m.d != null ? m.d.hp : m.hp);
            }
            return hp;
        }

        // U-223 (Khai 23/12): one step of the Wrecking Ball's arc, a -> b. Every member is struck once per swing, at its closest
        // approach to the ball's path (near = closest distance so far; struck once the ball moves away again, or at the end with
        // flush). The ball does not stop at the first block: each block it breaks or dents takes some of its energy (harder =
        // more), the damage of later blocks scales with what is left, never below eMin. Steel never breaks: shoved, clang, x0.6.
        // U-303(4): dents = (optional) the parts this step struck that took damage and still stand: where (the nearest point of the
        // part to the ball) and the share of its full hp the hit took. Only reported; the damage itself is unchanged.
        public struct Dent { public Member m; public Vector3 at; public float frac; }

        // U-334: heavyLeft (optional, one number) = how many more parts of full hp >= heavyHp (a concrete tower's frame) this swing
        // may still break; once it is 0 such a part is only dented, to 1 hp at the least (Game.BallHeavy*: the bigger ball breaks
        // a visible chunk of concrete, it does not cut a whole floor of the frame at once); null = as before
        // U-348 (off by default, Game.BallHeavyDentK / BallSpareColumns): heavyDentK >= 0 = a heavy part the swing may not break
        // takes that share of the hit (still never below 1 hp) instead of the whole hit down to 1 hp, so the second swing does
        // not find the frame it touched at 1 hp everywhere (U-334: 8-11 parts at 1 hp, then 72-96 % at swing 2); spareColumns =
        // a heavy upright part (a column: half height >= 1.5 x its half width) never breaks in a swing, the cap heavyLeft goes
        // to the frame's slabs, beams and walls the ball meets first (a chunk of wall and floor along its path, the columns
        // hold). -1 / false = as U-334.
        public int SweepHit(Vector3 a, Vector3 b, float dmg, float rc, float R, Dictionary<Member, float> near, HashSet<Member> done,
            ref int kills, int maxKills, ref float energy, float eMin, float shoveSteel, ref bool clang, bool flush, List<Dent> dents = null,
            float heavyHp = 0f, int[] heavyLeft = null, float heavyDentK = -1f, bool spareColumns = false)
        {
            foreach (var m in blocks)
            {
                if (m.dead || m.anchor || m.keep || m.rb == null || done.Contains(m)) continue;
                var c = NearestOnSeg(a, b, m.P); float dist = Vector3.Distance(NearestPoint(m, c), c);
                float best; bool seen = near.TryGetValue(m, out best);
                if (dist <= R && (!seen || dist < best)) near[m] = dist;
            }
            var go = new List<KeyValuePair<float, Member>>();
            foreach (var kv in near)
            {
                var m = kv.Key; if (done.Contains(m)) continue;
                if (m.dead) { done.Add(m); continue; }
                float now = Vector3.Distance(NearestPoint(m, b), b);
                if (flush || now > kv.Value + 0.25f) go.Add(new KeyValuePair<float, Member>(kv.Value, m));
            }
            go.Sort((x, y) => x.Key.CompareTo(y.Key));
            int n = 0;
            foreach (var h in go)
            {
                var m = h.Value; done.Add(m); if (m.dead) continue; n++;
                float dist = h.Key;
                float f = dist <= rc ? 1f : Mathf.Pow(Mathf.Clamp01(1f - (dist - rc) / (R - rc)), 0.9f);
                float k = MatK(m);
                if (k == 0f)
                {
                    if (dist < rc + 1f && m.rb != null) m.rb.AddForce((m.P - b).normalized * shoveSteel * energy, ForceMode.Impulse);
                    clang = true; energy = Mathf.Max(eMin, energy * 0.6f);
                    continue;
                }
                if (IsRC(m) && dist > rc) continue;
                if (kills >= maxKills) continue;
                float hp0 = m.hp, hit = dmg * f * k * energy;
                bool heavy = heavyLeft != null && (m.d != null && m.d.hp > 0f ? m.d.hp : hp0) >= heavyHp;
                bool held = heavy && (heavyLeft[0] <= 0 || (spareColumns && m.half.y >= 1.5f * Mathf.Max(m.half.x, m.half.z)));   // U-348
                if (held && heavyDentK >= 0f) hit *= heavyDentK;   // U-348: a share of the hit
                if (held && hit >= m.hp) hit = Mathf.Max(0f, m.hp - 1f);   // U-334: a dent, not a break
                Damage(m, hit, true, "blast");
                if (m.dead && heavy) heavyLeft[0]--;
                if (m.dead) { kills++; energy = Mathf.Max(eMin, energy - 0.012f / k); }
                else
                {
                    if (f > 0.5f) energy = Mathf.Max(eMin, energy - 0.05f / k);
                    float full = m.d != null && m.d.hp > 0f ? m.d.hp : Mathf.Max(1f, hp0);
                    if (dents != null && hp0 > m.hp) dents.Add(new Dent { m = m, at = NearestPoint(m, b), frac = (hp0 - m.hp) / full });
                }
            }
            return n;
        }

        static Vector3 NearestOnSeg(Vector3 a, Vector3 b, Vector3 p) { var ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)); return a + ab * t; }

        public void Loosen(Vector3 c, float r, float mul)
        {
            foreach (var l in links) if (l.alive && (Vector3.Distance(l.a.P, c) < r || Vector3.Distance(l.b.P, c) < r)) l.capMul = Mathf.Max(0.4f, l.capMul * mul);
        }

        public void Drive(Vector3 from, Vector3 dir, float imp, float R)
        {
            foreach (var m in blocks) if (!m.anchor && !m.keep && m.rb != null) { float d = Vector3.Distance(NearestPoint(m, from), from); if (d < R) m.rb.AddForceAtPosition(dir.normalized * imp * (1f - d / R), NearestPoint(m, from), ForceMode.Impulse); }
            foreach (var f in frags) if (f.rb != null) { float d = Vector3.Distance(f.P, from); if (d < R) f.rb.AddForce(dir.normalized * imp * 0.2f * (1f - d / R), ForceMode.Impulse); }
        }

        public float FastCount() { int n = 0; foreach (var b in blocks) if (!b.dead && !b.keep && !b.prop && !b.anchor && b.rb != null && b.rb.linearVelocity.sqrMagnitude > 9f) n++; return n; }
        public float StandingH() { return StandingHeight(); }

        public void WakeTarget() { foreach (var b in blocks) if (b.rb != null && !b.anchor && !b.keep) b.rb.WakeUp(); }

        // ------------------------------------------------------------------ score
        public bool Standing(Member b)
        {
            if (b.dead) return false;
            float tilt = 2f * Mathf.Acos(Mathf.Min(1f, Mathf.Abs(b.Q.w)));
            return (b.spawn.y - b.P.y) < L.standDrop && tilt < L.tiltMaxDeg * Mathf.Deg2Rad;
        }

        float StandingHeight()
        {
            float h = 0;
            foreach (var b in blocks) { if (b.dead || b.anchor || b.keep || b.prop || !Standing(b)) continue; h = Mathf.Max(h, b.P.y + b.half.y); }
            return h;
        }

        public float Score()
        {
            if (L.hard7)
            {   // g7 hard7: a hard member counts until broken; the rest by the ground rule; no height term
                float rem7 = 0, tot7 = 0;
                foreach (var o in blocks)
                {
                    if (o.anchor || o.keep || o.prop) continue;
                    tot7 += o.mass; if (o.dead) continue;
                    if (o.d.hard7) { rem7 += o.mass; continue; }
                    if (o.spawn.y - o.P.y > L.standDrop && o.P.y < L.groundY) continue;
                    rem7 += Standing(o) ? o.mass : o.mass * 0.5f;
                }
                return Mathf.Clamp01(1 - rem7 / Mathf.Max(0.01f, tot7));
            }
            float remain = 0;
            foreach (var b in blocks)
            {
                if (b.dead || b.anchor || b.keep || b.prop) continue;
                if (b.spawn.y - b.P.y > L.standDrop && b.P.y < L.groundY) continue;   // brought down to the ground
                remain += Standing(b) ? b.mass : b.mass * 0.5f;
            }
            float massFrac = Mathf.Clamp01(1 - remain / Mathf.Max(0.01f, structuralMass));
            float hFrac = Mathf.Clamp01(1 - StandingHeight() / Mathf.Max(0.01f, buildingH));
            return Mathf.Clamp01(massFrac * 0.6f + hFrac * 0.4f);
        }

        public float Collateral()
        {
            if (keepCount == 0) return 0;
            int hurt = 0;
            foreach (var b in blocks) { if (!b.keep || b.anchor) continue; if (KeepHurt(b)) hurt++; }
            return hurt / (float)Mathf.Max(1, keepCount);
        }

        // U-185: a protected piece counts as hurt (dead or moved > 0.9 m) only once its building was hit by a big body.
        public bool KeepHurt(Member b)
        {
            if (!(b.dead || Vector3.Distance(b.P, b.spawn) > 0.9f)) return false;
            return !keepSmallRubble || b.kg < 0 || b.kg >= keepHit.Length || keepHit[b.kg];
        }

        public bool KeepBuildingHit(int kg) { return kg >= 0 && kg < keepHit.Length && keepHit[kg]; }

        // U-182: raise / drop the Safety Net dome (see keepShield)
        public void SetKeepShield(bool on)
        {
            if (on == keepShield) return;
            keepShield = on;
            if (on)
            {
                shieldFrozen.Clear();
                foreach (var b in blocks)
                {
                    if (!b.keep || b.anchor || b.dead || b.rb == null || b.rb.isKinematic) continue;
                    var cd = b.rb.collisionDetectionMode;
                    b.rb.linearVelocity = Vector3.zero; b.rb.angularVelocity = Vector3.zero;
                    // a kinematic body takes only Discrete / ContinuousSpeculative (Unity warns on the others)
                    if (cd == CollisionDetectionMode.Continuous || cd == CollisionDetectionMode.ContinuousDynamic) b.rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                    b.rb.isKinematic = true;
                    shieldFrozen.Add(new KeyValuePair<Member, CollisionDetectionMode>(b, cd));
                }
                return;
            }
            foreach (var kv in shieldFrozen)
            {
                var b = kv.Key;
                if (b.rb == null) continue;
                b.rb.isKinematic = false;
                b.rb.collisionDetectionMode = kv.Value;
                b.rb.WakeUp();
            }
            shieldFrozen.Clear();
        }

        // U-185: protected members whose footprints touch (0.5 m slack) are one building (same rule as Game.BuildKeepGroups);
        // each gets a KeepSensor that marks its building when a big body hits it.
        void BuildKeepGroups()
        {
            var ks = blocks.FindAll(b => b.keep && !b.anchor);
            var p = new int[ks.Count];
            for (int i = 0; i < p.Length; i++) p[i] = i;
            for (int i = 0; i < ks.Count; i++)
                for (int j = i + 1; j < ks.Count; j++)
                {
                    var a = ks[i]; var b = ks[j];
                    float ra = Mathf.Max(a.half.x, a.half.z), rb = Mathf.Max(b.half.x, b.half.z);
                    if (Mathf.Abs(a.spawn.x - b.spawn.x) > ra + rb + 0.5f || Mathf.Abs(a.spawn.z - b.spawn.z) > ra + rb + 0.5f) continue;
                    int fa = KgRoot(p, i), fb = KgRoot(p, j);
                    if (fa != fb) p[fb] = fa;
                }
            var ids = new Dictionary<int, int>();
            for (int i = 0; i < ks.Count; i++)
            {
                int r = KgRoot(p, i), id;
                if (!ids.TryGetValue(r, out id)) { id = ids.Count; ids[r] = id; }
                ks[i].kg = id;
                if (ks[i].go != null) ks[i].go.AddComponent<KeepSensor>().Init(this, ks[i]);
            }
            keepHit = new bool[ids.Count];
        }

        static int KgRoot(int[] p, int i) { while (p[i] != i) { p[i] = p[p[i]]; i = p[i]; } return i; }

        public void KeepContact(Member m, Collision c)
        {
            if (!live || keepShield || m.kg < 0 || m.kg >= keepHit.Length || keepHit[m.kg]) return;   // U-182: nothing marks it under the dome
            var orb = c.rigidbody;
            if (orb == null) return;   // ground, the Net fence, anything without a body
            Member o;
            if (!byRb.TryGetValue(orb, out o) || o.anchor) return;
            if (c.relativeVelocity.sqrMagnitude < keepHitVel * keepHitVel) return;
            if (o.keep) { if (o.kg >= 0 && o.kg != m.kg && o.kg < keepHit.Length && keepHit[o.kg]) keepHit[m.kg] = true; return; }   // pushed by a building that was hit
            // a fragment (Fragment(): <= 4 pieces, so even a wall's pieces are 1.5-3.6 m long) is rubble unless it is heavy
            if (o.frag && o.mass < keepFragMass) return;
            if (2f * Mathf.Max(o.half.x, Mathf.Max(o.half.y, o.half.z)) >= keepBigEdge)
            {
                keepHit[m.kg] = true;
                if (keepHitLog.Count < 200) keepHitLog.Add("t" + F(gameT, "0.00") + " kg" + m.kg + " by " + (o.d != null ? o.d.bid + "/" + o.d.key : "?") + (o.frag ? " frag" : "") + (o.prop ? " prop" : "")
                    + " edge " + F(2f * Mathf.Max(o.half.x, Mathf.Max(o.half.y, o.half.z)), "0.00") + " kg " + F(o.mass, "0") + " v " + F(c.relativeVelocity.magnitude, "0.00"));
            }
        }
        public static readonly List<string> keepHitLog = new List<string>();   // U-185 diagnostics: what marked a protected building (cleared by hand)

        public int MovingCount()
        {
            int n = 0;
            foreach (var b in blocks) if (b.rb != null && !b.anchor && !b.rb.IsSleeping() && b.rb.linearVelocity.sqrMagnitude > 1) n++;
            foreach (var f in frags) if (f.rb != null && !f.rb.IsSleeping() && f.rb.linearVelocity.sqrMagnitude > 1) n++;
            return n;
        }

        public int BodyCount()
        {
            int n = frags.Count; foreach (var b in blocks) if (b.rb != null && !b.anchor) n++; return n;
        }

        // ------------------------------------------------------------------ U-30 probe (bench only, no effect on play)
        // The same numbers as snap() in unity/tools/web-ref-collapse.js (web side: unity/mac-shots/u30/web-ref.json), as one
        // JSON object: bonds alive / total, members (non-anchor/keep/prop, not dead), fragments, pieces (bond-connected
        // groups of members + loose fragments), singles, thin plates (smallest/largest half < 0.2), the largest piece (share
        // of building mass incl. fragments, bodies, AABB from P +- max half), score %. Extra (Unity only): rubble (dead members
        // still a body because the fragment budget was full). Call from execute_code: sim.Probe(game pct 0..1, phase name).
        public string Probe(float pct, string phase)
        {
            var idx = new Dictionary<Member, int>();
            for (int i = 0; i < blocks.Count; i++) idx[blocks[i]] = i;
            var par = new int[blocks.Count];
            for (int i = 0; i < par.Length; i++) par[i] = i;
            Func<int, int> find = null;
            find = i => { while (par[i] != i) { par[i] = par[par[i]]; i = par[i]; } return i; };
            int alive = 0;
            foreach (var l in links)
            {
                if (!l.alive) continue;
                alive++;
                if (!InBuilding(l.a) || !InBuilding(l.b) || l.a.dead || l.b.dead) continue;
                int ia, ib;
                if (!idx.TryGetValue(l.a, out ia) || !idx.TryGetValue(l.b, out ib)) continue;
                int ra = find(ia), rb2 = find(ib);
                if (ra != rb2) par[ra] = rb2;
            }
            var gm = new Dictionary<int, float>(); var gn = new Dictionary<int, int>();
            var glo = new Dictionary<int, Vector3>(); var ghi = new Dictionary<int, Vector3>(); var gh = new Dictionary<int, Vector3>();
            float massAll = 0; int members = 0, rubbleN = 0;
            for (int i = 0; i < blocks.Count; i++)
            {
                var b = blocks[i];
                if (b.rubble && b.rb != null) rubbleN++;
                if (!InBuilding(b) || b.dead) continue;
                members++; massAll += b.mass;
                int r = find(i);
                float e = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
                Vector3 p = b.P, lo = p - Vector3.one * e, hi = p + Vector3.one * e;
                if (!gm.ContainsKey(r)) { gm[r] = 0; gn[r] = 0; glo[r] = lo; ghi[r] = hi; gh[r] = b.half; }
                gm[r] += b.mass; gn[r]++;
                glo[r] = Vector3.Min(glo[r], lo); ghi[r] = Vector3.Max(ghi[r], hi);
            }
            int singles = 0, plates = 0, fragN = 0;
            foreach (var r in gn.Keys) if (gn[r] == 1) { singles++; if (Thin(gh[r])) plates++; }
            foreach (var f in frags)
            {
                if (f.keep || f.dead || (f.d != null && f.d.prop)) continue;
                fragN++; massAll += f.mass; if (Thin(f.half)) plates++;
            }
            int big = -1;
            foreach (var r in gm.Keys) if (big < 0 || gm[r] > gm[big]) big = r;
            var sb = new System.Text.StringBuilder();
            sb.Append("{\"t\":").Append(F(gameT)).Append(",\"bonds\":").Append(alive).Append(",\"bondsTotal\":").Append(links.Count)
              .Append(",\"members\":").Append(members).Append(",\"frags\":").Append(fragN).Append(",\"pieces\":").Append(gm.Count + fragN)
              .Append(",\"singles\":").Append(singles).Append(",\"plates\":").Append(plates).Append(",\"rubble\":").Append(rubbleN).Append(",\"big\":");
            if (big < 0) sb.Append("null");
            else
            {
                Vector3 sz = ghi[big] - glo[big];
                sb.Append("{\"share\":").Append(F(gm[big] / Mathf.Max(1e-6f, massAll))).Append(",\"bodies\":").Append(gn[big])
                  .Append(",\"size\":[").Append(F(sz.x)).Append(',').Append(F(sz.y)).Append(',').Append(F(sz.z)).Append("]}");
            }
            sb.Append(",\"pct\":").Append(F(Mathf.Round(pct * 1000f) / 10f)).Append(",\"phase\":\"").Append(phase).Append("\"}");
            return sb.ToString();
        }

        // U-30 "pre": poses now, then (after stepping ~1 s with the plan placed, before BLAST) the max drift of any
        // non-anchor live block from that pose, max speed, bonds lost, as JSON (web: r.pre in web-ref-collapse.js).
        public Vector3[] ProbePoses()
        {
            var p = new Vector3[blocks.Count];
            for (int i = 0; i < blocks.Count; i++) p[i] = blocks[i].P;
            return p;
        }

        public string ProbePre(Vector3[] p0, int bonds0)
        {
            float d = 0, v = 0;
            for (int i = 0; i < blocks.Count && i < p0.Length; i++)
            {
                var b = blocks[i];
                if (b.anchor || b.dead) continue;
                d = Mathf.Max(d, Vector3.Distance(b.P, p0[i]));
                if (b.rb != null) v = Mathf.Max(v, b.rb.linearVelocity.magnitude);
            }
            int now = 0; foreach (var l in links) if (l.alive) now++;
            return "{\"drift\":" + F(d, "0.####") + ",\"vmax\":" + F(v, "0.###") + ",\"bondsLost\":" + (bonds0 - now) + "}";
        }

        public int ProbeBonds() { int n = 0; foreach (var l in links) if (l.alive) n++; return n; }

        static bool InBuilding(Member b) { return !b.anchor && !b.keep && !b.prop; }
        static bool Thin(Vector3 h) { return Mathf.Min(h.x, Mathf.Min(h.y, h.z)) / Mathf.Max(1e-6f, Mathf.Max(h.x, Mathf.Max(h.y, h.z))) < 0.2f; }
        static string F(float x) { return F(x, "0.##"); }
        static string F(float x, string fmt) { return x.ToString(fmt, System.Globalization.CultureInfo.InvariantCulture); }
    }

    // U-185: on each protected member; tells the Sim what hit it (see Sim.KeepContact).
    public class KeepSensor : MonoBehaviour
    {
        Sim sim; Member m;
        public void Init(Sim s, Member mem) { sim = s; m = mem; }
        void OnCollisionEnter(Collision c) { if (sim != null && !m.dead) sim.KeepContact(m, c); }
        void OnCollisionStay(Collision c) { if (sim != null && !m.dead) sim.KeepContact(m, c); }
    }

    // A column (concrete / masonry bond) also crushes when the contact force on it from another member exceeds CRUSH_N
    // (web: Rapier contact-force events, ground contacts excluded).
    public class CrushSensor : MonoBehaviour
    {
        Sim sim; Member m; Collider ground;
        public void Init(Sim s, Member mem, Collider g) { sim = s; m = mem; ground = g; }
        void OnCollisionEnter(Collision c) { Check(c); }
        void OnCollisionStay(Collision c) { Check(c); }
        void Check(Collision c)
        {
            if (sim == null || m.dead || c.collider == ground) return;
            float F = c.impulse.magnitude / sim.SubDt;   // U-31: the impulse of one Simulate call (a substep)
            if (F >= sim.L.crushN) sim.QueueCrush(m);
        }
    }
}
