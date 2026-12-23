// Real-Play bench driver: the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it. Ran 21/12 on L30.
// Jobs: /tmp/cbm/jobs.txt "<level>:<mode>[:shot]" separated by spaces, newline at the end. F = stand 10 s, S = sample plan wave by wave
// (L14, L28, L30), P = whole plan in one BLAST, R<n> = n random taps from the opening view, X<n> / Z<n> = n TNT on the T2 stone (L30), T<n> = WT
// drums side (L28), B<n> = n TNT on V's back pier cluster (Unity x-, z+ = web x-, z-), nearest the corner first (L14, U-207), Q<n> = L14 plan entries 4.. (v5: the bare back face x-) only, one wave, houses untouched. Results /tmp/cbm/out.txt, last line DONE. Back up the save first; close any open level when done.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var fWave = tG.GetField("wave", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string outp = "/tmp/cbm/out.txt"; string jf = "/tmp/cbm/jobs.txt"; string jobTxt = System.IO.File.ReadAllText(jf); System.IO.File.WriteAllText(outp, "");
System.Func<string, List<string>> parse = (t) => new List<string>(t.Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
var jobs = parse(jobTxt); bool doneW = false; double tPoll = 0;
int k = 0, stage = 0, lastW = 0; double t0 = 0; string log = ""; bool mid = false, plan = false; var rnd = new System.Random(7);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game, string> bld = (g) => {
  var tot = new SortedDictionary<string,int>(); var dn = new Dictionary<string,int>();
  foreach (var b in g.sim.blocks) { if (b.anchor || b.prop || b.d == null) continue; string q = b.keep ? "KEEP" : b.d.bid; if (string.IsNullOrEmpty(q)) q = "?";
    int v; tot.TryGetValue(q, out v); tot[q] = v+1; if (b.dead || b.spawn.y - b.P.y > 1.5f) { dn.TryGetValue(q, out v); dn[q] = v+1; } }
  string s = ""; foreach (var kv in tot) { int v; dn.TryGetValue(kv.Key, out v); s += " " + kv.Key + ":" + v + "/" + kv.Value; } return s; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    if (!doneW) { doneW = true; System.IO.File.AppendAllText(outp, "DONE\n"); }
    if (now()-tPoll > 1) { tPoll = now(); string t = System.IO.File.ReadAllText(jf); if (t != jobTxt && t.EndsWith("\n")) { jobTxt = t; jobs = parse(t); k = 0; stage = 0; doneW = false; System.IO.File.WriteAllText(outp, ""); } }
    return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); string mode = pr[1]; string shot = pr.Length > 2 ? pr[2] : "";
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv-1, true, true); t0 = now(); stage = 1; lastW = 0; log = ""; mid = false; plan = false; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game; // not FindFirstObjectByType: right after PlayLevel it can return the old, finished Game (Destroy waits for the frame end)
  if (g == null || g.levelIdx != lv-1 || g.L == null) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOLOAD\n"); k++; stage = 0; } return; }
  int w = (int)fWave.GetValue(g);
  if (stage == 1) {
    if (g.phase == CityBlast.Game.Phase.Plan && w > lastW && now()-t0 > 2.5) {
      if (!plan) { plan = true;
        var cam = Camera.main; float x0=9,x1=-9,y0=9,y1=-9;
        foreach (var m in g.sim.blocks) { if (m.anchor || m.go == null) continue; foreach (var r in m.go.GetComponentsInChildren<Renderer>()) { var b = r.bounds;
          for (int c=0;c<8;c++){ var v = cam.WorldToViewportPoint(new Vector3((c&1)==0?b.min.x:b.max.x,(c&2)==0?b.min.y:b.max.y,(c&4)==0?b.min.z:b.max.z)); x0=Mathf.Min(x0,v.x);x1=Mathf.Max(x1,v.x);y0=Mathf.Min(y0,v.y);y1=Mathf.Max(y1,v.y);} } }
        log = " cam"+cam.pixelWidth+"x"+cam.pixelHeight+" x"+x0.ToString("0.000")+".."+x1.ToString("0.000")+" y"+y0.ToString("0.000")+".."+y1.ToString("0.000")+" b"+g.sim.alivBonds;
        if (shot != "") ScreenCapture.CaptureScreenshot("/tmp/cbm/"+shot+"-plan.png"); return; }
      if (mode == "F") { if (g.sim.gameT < 10 && now()-t0 < 60) return; System.IO.File.AppendAllText(outp, jobs[k]+log+" -> stand bonds "+g.sim.alivBonds+" score "+(g.sim.Score()*100).ToString("0.00")+" fuel "+g.sim.fuelBooms+" gameT "+g.sim.gameT.ToString("0.0")+bld(g)+"\n"); k++; stage = 0; return; }
      if (w > 1) log += " | W"+(w-1)+"="+(g.sim.Score()*100).ToString("0.0")+"/k"+(g.sim.Collateral()*100).ToString("0.0")+"/f"+g.sim.fuelBooms+bld(g);
      if (mEnd != null) mEnd.Invoke(g, null);
      int placed = 0; char mc = mode[0];
      if (mc == 'S' || mc == 'P' || mc == 'Q') {
        int[][] W = lv == 30 ? new[]{ new[]{0,1,2,3}, new[]{4,5,6,7,8,9} } : lv == 28 ? new[]{ new[]{0,1,2}, new[]{3,4}, new[]{5,6,7,8,9,10} } : lv == 14 ? new[]{ new[]{0,1,2,3}, new[]{4,5,6,7,8,9}, new[]{10,11,12,13}, new[]{14,15,16,17,18,19} } : new int[0][];   // L14 v5 (U-207 PREP 160): H4, back x- 6, 4, 6
        if (mc == 'Q') { int qn = int.Parse(mode.Substring(1)); var al = new List<int>(); for (int i = 4; i < 4 + qn && i < g.L.plan.Count; i++) al.Add(i); W = new[]{ al.ToArray() }; }
        if (mc == 'P') { var al = new List<int>(); for (int i=0;i<g.L.plan.Count;i++) al.Add(i); W = new[]{ al.ToArray() }; }
        if (w > W.Length) { stage = 2; return; }
        var usedW = new HashSet<CityBlast.Member>();
        foreach (int i in W[w-1]) { var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key];
          // U-207: the web re-selects "V:x- 0 i" after each blast (the next row in); the JSON plan keeps the block of level start. In S mode a
          // dead plan block is replaced by the nearest live upright of the same building at the same height (unused in this wave first).
          if ((m.dead || m.rb == null) && mc == 'S' && m.d != null) { var n0 = kv.Value - m.spawn; n0.y = 0; CityBlast.Member best = null; float bd = 1e9f;
            foreach (var cm in g.sim.blocks) { if (cm.dead || cm.rb == null || cm.anchor || cm.keep || cm.prop || cm.d == null || cm.d.bid != m.d.bid || cm.half.y < 1f || Mathf.Abs(cm.P.y - m.spawn.y) > 1f) continue;
              var dv = cm.P - m.spawn; dv.y = 0; float dd = dv.magnitude + (usedW.Contains(cm) ? 50f : 0f); if (dd < bd) { bd = dd; best = cm; } }
            if (best == null || n0.sqrMagnitude < 1e-6f) continue; n0.Normalize(); usedW.Add(best);
            var pb = best.P + n0 * (Mathf.Abs(n0.x)*best.half.x + Mathf.Abs(n0.z)*best.half.z) + Vector3.up * (kv.Value.y - m.spawn.y);
            if ((bool)mPlace.Invoke(g, new object[]{ best, pb, n0 })) placed++; continue; }
          if (m.dead || m.rb == null) continue; usedW.Add(m);
          var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
          if ((bool)mPlace.Invoke(g, new object[]{ m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
      } else {
        if (w > 1) { stage = 2; return; }
        int N = int.Parse(mode.Substring(1));
        if (mc == 'R') { for (int tr = 0; tr < 6000 && placed < N; tr++) { RaycastHit h; if (!Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3((float)rnd.NextDouble()*1080f, (float)rnd.NextDouble()*1920f, 0)), out h, 500f)) continue; if (h.point.y > 9f) continue;
            foreach (var m in g.sim.blocks) if (m.rb != null && m.rb == h.collider.attachedRigidbody) { if (!m.anchor && !m.keep && !m.prop && (bool)mPlace.Invoke(g, new object[]{ m, h.point, h.normal })) placed++; break; } } }
        else { string bid = mc == 'T' ? "WT" : mc == 'B' ? "V" : "T2"; var dir = mc == 'X' ? Vector3.right : mc == 'Z' ? Vector3.back : mc == 'B' ? new Vector3(-1, 0, 1).normalized : Vector3.left;
          var c = new List<CityBlast.Member>(); float ext = -999; foreach (var m in g.sim.blocks) { if (m.anchor || m.keep || m.prop || m.d == null || m.d.bid != bid || m.P.y > 5f) continue; if (mc != 'T' && mc != 'B' && m.d.key != "g7uLbStone") continue; ext = Mathf.Max(ext, Vector3.Dot(m.P, dir)); c.Add(m); }
          c = c.FindAll(m => Vector3.Dot(m.P, dir) > ext - (mc == 'B' ? 2.0f : 0.6f)); if (mc == 'B') c.Sort((p1, p2) => Vector3.Dot(p2.P, dir).CompareTo(Vector3.Dot(p1.P, dir)));
          for (int i = 0; i < N && c.Count > 0; i++) { var m = c[i % c.Count]; var pw = m.P + dir * Mathf.Abs(Vector3.Dot(m.half, new Vector3(Mathf.Abs(dir.x), 0, Mathf.Abs(dir.z)))) + Vector3.up * 0.3f * (i / c.Count); if ((bool)mPlace.Invoke(g, new object[]{ m, pw, dir })) placed++; } } }
      log += " p"+placed; if (placed == 0) { stage = 2; return; }
      mBlast.Invoke(g, null); lastW = w; t0 = now(); mid = false; return;
    }
    if (shot != "" && !mid && lastW > 0 && now()-t0 > 3.6 + lastW*0.4) { mid = true; ScreenCapture.CaptureScreenshot("/tmp/cbm/"+shot+"-w"+lastW+"mid.png"); }
    if (g.phase == CityBlast.Game.Phase.Done) stage = 2; else if (now()-t0 > 120) { log += " TIMEOUT"; stage = 2; }
    return; }
  if (stage == 2) {
    float s = g.sim.Score(), c = g.sim.Collateral(); if (shot != "") ScreenCapture.CaptureScreenshot("/tmp/cbm/"+shot+"-end.png");
    System.IO.File.AppendAllText(outp, jobs[k]+(s >= g.L.target && c <= g.L.keepMax ? " WIN " : c > g.L.keepMax ? " OOPS " : " LOSE ")+(s*100).ToString("0.0")+" k"+(c*100).ToString("0.0")+" w"+w+" f"+g.sim.fuelBooms+bld(g)+" ||"+log+"\n");
    stage = 3; t0 = now(); return; }
  if (stage == 3 && now()-t0 > 0.7) { k++; stage = 0; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR "+e+"\n"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " save " + PlayerPrefs.GetString("blastRush.save.v2","").Length;