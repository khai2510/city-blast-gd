// U-53 (luật B4, unity/levels-gd/README.md): the engine rules the level designers use, measured on the Unity physics
// instead of the web numbers (TNT reach 3.8 m, legs < 5 m die in pairs, legs >= 5.5 m for "one TNT one leg").
//
// Three measurements per level, headless like BotBench (own Sim, stepped directly, Blast Power off, no save write):
//   reach  (analytic, the damage model: same formula as the web) for every target material of the level:
//          the distance from the charge to the member's nearest surface at which one TNT still kills it
//          R * (1 - (hp / dmg_eff)^(1/1.1)), dmg_eff = tnt.dmg * mat.dmg * (1 - armor) [* (1 - hit7Armor)]; layer7 members: 0.
//   legs   (physics) one TNT on the outer face of a ground leg (centre height, 0.18 m off the face, as Game.Place);
//          at +0.25 s and +3 s, for every other ground leg within 9 m (centre to centre, x/z): dead (hp), cut (all its bonds gone),
//          down (not Standing). Gives the spacing below which one TNT takes two legs (web "< 5 m die in pairs").
//   tap    the opening camera of the level (as BotBench): share of the ground-storey members whose centre, and whose point
//          1 m above their foot, is the first thing a ray hits (= the player can put a TNT on it there).
//
// Run in Play mode over Unity MCP execute_code:
//   return CityBlast.Bench.RuleBench.Start("1-5", 12);   // levels "1-5" / "1,4,8" / "all"; legs tested per level (evenly spread)
//   return CityBlast.Bench.RuleBench.Tick(20);           // again until "DONE ..."; Status() / Stop()
// Output (unity/.loop/metrics/): rules-reach.csv, rules-legs.csv (one row per charge x neighbour), rules-tap.csv; Tick's DONE text
// is the summary (per material: largest spacing where the neighbour died, smallest where it lived).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace CityBlast.Bench
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class RuleBench
    {
        static readonly List<int> queue = new List<int>();
        static int legsPerLevel = 12;
        static string build = "?";
        static IEnumerator job; static int curIdx = -1; static string curName = "", stage = "";
        static int levelsDone;
        static readonly StringBuilder summary = new StringBuilder();
        static GameObject simGo; static Sim sim;
        static GameObject camGo; static Camera cam;
        static readonly Dictionary<Rigidbody, Member> byRb = new Dictionary<Rigidbody, Member>();

        // spacing stats over the whole run, by the neighbour's material: [max spacing killed, min spacing lived, killed n, lived n]
        class Agg { public float maxKill = -1f, minLive = 99f; public int nKill, nLive; public float maxDown = -1f; public int nDown; }
        static readonly Dictionary<string, Agg> agg = new Dictionary<string, Agg>();

        static string Root { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "../../.loop/metrics")); } }

        public static string Start(string levels, int legs)
        {
            if (!EditorApplication.isPlaying || App.I == null) return "enter Play mode first (App.I is null)";
            Stop();
            legsPerLevel = Mathf.Max(1, legs);
            build = GitHead();
            int n = App.I.levels.Count;
            queue.Clear();
            if (levels == "all") for (int i = 0; i < n; i++) queue.Add(i);
            else
                foreach (var part in levels.Split(','))
                {
                    var p = part.Trim(); if (p.Length == 0) continue;
                    int dash = p.IndexOf('-');
                    if (dash > 0) { int a = int.Parse(p.Substring(0, dash)), b = int.Parse(p.Substring(dash + 1)); for (int i = a; i <= b; i++) if (i >= 1 && i <= n) queue.Add(i - 1); }
                    else { int a = int.Parse(p); if (a >= 1 && a <= n) queue.Add(a - 1); }
                }
            levelsDone = 0; summary.Length = 0; agg.Clear();
            EditorApplication.isPaused = true;
            return "queued " + queue.Count + " levels (legs " + legsPerLevel + ", build " + build + "). Call Tick(20) until DONE.";
        }

        public static string Status()
        {
            return (curIdx >= 0 ? "L" + (curIdx + 1) + " " + curName + " · " + stage : "idle") + " · done " + levelsDone + ", left " + queue.Count + "\n" + summary;
        }

        public static string Stop()
        {
            job = null; curIdx = -1; queue.Clear(); stage = "";
            if (simGo != null) UnityEngine.Object.Destroy(simGo); simGo = null; sim = null;
            if (camGo != null) UnityEngine.Object.Destroy(camGo); camGo = null; cam = null;
            byRb.Clear();
            return "stopped";
        }

        public static string Tick(float seconds)
        {
            if (!EditorApplication.isPlaying || App.I == null) return "enter Play mode first";
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int power = Save.D.upg.power; Save.D.upg.power = 0;
            try
            {
                while (sw.Elapsed.TotalSeconds < seconds)
                {
                    if (job == null)
                    {
                        if (queue.Count == 0) { var s = "DONE " + levelsDone + " levels\n" + summary + Totals(); Stop(); return s; }
                        int idx = queue[0]; queue.RemoveAt(0);
                        LevelData L;
                        try { L = LevelData.Load(App.I.levels[idx].slot); }
                        catch (Exception e) { summary.AppendLine("L" + (idx + 1) + " ERR load: " + e.Message); continue; }
                        if (L == null) { summary.AppendLine("L" + (idx + 1) + " ERR no level"); continue; }
                        curIdx = idx; curName = L.name;
                        job = LevelJob(idx, L);
                    }
                    bool more;
                    try { more = job.MoveNext(); }
                    catch (Exception e) { summary.AppendLine("L" + (curIdx + 1) + " ERR " + e.GetType().Name + ": " + e.Message); Debug.LogException(e); more = false; }
                    if (!more) { levelsDone++; job = null; curIdx = -1; EditorApplication.Step(); }
                }
            }
            finally { Save.D.upg.power = power; }
            return "RUNNING " + Status();
        }

        // ------------------------------------------------------------------ helpers
        static void Fresh(LevelData L)
        {
            sim.Build(L, BondMode.Spring);
            byRb.Clear(); foreach (var m in sim.blocks) if (m.rb != null) byRb[m.rb] = m;
        }

        static void Step1() { sim.maxSteps = 1; sim.Tick(sim.L.dt * 1.001f); }
        static bool Tgt(Member b) { return !b.anchor && !b.keep && !b.prop && b.d != null && !string.IsNullOrEmpty(b.d.bid) && b.d.key != "plinth7"; }
        static float XZ(Vector3 a, Vector3 b) { return new Vector2(a.x - b.x, a.z - b.z).magnitude; }

        static bool Cut(Member b)
        {
            if (b.dead) return true;
            int tot = 0, live = 0; foreach (var l in b.links) { tot++; if (l.alive) live++; }
            return tot > 0 && live == 0;
        }

        // a ground leg: target member, upright (local y up), at least 2 m tall and 1.5x taller than wide, foot on its building's lowest level
        static List<int> GroundLegs()
        {
            var foot = new Dictionary<string, float>();
            foreach (var b in sim.blocks) if (Tgt(b)) { float v; float y = b.spawn.y - b.half.y; foot[b.d.bid] = foot.TryGetValue(b.d.bid, out v) ? Mathf.Min(v, y) : y; }
            var outL = new List<int>();
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var b = sim.blocks[i];
                if (!Tgt(b) || b.dead || b.rb == null) continue;
                if (Mathf.Abs(Vector3.Dot(b.d.q * Vector3.up, Vector3.up)) < 0.95f) continue;
                if (b.half.y < 1f || b.half.y < 1.5f * Mathf.Max(b.half.x, b.half.z)) continue;
                if (b.spawn.y - b.half.y > foot[b.d.bid] + 0.6f) continue;
                outL.Add(i);
            }
            return outL;
        }

        // ------------------------------------------------------------------ per level
        static IEnumerator LevelJob(int idx, LevelData L)
        {
            // 1. the opening camera (BotBench.LevelJob step 1)
            stage = "camera";
            var app = App.I;
            app.PlayLevel(idx, true, true);   // U-23a: no booster pick in the bench
            for (int k = 0; k < 150; k++)
            {
                EditorApplication.Step();
                var g = UnityEngine.Object.FindAnyObjectByType<Game>();
                if (k >= 12 && g != null && g.phase == Game.Phase.Plan) break;
                yield return null;
            }
            var mc = Camera.main;
            if (camGo == null) { camGo = new GameObject("RuleBenchCam"); cam = camGo.AddComponent<Camera>(); cam.enabled = false; }
            cam.CopyFrom(mc); cam.transform.SetPositionAndRotation(mc.transform.position, mc.transform.rotation); cam.enabled = false;
            app.GoHome(0);
            EditorApplication.Step(); EditorApplication.Step();
            if (simGo == null) { simGo = new GameObject("RuleBenchSim"); sim = simGo.AddComponent<Sim>(); }

            // 2. reach (analytic)
            stage = "reach";
            Fresh(L);
            Reach(idx, L);

            // 3. tap: ground storey seen from the opening camera
            stage = "tap";
            for (int s = 0; s < 30; s++) { Step1(); yield return null; }
            Tap(idx, L);

            // 4. legs: one TNT on a leg, the neighbours' fate
            var legs = GroundLegs();
            var order = legs.OrderBy(i => sim.blocks[i].d.bid).ThenBy(i => sim.blocks[i].spawn.x).ThenBy(i => sim.blocks[i].spawn.z).ToList();
            var tested = new List<int>();
            int nt = Mathf.Min(legsPerLevel, order.Count);
            for (int q = 0; q < nt; q++) { int c = order[Mathf.FloorToInt((q + 0.5f) * order.Count / nt)]; if (!tested.Contains(c)) tested.Add(c); }
            int pairsKilled = 0, pairs = 0;
            for (int t = 0; t < tested.Count; t++)
            {
                stage = "legs " + (t + 1) + "/" + tested.Count;
                Fresh(L);
                for (int s = 0; s < 30; s++) { Step1(); yield return null; }
                var host = sim.blocks[tested[t]];
                // outward from the building's centre, on the host's face, centre height (BotBench.PlaceDir), 0.18 m off the face
                float cx = 0, cz = 0; int cn = 0;
                foreach (var b in sim.blocks) if (Tgt(b) && b.d.bid == host.d.bid) { cx += b.spawn.x; cz += b.spawn.z; cn++; }
                cx /= Mathf.Max(1, cn); cz /= Mathf.Max(1, cn);
                float dx = host.spawn.x - cx, dz = host.spawn.z - cz;
                var dir = Mathf.Abs(dx) > Mathf.Abs(dz) ? new Vector3(Mathf.Sign(dx), 0, 0) : new Vector3(0, 0, dz != 0 ? Mathf.Sign(dz) : -1f);
                var lo = Quaternion.Inverse(host.Q) * dir;
                var at = host.P + host.Q * Vector3.Scale(lo, host.half) + dir * 0.18f;
                var nb = new List<Member>();
                foreach (var i in legs) { var o = sim.blocks[i]; if (o != host && XZ(o.spawn, host.spawn) < 9f) nb.Add(o); }
                var near = new Dictionary<Member, float>();
                foreach (var o in nb) near[o] = Vector3.Distance(NearestPoint(o, at), at);

                sim.WakeTarget(); sim.wave = 1;
                sim.Blast(at);
                for (int s = 0; s < 15; s++) { Step1(); yield return null; }   // +0.25 s
                bool hostDead = host.dead, hostCut = Cut(host);
                var dead1 = new Dictionary<Member, bool>(); var cut1 = new Dictionary<Member, bool>();
                foreach (var o in nb) { dead1[o] = o.dead; cut1[o] = Cut(o); }
                for (int s = 15; s < 180; s++) { Step1(); yield return null; }  // +3 s
                foreach (var o in nb)
                {
                    float sp = XZ(o.spawn, host.spawn);
                    bool killed = dead1[o] || cut1[o], down = !sim.Standing(o);
                    pairs++; if (killed) pairsKilled++;
                    string key = o.def != null ? o.def.key : o.d.key;
                    Agg a; if (!agg.TryGetValue(key, out a)) agg[key] = a = new Agg();
                    if (killed) { a.nKill++; a.maxKill = Mathf.Max(a.maxKill, sp); } else { a.nLive++; a.minLive = Mathf.Min(a.minLive, sp); }
                    if (down) { a.nDown++; a.maxDown = Mathf.Max(a.maxDown, sp); }
                    Append("rules-legs.csv", "Ngay,Level,Ten,Build,Host,HostKey,HostDead,HostCut,Nb,NbKey,SameBid,SpacingM,NearestM,Dead025,Cut025,Down3s",
                        Now() + "," + (idx + 1) + "," + Q(L.name) + "," + build + "," + host.d.bid + ":" + tested[t] + "," + host.def.key + "," + B(hostDead) + "," + B(hostCut) + "," +
                        o.d.bid + ":" + sim.blocks.IndexOf(o) + "," + key + "," + B(o.d.bid == host.d.bid) + "," + sp.ToString("0.00") + "," + near[o].ToString("0.00") + "," +
                        B(dead1[o]) + "," + B(cut1[o]) + "," + B(down));
                }
                if (!hostDead && !hostCut) summary.AppendLine("  L" + (idx + 1) + " leg " + host.d.bid + ":" + tested[t] + " (" + host.def.key + ") survived its own TNT");
            }
            summary.AppendLine("L" + (idx + 1) + " " + L.name + ": legs " + legs.Count + ", tested " + tested.Count + ", neighbour pairs " + pairs + ", taken by one TNT " + pairsKilled);
        }

        static Vector3 NearestPoint(Member o, Vector3 p)
        {
            var lp = Quaternion.Inverse(o.Q) * (p - o.P);
            lp.x = Mathf.Clamp(lp.x, -o.half.x, o.half.x); lp.y = Mathf.Clamp(lp.y, -o.half.y, o.half.y); lp.z = Mathf.Clamp(lp.z, -o.half.z, o.half.z);
            return o.Q * lp + o.P;
        }

        // the damage model's one-TNT kill distance (from the member's nearest surface), Sim.Blast + Sim.Damage, Blast Power 0
        static void Reach(int idx, LevelData L)
        {
            var byKey = new Dictionary<string, List<float>>();
            foreach (var b in sim.blocks)
            {
                if (!Tgt(b) || b.def == null) continue;
                List<float> l; if (!byKey.TryGetValue(b.def.key, out l)) byKey[b.def.key] = l = new List<float>();
                l.Add(b.d.hp > 0 ? b.d.hp : b.hp);
            }
            foreach (var kv in byKey)
            {
                var def = L.mats.ContainsKey(kv.Key) ? L.mats[kv.Key] : null; if (def == null) continue;
                bool l7 = L.layer7Keys != null && L.layer7Keys.Contains(kv.Key);
                bool h7 = L.hit7Keys != null && L.hit7Keys.Contains(kv.Key);
                float eff = L.tntDmg * def.dmg * (1f - Mathf.Max(0f, def.armor)) * (h7 ? 1f - L.hit7Armor : 1f);
                var hs = kv.Value.OrderBy(x => x).ToList(); float hMed = hs[hs.Count / 2], hMin = hs[0], hMax = hs[hs.Count - 1];
                Func<float, float> rk = hp => l7 && L.layer7N > 1 ? 0f : (eff <= hp ? 0f : L.tntRadius * (1f - Mathf.Pow(hp / eff, 1f / 1.1f)));
                Append("rules-reach.csv", "Ngay,Level,Ten,Build,Key,N,HpMin,HpMed,HpMax,DmgEff,RadiusM,KillM_med,KillM_weakest,KillM_strongest,Rule",
                    Now() + "," + (idx + 1) + "," + Q(L.name) + "," + build + "," + kv.Key + "," + kv.Value.Count + "," + hMin.ToString("0") + "," + hMed.ToString("0") + "," + hMax.ToString("0") + "," +
                    eff.ToString("0") + "," + L.tntRadius.ToString("0.00") + "," + rk(hMed).ToString("0.00") + "," + rk(hMin).ToString("0.00") + "," + rk(hMax).ToString("0.00") + "," + (l7 ? "layer7" : h7 ? "hit7" : ""));
            }
        }

        // ground storey (floor <= the building's lowest floor) seen from the opening camera: centre ray / foot + 1 m ray hits it first
        static void Tap(int idx, LevelData L)
        {
            var fmin = new Dictionary<string, int>();
            foreach (var b in sim.blocks) if (Tgt(b)) { int v; fmin[b.d.bid] = fmin.TryGetValue(b.d.bid, out v) ? Math.Min(v, b.d.floor) : b.d.floor; }
            var rect = cam.pixelRect;
            foreach (var bid in fmin.Keys.OrderBy(k => k))
            {
                int n = 0, onScreen = 0, pickC = 0, pickF = 0;
                foreach (var b in sim.blocks)
                {
                    if (!Tgt(b) || b.dead || b.rb == null || b.d.bid != bid || b.d.floor > fmin[bid]) continue;
                    n++;
                    var sc = cam.WorldToScreenPoint(b.P);
                    if (sc.z <= 0 || !rect.Contains(new Vector2(sc.x, sc.y))) continue;
                    onScreen++;
                    if (FirstHit(new Vector2(sc.x, sc.y)) == b) pickC++;
                    var footP = b.P + b.Q * new Vector3(0, -b.half.y + Mathf.Min(1f, b.half.y), 0);
                    var sf = cam.WorldToScreenPoint(footP);
                    if (sf.z > 0 && FirstHit(new Vector2(sf.x, sf.y)) == b) pickF++;
                }
                Append("rules-tap.csv", "Ngay,Level,Ten,Build,Bid,GroundMembers,OnScreen,PickCentre,PickFoot1m,PickCentrePct,PickFootPct",
                    Now() + "," + (idx + 1) + "," + Q(L.name) + "," + build + "," + bid + "," + n + "," + onScreen + "," + pickC + "," + pickF + "," +
                    (n > 0 ? (100f * pickC / n).ToString("0") : "") + "," + (n > 0 ? (100f * pickF / n).ToString("0") : ""));
            }
        }

        static Member FirstHit(Vector2 s)
        {
            RaycastHit hit; Member m;
            if (!Physics.Raycast(cam.ScreenPointToRay(s), out hit, 500f)) return null;
            var rb = hit.collider.attachedRigidbody;
            if (rb == null || !byRb.TryGetValue(rb, out m)) return null;
            return m;
        }

        static string Totals()
        {
            var sb = new StringBuilder("Spacing (centre to centre, x/z) of a neighbour ground leg vs one TNT on a leg:\n");
            foreach (var kv in agg.OrderBy(k => k.Key))
            {
                var a = kv.Value;
                sb.AppendLine("  " + kv.Key + ": taken (dead/cut at 0.25 s) " + a.nKill + (a.nKill > 0 ? " up to " + a.maxKill.ToString("0.0") + " m" : "") +
                    " · stood " + a.nLive + (a.nLive > 0 ? " from " + a.minLive.ToString("0.0") + " m" : "") +
                    " · down at 3 s " + a.nDown + (a.nDown > 0 ? " up to " + a.maxDown.ToString("0.0") + " m" : ""));
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------------ output
        static string B(bool v) { return v ? "1" : "0"; }
        static string Q(string s) { return "\"" + (s ?? "").Replace("\"", "'") + "\""; }
        static string Now() { return DateTime.Now.ToString("yyyy-MM-dd HH:mm"); }

        static void Append(string file, string header, string line)
        {
            Directory.CreateDirectory(Root);
            var p = Path.Combine(Root, file);
            if (!File.Exists(p)) File.WriteAllText(p, header + "\n");
            File.AppendAllText(p, line + "\n");
        }

        static string GitHead()
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("git", "rev-parse --short HEAD") { WorkingDirectory = Application.dataPath, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true };
                using (var p = System.Diagnostics.Process.Start(psi)) { var s = p.StandardOutput.ReadToEnd().Trim(); p.WaitForExit(3000); return s.Length > 0 ? s : "?"; }
            }
            catch (Exception) { return "?"; }
        }
    }
}
