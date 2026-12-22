// U-194 hang scan: the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it.
// Jobs: /tmp/cbm/hang-jobs.txt "<level>[:shot[:R<n>]]" (default whole plan) separated by spaces, newline at the end. Each level: whole plan in one BLAST, wait until
// the wave ends (or 25 s) + 3 s, then count (a) "body hang": a live, non-anchor body that is still (v < 0.05), not on the ground, moved
// > 0.4 m from its spawn, whose box moved 0.12 m down touches no other collider (OverlapBox), (b) "decor hang": a visible decor piece (kd *, footprint >= 4 m2, bottom
// > 0.8 m) with no collider (its host counts) within 0.8 m under the middle 80 % of its footprint
// that was not so before the BLAST. Sim.sharedMinArea = 1e9f before a level switches U-194 off (A/B). Results /tmp/cbm/hang-out.txt, DONE.
// Back up the save first (blastRush.save.v2); close any open level when done.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var fWave = tG.GetField("wave", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string outp = "/tmp/cbm/hang-out.txt"; string jf = "/tmp/cbm/hang-jobs.txt"; System.IO.File.WriteAllText(outp, "");
var jobs = new List<string>(System.IO.File.ReadAllText(jf).Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
int k = 0, stage = 0; double t0 = 0; bool doneW = false;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
var preHang = new HashSet<MeshRenderer>(); bool isPre = false;   // decor already "floating" in the intact building (cantilevers, open halls) is design
System.Func<CityBlast.Game, string> scan = (g) => {
  int bh = 0, dh = 0; string det = "";
  foreach (var m in g.sim.blocks) {
    if (m.anchor || m.rb == null || m.rb.isKinematic || m.go == null) continue;   // dead rubble keeps its body and its decor
    RaycastHit h;
    bool held = false;
    foreach (var c in Physics.OverlapBox(m.P + Vector3.down * 0.12f, m.half * 0.98f, m.Q, ~0, QueryTriggerInteraction.Ignore)) if (c.attachedRigidbody != m.rb) { held = true; break; }
    if (m.rb.linearVelocity.magnitude < 0.05f && m.P.y > m.half.y + 0.3f && (m.P - m.spawn).magnitude > 0.4f && !held) {
      bh++; if (det.Length < 600) det += " B" + m.i + (m.d != null ? m.d.key : "frag") + "@" + m.P.y.ToString("0.0"); }
    foreach (var r in m.go.GetComponentsInChildren<MeshRenderer>()) {
      if (!r.enabled || !r.gameObject.activeInHierarchy || !r.gameObject.name.StartsWith("kd ")) continue;
      var b = r.bounds; if (b.min.y < 0.8f || b.size.x * b.size.z < 4f) continue;   // small trim cannot read as a floating floor
      bool under = Physics.CheckBox(new Vector3(b.center.x, b.min.y - 0.4f, b.center.z), new Vector3(b.extents.x * 0.8f, 0.42f, b.extents.z * 0.8f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
      bool hit = Physics.Raycast(new Vector3(b.center.x, b.min.y, b.center.z), Vector3.down, out h, 30f, ~0, QueryTriggerInteraction.Ignore);
      if (!under && isPre) { preHang.Add(r); continue; }
      if (!under && !preHang.Contains(r)) { dh++; if (det.Length < 900) det += " D" + m.i + (m.d != null ? m.d.key : "") + "/" + r.gameObject.name + "@" + b.min.y.ToString("0.0") + "gap" + (hit ? h.distance.ToString("0.0") : ">30") + "sz" + b.size.x.ToString("0") + "x" + b.size.z.ToString("0"); }
    }
  }
  return " shared " + g.sim.sharedDecorCount + "/hid" + g.sim.sharedDecorHidden + " bodyHang " + bh + " decorHang " + dh + det; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { if (!doneW) { doneW = true; System.IO.File.AppendAllText(outp, "DONE\n"); EditorApplication.update -= cb; } return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); string shot = pr.Length > 1 ? pr[1] : "";
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv-1, true, true); t0 = now(); stage = 1; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv-1 || g.L == null) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOLOAD\n"); k++; stage = 0; } return; }
  int w = (int)fWave.GetValue(g);
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || w < 1 || now()-t0 < 2.5) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOPLAN\n"); k++; stage = 0; } return; }
    preHang.Clear(); isPre = true; string pre = scan(g); isPre = false;
    if (mEnd != null) mEnd.Invoke(g, null);
    int placed = 0; string md = pr.Length > 2 ? pr[2] : "P";
    if (md[0] == 'R') { int N = int.Parse(md.Substring(1)); var rnd = new System.Random(lv * 1000 + k);   // R<n>: n random taps from the opening view
      for (int tr = 0; tr < 6000 && placed < N; tr++) { RaycastHit h; if (!Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3((float)rnd.NextDouble()*Screen.width, (float)rnd.NextDouble()*Screen.height, 0)), out h, 500f)) continue;
        foreach (var m in g.sim.blocks) if (m.rb != null && m.rb == h.collider.attachedRigidbody) { if (!m.anchor && !m.keep && !m.prop && (bool)mPlace.Invoke(g, new object[]{ m, h.point, h.normal })) placed++; break; } } }
    else for (int i = 0; i < g.L.plan.Count; i++) { var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
      var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
      if ((bool)mPlace.Invoke(g, new object[]{ m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
    System.IO.File.AppendAllText(outp, jobs[k] + " pre:" + pre + " p" + placed + "\n");
    mBlast.Invoke(g, null); t0 = now(); stage = 2; return; }
  if (stage == 2) {
    bool end = now()-t0 > 4 && (g.phase == CityBlast.Game.Phase.Plan || g.phase == CityBlast.Game.Phase.Done);
    if (end || now()-t0 > 25) { stage = 3; t0 = now(); }
    return; }
  if (stage == 3 && now()-t0 > 3) {
    if (shot != "") ScreenCapture.CaptureScreenshot("/tmp/cbm/" + shot + "-end.png");
    System.IO.File.AppendAllText(outp, jobs[k] + " post: score " + (g.sim.Score()*100).ToString("0.0") + scan(g) + "\n");
    stage = 4; t0 = now(); return; }
  if (stage == 4 && now()-t0 > 0.7) { k++; stage = 0; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR "+e+"\n"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " save " + PlayerPrefs.GetString("blastRush.save.v2","").Length;
