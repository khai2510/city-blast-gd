// Headless multi-wave bench: the BODY of an MCP execute_code call (Play mode, Home screen, no level open). Not in Assets, Unity never compiles it.
// Jobs: /tmp/cbm/var.txt, one per line "<level> <bid> <shove or -> <runs>", e.g. "28 P 16 100" (the file must end with a newline).
// "-" keeps the level's own shove. A changed file starts a new batch. Results: /tmp/cbm/waves.txt, last line DONE (or ERR ...).
// Each run: the level's sample plan, wave by wave (0.2 s between TNT, as Game.Blast), placement jittered +-0.3 m, own Sim, no save write.
// A wave ends like Game.WaveDone (calm 0.5 s, or > 4 s with < 3 moving, or 10 s), without the TIMBER shortcut: real Play stays the verdict.
Application.runInBackground = true; int lastFrame = -1;
string o = "/tmp/cbm/waves.txt", vf = "/tmp/cbm/var.txt"; System.IO.File.WriteAllText(o, "");
EditorApplication.CallbackFunction cb = null; CityBlast.Sim sim = null; var rnd = new System.Random(11);
string txt = System.IO.File.ReadAllText(vf); var lines = new List<string>(txt.Split(new[]{'\n'}, System.StringSplitOptions.RemoveEmptyEntries));
int vi = 0, run = 0, win = 0, oops = 0, lose = 0, w1win = 0; float sum = 0, min = 999, kMax = 0; double tPoll = 0; bool dn = false; string bad = "";
var w1Down = new SortedDictionary<string, int>();   // runs in which > 20 % of a building's members were down after wave 1
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  if (UnityEngine.Object.FindFirstObjectByType<CityBlast.Game>() != null) return;   // a level is open: wait
  if (vi >= lines.Count) {
    if (!dn) { dn = true; System.IO.File.AppendAllText(o, "DONE\n"); if (sim != null) { sim.Clear(); UnityEngine.Object.Destroy(sim.gameObject); sim = null; } }
    if (EditorApplication.timeSinceStartup - tPoll > 1) { tPoll = EditorApplication.timeSinceStartup; var t = System.IO.File.ReadAllText(vf);
      if (t != txt && t.EndsWith("\n")) { txt = t; lines = new List<string>(t.Split(new[]{'\n'}, System.StringSplitOptions.RemoveEmptyEntries)); vi = 0; run = 0; dn = false; System.IO.File.WriteAllText(o, ""); } }
    return; }
  // one run per player frame: Destroy() of the last run's bodies waits for the player loop, which can stand still in the background
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); if (Time.frameCount == lastFrame) return; lastFrame = Time.frameCount;
  if (sim == null) sim = new GameObject("ProbeSim").AddComponent<CityBlast.Sim>();
  var a = lines[vi].Split(' '); int lv = int.Parse(a[0]), N = int.Parse(a[3]);
  if (run == 0) { win = oops = lose = w1win = 0; sum = 0; min = 999; kMax = 0; bad = ""; w1Down.Clear(); }
  var L = CityBlast.LevelData.LoadRes("Levels/L" + lv.ToString("00"));
  if (a[2] != "-") foreach (var g in L.groups) if (g.bid == a[1]) g.shove = float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture);
  int[] W = lv == 28 ? new[]{ 3, 2, 6 } : lv == 30 ? new[]{ 4, 6 } : new[]{ L.plan.Count };   // TNT per wave (levels.js solW)
  sim.bondStrength = 1f; sim.Build(L, CityBlast.BondMode.Spring);
  System.Action step = () => { sim.maxSteps = 1; sim.Tick(L.dt * 1.001f); };
  int ns = 30 + rnd.Next(30); for (int s = 0; s < ns; s++) step();
  int idx = 0; float S = 0, C = 0; string trace = ""; int res = 0;
  for (int w = 0; w < W.Length && res == 0; w++) {
    sim.WakeTarget(); sim.wave = w + 1; int fired = 0;
    for (int i = 0; i < W[w]; i++) { var kv = L.plan[idx++]; var m = sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
      var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)) + new Vector3(0, (float)rnd.NextDouble() * 0.6f, ((float)rnd.NextDouble() - 0.5f) * 0.6f);
      sim.Later(fired * 0.2f, () => sim.Blast(pw)); fired++; }
    if (fired == 0) continue;
    float last = sim.gameT + (fired - 1) * 0.2f;
    for (int s = 0; s < 3000; s++) { step(); float t = sim.gameT - last; if (t < 1f) continue;
      if (sim.calmSteps * L.dt > 0.5f || t > 10f || (t > 4f && sim.MovingCount() < 3)) break; }
    S = sim.Score(); C = sim.Collateral(); trace += " " + (S * 100).ToString("0") + "/k" + (C * 100).ToString("0") + "/f" + sim.fuelBooms;
    if (w == 0) { var tot = new Dictionary<string, int>(); var down = new Dictionary<string, int>();
      foreach (var b in sim.blocks) { if (b.anchor || b.keep || b.prop || string.IsNullOrEmpty(b.d.bid)) continue; int v; tot.TryGetValue(b.d.bid, out v); tot[b.d.bid] = v + 1;
        if (b.dead || b.spawn.y - b.P.y > 1.5f) { down.TryGetValue(b.d.bid, out v); down[b.d.bid] = v + 1; } }
      foreach (var kv in down) if (kv.Value > 0.2f * tot[kv.Key]) { int v; w1Down.TryGetValue(kv.Key, out v); w1Down[kv.Key] = v + 1; } }
    if (C > L.keepMax) res = 2; else if (S >= L.target) { res = 1; if (w == 0) w1win++; }
  }
  if (res == 1) win++; else if (res == 2) oops++; else lose++;
  if (res != 1 && bad.Length < 500) bad += " #" + run + (res == 2 ? "OOPS" : "LOSE") + trace;
  sum += S * 100; min = Mathf.Min(min, S * 100); kMax = Mathf.Max(kMax, C * 100); run++;
  if (run >= N) { string s = lines[vi] + " | WIN " + win + " OOPS " + oops + " LOSE " + lose + " /" + N + " w1win " + w1win + " avg " + (sum / N).ToString("0.0") + " min " + min.ToString("0.0") + " kMax " + kMax.ToString("0.0") + " | down after W1:";
    foreach (var kv in w1Down) s += " " + kv.Key + "=" + kv.Value; System.IO.File.AppendAllText(o, s + " |" + bad + "\n"); run = 0; vi++; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(o, "ERR " + e + "\n"); EditorApplication.update -= cb; } };
EditorApplication.update += cb; return "on " + lines.Count + " jobs";
