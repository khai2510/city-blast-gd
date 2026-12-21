// U-122 tap grid: the BODY of an MCP execute_code call (Play mode, phone Game view). Not in Assets, Unity never compiles it. Ran 21/12 (L1-30, all OK).
// Jobs: /tmp/cbm/tap.txt = "<step pt> <level> <level> ..." e.g. "12 1 2 3" (newline at the end). Results: /tmp/cbm/tap-out.txt, last line DONE (or ERR ...).
// Per level, 8 yaws (45 deg apart round the pad; the camera is turned inside one callback and put back, the rig never sees it), a grid over the screen:
//   truth = first DRAWN mesh on the ray, asked from PhysX with temporary MeshColliders on layer 31 (independent of Game's own triangle test);
//   counted = the truth is a member that takes TNT; new = Game.Aim gives a placeable member; old = the pick before U-122 (collider, 22 pt rings, SitOnLook);
//   off = Aim's point is > 0.05 m from the truth point while nothing was snapped (same member). ms = Aim alone (avg / max).
// Each off point is listed as "yaw x,y(pt) key o <truth - aim, m> cos <truth face . ray>".
// A few missed points per level are listed as "yaw x,y(pt) key" for the screenshots. Nothing is placed, no save write.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", BF);
var mAim = tG.GetMethod("Aim", BF); var mPick = tG.GetMethod("PickAt", BF); var mSit = tG.GetMethod("SitOnLook", BF);
string o = "/tmp/cbm/tap-out.txt"; System.IO.File.WriteAllText(o, "");
var a = System.IO.File.ReadAllText("/tmp/cbm/tap.txt").Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries);
float stepPt = float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture); int k = 1, stage = 0, yaw = 0; double t0 = 0;
int n = 0, okN = 0, okO = 0, off = 0, edge = 0, missN = 0; double msSum = 0, msMax = 0, missMsSum = 0, missMsMax = 0; string bad = ""; string per = ""; string offs = "";
System.Func<CityBlast.Member, bool> can = (m) => m != null && !m.keep && !m.anchor && !m.dead && m.go != null;
EditorApplication.CallbackFunction cb = null;
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= a.Length) { System.IO.File.AppendAllText(o, "DONE\n"); EditorApplication.update -= cb; return; }
  int lv = int.Parse(a[k]);
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv - 1, true, true); t0 = EditorApplication.timeSinceStartup; stage = 1; yaw = 0; n = okN = okO = off = edge = missN = 0; msSum = msMax = missMsSum = missMsMax = 0; bad = ""; per = ""; offs = ""; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv - 1 || g.phase != CityBlast.Game.Phase.Plan || EditorApplication.timeSinceStartup - t0 < 2.5) {
    if (EditorApplication.timeSinceStartup - t0 > 60) { System.IO.File.AppendAllText(o, "L" + lv + " NOLOAD\n"); k++; stage = 0; } return; }
  var cam = Camera.main; var ct = cam.transform; var p0 = ct.position; var q0 = ct.rotation;
  var pivot = new Vector3(g.L.padX, 0f, g.L.padZ); float scale = CityBlast.UI.Scale;
  var tmp = new GameObject("tapgrid"); var owner = new Dictionary<Collider, CityBlast.Member>();
  try {
    ct.RotateAround(pivot, Vector3.up, 45f * yaw);
    foreach (var m in g.sim.blocks) { if (m.dead || m.go == null) continue;
      foreach (var mf in m.go.GetComponentsInChildren<MeshFilter>(false)) { var mr = mf.GetComponent<MeshRenderer>(); if (mr == null || !mr.enabled || mf.sharedMesh == null) continue;
        var c = new GameObject("t"); c.layer = 31; c.transform.SetParent(tmp.transform, false); c.transform.SetPositionAndRotation(mf.transform.position, mf.transform.rotation);
        c.transform.localScale = mf.transform.lossyScale; var mc = c.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; owner[mc] = m; } }
    Physics.SyncTransforms();
    var pts = new List<Vector2>(); var hits = new List<RaycastHit>(); var own = new List<CityBlast.Member>(); var missPts = new List<Vector2>();
    for (float y = stepPt; y < cam.pixelHeight / scale; y += stepPt) for (float x = stepPt; x < cam.pixelWidth / scale; x += stepPt) {
      RaycastHit h; var s = new Vector2(x, y) * scale;
      if (!Physics.Raycast(cam.ScreenPointToRay(s), out h, 500f, 1 << 31)) { missPts.Add(s); continue; }
      var m = owner[h.collider]; if (!can(m)) { missPts.Add(s); continue; } pts.Add(s); hits.Add(h); own.Add(m); }
    tmp.SetActive(false); Physics.SyncTransforms();
    int n0 = n, a0 = okN, b0 = okO; var offI = new List<int>(); var offP = new List<Vector3>(); var offM = new List<CityBlast.Member>();
    for (int i = 0; i < pts.Count; i++) {
      n++;
      var ar = new object[]{ pts[i], null, null, null, null }; var sw = System.Diagnostics.Stopwatch.StartNew(); mAim.Invoke(g, ar); double ms = sw.Elapsed.TotalMilliseconds;
      msSum += ms; if (ms > msMax) msMax = ms; var m = ar[1] as CityBlast.Member;
      if (can(m)) { okN++; if (m == own[i] && Vector3.Distance((Vector3)ar[2], hits[i].point) > 0.05f) { offI.Add(i); offP.Add((Vector3)ar[2]); offM.Add(m); } }
      else if (bad.Length < 400) bad += " " + (45 * yaw) + " " + Mathf.RoundToInt(pts[i].x / scale) + "," + Mathf.RoundToInt(pts[i].y / scale) + " " + own[i].d.key + ";";
      // the pick before U-122
      var pr = new object[]{ pts[i], null, null, null }; bool hit = (bool)mPick.Invoke(g, pr);
      if (!hit) { float[] R = { 7.5f, 15f, 22f }; for (int r = 0; r < 3 && !hit; r++) for (int e = 0; e < (r > 0 ? 12 : 8); e++) { float an = e / (r > 0 ? 12f : 8f) * 6.2832f + r * 0.26f;
          pr = new object[]{ pts[i] + new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * R[r] * scale, null, null, null }; if ((bool)mPick.Invoke(g, pr) && can(pr[1] as CityBlast.Member)) { hit = true; break; } } }
      if (hit && can(pr[1] as CityBlast.Member)) { var sr = new object[]{ pr[1], pr[2], pr[3] }; if ((bool)mSit.Invoke(g, sr)) okO++; }
    }
    for (int i = 0; i < missPts.Count; i++) {
      missN++;
      var ar = new object[]{ missPts[i], null, null, null, null }; var sw = System.Diagnostics.Stopwatch.StartNew(); mAim.Invoke(g, ar); double ms = sw.Elapsed.TotalMilliseconds;
      missMsSum += ms; if (ms > missMsMax) missMsMax = ms;
    }
    // edge = the truth itself flips to Aim's face when its ray moves half a pixel: the tap is on the very edge of a face, both are right
    if (offI.Count > 0) { tmp.SetActive(true); Physics.SyncTransforms();
      for (int q = 0; q < offI.Count; q++) { int i = offI[q]; bool near = false; var r0 = cam.ScreenPointToRay(pts[i]); float da = Vector3.Distance(r0.origin, offP[q]);
        for (int e = 0; e < 8 && !near; e++) { RaycastHit h; var rj = cam.ScreenPointToRay(pts[i] + new Vector2(Mathf.Cos(e * 0.7854f), Mathf.Sin(e * 0.7854f)) * 0.5f);
          near = Physics.Raycast(rj, out h, 500f, 1 << 31) && Mathf.Abs(h.distance - da) <= 0.05f; }
        if (near) edge++; else off++;
        if (offs.Length < 500) offs += (near ? " edge " : " OFF ") + (45 * yaw) + " " + Mathf.RoundToInt(pts[i].x / scale) + "," + Mathf.RoundToInt(pts[i].y / scale) + " " + offM[q].d.key + " o " + (hits[i].distance - da).ToString("0.000") + " cos " + Vector3.Dot(hits[i].normal, r0.direction).ToString("0.000") + ";"; } }
    per += " " + (45 * yaw) + ":" + (n - n0) + "/" + (okN - a0) + "/" + (okO - b0);
  } finally { ct.SetPositionAndRotation(p0, q0); UnityEngine.Object.DestroyImmediate(tmp); Physics.SyncTransforms(); }
  yaw++;
  if (yaw >= 8) { float d = Mathf.Max(1, n), dm = Mathf.Max(1, missN);
    System.IO.File.AppendAllText(o, "L" + lv + " points " + n + " new " + (100f * okN / d).ToString("0.00") + "% old " + (100f * okO / d).ToString("0.00") + "% off>0.05 " + off + " edge " + edge + " ms avg " + (msSum / d).ToString("0.00") + " max " + msMax.ToString("0.0") + " miss(" + missN + ") avg " + (missMsSum / dm).ToString("0.00") + " max " + missMsMax.ToString("0.0") + " | yaw:points/new/old" + per + " | missed" + bad + " | off" + offs + "\n");
    k++; stage = 0; }
} catch (System.Exception e) { System.IO.File.AppendAllText(o, "ERR " + e + "\n"); EditorApplication.update -= cb; } };
EditorApplication.update += cb; return "on " + (a.Length - 1);
