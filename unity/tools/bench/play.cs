// Real-Play bench driver: the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it. Ran 21/12 on L30.
// Jobs: /tmp/cbm/jobs.txt "<level>:<mode>[:shot]" separated by spaces, newline at the end. F = stand 10 s, S = sample plan wave by wave
// (L14, L28, L30), P = whole plan in one BLAST, R<n> = n random taps from the opening view, X<n> / Z<n> = n TNT on the T2 stone (L30), T<n> = WT
// drums side (L28), B<n> = n TNT on V's back pier cluster (Unity x-, z+ = web x-, z-), nearest the corner first (L14, U-207), Q<n> = L14 plan entries 12.. (the bare back faces) only, one wave, houses untouched. G<n> (U-264, L45g) = n TNT on each of plan[0] and plan[1] (the z+ glass panes), one wave; L45 S = L45g waves [0,1] / [2..7] / [8..11] (K/N/U below are the old 30/12 L45 piers). M (U-236 L49, web solW mop-up) = wave 1 the whole plan, wave 2 one TNT on the x+ face of the first standing ground-storey member of every building still up, then stop. U-301 (PREP 322), any level: W<k> = the first k plan entries in one BLAST, then stop (the wave-1 rule: a workshop plan must not win its wave 1 with <= 1/3 of the TNT); V<n1>,<n2>,... = the plan split into waves of n1, n2, ... entries in plan order (a workshop level's solW: its plan is solW[0] + solW[1] + ...), e.g. "48:V8,8". <level> is the play POSITION (PlayLevel index + 1), not the file slot (or "L<slot>", see below). A job "size:<w>x<h>" (no level) sets the Game view, e.g. "size:1320x2868 48:F". Results /tmp/cbm/out.txt, last line DONE. Back up the save first; close any open level when done.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var fWave = tG.GetField("wave", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string outp = "/tmp/cbm/out.txt"; string jf = "/tmp/cbm/jobs.txt"; string jobTxt = System.IO.File.ReadAllText(jf); System.IO.File.WriteAllText(outp, "");
System.Func<string, List<string>> parse = (t) => new List<string>(t.Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
var jobs = parse(jobTxt); bool doneW = false; double tPoll = 0;
// U-301 (PREP 01/01 23:06): <level> may be "L<file slot>" (e.g. "L52:F"): the job finds the level's play position itself, so a job list
// stays right while new levels play after LevelData.Order in file order (a level not on the path prints "<job> NOSLOT"). The first line
// of the results is the path from position 46 on, "map 46=L46 47=L47 48=L49 ...". Mode C = the opening-view framing only (the "cam"
// part of an F line), no 10 s stand: the second Game view size of a batch. Mode H<i>x<n>[+<i>x<n>...] = one wave, n TNT on block i
// (the level file's block index, the "i" of its plan entries) on the block face turned to the camera, 35 % up: a cheap-win probe
// (e.g. L62 "H29x4+30x4" = 4 + 4 on section B's two thin columns, a web win at 90 % with 8 of 24 TNT).
// U-301 (PREP 02/01): mode Y[<plan>][~] = waves from /tmp/cbm/solw/L<file slot>.txt, written by unity/tools/levelgen/solw.js from the
// workshop page: "Y" = the whole L.solW (the level JSON "plan" of L81-L100 is wave 1 only), "Y~" = each wave as the web picked it when
// that wave started (L73: the start pick of wave 3 is dead by then), "Y<probe>" = a named one-wave probe (w<k>, one, L72 cheap8 ...).
System.Func<string> posMap = () => { var sb = new System.Text.StringBuilder("map"); var lvs = CityBlast.App.I.levels;
  for (int i = 45; i < lvs.Count; i++) sb.Append(" " + (i + 1) + "=L" + lvs[i].slot); return sb.ToString(); };
System.Func<string, int> posOf = (tok) => { if (!tok.StartsWith("L")) return int.Parse(tok); int sl = int.Parse(tok.Substring(1)); var lvs = CityBlast.App.I.levels;
  for (int i = 0; i < lvs.Count; i++) if (lvs[i].slot == sl) return i + 1; return -1; };
System.IO.File.WriteAllText(outp, posMap() + "\n");
int k = 0, stage = 0, lastW = 0; double t0 = 0; string log = ""; bool mid = false, plan = false; var rnd = new System.Random(7);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
// U-301 (PREP 322): job "size:<w>x<h>" sets the Game view to that fixed size (added when missing, as crisp.cs does), waits 1 s, then
// the next job; a level started after it frames at that size (the "cam<w>x<h>" of its line says what the camera had).
var gvEa = typeof(Editor).Assembly; var gvT = gvEa.GetType("UnityEditor.GameView"); var gvTS = gvEa.GetType("UnityEditor.GameViewSizes"); var gvTZ = gvEa.GetType("UnityEditor.GameViewSize"); var gvTT = gvEa.GetType("UnityEditor.GameViewSizeType");
System.Func<int, int, string> gvSet = (gw, gh) => {
  var sizes = typeof(ScriptableSingleton<>).MakeGenericType(gvTS).GetProperty("instance").GetValue(null, null);
  var grp = gvTS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), at = -1;
  for (int i = 0; i < cnt && at < 0; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)gvTZ.GetProperty("width").GetValue(z, null) == gw && (int)gvTZ.GetProperty("height").GetValue(z, null) == gh) at = i; }
  if (at < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new object[] { System.Activator.CreateInstance(gvTZ, new object[] { System.Enum.Parse(gvTT, "FixedResolution"), gw, gh, "iPhone " + gw + "x" + gh }) }); at = cnt; }
  var gv = EditorWindow.GetWindow(gvT); gvT.GetProperty("selectedSizeIndex", BF).SetValue(gv, at, null); return "size " + gw + "x" + gh + " (index " + at + ")"; };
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
    if (now()-tPoll > 1) { tPoll = now(); string t = System.IO.File.ReadAllText(jf); if (t != jobTxt && t.EndsWith("\n")) { jobTxt = t; jobs = parse(t); k = 0; stage = 0; doneW = false; System.IO.File.WriteAllText(outp, posMap() + "\n"); } }
    return; }
  var pr = jobs[k].Split(':');
  if (pr[0] == "size") {
    if (stage == 0) { var wh = pr[1].Split('x'); System.IO.File.AppendAllText(outp, jobs[k] + " -> " + gvSet(int.Parse(wh[0]), int.Parse(wh[1])) + "\n"); t0 = now(); stage = 9; return; }
    if (now() - t0 > 1.0) { k++; stage = 0; } return; }
  int lv = posOf(pr[0]); string mode = pr[1]; string shot = pr.Length > 2 ? pr[2] : "";
  if (lv < 1) { System.IO.File.AppendAllText(outp, jobs[k] + " NOSLOT\n"); k++; stage = 0; return; }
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
      if (mode == "C") { System.IO.File.AppendAllText(outp, jobs[k]+log+"\n"); k++; stage = 0; return; }
      if (mode == "F") { if (g.sim.gameT < 10 && now()-t0 < 60) return; System.IO.File.AppendAllText(outp, jobs[k]+log+" -> stand bonds "+g.sim.alivBonds+" score "+(g.sim.Score()*100).ToString("0.00")+" fuel "+g.sim.fuelBooms+" gameT "+g.sim.gameT.ToString("0.0")+bld(g)+"\n"); k++; stage = 0; return; }
      if (w > 1) log += " | W"+(w-1)+"="+(g.sim.Score()*100).ToString("0.0")+"/k"+(g.sim.Collateral()*100).ToString("0.0")+"/f"+g.sim.fuelBooms+bld(g);
      if (mEnd != null) mEnd.Invoke(g, null);
      int placed = 0; char mc = mode[0];
      if (mc == 'M') {
        if (w > 2) { stage = 2; return; }
        if (w == 1) foreach (var kv in g.L.plan) { var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
          var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
          if ((bool)mPlace.Invoke(g, new object[]{ m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
        else { var seen = new HashSet<string>();
          foreach (var m in g.sim.blocks) { if (m.anchor || m.keep || m.prop || m.d == null || m.dead || m.rb == null || m.d.floor != 0 || m.spawn.y - m.P.y > 1.5f || seen.Contains(m.d.bid)) continue;
            seen.Add(m.d.bid); if ((bool)mPlace.Invoke(g, new object[]{ m, m.P + m.Q * new Vector3(m.half.x, 0, 0), (m.Q * Vector3.right).normalized })) placed++; } }
      } else
      if (mc == 'Y') { // U-301 (PREP 02/01): a side plan of unity/tools/levelgen/solw.js, /tmp/cbm/solw/L<file slot>.txt, lines
        // "<plan> <wave> <block> <x> <y> <z>" (web frame, the point on the block at its pose in the level file, as "plan"). Y = plan "sol"
        // (L.solW, every wave resolved at level start), Y~ = "sol~" (each wave resolved on the web when it starts: L73 needs it),
        // Y<name> / Y<name>~ = a probe (e.g. L72 "Ycheap8"). No file / no such plan: the line says NOPLAN.
        string pn = mode.Length > 1 ? mode.Substring(1) : "sol"; if (pn == "~") pn = "sol~";
        string yf = "/tmp/cbm/solw/L" + g.L.slot + ".txt"; var ci = System.Globalization.CultureInfo.InvariantCulture;
        var yw = new List<List<KeyValuePair<int, Vector3>>>();
        if (System.IO.File.Exists(yf)) foreach (var ln in System.IO.File.ReadAllLines(yf)) { var t = ln.Split(' ');
          if (t.Length < 6 || t[0] != pn) continue; int wi = int.Parse(t[1]) - 1; while (yw.Count <= wi) yw.Add(new List<KeyValuePair<int, Vector3>>());
          yw[wi].Add(new KeyValuePair<int, Vector3>(int.Parse(t[2]), new Vector3(float.Parse(t[3], ci), float.Parse(t[4], ci), -float.Parse(t[5], ci)))); }
        if (yw.Count == 0) { log += " NOPLAN " + pn + " (" + yf + ")"; stage = 2; return; }
        if (w > yw.Count) { stage = 2; return; }
        foreach (var kv in yw[w-1]) { if (kv.Key < 0 || kv.Key >= g.sim.blocks.Count) continue; var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
          var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
          if ((bool)mPlace.Invoke(g, new object[]{ m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
      } else
      if (mc == 'S' || mc == 'P' || mc == 'Q' || mc == 'G' || mc == 'W' || mc == 'V') {
        int[][] W = lv == 45 ? new[]{ new[]{0,1}, new[]{2,3,4,5,6,7}, new[]{8,9,10,11} } : lv == 44 ? new[]{ new[]{0,1,2}, new[]{3,4,5,6} } : lv == 30 ? new[]{ new[]{0,1,2,3,4,5,6,7}, new[]{8,9,10,11,12,13} } : lv == 28 ? new[]{ new[]{0,1,2}, new[]{3,4}, new[]{5,6,7,8,9,10} } : lv == 14 ? new[]{ new[]{0,1,2,3,4,5,6,7,8,9,10,11}, new[]{12,13,14,15,16,17,18,19} } : new int[0][];
        if (mc == 'Q') { int qn = int.Parse(mode.Substring(1)); var al = new List<int>(); for (int i = 12; i < 12 + qn && i < g.L.plan.Count; i++) al.Add(i); W = new[]{ al.ToArray() }; }
        if (mc == 'G') { int gn = int.Parse(mode.Substring(1)); var al = new List<int>(); for (int r = 0; r < gn; r++) { al.Add(0); al.Add(1); } W = new[]{ al.ToArray() }; }
        if (mc == 'P') { var al = new List<int>(); for (int i=0;i<g.L.plan.Count;i++) al.Add(i); W = new[]{ al.ToArray() }; }
        if (mc == 'W') { int wn = int.Parse(mode.Substring(1)); var al = new List<int>(); for (int i = 0; i < wn && i < g.L.plan.Count; i++) al.Add(i); W = new[]{ al.ToArray() }; }
        if (mc == 'V') { var vl = new List<int[]>(); int at = 0;
          foreach (var vs in mode.Substring(1).Split(',')) { int cnt = int.Parse(vs); var al = new List<int>(); for (int i = 0; i < cnt && at < g.L.plan.Count; i++) al.Add(at++); if (al.Count > 0) vl.Add(al.ToArray()); }
          W = vl.ToArray(); }
        if (w > W.Length) { stage = 2; return; }
        foreach (int i in W[w-1]) { var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
          var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
          if ((bool)mPlace.Invoke(g, new object[]{ m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
      } else {
        if (w > 1) { stage = 2; return; }
        int N = mode.Length > 1 && mc != 'H' ? int.Parse(mode.Substring(1)) : 0;
        if (lv == 45 && (mc == 'K' || mc == 'N' || mc == 'U')) { // L45 G piers 1..6 (web x -10.5/-4/2.5, z -9.5/-2.5): K = trap x+ [z+]+[z-] 3+3, N = not adjacent z+ [x-]+[x+] 3+3, U = 1 on the outer face of each pier
          var e0 = g.L.plan[0]; float zf = Mathf.Sign(e0.Value.z - g.sim.blocks[e0.Key].d.p.z); // z+ (web) face side in Unity
          var jl = new List<int[]>(); // {block, dirX, dirZ(web), n}
          if (mc == 'K') { jl.Add(new[]{6,1,0,3}); jl.Add(new[]{5,1,0,3}); }
          else if (mc == 'N') { jl.Add(new[]{2,0,1,3}); jl.Add(new[]{6,0,1,3}); }
          else { jl.Add(new[]{1,-1,0,1}); jl.Add(new[]{2,0,1,1}); jl.Add(new[]{3,0,-1,1}); jl.Add(new[]{4,0,1,1}); jl.Add(new[]{5,1,0,1}); jl.Add(new[]{6,1,0,1}); }
          foreach (var j in jl) { var m = g.sim.blocks[j[0]]; if (m.dead || m.rb == null) continue; var dl = new Vector3(j[1], 0, j[2] * zf);
            var lp = m.d.p + dl * 1.0f; lp.y = e0.Value.y; var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (lp - m.d.p));
            for (int r = 0; r < j[3]; r++) if ((bool)mPlace.Invoke(g, new object[]{ m, pw, dl })) placed++; } }
        else if (mc == 'H') { // U-301: H<i>x<n>+<i>x<n>... (header): n TNT on block i, on its face turned to the camera, 35 % up
          foreach (var hs in mode.Substring(1).Split('+')) { var hp = hs.Split('x'); int bi = int.Parse(hp[0]), bn = hp.Length > 1 ? int.Parse(hp[1]) : 1;
            if (bi < 0 || bi >= g.sim.blocks.Count) { log += " H" + bi + "?"; continue; } var m = g.sim.blocks[bi]; if (m.dead || m.rb == null || m.anchor || m.keep) { log += " H" + bi + "skip"; continue; }
            var tc = Camera.main.transform.position - m.P; tc.y = 0; Vector3 ax = m.Q * Vector3.right, az = m.Q * Vector3.forward;
            float dx = Vector3.Dot(tc, ax), dz = Vector3.Dot(tc, az); bool useX = Mathf.Abs(dx) >= Mathf.Abs(dz);
            Vector3 nrm = useX ? ax * Mathf.Sign(dx) : az * Mathf.Sign(dz); float ext = useX ? m.half.x : m.half.z;
            var pw = m.P + nrm * ext - Vector3.up * (0.3f * m.half.y);
            int got = 0; for (int r = 0; r < bn; r++) if ((bool)mPlace.Invoke(g, new object[]{ m, pw, nrm })) got++;
            placed += got; log += " H" + bi + (m.d != null ? "/" + m.d.bid : "") + "x" + got; } }
        else if (mc == 'R') { for (int tr = 0; tr < 6000 && placed < N; tr++) { RaycastHit h; if (!Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3((float)rnd.NextDouble()*1080f, (float)rnd.NextDouble()*1920f, 0)), out h, 500f)) continue; if (h.point.y > 9f) continue;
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