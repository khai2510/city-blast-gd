// U-57 (Khai 17/12 20:55, unity/levels-gd/README.md "Ba điều" 1): the web's difficulty bots and gates, run on the Unity physics.
// Ported (read only) from city-blast/levels-gd/WS-BOT3/testers3.js (casual, expert), city-blast/graph/gate.js (gates 1, 3, 4,
// spread), city-blast/pipeline7/tester.js oneBomb (gate 2) and the bands of city-blast/graph/lv.js (BAND, tierOf, gates 6/7).
//
// Headless: the bench builds its own Sim (the same Build / Blast / Score / Collateral as Game), steps it directly (no frames,
// no UI, no sound, no save write) and replays Game's own wave rules: count 3-2-1 (0.45 s), charges in Volley's rhythm riding
// their block, Settle 0.5 s after the last one, Game.WaveDone (dud, stableT, TIMBER + 2.5 s, 4 s / 10 s caps) and Game.WaveEnd
// (win >= target with keep <= keepMax; OOPS / out of TNT / max waves = lose). Upgrades are off (Blast Power 0, TNT = L.tnt).
// Taps: the opening camera of each level is copied once (App.PlayLevel retry, a few frames, back Home); a member is tappable
// when the ray through its centre on screen hits it first (web members().pickable); the bot places where that ray lands.
// U-93: from level `rotFrom` (16) on the bots may turn the camera: the opening camera is also turned a quarter / half turn about its
// look point (CameraRig's swipe). Expert taps the union of the 4 views; casual plays wave 1 from the opening view, and once wave 1
// scores < 60 % (or nothing is left to tap there) turns to the view showing the most standing ground members. Log tokens then read
// "<placed>v<views>=<pct>" and GhiChu ends in " rot". BotBench.rotFrom = 1 before Start to let the bots turn on every level.
//
// Run in Play mode over Unity MCP execute_code (EditorApplication.isPaused = true is fine: the bench steps the physics itself):
//   return CityBlast.Bench.BotBench.Start("1-5", 10, 3, true);   // levels "1-5" / "1,4,8" / "all"; casual runs, expert runs, gates
//   return CityBlast.Bench.BotBench.Tick(20);                     // call again until it returns "DONE ..." (20 s per call)
//   return CityBlast.Bench.BotBench.Status();  /  CityBlast.Bench.BotBench.Stop();
// U-70 variants (research only, the level files are not touched): set before Start, e.g.
//   BotBench.tntOverride = 20; BotBench.hpMul = 2f; BotBench.bondMul = 2f; return BotBench.Start("1-5", 10, 0, false, 0, 0, 0, "u70-t20h2b2");
//   tntOverride > 0 replaces L.tnt, hpMul scales every member's hp, bondMul scales Sim.bondStrength (all bonds). Stop() resets them.
//   Casual rows then carry "t <s> fall <n> ms <ms/step>" in GhiChu: collapse time (first BLAST to the end), members down, physics cost.
// U-97 (Khai 19/12 11:4x): three "blind" testers that see only what the player sees (no plan, no bid "A", no spec): moi (new player:
// opening view, taps the ground storey of the biggest building evenly, ~60 % of the TNT in wave 1, no turn before wave 1), thuong
// (turns to the view showing the most feet, stacks 3-4 TNT per foot, several waves), gioi (trial and error with memory: stacks 4 TNT
// on the lowest hard members of the tallest standing building, looks around every wave, keeps >= 3 TNT in reserve, avoids the
// blue building). The old expert (knows building A) is now "loigiai": a solvability gate only, not a player win rate.
//   return CityBlast.Bench.BotBench.StartBlind("1-15", 10, null);   // 10 runs x 3 blind profiles per level, no casual/gates
// U-157(1): BotBench.rescueTnt = -1 (the game's +3 / +1) before StartBlind: an "out of TNT" loss takes Play On once and plays on
// (KQ token gets "r", GhiChu "resc <pct at loss> -> <final> W|L", the summary bins rescued runs <50 / 50-70 / 70-85 %). Stop() resets it.
// Each bot row's GhiChu carries "tg <s>": game time from entering the level to the result (physics + 1.5 s a tap + 1 s a quarter turn).
// Output: unity/.loop/metrics/bots.csv (one row per level), unity/.loop/metrics/bots-runs.csv (one row per bot / gate run),
// unity/.loop/metrics/bots-blind.csv (U-97: one row per level x blind profile).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace CityBlast.Bench
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class BotBench
    {
        // ------------------------------------------------------------------ config + state
        static readonly List<int> queue = new List<int>();   // level indices (0-based) still to run
        static int nCasual = 10, nExpert = 3, nRandom = 30, nHalf = 30, maxPairs = 12, nBlind = 0;
        static readonly string[] BLIND = { "moi", "thuong", "gioi" };   // U-97 blind testers
        static bool gates = true;
        static string build = "?";
        static Lv cur;
        static IEnumerator job;
        static string stage = "";
        static int levelsDone;
        static readonly StringBuilder summary = new StringBuilder();
        public static int tntOverride = 0; public static float hpMul = 1f, bondMul = 1f;   // U-70 variants
        // U-157(1) (research only): a blind run lost by "out of TNT" or waves (not OOPS: Game.Lose canRescue) takes the Lose card's Play On once, as
        // Game.DoRescue: stock += rescueTnt (-1 = Economy.RescueTnt, the game's +3 / +1 at L1-2), wave++, then plays on. 0 = off.
        // The run row's GhiChu gets "resc <pct at the loss> -> <final pct> W|L"; the summary bins the rescued runs by the % at the loss.
        public static int rescueTnt = 0;
        // U-112: bench a trial level file in its slot (e.g. levelRes = "Levels/L14b", levelResSlot = 14); the caller also puts the
        // same LevelData in App's cache so PlayLevel (opening camera) shows it. Stop() resets it.
        public static string levelRes = null; public static int levelResSlot = 0;

        // U-127b: true = BlindRun also logs, per wave, what was tapped (building:height in m) and the standing ground columns of the hero
        // per plan quarter (Unity x, z signs). Only the log text changes, never a tap.
        public static bool detail = false;

        // U-301: 1 = the blind testers aim like the workshop's web bot with NOISE=1 (unity/tools/levelgen/blind.js): a chosen point
        // slips to another visible member within 130 px (moi 35 %, thuong 22 %, gioi 12 %; a stack slips as one) and one wave in three
        // places 1-2 TNT fewer. 0 = the exact aim of before (every earlier number). A variant like tntOverride: Stop() resets it.
        public static int noise = 0;

        static GameObject simGo; static Sim sim;
        static GameObject camGo; static Camera cam;   // = view 0 (the opening camera)
        // U-93: the four quarter-turn views. 0 = opening, 1 = +90 deg, 2 = 180 deg, 3 = -90 deg (yaw about the look point).
        static readonly GameObject[] camGos = new GameObject[4]; static readonly Camera[] cams = new Camera[4];
        static readonly float[] VIEW_DEG = { 0f, 90f, 180f, -90f };
        static readonly int[] ONE_VIEW = { 0 }, ALL_VIEWS = { 0, 1, 3, 2 };   // the expert looks at the quarter turns before the half turn
        public static int rotFrom = 16;   // U-93: bots may turn the camera from this level number on (1 = every level, 999 = never)
        static float px = 1f;   // canvas scale: 1 web CSS px (393-wide phone) on this screen
        static readonly Dictionary<Rigidbody, Member> byRb = new Dictionary<Rigidbody, Member>();

        static readonly HashSet<string> HARD = new HashSet<string> { "rc", "rcs", "hrc", "core", "steel", "sdeck", "tdeck", "truss", "hard7", "hard7s", "hard7v", "hard7e", "hard7i", "hard7t", "hard7p", "drum7" };
        static readonly Regex WALLISH = new Regex("wall|cpan|wwall|glass");
        static readonly Regex HERO = new Regex("post|bk|concrete|g7");

        public static string outDir = null;   // U-130a: the Level Editor's quick check writes its rows here, not into the loop's metrics
        static string Root { get { return outDir ?? Path.GetFullPath(Path.Combine(Application.dataPath, "../../.loop/metrics")); } }

        public static string Start(string levels, int casualRuns, int expertRuns, bool withGates)
        {
            return Start(levels, casualRuns, expertRuns, withGates, 30, 30, 12, null);
        }

        public static string Start(string levels, int casualRuns, int expertRuns, bool withGates, int randomPlans, int halfPlans, int pairCap, string buildTag)
        {
            return Start(levels, casualRuns, expertRuns, withGates, randomPlans, halfPlans, pairCap, buildTag, 0);
        }

        // U-97: only the blind testers (runs per profile), no casual / loigiai / gates 2-4
        public static string StartBlind(string levels, int runs, string buildTag)
        {
            return Start(levels, 0, 0, false, 0, 0, 0, buildTag, runs);
        }

        public static string Start(string levels, int casualRuns, int expertRuns, bool withGates, int randomPlans, int halfPlans, int pairCap, string buildTag, int blindRuns)
        {
            if (!EditorApplication.isPlaying || App.I == null) return "enter Play mode first (App.I is null)";
            int vT = tntOverride, vR = rotFrom, vRe = rescueTnt, vN = noise; float vH = hpMul, vB = bondMul; string vL = levelRes; int vS = levelResSlot;   // Stop() resets the variant: keep the one set for this run
            Stop();
            tntOverride = vT; hpMul = vH; bondMul = vB; rotFrom = vR; levelRes = vL; levelResSlot = vS; rescueTnt = vRe; noise = vN;   // U-127b: the trial file was lost here (the 20/12 "L14v2" run played the old L14: stock 26, not 20)
            nCasual = casualRuns; nExpert = expertRuns; gates = withGates; nRandom = randomPlans; nHalf = halfPlans; maxPairs = pairCap; nBlind = Mathf.Max(0, blindRuns);
            build = string.IsNullOrEmpty(buildTag) ? GitHead() : buildTag;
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
            levelsDone = 0; summary.Length = 0;
            EditorApplication.isPaused = true;
            return "queued " + queue.Count + " levels (casual " + nCasual + ", loigiai " + nExpert + ", blind " + nBlind + "x3" + (noise > 0 ? " noise " + noise : "") + ", gates " + gates + ", build " + build + "). Call Tick(20) until DONE.";
        }

        public static string Status()
        {
            return (cur != null ? "L" + (cur.idx + 1) + " " + cur.L.name + " · " + stage : "idle") + " · done " + levelsDone + ", left " + queue.Count + "\n" + summary;
        }

        public static string Stop()
        {
            job = null; cur = null; queue.Clear(); stage = ""; tntOverride = 0; hpMul = 1f; bondMul = 1f; rotFrom = 16; levelRes = null; levelResSlot = 0; rescueTnt = 0; noise = 0;
            if (simGo != null) UnityEngine.Object.Destroy(simGo); simGo = null; sim = null;
            for (int v = 0; v < 4; v++) { if (camGos[v] != null) UnityEngine.Object.Destroy(camGos[v]); camGos[v] = null; cams[v] = null; }
            camGo = null; cam = null;
            byRb.Clear();
            return "stopped";
        }

        // Advance the bench for up to `seconds` of wall time. Each MoveNext of a level job is one physics step (or one editor frame
        // while the camera is copied), so a call returns in about `seconds`.
        public static string Tick(float seconds)
        {
            if (!EditorApplication.isPlaying || App.I == null) return "enter Play mode first";
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int power = Save.D.upg.power; Save.D.upg.power = 0;   // harmless since U-82 (no upgrades; Sim.Blast uses L.tnt* as is)
            try
            {
                while (sw.Elapsed.TotalSeconds < seconds)
                {
                    if (job == null)
                    {
                        if (queue.Count == 0) { var s = "DONE " + levelsDone + " levels\n" + summary; Stop(); return s; }
                        int idx = queue[0]; queue.RemoveAt(0);
                        try { cur = new Lv(idx, App.I.levels[idx].slot); }
                        catch (Exception e) { summary.AppendLine("L" + (idx + 1) + " ERR load: " + e.Message); cur = null; continue; }
                        job = LevelJob(cur);
                    }
                    bool more;
                    try { more = job.MoveNext(); }
                    catch (Exception e) { cur.err = e.GetType().Name + ": " + e.Message; Debug.LogException(e); more = false; }
                    if (!more)
                    {
                        WriteLevel(cur); levelsDone++; job = null; cur = null;
                        EditorApplication.Step();   // the frame end runs the deferred Destroy of the old level roots
                    }
                }
            }
            finally { Save.D.upg.power = power; }
            return "RUNNING " + Status();
        }

        // ------------------------------------------------------------------ per level
        class Lv
        {
            public int idx, slot; public LevelData L; public string err;
            public string specTier;          // N / R / H / SH (lv.js tierOf)
            public float restPct = -1; public int restDead = -1;
            public int padBad = -1; public float padOver; public string padWho = "";
            public List<RunRes> casual = new List<RunRes>(), expert = new List<RunRes>();   // expert = the "loigiai" bot (U-97)
            public readonly Dictionary<string, List<RunRes>> blind = new Dictionary<string, List<RunRes>>();
            public float g2Best = -1, g2Fall = -1; public string g2At = "";
            public float g3 = -1, g3m = -1, g4 = -1, g4m = -1, spread = -1; public int half; public bool tall;
            public Lv(int i, int s)
            {
                idx = i; slot = s; L = levelRes != null && s == levelResSlot ? LevelData.LoadRes(levelRes) : LevelData.Load(s);
                if (tntOverride > 0) L.tnt = tntOverride;
                if (hpMul != 1f) foreach (var b in L.blocks) b.hp *= hpMul;
                specTier = L.boss || L.tier == "B" || L.tier == "SH" ? "SH" : L.tier == "H" ? "H" : L.tier == "R" ? "R" : "N";
            }
        }

        class RunRes { public string bot; public int seed; public bool win, rot; public float pct, keep, tCollapse, msStep, tGame; public int used, B, waves, down; public string log = "", res = ""; public float rescAt = -1f; }   // rescAt: U-157 % at the "out of TNT" loss that took the rescue

        class Mem { public Member m; public Vector2 s; public Vector3 p; public bool on, pick; public float anchorY, dk; public int d, hd, view; }

        static IEnumerator LevelJob(Lv lv)
        {
            // 1. the opening camera, as the player sees the level
            stage = "camera";
            var app = App.I;
            app.PlayLevel(lv.idx, true, true);   // U-23a: no booster pick in the bench
            for (int k = 0; k < 150; k++)
            {
                EditorApplication.Step();
                var g = UnityEngine.Object.FindAnyObjectByType<Game>();
                if (k >= 12 && g != null && g.phase == Game.Phase.Plan) break;
                yield return null;
            }
            var rig = UnityEngine.Object.FindAnyObjectByType<CameraRig>();
            var mc = rig != null && rig.cam != null ? rig.cam : Camera.main;
            // U-93: the 3 other quarter turns (CameraRig.DragEnd: baseYaw +- PI/2, PI) orbit the same look point, so each view is the
            // opening camera turned about the vertical line through that point (same pitch, distance, lens shift).
            var axis = LookXZ(rig, mc, lv.L);
            for (int v = 0; v < 4; v++)
            {
                if (camGos[v] == null) { camGos[v] = new GameObject("BotBenchCam" + v); cams[v] = camGos[v].AddComponent<Camera>(); cams[v].enabled = false; }
                var c = cams[v];
                c.CopyFrom(mc);
                var turn = Quaternion.AngleAxis(VIEW_DEG[v], Vector3.up);
                var p0 = mc.transform.position;
                var off = turn * new Vector3(p0.x - axis.x, 0f, p0.z - axis.y);   // axis = look point x/z (Vector2: y holds z)
                c.transform.SetPositionAndRotation(new Vector3(axis.x + off.x, p0.y, axis.y + off.z), turn * mc.transform.rotation);
                c.enabled = false;
            }
            camGo = camGos[0]; cam = cams[0];
            px = UI.Scale;
            app.GoHome(0);
            EditorApplication.Step(); EditorApplication.Step();
            if (simGo == null) { simGo = new GameObject("BotBenchSim"); sim = simGo.AddComponent<Sim>(); }

            // 2. probe: the yellow pad (B1, on the built level), gate 1 at rest 8 s, the ground members for gates 3/4
            stage = "probe";
            Fresh(lv, 999);
            PadCheck(lv);
            for (int s = 0; s < 30; s++) { Step1(); yield return null; }
            var bs = new Dictionary<string, float>();
            foreach (var b in sim.blocks) if (Tgt(b)) { float v; bs[b.d.bid] = bs.TryGetValue(b.d.bid, out v) ? Mathf.Min(v, b.P.y) : b.P.y; }
            var ground = Enumerable.Range(0, sim.blocks.Count).Where(i => { var b = sim.blocks[i]; return Tgt(b) && !b.dead && b.P.y < bs[b.d.bid] + 2.5f && b.half.y > 0.5f; }).ToList();   // list positions (= Sim.blocks index)
            var tops = new Dictionary<string, float>();
            foreach (var b in sim.blocks) if (Tgt(b)) { float v; tops[b.d.bid] = tops.TryGetValue(b.d.bid, out v) ? Mathf.Max(v, b.spawn.y + b.half.y) : b.spawn.y + b.half.y; }
            var topList = tops.Values.OrderByDescending(x => x).ToList();
            lv.tall = topList.Count > 1 && topList[0] >= 1.6f * topList[1];
            for (int s = 30; s < 480; s++) { Step1(); yield return null; }
            lv.restPct = sim.Score() * 100f; lv.restDead = sim.blocks.Count(b => b.dead && !b.anchor);
            Log(lv, "rest", 0, sim.Score() * 100f, 0, "dead " + lv.restDead, "");

            // 3. bots (gates 6, 7)
            for (int sd = 1; sd <= nCasual; sd++) { stage = "casual " + sd + "/" + nCasual; var r = new RunRes { bot = "casual", seed = sd }; var e = BotRun(lv, "casual", sd, r); while (e.MoveNext()) yield return null; lv.casual.Add(r); LogRun(lv, r); }
            for (int sd = 1; sd <= nExpert; sd++) { stage = "loigiai " + sd + "/" + nExpert; var r = new RunRes { bot = "loigiai", seed = sd }; var e = BotRun(lv, "loigiai", sd, r); while (e.MoveNext()) yield return null; lv.expert.Add(r); LogRun(lv, r); }
            foreach (var prof in BLIND)
            {
                if (nBlind <= 0) break;
                var lst = new List<RunRes>(); lv.blind[prof] = lst;
                for (int sd = 1; sd <= nBlind; sd++) { stage = prof + " " + sd + "/" + nBlind; var r = new RunRes { bot = prof, seed = sd }; var e = BlindRun(lv, prof, sd, r); while (e.MoveNext()) yield return null; lst.Add(r); LogRun(lv, r); }
            }
            if (!gates) yield break;

            // 4. gate 2: one TNT on each low member of every building (tester.js oneBomb, 18 candidates)
            var cands = OneBombCands(lv);
            for (int c = 0; c < cands.Count; c++)
            {
                stage = "gate2 " + (c + 1) + "/" + cands.Count;
                Fresh(lv, 999); for (int s = 0; s < 30; s++) { Step1(); yield return null; }
                var host = sim.blocks[cands[c].Key]; var w2 = Cur;
                PlaceDir(w2, host, cands[c].Value);
                var e = FireWave(w2); while (e.MoveNext()) yield return null;
                float pct = w2.pct * 100f, fall = MaxBuildingFall();
                Log(lv, "gate2", c, pct, 1, "fall " + Mathf.RoundToInt(fall * 100) + " %", host.d.key + "@" + host.d.bid + ":f" + host.d.floor);
                if (pct > lv.g2Best) { lv.g2Best = pct; lv.g2At = host.d.key + "@" + host.d.bid + ":f" + host.d.floor; }
                lv.g2Fall = Mathf.Max(lv.g2Fall, fall * 100f);
            }

            // 5. gates 3 / 4 / spread (gate.js): random plans on the ground members, one blast each
            if (ground.Count == 0) yield break;
            long gs = 11;
            Func<float> grnd = () => { gs = (gs * 16807) % 2147483647; return gs / 2147483647f; };
            Func<List<int>, int> pick = a => a[Mathf.Min(a.Count - 1, Mathf.FloorToInt(grnd() * a.Count))];
            var hero = ground.Where(i => sim.blocks[i].d.bid == "A" && HERO.IsMatch(sim.blocks[i].d.key)).ToList();
            float dmin = float.PositiveInfinity;
            foreach (var a in hero) foreach (var b in hero) if (a != b) dmin = Mathf.Min(dmin, XZ(sim.blocks[a].spawn, sim.blocks[b].spawn));
            var pairs = new List<int[]>();
            for (int i = 0; i < hero.Count; i++) for (int j = i + 1; j < hero.Count; j++)
                    if (XZ(sim.blocks[hero[i]].spawn, sim.blocks[hero[j]].spawn) < Mathf.Max(5.5f, dmin * 1.5f)) pairs.Add(new[] { hero[i], hero[j] });
            if (pairs.Count > maxPairs) { var keepP = new List<int[]>(); for (int k = 0; k < maxPairs; k++) keepP.Add(pairs[Mathf.FloorToInt((k + 0.5f) * pairs.Count / maxPairs)]); pairs = keepP; }   // cap (Unity time), evenly spread
            var plans3 = new List<List<int>>();
            foreach (var pr in pairs) for (int k = 0; k < 4; k++) { var rest = ground.Where(i => i != pr[0] && i != pr[1]).ToList(); if (rest.Count == 0) break; plans3.Add(new List<int> { pr[0], pr[1], pick(rest) }); }
            for (int k = 0; k < nRandom && ground.Count >= 3; k++) { var pk = new List<int>(); while (pk.Count < 3) { int m = pick(ground); if (!pk.Contains(m)) pk.Add(m); } plans3.Add(pk); }
            lv.half = lv.L.tnt / 2;
            var bids = ground.Select(i => sim.blocks[i].d.bid).Distinct().ToList();
            var plansH = new List<List<int>>();
            for (int k = 0; k < nHalf && lv.half > 0; k++)
            {
                var pk = new List<int>();
                if (k % 2 == 0 && pairs.Count > 0) { var pr = pairs[Mathf.Min(pairs.Count - 1, Mathf.FloorToInt(grnd() * pairs.Count))]; pk.Add(pr[0]); pk.Add(pr[1]); }
                int guard = 0;
                while (pk.Count < lv.half && guard++ < 200)
                {
                    var bd = bids[(k + pk.Count) % bids.Count];
                    var c = ground.Where(i => sim.blocks[i].d.bid == bd && !pk.Contains(i)).ToList();
                    int m = c.Count > 0 ? pick(c) : pick(ground); if (!pk.Contains(m)) pk.Add(m);
                }
                plansH.Add(pk);
            }
            var sp = new List<int>();
            {
                var bq = new Dictionary<string, int>(); foreach (var k in bids) bq[k] = lv.L.tnt / bids.Count;
                var ord = bids.OrderByDescending(k => k == "A" ? 1 : 0).ToList();
                for (int r = lv.L.tnt - bids.Count * (lv.L.tnt / bids.Count), j = 0; r > 0; r--, j++) bq[ord[j % ord.Count]]++;
                foreach (var k in bids)
                {
                    var c = ground.Where(i => sim.blocks[i].d.bid == k).OrderBy(i => sim.blocks[i].spawn.x).ToList(); int n = bq[k];
                    for (int q = 0; q < n && c.Count > 0; q++) sp.Add(c[Mathf.Min(c.Count - 1, Mathf.FloorToInt((q + 0.5f) * c.Count / n))]);
                }
            }
            for (int k = 0; k < plans3.Count; k++)
            {
                stage = "gate3 " + (k + 1) + "/" + plans3.Count; float[] res = new float[2];
                var e = PlanRun(lv, plans3[k], res); while (e.MoveNext()) yield return null;
                lv.g3 = Mathf.Max(lv.g3, res[0]); lv.g3m = Mathf.Max(lv.g3m, res[1]); Log(lv, "gate3", k, res[0], 3, "mass " + Mathf.RoundToInt(res[1]) + " %", Ids(plans3[k]));
            }
            for (int k = 0; k < plansH.Count; k++)
            {
                stage = "gate4 " + (k + 1) + "/" + plansH.Count; float[] res = new float[2];
                var e = PlanRun(lv, plansH[k], res); while (e.MoveNext()) yield return null;
                lv.g4 = Mathf.Max(lv.g4, res[0]); lv.g4m = Mathf.Max(lv.g4m, res[1]); Log(lv, "gate4", k, res[0], plansH[k].Count, "mass " + Mathf.RoundToInt(res[1]) + " %", Ids(plansH[k]));
            }
            if (sp.Count > 0)
            {
                stage = "spread"; float[] res = new float[2];
                var e = PlanRun(lv, sp, res); while (e.MoveNext()) yield return null;
                lv.spread = res[0]; Log(lv, "spread", 0, res[0], sp.Count, "mass " + Mathf.RoundToInt(res[1]) + " %", Ids(sp));
            }
        }

        static string Ids(List<int> l) { return string.Join(" ", l.Select(i => i.ToString()).ToArray()); }

        // ------------------------------------------------------------------ one world (Game's state for one attempt)
        class Ch { public Member host; public Vector3 local, world; public bool fired; public Ch stack; }   // U-203: stack = Game.Charge.stack
        class W
        {
            public LevelData L; public int stock, wave = 1;
            public float lastBlastT = -1f, firstBlastT = -1f, timberT = -1f, pct, coll; public bool timberDone, timberDue, dud;
            public readonly List<Ch> live = new List<Ch>();
        }
        static W Cur;

        static W Fresh(Lv lv, int stock)
        {
            sim.bondStrength = bondMul;
            sim.Build(lv.L, BondMode.Spring);
            byRb.Clear(); foreach (var m in sim.blocks) if (m.rb != null) byRb[m.rb] = m;
            Cur = new W { L = lv.L, stock = stock };
            return Cur;
        }

        static void Step1() { sim.maxSteps = 1; sim.Tick(sim.L.dt * 1.001f); }   // exactly one game step (the excess is dropped by Tick)

        static bool Tgt(Member b) { return !b.anchor && !b.keep && !b.prop && b.d != null && !string.IsNullOrEmpty(b.d.bid) && b.d.key != "plinth7"; }
        static bool IsHard(Member b) { return HARD.Contains(b.d.key) || b.d.hard7; }
        static float XZ(Vector3 a, Vector3 b) { return new Vector2(a.x - b.x, a.z - b.z).magnitude; }

        // Game.Place: same refusals, same offset (0.18 off the face, stacked 0.22 up), the charge rides its block
        static bool Place(W w, Member m, Vector3 point, Vector3 normal)
        {
            if (w.stock <= 0 || m.dead || m.anchor || m.go == null || m.keep) return false;
            int stacked = 0; Ch head = null;
            foreach (var c in w.live) if (c.host == m && Vector3.Distance(c.world, point) < 0.6f) { stacked++; if (head == null) head = c.stack ?? c; }
            w.stock--;
            var at = point + normal * 0.18f + Vector3.up * 0.22f * stacked;
            w.live.Add(new Ch { host = m, local = Quaternion.Inverse(m.Q) * (at - m.P), world = at, stack = head });
            return true;
        }

        // a test charge on the member's face towards world direction `dir` (web T.charge(i, nx, nz))
        static bool PlaceDir(W w, Member m, Vector3 dir)
        {
            var l = Quaternion.Inverse(m.Q) * dir;
            var face = m.P + m.Q * Vector3.Scale(l, m.half);
            return Place(w, m, face, dir);
        }

        // U-93: the x/z of CameraRig's look point (Apply: Lerp(pivot, heroXZ, tiltK)), read from the rig's private pose. Fallback when the
        // fields are missing: the point of the camera's ground track nearest the pad centre.
        static Vector2 LookXZ(CameraRig rig, Camera mc, LevelData L)
        {
            if (rig != null)
            {
                const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
                var fp = typeof(CameraRig).GetField("pivot", F); var fh = typeof(CameraRig).GetField("heroXZ", F); var ft = typeof(CameraRig).GetField("tiltK", F);
                if (fp != null && fh != null && ft != null)
                {
                    var l = Vector3.Lerp((Vector3)fp.GetValue(rig), (Vector3)fh.GetValue(rig), (float)ft.GetValue(rig));
                    return new Vector2(l.x, l.z);
                }
                Debug.LogWarning("BotBench U-93: CameraRig pivot/heroXZ/tiltK not found, turning about the pad centre's nearest track point");
            }
            var p = mc.transform.position; var f = mc.transform.forward;
            var d = new Vector2(f.x, f.z); if (d.sqrMagnitude < 1e-6f) return new Vector2(p.x, p.z); d.Normalize();
            var o = new Vector2(p.x, p.z); float t = Vector2.Dot(new Vector2(L.padX, L.padZ) - o, d);
            return o + d * Mathf.Max(0f, t);
        }

        // a screen tap (Game.Tap without the double tap): the first collider under the finger, on view `view`
        static bool Tap(W w, int view, Vector2 s)
        {
            RaycastHit hit; Member m;
            if (!Physics.Raycast(cams[view].ScreenPointToRay(s), out hit, 500f)) return false;
            var rb = hit.collider.attachedRigidbody;
            if (rb == null || !byRb.TryGetValue(rb, out m)) return false;
            return Place(w, m, hit.point, hit.normal);
        }

        // Game.Fire + Game.WaveDone: one volley and the world until the wave ends
        static IEnumerator FireWave(W w)
        {
            var all = new List<Ch>(w.live); w.live.Clear();
            // U-203 (Game.Stacks): one volley shot = one stack, one blast Sim.Blast(mean point, N)
            var wv = new List<List<Ch>>(); var of = new Dictionary<Ch, List<Ch>>();
            foreach (var c in all) { var h = Volley.stack ? (c.stack ?? c) : c; List<Ch> sk; if (!of.TryGetValue(h, out sk)) { sk = new List<Ch>(); of[h] = sk; wv.Add(sk); } sk.Add(c); }
            int n = wv.Count;
            for (int s = 0; s < 27; s++) { Track(all); Step1(); yield return null; }   // 3-2-1, 150 ms apart
            var start = new Dictionary<Member, Vector3>(); foreach (var m in sim.blocks) if (m.rb != null && !m.anchor) start[m] = m.P;
            sim.WakeTarget(); sim.wave = w.wave;
            if (w.firstBlastT < 0) w.firstBlastT = sim.gameT;
            float t0 = sim.gameT; w.lastBlastT = t0; w.dud = false;
            // U-124 / U-126: the game's own rhythm and chain rule
            var vol = new Volley(sim, n, i => wv[i][0].host.rb == null, i =>
            {
                var at = Vector3.zero; foreach (var c in wv[i]) { c.fired = true; at += c.world; }
                w.lastBlastT = sim.gameT; sim.Blast(at / wv[i].Count, wv[i].Count);
            }, null);
            float stableT = 0f; bool dudChecked = false;
            for (int guard = 0; guard < 60 * 40; guard++)
            {
                Track(all); Step1(); yield return null;
                CheckTimber(w, vol);
                if (!vol.Done || sim.gameT < vol.SettleAt) continue;
                float t = sim.gameT - w.lastBlastT; int moving = sim.MovingCount();
                if (!dudChecked && t > 1f && moving < 3) { dudChecked = true; if (!Budged(start)) { w.dud = true; break; } }
                stableT = sim.calmSteps >= 1 ? stableT + w.L.dt : 0f;
                if (stableT > 0.5f && t > 1f) break;
                if (w.timberT >= 0 && sim.gameT - w.timberT > 2.5f && moving < 3) break;
                if ((t > 4f && moving < 3) || t > 10f) break;
            }
            w.pct = sim.Score(); w.coll = sim.Collateral();
        }

        static void Track(List<Ch> wv) { foreach (var c in wv) if (!c.fired && c.host.rb != null) c.world = c.host.P + c.host.Q * c.local; }

        static bool Budged(Dictionary<Member, Vector3> start)
        {
            foreach (var kv in start) { var m = kv.Key; if (m.rb == null || m.keep || m.prop) continue; if (Vector3.Distance(m.P, kv.Value) > 0.3f) return true; }
            return false;
        }

        static void CheckTimber(W w, Volley vol)   // Game.CheckTimber: only the TIMBER time matters to the wave end
        {
            if (w.timberDone || w.firstBlastT < 0) return;
            if (sim.gameT - w.firstBlastT < 0.12f) return;
            if (sim.FastCount() >= Mathf.Max(6, 0.18f * sim.targetCount) || sim.StandingH() < 0.8f * sim.buildingH) w.timberDue = true;
            if (w.timberDue && (vol.Done || Volley.plan == '0')) { w.timberDone = true; w.timberT = sim.gameT; }
        }

        // a fixed plan of member indices, one blast (gate.js run): [score %, mass down %]
        static IEnumerator PlanRun(Lv lv, List<int> ids, float[] res)
        {
            var w = Fresh(lv, 999);
            for (int s = 0; s < 30; s++) { Step1(); yield return null; }
            foreach (var i in ids) PlaceDir(w, sim.blocks[i], new Vector3(0, 0, -1));   // web (0, 1): Unity z is the web's -z
            var e = FireWave(w); while (e.MoveNext()) yield return null;
            float mt = 0, md = 0;
            foreach (var b in sim.blocks) { if (!Tgt(b)) continue; mt += b.mass; if (b.dead || b.spawn.y - b.P.y > 1.5f) md += b.mass; }
            res[0] = w.pct * 100f; res[1] = 100f * md / Mathf.Max(1f, mt);
        }

        static float MaxBuildingFall()
        {
            var tot = new Dictionary<string, float>(); var down = new Dictionary<string, float>();
            foreach (var b in sim.blocks)
            {
                if (!Tgt(b)) continue; var k = b.d.bid; float v;
                tot[k] = (tot.TryGetValue(k, out v) ? v : 0) + b.mass;
                if (b.dead || b.spawn.y - b.P.y > 1.5f) down[k] = (down.TryGetValue(k, out v) ? v : 0) + b.mass;
            }
            float mx = 0; foreach (var kv in down) mx = Mathf.Max(mx, kv.Value / Mathf.Max(0.01f, tot[kv.Key])); return mx;
        }

        // tester.js oneBomb: the lowest storeys (floor <= min + 1) of every building, spread over x/z, 18 in all
        static List<KeyValuePair<int, Vector3>> OneBombCands(Lv lv)
        {
            Fresh(lv, 999);
            var byPart = new Dictionary<string, List<Member>>();
            foreach (var b in sim.blocks) if (Tgt(b) && !b.dead && b.half.y > 0.8f && sim.Standing(b)) { List<Member> l; if (!byPart.TryGetValue(b.d.bid, out l)) byPart[b.d.bid] = l = new List<Member>(); l.Add(b); }
            var outL = new List<KeyValuePair<int, Vector3>>();
            foreach (var kv in byPart)
            {
                var list = kv.Value; int fmin = list.Min(b => b.d.floor);
                var low = list.Where(b => b.d.floor <= fmin + 1).OrderBy(b => b.d.floor).ThenBy(b => b.spawn.x).ThenBy(b => b.spawn.z).ToList();
                int k = Mathf.Min(low.Count, Mathf.CeilToInt(18f / byPart.Count));
                var all = sim.blocks.Where(b => Tgt(b) && b.d.bid == kv.Key).ToList();
                float cx = all.Average(b => b.spawn.x), cz = all.Average(b => b.spawn.z);
                for (int q = 0; q < k; q++)
                {
                    var c = low[Mathf.FloorToInt((q + 0.5f) * low.Count / k)];
                    float dx = c.spawn.x - cx, dz = c.spawn.z - cz;
                    var dir = Mathf.Abs(dx) > Mathf.Abs(dz) ? new Vector3(Mathf.Sign(dx), 0, 0) : new Vector3(0, 0, dz != 0 ? Mathf.Sign(dz) : 1f);
                    outL.Add(new KeyValuePair<int, Vector3>(sim.blocks.IndexOf(c), dir));
                }
            }
            return outL;
        }

        // B1: every member with physics / score inside the pad (lv.js: corner distance > r + 0.5 m = out), on the built level
        static void PadCheck(Lv lv)
        {
            var L = lv.L; lv.padBad = 0; lv.padOver = 0; var who = new HashSet<string>();
            if (L.padR <= 0) { lv.padWho = "no pad"; return; }
            foreach (var b in sim.blocks)
            {
                if (b.prop || b.d == null) continue;
                float mx = 0;
                for (int c = 0; c < 8; c++)
                {
                    var o = new Vector3((c & 1) != 0 ? b.half.x : -b.half.x, (c & 2) != 0 ? b.half.y : -b.half.y, (c & 4) != 0 ? b.half.z : -b.half.z);
                    var p = b.spawn + b.d.q * o;
                    mx = Mathf.Max(mx, new Vector2(p.x - L.padX, p.z - L.padZ).magnitude);
                }
                if (mx > L.padR + 0.5f) { lv.padBad++; lv.padOver = Mathf.Max(lv.padOver, mx - L.padR); who.Add((string.IsNullOrEmpty(b.d.bid) ? "?" : b.d.bid) + (b.keep ? "(xanh)" : "")); }
            }
            lv.padWho = string.Join(" ", who.ToArray());
        }

        // ------------------------------------------------------------------ the tap bots (testers3.js play / choose)
        static long rs = 1;
        static float Rnd() { rs = (rs * 16807) % 2147483647; return rs / 2147483647f; }

        // every live member; on / pick / s / view come from the first view in `views` where the ray through its centre hits it first
        // (pickable = the union of those views); a member no view can pick keeps the first view's screen point
        static List<Mem> Members(int[] views)
        {
            var outL = new List<Mem>();
            foreach (var b in sim.blocks)
            {
                if (b.anchor || b.dead || b.rb == null) continue;
                Mem mm = null;
                for (int k = 0; k < views.Length; k++)
                {
                    int v = views[k]; var c = cams[v];
                    var sp = c.WorldToScreenPoint(b.P);
                    var s = new Vector2(sp.x, sp.y);
                    bool on = sp.z > 0 && c.pixelRect.Contains(s), pick = false;
                    if (on)
                    {
                        RaycastHit hit; Member hm;
                        if (Physics.Raycast(c.ScreenPointToRay(s), out hit, 500f) && hit.collider.attachedRigidbody != null && byRb.TryGetValue(hit.collider.attachedRigidbody, out hm) && hm == b) pick = true;
                    }
                    if (k == 0) mm = new Mem { m = b, s = s, p = b.P, anchorY = b.spawn.y, on = on, pick = pick, view = v };
                    else if (pick) { mm.s = s; mm.on = true; mm.pick = true; mm.view = v; }
                    if (pick) break;
                }
                outL.Add(mm);
            }
            return outL;
        }

        static bool Spaced(List<Mem> list, Mem m)
        {
            foreach (var u in list) if ((u.view == m.view && Vector2.Distance(u.s, m.s) < 45f * px) || Vector3.Distance(u.p, m.p) < 1.2f) return false;
            return true;
        }

        static void EvenPick(List<Mem> c0, int n, List<Mem> outL, float ph)
        {
            var c = c0.OrderBy(m => m.view).ThenBy(m => m.s.x).ToList(); if (c.Count == 0 || n <= 0) return;
            float step = c.Count / (float)n;
            for (int k = 0; k < n; k++) { var m = c[Mathf.Min(c.Count - 1, Mathf.FloorToInt((k + ph) * step))]; if (Spaced(outL, m)) outL.Add(m); }
            foreach (var m in c) { if (outL.Count >= n) break; if (Spaced(outL, m)) outL.Add(m); }
        }

        static List<Mem> Choose(string prof, int w, int left, int B, List<Mem> stand, List<Mem> heap)
        {
            var want = new List<Mem>();
            if (stand.Count == 0)
            {
                foreach (var m in heap) { var mm = m; mm.d = heap.Count(o => XZ(o.p, mm.p) < 3f); mm.hd = IsHard(mm.m) ? 1 : 0; }
                var hs = heap.OrderByDescending(m => m.hd).ThenByDescending(m => m.d).ToList();
                int nh = prof == "casual" || prof == "moi" ? left : Mathf.Min(left, 4);
                foreach (var m in hs) { if (want.Count >= nh) break; var mm = m; if (want.Any(u => XZ(u.p, mm.p) < 3f)) continue; want.Add(m); }
                return want;
            }
            float y0 = stand.Min(m => m.anchorY);
            if (prof == "casual")
            {
                int n = w == 0 ? Math.Max(1, (int)Math.Ceiling(B * 0.6 * (0.85 + 0.3 * Rnd()))) : left;
                int nn = Math.Min(n, left);
                EvenPick(stand.Where(m => m.anchorY < y0 + 0.8f).ToList(), nn, want, Rnd());
                if (want.Count < nn) EvenPick(stand.Where(m => m.anchorY < y0 + 3.5f && !want.Contains(m)).ToList(), nn - want.Count, want, 0.5f);
                return want.Take(nn).ToList();
            }
            // loigiai (the old expert), plan 1 (bots.js always plays attempt 1): hard members first, then the foot of the main building, ~45 %
            var A = stand.Where(m => m.m.d.bid == "A").ToList(); var main = A.Count > 0 ? A : stand; float yA = main.Min(m => m.anchorY);
            int ne = Math.Min(left, Math.Max(2, (int)Math.Ceiling(B * 0.45)));
            foreach (var m in main.Where(q => IsHard(q.m) && q.anchorY < yA + 3.2f).OrderBy(q => q.anchorY)) { if (want.Count >= ne) break; if (!Spaced(want, m)) continue; want.Add(m); }
            EvenPick(main.Where(m => m.anchorY < yA + 0.8f && !want.Contains(m) && !WALLISH.IsMatch(m.m.d.key)).ToList(), ne - want.Count, want, 0.5f);
            if (want.Count < ne) EvenPick(stand.Where(m => !want.Contains(m) && m.anchorY < y0 + 3f).ToList(), ne - want.Count, want, 0.5f);
            return want.Take(ne).ToList();
        }

        // U-93: the view a looking-around casual player settles on: the most standing ground members it can tap (the heap when nothing
        // stands). The current view wins ties; the other three are tried in a seeded random order.
        static int BestView(int curView)
        {
            var standAll = sim.blocks.Where(b => Tgt(b) && !b.dead && b.rb != null && sim.Standing(b)).ToList();
            float y0 = standAll.Count > 0 ? standAll.Min(b => b.spawn.y) : 0f;
            var order = new List<int> { curView };
            var rest = new List<int>(); for (int v = 0; v < 4; v++) if (v != curView) rest.Add(v);
            while (rest.Count > 0) { int k = Mathf.Min(rest.Count - 1, Mathf.FloorToInt(Rnd() * rest.Count)); order.Add(rest[k]); rest.RemoveAt(k); }
            int best = curView, bestN = -1, bestH = -1;
            foreach (var v in order)
            {
                var ms = Members(new[] { v }).Where(m => m.pick && Tgt(m.m)).ToList();
                int n = standAll.Count > 0 ? ms.Count(m => sim.Standing(m.m) && m.anchorY < y0 + 0.8f) : 0;
                int h = ms.Count(m => !sim.Standing(m.m));
                if (n > bestN || (n == bestN && bestN == 0 && h > bestH)) { best = v; bestN = n; bestH = h; }
            }
            return best;
        }

        static IEnumerator BotRun(Lv lv, string prof, int seed, RunRes r)
        {
            rs = 7919L * (lv.idx + 1) + 104729L * seed + (prof == "casual" ? 1 : 2); rs %= 2147483647; for (int q = 0; q < 3; q++) Rnd();
            int B = lv.L.tnt; r.B = B;
            var w = Fresh(lv, B);
            for (int s = 0; s < 30; s++) { Step1(); yield return null; }
            var swR = System.Diagnostics.Stopwatch.StartNew(); float g0 = sim.gameT;
            var log = new List<string>(); int stuck = 0, wi = 0; bool over = false, win = false; string code = "";
            // U-93 views: off below rotFrom (the opening camera only, as before). Expert: the union of the 4 quarter turns. Casual: the
            // opening view for wave 1; once wave 1 scores < 60 % (or the view has nothing left to tap) it turns to the view that shows
            // the most standing ground members, and looks again before each later wave.
            bool rot = lv.idx + 1 >= rotFrom; r.rot = rot;
            int view = 0; bool turning = false; float w1 = -1f; int taps = 0, turns = 0;
            for (int q = 0; q < 30 && !over && w.stock > 0; q++)
            {
                if (rot && prof == "casual" && (turning || (wi >= 1 && w1 < 0.6f))) { turning = true; int pv = view; view = BestView(view); turns += Quarters(pv, view); }
                int[] views = !rot ? ONE_VIEW : prof == "loigiai" ? ALL_VIEWS : new[] { view };
                var all = Members(views);
                var M = all.Where(m => !m.m.keep && m.pick).ToList();
                var KP = all.Where(m => m.m.keep).ToList();
                var stand = M.Where(m => Tgt(m.m) && sim.Standing(m.m)).ToList();
                bool careful = prof == "loigiai";   // the casual player learns the blue building after one hit (attempt >= 2: not run)
                if (careful && KP.Count > 0)
                {
                    var f = stand.Where(m => !KP.Any(k => XZ(k.p, m.p) < 2.8f)).ToList(); if (f.Count > 0) stand = f;
                    foreach (var m in stand) { var mm = m; mm.dk = KP.Min(k => XZ(k.p, mm.p)); }
                    if (stand.Count > 0 && wi == 0)
                    {
                        var ds = stand.Select(m => m.dk).OrderBy(x => x).ToList(); float med = ds[ds.Count / 2];
                        var far = stand.Where(m => m.dk >= med).ToList(); if (far.Count > 0) stand = far;
                    }
                }
                var heap = M.Where(m => Tgt(m.m) && !sim.Standing(m.m)).ToList();
                var want = Choose(prof, wi, w.stock, B, stand, heap);
                if (want.Count == 0 && rot && prof == "casual" && !turning) { turning = true; continue; }   // nothing to tap here: look around
                if (want.Count == 0) { code = "no target"; break; }
                int placed = 0; var vs = new List<int>();
                foreach (var m in want) { if (w.stock <= 0) break; if (Tap(w, m.view, m.s)) { placed++; if (!vs.Contains(m.view)) vs.Add(m.view); } }
                taps += placed;
                if (placed == 0) { if (++stuck > 2) { code = "stuck"; break; } continue; }
                var e = FireWave(w); while (e.MoveNext()) yield return null;
                log.Add(placed + (rot ? "v" + string.Join("", vs.Select(x => x.ToString()).ToArray()) : "") + "=" + Mathf.RoundToInt(w.pct * 100));
                if (wi == 0) w1 = w.pct;
                wi++;
                // Game.WaveEnd
                if (w.pct >= w.L.target && w.coll <= w.L.keepMax) { over = true; win = true; code = "WIN"; }
                else if (w.coll > w.L.keepMax || w.stock == 0 || w.wave >= w.L.maxWaves) { over = true; code = "LOSE " + (w.coll > w.L.keepMax ? "OOPS" : w.stock == 0 ? "TNT" : "waves"); }
                else w.wave++;
            }
            r.tCollapse = w.firstBlastT >= 0 ? sim.gameT - w.firstBlastT : 0f;
            r.down = sim.blocks.Count(b => Tgt(b) && (b.dead || b.spawn.y - b.P.y > 1.5f));
            int nSteps = Mathf.Max(1, Mathf.RoundToInt((sim.gameT - g0) / lv.L.dt)); r.msStep = (float)swR.Elapsed.TotalMilliseconds / nSteps;
            r.tGame = (sim.gameT - g0) + TAP_S * taps + TURN_S * turns;
            r.win = win; r.pct = w.pct * 100f; r.keep = w.coll; r.used = B - w.stock; r.waves = wi; r.log = string.Join(" ", log.ToArray());
            r.res = win ? "WIN" : (code.StartsWith("LOSE") ? code : "LOSE " + (code == "" ? "end" : code));
        }

        // ------------------------------------------------------------------ U-97 blind testers (moi / thuong / gioi)
        // They read only what is on the screen: members their camera can tap, where they stand, how big / tall each building looks and
        // what it is made of (concrete / steel read as hard). No plan, no bid "A", no spec. The blue building is visible (only gioi steers
        // clear of it; the others find out by OOPS, like a first play).
        const float TAP_S = 1.5f, TURN_S = 1f;   // U-97 player time: 1.5 s a tap, 1 s a quarter turn (added to the physics time)

        static int Quarters(int a, int b)
        {
            if (a == b) return 0;
            float d = Mathf.Abs(Mathf.DeltaAngle(VIEW_DEG[a], VIEW_DEG[b]));
            return Mathf.Max(1, Mathf.RoundToInt(d / 90f));
        }

        static float Vol(Member b) { return b.half.x * b.half.y * b.half.z; }

        // the building that looks biggest in the view (standing volume), "" when nothing stands
        static string BiggestBid(List<Mem> stand)
        {
            string best = ""; float bv = -1f;
            foreach (var g in stand.GroupBy(m => m.m.d.bid)) { float v = g.Sum(m => Vol(m.m)); if (v > bv) { bv = v; best = g.Key; } }
            return best;
        }

        // EvenPick that adds up to n more members to outL (spread across the screen, spaced as a finger would)
        static void EvenAdd(List<Mem> c0, int n, List<Mem> outL, float ph)
        {
            if (n <= 0) return;
            var c = c0.Where(m => !outL.Contains(m)).OrderBy(m => m.view).ThenBy(m => m.s.x).ToList(); if (c.Count == 0) return;
            int goal = outL.Count + n; float step = c.Count / (float)n;
            for (int k = 0; k < n; k++) { var m = c[Mathf.Min(c.Count - 1, Mathf.FloorToInt((k + ph) * step))]; if (outL.Count < goal && Spaced(outL, m)) outL.Add(m); }
            foreach (var m in c) { if (outL.Count >= goal) break; if (Spaced(outL, m)) outL.Add(m); }
        }

        // the heads, tapped again and again in turn until `quota` TNT (a stack of quota / heads on each)
        static List<Mem> Stack(List<Mem> heads, int quota)
        {
            var want = new List<Mem>();
            while (heads.Count > 0 && want.Count < quota) foreach (var h in heads) { if (want.Count >= quota) break; want.Add(h); }
            return want;
        }

        // gioi's targets, best first: the lowest members (base within 3.2 m) of the tallest standing building, hard ones first, then
        // low, then bulky. Members it already bombed that still stand go last (memory: they did not give). Not near the blue building.
        static List<Member> GioiTargets(HashSet<Member> tried)
        {
            var standAll = sim.blocks.Where(b => Tgt(b) && !b.dead && b.rb != null && sim.Standing(b)).ToList();
            var keeps = sim.blocks.Where(b => b.keep && !b.dead && b.rb != null).ToList();
            if (keeps.Count > 0) { var f = standAll.Where(b => !keeps.Any(k => XZ(k.P, b.P) < 2.8f)).ToList(); if (f.Count > 0) standAll = f; }
            if (standAll.Count == 0) return new List<Member>();
            string tallest = standAll.GroupBy(b => b.d.bid).OrderByDescending(g => g.Max(b => b.P.y + b.half.y)).First().Key;
            var bld = standAll.Where(b => b.d.bid == tallest).ToList();
            float yb = bld.Min(b => b.spawn.y - b.half.y);
            return bld.Where(b => b.spawn.y - b.half.y < yb + 3.2f)
                      .OrderBy(b => tried.Contains(b) ? 1 : 0).ThenByDescending(b => IsHard(b) ? 1 : 0)
                      .ThenBy(b => Mathf.Round((b.spawn.y - b.half.y) * 2f)).ThenByDescending(b => Vol(b)).ToList();
        }

        // gioi looks around every wave: the view where the most of its first 8 targets can be tapped (earlier = worth more)
        static int GioiView(int curView, List<Member> cand)
        {
            if (cand.Count == 0) return BestView(curView);
            int best = curView, bestS = -1;
            var order = new List<int> { curView }; foreach (var v in ALL_VIEWS) if (v != curView) order.Add(v);
            foreach (var v in order)
            {
                var pick = new HashSet<Member>(Members(new[] { v }).Where(m => m.pick).Select(m => m.m));
                int sc = 0; for (int k = 0; k < cand.Count && k < 8; k++) if (pick.Contains(cand[k])) sc += 8 - k;
                if (sc > bestS) { best = v; bestS = sc; }
            }
            return best;
        }

        static string Detail(List<Mem> want)
        {
            string taps = string.Join(",", want.GroupBy(m => m.m.d.bid + ":" + Mathf.RoundToInt(m.m.spawn.y) + (m.m.spawn.y < 5f ? "(" + Mathf.RoundToInt(m.m.spawn.x) + " " + Mathf.RoundToInt(m.m.spawn.z) + ")" : "")).Select(g => g.Key + (g.Count() > 1 ? "x" + g.Count() : "")).ToArray());
            var all = sim.blocks.Where(b => Tgt(b)).ToList(); if (all.Count == 0) return "";
            string hero = all.OrderByDescending(b => b.spawn.y + b.half.y).First().d.bid;
            var foot = all.Where(b => b.d.bid == hero && b.spawn.y - b.half.y < 0.5f).ToList();
            System.Func<int, int, string> q = (sx, sz) => { var l = foot.Where(b => b.spawn.x * sx > 0 && b.spawn.z * sz > 0).ToList(); return l.Count(b => !b.dead && sim.Standing(b)) + "/" + l.Count; };
            return "{" + taps + " | ++" + q(1, 1) + " +-" + q(1, -1) + " -+" + q(-1, 1) + " --" + q(-1, -1) + "}";
        }

        static IEnumerator BlindRun(Lv lv, string prof, int seed, RunRes r)
        {
            rs = 7919L * (lv.idx + 1) + 104729L * seed + (prof == "moi" ? 3 : prof == "thuong" ? 4 : 5); rs %= 2147483647; for (int q = 0; q < 3; q++) Rnd();
            int B = lv.L.tnt; r.B = B; r.rot = true;
            var w = Fresh(lv, B);
            for (int s = 0; s < 30; s++) { Step1(); yield return null; }
            var swR = System.Diagnostics.Stopwatch.StartNew(); float g0 = sim.gameT;
            var log = new List<string>(); int stuck = 0, wi = 0, taps = 0, turns = 0; bool over = false, win = false; string code = "";
            int view = 0, extra = 0; bool lookAround = false; float w1 = -1f;
            var tried = new HashSet<Member>();
            for (int q = 0; q < 30 && !over && w.stock > 0; q++)
            {
                // 1. where to look. moi: the opening view; it turns only after a weak wave 1 once the game has taught turning (rotFrom,
                // the L16 "Swipe to turn" card), or when nothing is left to tap. thuong: the view with the most feet, every wave.
                // gioi: the view that shows its targets best, every wave.
                List<Member> cand = null;
                int pv = view;
                if (prof == "moi") { if (lookAround || (wi >= 1 && w1 < 0.6f && lv.idx + 1 >= rotFrom)) { lookAround = true; view = BestView(view); } }
                else if (prof == "thuong") view = BestView(view);
                else { cand = GioiTargets(tried); view = GioiView(view, cand); }
                turns += Quarters(pv, view);

                var all = Members(new[] { view });
                var M = all.Where(m => !m.m.keep && m.pick).ToList();
                var stand = M.Where(m => Tgt(m.m) && sim.Standing(m.m)).ToList();
                var heap = M.Where(m => Tgt(m.m) && !sim.Standing(m.m)).ToList();
                int left = w.stock, wavesLeft = w.L.maxWaves - w.wave + 1;
                var want = new List<Mem>();
                if (stand.Count == 0) want = Choose(prof == "moi" ? "moi" : "loigiai", wi, left, B, stand, heap);   // only rubble left: the heap rule
                else if (prof == "moi")
                {
                    if (wi == 0)
                    {
                        int n = Math.Min(left, Math.Max(1, (int)Math.Ceiling(B * 0.6 * (0.85 + 0.3 * Rnd()))));
                        string big = BiggestBid(stand);
                        var bigS = stand.Where(m => m.m.d.bid == big).ToList(); float yb = bigS.Min(m => m.anchorY), y0 = stand.Min(m => m.anchorY);
                        EvenAdd(bigS.Where(m => m.anchorY < yb + 0.8f).ToList(), n, want, Rnd());
                        EvenAdd(stand.Where(m => m.anchorY < y0 + 0.8f).ToList(), n - want.Count, want, 0.5f);
                        EvenAdd(stand.Where(m => m.anchorY < y0 + 3.5f).ToList(), n - want.Count, want, 0.5f);
                    }
                    else want = Choose("casual", wi, left, B, stand, heap);   // after wave 1: everything on what still stands
                }
                else if (prof == "thuong")
                {
                    int quota = wavesLeft <= 1 ? left : Math.Min(left, Math.Max(3, (int)Math.Ceiling(B * 0.4)));
                    int per = Rnd() < 0.5f ? 3 : 4, nf = Math.Max(1, (quota + per - 1) / per);
                    string big = BiggestBid(stand); float y0 = stand.Min(m => m.anchorY);
                    var feet = stand.Where(m => m.anchorY < y0 + 0.8f).ToList();
                    var heads = new List<Mem>();
                    EvenAdd(feet.Where(m => m.m.d.bid == big).ToList(), nf, heads, Rnd());
                    EvenAdd(feet, nf - heads.Count, heads, 0.5f);
                    EvenAdd(stand.Where(m => m.anchorY < y0 + 3.5f).ToList(), nf - heads.Count, heads, 0.5f);
                    want = Stack(heads, quota);
                }
                else
                {
                    int quota = wavesLeft <= 1 || left <= 3 ? left : Math.Min(left - 3, Math.Max(4, (int)Math.Ceiling(B * 0.4)));
                    var map = new Dictionary<Member, Mem>(); foreach (var m in stand) map[m.m] = m;
                    var heads = new List<Mem>(); int nh = Math.Max(1, (quota + 3) / 4);
                    foreach (var b in cand) { Mem mm; if (heads.Count >= nh) break; if (!map.TryGetValue(b, out mm) || !Spaced(heads, mm)) continue; heads.Add(mm); }
                    if (heads.Count < nh) { float y0 = stand.Min(m => m.anchorY); EvenAdd(stand.Where(m => m.anchorY < y0 + 0.8f).ToList(), nh - heads.Count, heads, 0.5f); }
                    foreach (var h in heads) tried.Add(h.m);
                    want = Stack(heads, quota);
                }
                // U-301 noise = 1 (see the field): blind.js after its "want", same draws in the same order. A drawn index is clamped:
                // Rnd() can round up to 1f in float, the web's double never does.
                if (noise > 0 && want.Count > 0)
                {
                    float pr = prof == "moi" ? 0.35f : prof == "thuong" ? 0.22f : 0.12f;
                    var src = stand.Count > 0 ? stand : M.Where(o => Tgt(o.m)).ToList();
                    var slip = new Dictionary<Mem, Mem>();
                    foreach (var m in want)
                    {
                        if (slip.ContainsKey(m)) continue;
                        var to = m;
                        if (Rnd() < pr)
                        {
                            var nb = src.Where(o => o != m && Vector2.Distance(o.s, m.s) < 130f * px).ToList();
                            if (nb.Count > 0) to = nb[Math.Min(nb.Count - 1, (int)(Rnd() * nb.Count))];
                        }
                        slip[m] = to;
                    }
                    want = want.Select(m => slip[m]).ToList();
                    if (left > want.Count && want.Count > 5 && Rnd() < 0.34f) want = want.Take(want.Count - 1 - Math.Min(1, (int)(Rnd() * 2))).ToList();
                }
                if (want.Count == 0 && prof == "moi" && !lookAround) { lookAround = true; continue; }   // nothing to tap here: look around
                if (want.Count == 0) { code = "no target"; break; }
                int placed = 0;
                foreach (var m in want) { if (w.stock <= 0) break; if (Tap(w, m.view, m.s)) placed++; }
                taps += placed;
                if (placed == 0) { if (++stuck > 2) { code = "stuck"; break; } continue; }
                var e = FireWave(w); while (e.MoveNext()) yield return null;
                log.Add(placed + "v" + view + "=" + Mathf.RoundToInt(w.pct * 100) + (detail ? Detail(want) : ""));
                if (wi == 0) w1 = w.pct;
                wi++;
                // Game.WaveEnd
                if (w.pct >= w.L.target && w.coll <= w.L.keepMax) { over = true; win = true; code = "WIN"; }
                else if (w.coll <= w.L.keepMax && (w.stock == 0 || w.wave >= w.L.maxWaves) && rescueTnt != 0 && r.rescAt < 0f)
                {   // U-157(1): the Lose card's Play On (Game.Lose canRescue: not OOPS, once per try) -> Game.DoRescue
                    int add = rescueTnt > 0 ? rescueTnt : Economy.RescueTnt(lv.idx + 1);
                    r.rescAt = w.pct * 100f; w.stock += add; extra += add; w.wave++; log.Add("+" + add);
                }
                else if (w.coll > w.L.keepMax || w.stock == 0 || w.wave >= w.L.maxWaves) { over = true; code = "LOSE " + (w.coll > w.L.keepMax ? "OOPS" : w.stock == 0 ? "TNT" : "waves"); }
                else w.wave++;
            }
            r.tCollapse = w.firstBlastT >= 0 ? sim.gameT - w.firstBlastT : 0f;
            r.down = sim.blocks.Count(b => Tgt(b) && (b.dead || b.spawn.y - b.P.y > 1.5f));
            int nSteps = Mathf.Max(1, Mathf.RoundToInt((sim.gameT - g0) / lv.L.dt)); r.msStep = (float)swR.Elapsed.TotalMilliseconds / nSteps;
            r.tGame = (sim.gameT - g0) + TAP_S * taps + TURN_S * turns;
            r.win = win; r.pct = w.pct * 100f; r.keep = w.coll; r.used = B + extra - w.stock; r.B = B + extra; r.waves = wi; r.log = string.Join(" ", log.ToArray());
            r.res = win ? "WIN" : (code.StartsWith("LOSE") ? code : "LOSE " + (code == "" ? "end" : code));
        }

        // ------------------------------------------------------------------ output
        static void Log(Lv lv, string bot, int seed, float pct, int used, string note, string at)
        {
            Append("bots-runs.csv", "Ngay,Level,Ten,Build,Bot,Seed,KQ,Pct,Used,B,Waves,Log,Keep,GhiChu",
                Now() + "," + (lv.idx + 1) + "," + Q(lv.L.name) + "," + build + "," + bot + "," + seed + ",," + pct.ToString("0.0") + "," + used + "," + lv.L.tnt + ",,,," + Q(note + (at != "" ? " · " + at : "")));
        }

        static void LogRun(Lv lv, RunRes r)
        {
            Append("bots-runs.csv", "Ngay,Level,Ten,Build,Bot,Seed,KQ,Pct,Used,B,Waves,Log,Keep,GhiChu",
                Now() + "," + (lv.idx + 1) + "," + Q(lv.L.name) + "," + build + "," + r.bot + "," + r.seed + "," + r.res + "," + r.pct.ToString("0.0") + "," + r.used + "," + r.B + "," + r.waves + "," + Q(r.log) + "," + (r.keep * 100f).ToString("0.0") + "," + Q("t " + r.tCollapse.ToString("0.0") + " fall " + r.down + " ms " + r.msStep.ToString("0.00") + " tg " + r.tGame.ToString("0") + (r.rot ? " rot" : "") +
                (r.rescAt >= 0f ? " resc " + r.rescAt.ToString("0") + " -> " + r.pct.ToString("0") + " " + (r.win ? "W" : "L") : "")));
        }

        static void WriteLevel(Lv lv)
        {
            string band = lv.specTier == "R" ? "N" : lv.specTier;
            int wLo = band == "N" ? 80 : band == "H" ? 30 : 25, wHi = band == "N" ? 90 : band == "H" ? 50 : 35, uLo = band == "N" ? 70 : 85, uHi = band == "N" ? 80 : 100;
            var cas = lv.casual; int cw = cas.Count(x => x.win);
            int wr = cas.Count > 0 ? Mathf.RoundToInt(100f * cw / cas.Count) : -1;
            var wins = cas.Concat(lv.expert).Where(x => x.win).ToList();
            int um = wins.Count > 0 ? Mathf.RoundToInt((float)wins.Average(x => 100.0 * x.used / Math.Max(1, x.B))) : -1;
            string measured = wr < 0 ? "?" : wr >= 80 ? "N" : wr > 50 ? "N-H" : wr >= 36 ? "H" : wr >= 30 ? "H/SH" : wr >= 25 ? "SH" : "<SH";
            string g1 = lv.restPct < 0 ? "" : (lv.restPct <= 0.5f && lv.restDead == 0 ? "PASS " : "FAIL ") + lv.restPct.ToString("0.0") + "% dead " + lv.restDead;
            string g2 = lv.g2Best < 0 ? "" : (lv.g2Fall < 50f ? "PASS " : "CHECK ") + "best " + lv.g2Best.ToString("0") + "% fall " + lv.g2Fall.ToString("0") + "% @" + lv.g2At;
            float k3 = lv.tall ? lv.g3m : lv.g3, kh = lv.tall ? lv.g4m : lv.g4;
            string g3 = lv.g3 < 0 ? "" : (k3 < 50 ? "PASS " : "FAIL ") + k3.ToString("0") + "%" + (lv.tall ? " (mass, tall hero; score " + lv.g3.ToString("0") + "%)" : "");
            string g4 = lv.g4 < 0 ? "" : (kh < 85 ? "PASS " : "FAIL ") + kh.ToString("0") + "% (" + lv.half + " TNT" + (lv.tall ? ", mass; score " + lv.g4.ToString("0") + "%" : "") + ")";
            int slack = band == "N" ? 10 : 0;
            string g6 = wr < 0 ? "" : (cas.Count >= 10 && wr >= wLo && wr <= wHi + slack ? "PASS " : "FAIL ") + cw + "/" + cas.Count + "=" + wr + "% band " + wLo + "-" + wHi;
            string g7 = um < 0 ? (cas.Count + lv.expert.Count == 0 ? "" : "FAIL no win") : (um >= uLo && um <= uHi ? "PASS " : "FAIL ") + um + "% band " + uLo + "-" + uHi;
            string pad = lv.padBad < 0 ? "" : (lv.padBad == 0 ? "PASS" : "FAIL " + lv.padBad + " khối, +" + lv.padOver.ToString("0.0") + " m: " + lv.padWho);
            // §8 big collapse: half the wins have one wave that adds >= 50 points
            int big = 0; foreach (var x in wins) { int prev = 0, mx = 0; foreach (var t in x.log.Split(' ')) { int eq = t.IndexOf('='); int v; if (eq > 0 && int.TryParse(t.Substring(eq + 1), out v)) { mx = Math.Max(mx, v - prev); prev = v; } } if (mx >= 50) big++; }
            string sap = wins.Count == 0 ? "" : (big * 2 >= wins.Count ? "PASS " : "FAIL ") + big + "/" + wins.Count;
            string pcts = string.Join(" ", cas.Select(x => x.pct.ToString("0")).ToArray());
            string exp = lv.expert.Count == 0 ? "" : lv.expert.Count(x => x.win) + "/" + lv.expert.Count + " " + string.Join(" ", lv.expert.Select(x => x.res + ":" + x.log).ToArray());
            string spread = lv.spread < 0 ? "" : lv.spread.ToString("0") + "% " + (lv.spread < 70 ? "WALL" : lv.spread > 95 ? "EASY" : "OK");
            Append("bots.csv", "Ngay,Level,Ten,Build,BacSpec,BacDo,ThangLanDau,TNTDung,PctTungLuot,Cong1,Cong2,Cong3,Cong4,Cong6,Cong7,Bai,SapLon,Expert,Spread,Loi",
                Now() + "," + (lv.idx + 1) + "," + Q(lv.L.name) + "," + build + "," + lv.specTier + "," + measured + "," + wr + "," + um + "," + Q(pcts) + "," + Q(g1) + "," + Q(g2) + "," + Q(g3) + "," + Q(g4) + "," + Q(g6) + "," + Q(g7) + "," + Q(pad) + "," + Q(sap) + "," + Q(exp) + "," + Q(spread) + "," + Q(lv.err ?? ""));
            summary.AppendLine("L" + (lv.idx + 1) + " " + lv.L.name + " [" + lv.specTier + "→" + measured + "] casual " + wr + "% used " + um + "% · g1 " + g1 + " · g6 " + g6 + " · g7 " + g7 + " · pad " + pad + (lv.err != null ? " · ERR " + lv.err : ""));
            // U-97: one row per blind profile; the player win rate is these, not casual / loigiai
            foreach (var kv in lv.blind)
            {
                var l = kv.Value; if (l.Count == 0) continue;
                int nw = l.Count(x => x.win), nw1 = l.Count(x => x.win && x.waves == 1);
                Append("bots-blind.csv", "Ngay,Level,Ten,Build,BacSpec,Bot,Luot,Thang,Thua,TiLeThang,ThangDot1,PctTB,TNTDungTB,TNTConTB,DotTB,TgTB,KQ",
                    Now() + "," + (lv.idx + 1) + "," + Q(lv.L.name) + "," + build + "," + lv.specTier + "," + kv.Key + "," + l.Count + "," + nw + "," + (l.Count - nw) + "," +
                    Mathf.RoundToInt(100f * nw / l.Count) + "," + nw1 + "," + l.Average(x => x.pct).ToString("0.0") + "," + l.Average(x => (float)x.used).ToString("0.0") + "," +
                    l.Average(x => (float)(x.B - x.used)).ToString("0.0") + "," + l.Average(x => (float)x.waves).ToString("0.0") + "," + l.Average(x => x.tGame).ToString("0") + "," +
                    Q(string.Join(" ", l.Select(x => (x.res == "WIN" ? "W" + x.waves : x.res.Replace("LOSE ", "L-")) + (x.rescAt >= 0f ? "r" : "")).ToArray())));
                summary.AppendLine("  " + kv.Key + " " + nw + "/" + l.Count + " (dot1 " + nw1 + ") pct " + l.Average(x => x.pct).ToString("0") + " tnt " + l.Average(x => (float)x.used).ToString("0.0") + "/" + l[0].B + " tg " + l.Average(x => x.tGame).ToString("0") + " s");
                if (rescueTnt != 0)
                {   // U-157(1): rescued runs (won after the Play On / all rescued) by the % at the "out of TNT" loss
                    var rr = l.Where(x => x.rescAt >= 0f).ToList(); var rSb = new StringBuilder("    rescue");
                    float[] rLo = { 0f, 50f, 70f }, rHi = { 50f, 70f, 85f }; string[] rNm = { "<50", "50-70", "70-85" };
                    for (int k = 0; k < 3; k++) { var rBin = rr.Where(x => x.rescAt >= rLo[k] && x.rescAt < rHi[k]).ToList(); rSb.Append(" " + rNm[k] + " " + rBin.Count(x => x.win) + "/" + rBin.Count); }
                    summary.AppendLine(rSb.ToString() + " (no rescue: " + (l.Count - rr.Count) + ")");
                }
            }
        }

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
