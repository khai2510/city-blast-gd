// Headless multi-wave bench: the BODY of an MCP execute_code call (Play mode, Home screen, no level open). Not in Assets, Unity never compiles it.
// Jobs: /tmp/cbm/var.txt, one per line "<level> <variant or -> <runs>", e.g. "30 T1=20,T2=14 60" (the file must end with a newline).
// Variant: <bid>=<shove> overrides a group's shove; KX= / KZ= move the green building (Unity frame, z flipped from the web; not tried yet).
// A changed file starts a new batch. Results: /tmp/cbm/waves.txt, last line DONE (or ERR ...).
// Each run: the level's sample plan, wave by wave (L28, L30; other levels in one wave), placement jittered +-0.3 m, own Sim, no save write.
// "near Wn" = runs with a member or a > 200 kg fragment within 0.5 m of the green building's box in wave n: moves long before OOPS does,
// so compare variants on it. "hurt" = runs where the green building lost score in that wave. Real Play (play.cs) stays the verdict.
// Ran 21/12 on L30: 60 runs take ~35 s with Unity in front.
Application.runInBackground = true; int lastFrame = -1; string o = "/tmp/cbm/waves.txt", vf = "/tmp/cbm/var.txt"; System.IO.File.WriteAllText(o, "");
EditorApplication.CallbackFunction cb = null; CityBlast.Sim sim = null; var rnd = new System.Random(23);
string txt = System.IO.File.ReadAllText(vf); var lines = new List<string>(txt.Split(new[]{'\n'}, System.StringSplitOptions.RemoveEmptyEntries));
int vi = 0, run = 0, win = 0, oops = 0, lose = 0; float sum = 0, min = 999, kMax = 0; double tPoll = 0; bool dn = false; string bad = "";
int[] near = new int[4], hurt = new int[4]; var who = new Dictionary<string,int>(); int t2w1 = 0;
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  if (UnityEngine.Object.FindFirstObjectByType<CityBlast.Game>() != null) return;
  if (vi >= lines.Count) {
    if (!dn) { dn = true; System.IO.File.AppendAllText(o, "DONE\n"); if (sim != null) { sim.Clear(); UnityEngine.Object.Destroy(sim.gameObject); sim = null; } }
    if (EditorApplication.timeSinceStartup - tPoll > 1) { tPoll = EditorApplication.timeSinceStartup; var t = System.IO.File.ReadAllText(vf);
      if (t != txt && t.EndsWith("\n")) { txt = t; lines = new List<string>(t.Split(new[]{'\n'}, System.StringSplitOptions.RemoveEmptyEntries)); vi = 0; run = 0; dn = false; System.IO.File.WriteAllText(o, ""); } }
    return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); if (Time.frameCount == lastFrame) return; lastFrame = Time.frameCount;
  if (sim == null) sim = new GameObject("ProbeSim").AddComponent<CityBlast.Sim>();
  var a = lines[vi].Split(' '); int lv = int.Parse(a[0]), N = int.Parse(a[2]);
  if (run == 0) { win = oops = lose = t2w1 = 0; sum = 0; min = 999; kMax = 0; bad = ""; near = new int[4]; hurt = new int[4]; who.Clear(); }
  var L = CityBlast.LevelData.LoadRes("Levels/L" + lv.ToString("00"));
  float kx = 0, kz = 0;
  if (a[1] != "-") foreach (var q in a[1].Split(',')) { var e = q.Split('='); float v = float.Parse(e[1], System.Globalization.CultureInfo.InvariantCulture);
    if (e[0] == "KX") kx = v; else if (e[0] == "KZ") kz = v; else foreach (var g in L.groups) if (g.bid == e[0]) g.shove = v; }
  if (kx != 0 || kz != 0) foreach (var b in L.blocks) if (b.keep) { b.p += new Vector3(kx,0,kz); b.spawn += new Vector3(kx,0,kz); }
  int[] W = lv == 28 ? new[]{ 3, 2, 6 } : lv == 30 ? new[]{ 4, 6 } : new[]{ L.plan.Count };
  sim.bondStrength = 1f; sim.Build(L, CityBlast.BondMode.Spring);
  Bounds kb = new Bounds(); bool kf = false; foreach (var m in sim.blocks) if (m.keep) { var bb = new Bounds(m.P, m.half*2); if (!kf) { kb = bb; kf = true; } else kb.Encapsulate(bb); }
  System.Action step = () => { sim.maxSteps = 1; sim.Tick(L.dt * 1.001f); };
  int ns = 30 + rnd.Next(30); for (int s = 0; s < ns; s++) step();
  int idx = 0; float S = 0, C = 0; string trace = ""; int res = 0;
  for (int w = 0; w < W.Length && res == 0; w++) {
    sim.WakeTarget(); sim.wave = w + 1; int fired = 0; float c0 = C; var ps = new List<Vector3>(); var hs = new List<CityBlast.Member>(); var seen = new HashSet<string>();
    for (int i = 0; i < W[w]; i++) { var kv = L.plan[idx++]; var m = sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
      var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)) + new Vector3(0, (float)rnd.NextDouble() * 0.6f, ((float)rnd.NextDouble() - 0.5f) * 0.6f);
      ps.Add(pw); hs.Add(m); fired++; }
    if (fired == 0) continue;
    var vol = new CityBlast.Volley(sim, fired, i => hs[i].rb == null, i => sim.Blast(ps[i]), null);  // the game's own rhythm (U-126)
    var box = kb; box.Expand(1.0f);
    for (int s = 0; s < 3000; s++) { step(); float t = vol.Done ? sim.gameT - vol.lastT : 0f;
      if (s % 3 == 0) { foreach (var m in sim.blocks) if (!m.keep && !m.anchor && !m.prop && !m.dead && m.rb != null && box.Contains(m.rb.ClosestPointOnBounds(kb.center))) seen.Add("mem "+m.d.bid+"/"+m.d.key);
        foreach (var m in sim.frags) if (m.rb != null && m.mass > 200f && box.Contains(m.rb.ClosestPointOnBounds(kb.center))) seen.Add("frag"); }
      if (t < 1f) continue;
      if (sim.calmSteps * L.dt > 0.5f || t > 10f || (t > 4f && sim.MovingCount() < 3)) break; }
    S = sim.Score(); C = sim.Collateral(); trace += " " + (S * 100).ToString("0") + "/k" + (C * 100).ToString("0");
    if (seen.Count > 0) near[w]++; if (C > c0 + 0.001f) hurt[w]++;
    foreach (var x in seen) { string y = "W"+(w+1)+" "+x; int v; who.TryGetValue(y, out v); who[y] = v+1; }
    if (w == 0) { int d2 = 0; foreach (var b in sim.blocks) if (b.d != null && b.d.bid == "T2" && !b.anchor && (b.dead || b.spawn.y - b.P.y > 1.5f)) d2++; if (d2 > 11) t2w1++; }
    if (C > L.keepMax) res = 2; else if (S >= L.target) res = 1;
  }
  if (res == 1) win++; else if (res == 2) oops++; else lose++;
  if (res != 1 && bad.Length < 300) bad += " #" + run + (res == 2 ? "OOPS" : "LOSE") + trace;
  sum += S * 100; min = Mathf.Min(min, S * 100); kMax = Mathf.Max(kMax, C * 100); run++;
  if (run >= N) { string s = lines[vi] + " | WIN " + win + " OOPS " + oops + " LOSE " + lose + " avg " + (sum / N).ToString("0.0") + " min " + min.ToString("0.0") + " kMax " + kMax.ToString("0.0") + " T2downW1 " + t2w1 + " | near W1 " + near[0] + " W2 " + near[1] + " W3 " + near[2] + " hurt " + hurt[0] + "/" + hurt[1] + "/" + hurt[2] + " |";
    foreach (var kv in who) s += " " + kv.Key + "=" + kv.Value + ";"; System.IO.File.AppendAllText(o, s + " |" + bad + "\n"); run = 0; vi++; }
} catch (System.Exception e) { System.IO.File.AppendAllText(o, "ERR " + e + "\n"); EditorApplication.update -= cb; } };
EditorApplication.update += cb; return "on " + lines.Count;
