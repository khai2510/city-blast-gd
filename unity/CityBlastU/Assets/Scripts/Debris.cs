// U-78 (Khai 18/12 15:3x): big panels must burst into many small pieces, not fly off as whole slabs.
// Visual-only debris "chips": when a member breaks (Sim.onFail), is hit by a blast (Sim.onBoom) or lands hard (Sim.onLand),
// it throws pre-shaped pieces by material: planks (timber), tiles (roofs), bricks (masonry), chunks (concrete / stone),
// shards (glass), plates (steel). Each chip inherits the member's velocity plus a kick away from the blast, flies under
// gravity, bounces on the ground (y = 0), and shrinks away after 2.6-4 s.
// Chips have no collider and no rigidbody and are not in Sim.frags: physics, score, camera framing are unchanged
// (L1-5 % stays as measured). They draw with the member's own skinned material (GPU instanced), shadows off.
// Knobs are public statics so the Unity turn can switch / tune them over MCP: mode 0 = off (before U-78), 1 = on.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // tuning knobs set over MCP; plain statics
    public class Debris
    {
        public static int mode = 1;            // 0 off, 1 chips on
        public static int maxChips = 420;      // ring buffer: a new chip replaces the oldest when full
        public static float density = 1f;      // x chips per break (Reduce motion halves it)
        public static int perBreakMax = 12;    // chips per broken member
        // Fx.Blast (U-79) already throws ~15 material chunks per TNT and Fx.Landing a few on heavy landings: keep Spall/Knock light
        // so 16-20 TNT waves (16 x 12 = 192) never push the Shatter pieces (the U-78 look) out of the ring.
        public static int perBlastMax = 12;    // spall chips per TNT over all members in range (was 36 before U-79 merged)
        public static int perLandMax = 3;      // knock chips per hard landing (was 6 before U-79 merged)
        public static bool reduceMotion;

        struct Chip
        {
            public Vector3 p, v, s, axis;
            public Quaternion q;
            public float age, life, spin;
            public int mat;
            public bool live, rest;
        }

        readonly Chip[] chips;
        int head, live;
        readonly List<Material> mats = new List<Material>();
        readonly Matrix4x4[] buf = new Matrix4x4[1023];
        readonly System.Random rng = new System.Random(7801);   // own stream: never touches UnityEngine.Random
        static Mesh mesh;

        public Debris()
        {
            chips = new Chip[Mathf.Max(16, maxChips)];
            if (mesh == null) mesh = BuildMesh();
        }

        public int Count { get { return live; } }

        float R01() { return (float)rng.NextDouble(); }
        float R(float a, float b) { return a + (b - a) * R01(); }
        Vector3 InUnit() { return new Vector3(R(-1f, 1f), R(-1f, 1f), R(-1f, 1f)); }

        // ------------------------------------------------------------------ material class (same groups as Game.SndOf)
        enum Kind { Plank, Tile, Brick, Chunk, Shard, Plate }

        static Kind KindOf(Member b, string snd)
        {
            var k = b.def.key ?? "";
            if (b.def.glass || snd == "glass") return Kind.Shard;
            if (k.Contains("roof") || k.Contains("tile") || k == "slate") return Kind.Tile;
            if (snd == "wood") return Kind.Plank;
            if (snd == "metal") return Kind.Plate;
            if (k == "bk" || k == "bkw" || k == "g7bk" || k == "g7bkw" || k.Contains("brick") || b.def.bond == "masonry") return Kind.Brick;
            return Kind.Chunk;
        }

        // size (full extents, metres) of one chip of this kind; x = long axis
        Vector3 SizeOf(Kind k, Member b)
        {
            switch (k)
            {
                case Kind.Plank:
                {
                    float longest = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z)) * 2f;
                    return new Vector3(Mathf.Min(longest, R(0.6f, 1.5f)), R(0.14f, 0.24f), R(0.05f, 0.08f));
                }
                case Kind.Tile: return new Vector3(R(0.30f, 0.42f), R(0.035f, 0.05f), R(0.22f, 0.30f));
                case Kind.Brick: return new Vector3(R(0.28f, 0.36f), R(0.13f, 0.17f), R(0.15f, 0.19f));
                case Kind.Shard: return new Vector3(R(0.16f, 0.38f), R(0.012f, 0.02f), R(0.12f, 0.30f));
                case Kind.Plate: return new Vector3(R(0.35f, 0.6f), R(0.03f, 0.05f), R(0.2f, 0.35f));
                default: { float c = R(0.2f, 0.5f); return new Vector3(c * R(0.8f, 1.3f), c * R(0.6f, 1f), c * R(0.8f, 1.2f)); }
            }
        }

        int MatIndex(Material m)
        {
            int i = mats.IndexOf(m);
            if (i >= 0) return i;
            mats.Add(m); return mats.Count - 1;
        }

        static Material MaterialOf(Member b)
        {
            if (b.mr != null && b.mr.enabled && b.mr.sharedMaterial != null) return b.mr.sharedMaterial;
            if (b.go == null) return null;
            // def.hide members draw only their decor: take the first visible decor piece's look
            var t = b.go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = t.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null && r.enabled && r.sharedMaterial != null) return r.sharedMaterial;
            }
            return b.mr != null ? b.mr.sharedMaterial : null;
        }

        void Add(Vector3 p, Vector3 v, Vector3 s, Quaternion q, int mat)
        {
            var c = new Chip { p = p, v = v, s = s, q = q, mat = mat, live = true, age = 0f, life = R(2.6f, 4f),
                axis = InUnit().normalized, spin = R(240f, 720f) * (R01() < 0.5f ? -1f : 1f) };
            if (c.axis.sqrMagnitude < 0.01f) c.axis = Vector3.up;
            if (!chips[head].live) live++;
            chips[head] = c;
            head = (head + 1) % chips.Length;
        }

        int Scaled(float n)
        {
            float k = density * (reduceMotion ? 0.5f : 1f);
            return Mathf.Max(0, Mathf.RoundToInt(n * k));
        }

        // ------------------------------------------------------------------ events
        // A member broke (blast / impact / crush / bond chain): pieces fill its box and burst outward.
        // `from` = the nearest TNT point (Vector3.zero with hasFrom false: burst from the member's centre).
        public void Shatter(Member b, string cause, string snd, Vector3 from, bool hasFrom)
        {
            if (mode == 0 || b == null || b.rb == null || b.prop) return;
            var mat = MaterialOf(b); if (mat == null) return;
            var kind = KindOf(b, snd);
            Vector3 ext = b.half * 2f;
            float area = ext.x * ext.y + ext.y * ext.z + ext.x * ext.z;   // surface/2: panels give more than posts
            int n = Scaled(Mathf.Clamp(area * 0.9f, 3f, perBreakMax));
            if (n <= 0) return;
            int mi = MatIndex(mat);
            Vector3 P = b.P, v0 = b.rb.linearVelocity, w0 = b.rb.angularVelocity; Quaternion Q = b.Q;
            bool blast = cause == "blast";
            // chip x = its long axis: turn it onto the member's longest axis (planks of a post run up, of a beam run along)
            Quaternion along = Quaternion.identity;
            if (b.half.y > b.half.x && b.half.y >= b.half.z) along = Quaternion.Euler(0f, 0f, 90f);
            else if (b.half.z > b.half.x && b.half.z > b.half.y) along = Quaternion.Euler(0f, 90f, 0f);
            for (int i = 0; i < n; i++)
            {
                var local = Vector3.Scale(InUnit(), b.half * 0.9f);
                var r = Q * local; var p = P + r;
                Vector3 dir = hasFrom ? (p - from) : r;
                if (dir.sqrMagnitude < 1e-4f) dir = Vector3.up;
                dir.Normalize();
                float kick = blast ? R(5f, 11f) : (cause == "impact" ? R(1.5f, 4f) : R(0.8f, 2.5f));
                var v = v0 + Vector3.Cross(w0, r) + dir * kick + Vector3.up * (blast ? R(2f, 6f) : R(0.5f, 2f)) + InUnit() * 1.2f;
                // pieces lie along the member's long axis (planks of a wall, tiles of a roof) with a little scatter
                var q = Q * along * Quaternion.Euler(R(-25f, 25f), R(-25f, 25f), R(-25f, 25f));
                Add(p, v, SizeOf(kind, b), q, mi);
            }
        }

        // A TNT went off: members in range (still standing) spall a few pieces from the face toward the blast.
        public void Spall(Sim sim, Vector3 origin, float R0)
        {
            if (mode == 0 || sim == null) return;
            int budget = Scaled(perBlastMax);
            for (int i = 0; i < sim.blocks.Count && budget > 0; i++)
            {
                var b = sim.blocks[i];
                if (b.dead || b.anchor || b.keep || b.prop || b.rb == null) continue;
                var cp = Nearest(b, origin);
                float d = Vector3.Distance(cp, origin);
                if (d > R0) continue;
                int n = Mathf.Min(budget, Scaled(4f * (1f - d / R0) + 0.5f));
                if (n <= 0) continue;
                var mat = MaterialOf(b); if (mat == null) continue;
                int mi = MatIndex(mat);
                var kind = KindOf(b, null);
                Vector3 dir = cp - origin; if (dir.sqrMagnitude < 1e-4f) dir = Vector3.up; dir.Normalize();
                for (int k = 0; k < n; k++)
                {
                    var v = dir * R(6f, 12f) * (1f - 0.5f * d / R0) + Vector3.up * R(2f, 5f) + InUnit() * 1.5f;
                    Add(cp + InUnit() * 0.15f, v, SizeOf(kind, b) * 0.8f, b.Q * Quaternion.Euler(InUnit() * 40f), mi);
                }
                budget -= n;
            }
        }

        // A member came down hard (Sim.onLand): a few pieces knock off where it hits the ground.
        public void Knock(Member b, string snd)
        {
            if (mode == 0 || b == null || b.rb == null || b.prop) return;
            float size = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
            if (size < 0.6f) return;
            var mat = MaterialOf(b); if (mat == null) return;
            int n = Scaled(Mathf.Clamp(size * 2f, 1f, Mathf.Max(1, perLandMax)));
            int mi = MatIndex(mat); var kind = KindOf(b, snd);
            Vector3 P = b.P, v0 = b.rb.linearVelocity;
            for (int k = 0; k < n; k++)
            {
                var p = P + b.Q * Vector3.Scale(InUnit(), b.half * 0.9f); p.y = Mathf.Max(0.1f, Mathf.Min(p.y, 0.6f));
                var v = new Vector3(v0.x * 0.5f, 0f, v0.z * 0.5f) + new Vector3(R(-2.5f, 2.5f), R(1.5f, 4f), R(-2.5f, 2.5f));
                Add(p, v, SizeOf(kind, b), b.Q * Quaternion.Euler(InUnit() * 30f), mi);
            }
        }

        static Vector3 Nearest(Member b, Vector3 o)
        {
            var Q = b.Q; var l = Quaternion.Inverse(Q) * (o - b.P);
            l = new Vector3(Mathf.Clamp(l.x, -b.half.x, b.half.x), Mathf.Clamp(l.y, -b.half.y, b.half.y), Mathf.Clamp(l.z, -b.half.z, b.half.z));
            return b.P + Q * l;
        }

        // ------------------------------------------------------------------ step / draw
        // dt = game time (follows hit-stop, slow-mo and fast-forward like the physics)
        public void Tick(float dt)
        {
            if (live == 0 || dt <= 0f) return;
            float drag = Mathf.Clamp01(1f - 0.35f * dt);
            for (int i = 0; i < chips.Length; i++)
            {
                if (!chips[i].live) continue;
                var c = chips[i];
                c.age += dt;
                if (c.age >= c.life) { chips[i].live = false; live--; continue; }
                if (!c.rest)
                {
                    c.v.y -= 9.81f * dt; c.v *= drag;
                    c.p += c.v * dt;
                    c.q = Quaternion.AngleAxis(c.spin * dt, c.axis) * c.q;
                    float floor = 0.5f * Mathf.Min(c.s.x, Mathf.Min(c.s.y, c.s.z));
                    if (c.p.y < floor)
                    {
                        c.p.y = floor;
                        if (c.v.y < 0f) c.v.y = -c.v.y * 0.28f;
                        c.v.x *= 0.55f; c.v.z *= 0.55f; c.spin *= 0.5f;
                        if (c.v.sqrMagnitude < 0.25f) { c.rest = true; c.v = Vector3.zero; c.q = Flat(c.q); }
                    }
                }
                chips[i] = c;
            }
        }

        static Quaternion Flat(Quaternion q)   // settle a resting chip on its broad face
        {
            var e = q.eulerAngles;
            return Quaternion.Euler(Mathf.Round(e.x / 90f) * 90f, e.y, Mathf.Round(e.z / 90f) * 90f);
        }

        public void Draw()
        {
            if (live == 0 || mesh == null) return;
            for (int m = 0; m < mats.Count; m++)
            {
                var mat = mats[m]; if (mat == null) continue;
                bool inst = mat.enableInstancing && SystemInfo.supportsInstancing;
                int k = 0;
                for (int i = 0; i < chips.Length; i++)
                {
                    if (!chips[i].live || chips[i].mat != m) continue;
                    var c = chips[i];
                    float left = c.life - c.age, sh = left < 0.6f ? Mathf.Max(0.01f, left / 0.6f) : 1f;
                    var M = Matrix4x4.TRS(c.p, c.q, c.s * sh);
                    if (inst) { buf[k++] = M; if (k == buf.Length) { Graphics.DrawMeshInstanced(mesh, 0, mat, buf, k, null, ShadowCastingMode.Off, true); k = 0; } }
                    else Graphics.DrawMesh(mesh, M, mat, 0, null, 0, null, false, true);
                }
                if (k > 0) Graphics.DrawMeshInstanced(mesh, 0, mat, buf, k, null, ShadowCastingMode.Off, true);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < chips.Length; i++) chips[i].live = false;
            live = 0; head = 0; mats.Clear();
        }

        // unit cube with UVs covering ~1/8 of the texture tile, so a 0.3 m chip shows a few bricks / grain lines, not the
        // whole 3.2 m tile squeezed down
        static Mesh BuildMesh()
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var src = tmp.GetComponent<MeshFilter>().sharedMesh;
            var m = Object.Instantiate(src);
            Object.DestroyImmediate(tmp);
            var uv = m.uv;
            for (int i = 0; i < uv.Length; i++) uv[i] = uv[i] * 0.12f + new Vector2(0.3f, 0.3f);
            m.uv = uv; m.name = "debris-chip";
            return m;
        }
    }
}
