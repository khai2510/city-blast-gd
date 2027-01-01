// U-325 (PREP 320): the BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets. C# 6.
// (1) two quick taps ~40 px apart at the start of a level are two TNT, not a pinch (tester vòng 2 bản 108, L13: the view ran
//     far out); a real pinch still zooms. Fingers are fed through Game.FakePts (one list per frame, ids 9101 / 9102).
// (2) Pause > Home / Restart after the try is spent with a streak shown: the Lose card's "Lose Your Streak?" first.
// Level: position 13 (L13). Jobs in /tmp/cbm/u325-jobs.txt (one per line), default list below. <d> = "40px" or "17pt".
//   tap2:<gap>:<order>   f1 down; f1 + f2 down <gap> away; order a = f1 lifts first, b = f2 lifts first, s = same frame
//                        (each contact shifts 2-3 px as it lifts). Want: +2 TNT, zoomT / yaw / pan unchanged, no BLAST.
//                        Run k of a gap takes the k-th pair of spots (two parts, aim points >= 1.2 m apart, so a quick second tap
//                        is no double tap on the first TNT).
//   jump:<gap>:<to>      as tap2:s, but on the lift frame the fingers come <to> apart (the old bug: 40 -> 12 px = pinch-in to
//                        the far end). Want: framing unchanged (TNT count only noted).
//   pinch:out / pinch:in both fingers down 50 pt / 150 pt apart, 7 frames to 150 pt / 50 pt, both up. Want: zoomT down / up,
//                        no TNT; then one plain tap places one TNT (no state left from the pinch).
//   swap                 (review fix) three quick taps A, B, C: B comes down 40 px from A, A lifts, C comes down (far from B, the
//                        pair's distance jumps) in the next frame, both lift. Want: +3 TNT, framing unchanged (before: the new
//                        pair B-C was measured against A-B's distance and started a pinch that ate B and C).
//   dead                 (review fix) a finger rests on the town, the game pauses, it lifts while paused (no frame ends it),
//                        Resume: its id is forgotten (Game.downId empty) and a new finger's 120 pt drag sideways turns the view a
//                        quarter, no TNT (before: every later touch was a second finger: no drag, no turn, U-323's wait held).
//   streak:<n>:<how>     streak count n (step n, chest 3 paid when n >= 3) on a new L13; how = home / restart (1 TNT + BLAST,
//                        Pause after 1.5 s, the button): n >= 2 -> the warning over the pause card (its panel hidden), Keep Playing
//                        = back to the pause card (still paused, streak kept), the button again -> the warning, Give Up Streak
//                        -> Home / the level again with the streak 0; n < 2 -> straight on. noblast = Pause > Home with no BLAST
//                        (the try not spent): straight Home, streak kept. old = L13 already beaten: straight Home, streak kept.
// The real save (PlayerPrefs string + Save.D) and Game.FakePts are put back at the end. Writes /tmp/cbm/u325.txt: "ok"/"FAIL"
// lines, "OK n" or "FAIL bad/all", "DONE" last. Shot of the warning over the pause card: /tmp/cbm/u325-<job>-warn.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tR = typeof(CityBlast.CameraRig);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fRig = tG.GetField("rig", BF); var fCharges = tG.GetField("charges", BF); var fStock = tG.GetField("stock", BF); var fPaused = tG.GetField("paused", BF);
var fZoomT = tR.GetField("zoomT", BF); var fYaw = tR.GetField("baseYaw", BF); var fPan = tR.GetField("panT", BF); var fZMin = tR.GetField("zMin", BF); var fZMax = tR.GetField("zMax", BF);
var mAim = tG.GetMethod("Aim", BF); var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mPause = tG.GetMethod("Pause", BF); var fDownId = tG.GetField("downId", BF);
foreach (var o in new object[] { fGame, fBusy, fRig, fCharges, fStock, fPaused, fZoomT, fYaw, fPan, fZMin, fZMax, mAim, mPlace, mBlast, mEnd, mPause, fDownId })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u325.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.IO.File.WriteAllText("/tmp/cbm/u325-save.txt", save0);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F3 = v => v.ToString("0.000", inv);
const int IDX = 12;   // position 13 = L13
string jf = "/tmp/cbm/u325-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "tap2:40px:a", "tap2:40px:b", "tap2:40px:s", "tap2:40px:a", "tap2:40px:b", "tap2:40px:s", "tap2:40px:a", "tap2:40px:b", "tap2:40px:s", "tap2:40px:a",
      "tap2:40pt:a", "tap2:40pt:s", "jump:40px:12px", "jump:17pt:5pt", "jump:50pt:40pt", "swap", "dead", "pinch:out", "pinch:in",
      "streak:4:home", "streak:4:restart", "streak:0:home", "streak:4:noblast", "streak:4:old" };
int k = 0, stage = 0, sub = 0; double t0 = 0, tJob = 0; string line = "";
var runOf = new Dictionary<string, int>();   // k-th run of a gap -> k-th pair of spots
float z0 = 0f, yaw0 = 0f, pan0 = 0f; int live0 = 0, stock0 = 0;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, CityBlast.CameraRig> rigOf = g => fRig.GetValue(g) as CityBlast.CameraRig;
System.Func<CityBlast.Game, float> zoomOf = g => (float)fZoomT.GetValue(rigOf(g));
System.Func<CityBlast.Game, string> frame = g => { var r = rigOf(g); return "zoomT " + F3((float)fZoomT.GetValue(r)) + " yaw " + F3((float)fYaw.GetValue(r)) + " pan " + F3((float)fPan.GetValue(r))
  + " (zMin " + F3((float)fZMin.GetValue(r)) + " zMax " + F3((float)fZMax.GetValue(r)) + ")"; };
System.Func<CityBlast.Game, bool> sameFrame = g => { var r = rigOf(g);
  return Mathf.Abs((float)fZoomT.GetValue(r) - z0) < 0.01f && Mathf.Abs((float)fYaw.GetValue(r) - yaw0) < 0.001f && Mathf.Abs((float)fPan.GetValue(r) - pan0) < 0.01f; };
System.Func<CityBlast.Game, int> live = g => { int n = 0; foreach (var o in (System.Collections.IList)fCharges.GetValue(g)) { var f = o.GetType().GetField("fired"); if (!(bool)f.GetValue(o)) n++; } return n; };
System.Func<CityBlast.Game, int> fired = g => { int n = 0; foreach (var o in (System.Collections.IList)fCharges.GetValue(g)) { var f = o.GetType().GetField("fired"); if ((bool)f.GetValue(o)) n++; } return n; };
System.Func<CityBlast.Game, int> stockOf = g => (int)fStock.GetValue(g);
// the part a tap at s takes (Game.Aim, as a finger): null = none / a protected one / decor
System.Func<CityBlast.Game, Vector2, object[]> aim = (g, s) => {
  var a = new object[] { s, null, Vector3.zero, Vector3.up, false };
  if (!(bool)mAim.Invoke(g, a)) return null;
  var m = a[1] as CityBlast.Member; if (m == null || m.keep || m.anchor || m.dead || m.prop) return null;
  return a; };
System.Func<string, float> px = spec => spec.EndsWith("pt") ? float.Parse(spec.Substring(0, spec.Length - 2), inv) * CityBlast.UI.Scale : float.Parse(spec.Replace("px", ""), inv);
// pairs of spots gap px apart on two parts whose aim points are >= 1.2 m apart (a TNT within 0.8 m of the second tap would make
// it a double tap = BLAST), nearest to the middle of the screen first
System.Func<CityBlast.Game, float, List<Vector2[]>> pairs = (g, gap) => {
  var cam = Camera.main; var c0 = new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.5f); var cand = new List<Vector2>();
  foreach (var b in g.sim.blocks) {
    if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !g.sim.Standing(b)) continue;
    var s = cam.WorldToScreenPoint(b.P); if (s.z <= 0) continue;
    if (s.x < cam.pixelWidth * 0.15f || s.x > cam.pixelWidth * 0.85f || s.y < cam.pixelHeight * 0.25f || s.y > cam.pixelHeight * 0.8f) continue;
    cand.Add(new Vector2(s.x, s.y)); }
  cand.Sort((x, y) => Vector2.Distance(x, c0).CompareTo(Vector2.Distance(y, c0)));
  var res = new List<Vector2[]>();
  foreach (var s1 in cand) {
    var a1 = aim(g, s1); if (a1 == null) continue;
    for (int i = 0; i < 16; i++) {
      float th = i * Mathf.PI / 8f; var s2 = s1 + new Vector2(Mathf.Cos(th), Mathf.Sin(th)) * gap;
      var a2 = aim(g, s2); if (a2 == null || a2[1] == a1[1] || Vector3.Distance((Vector3)a1[2], (Vector3)a2[2]) < 1.2f) continue;
      res.Add(new[] { s1, s2 }); break; }
    if (res.Count >= 12) break; }
  return res; };
System.Func<int, Vector2, bool, bool, CityBlast.Pt> P = (id, pos, began, ended) => new CityBlast.Pt { id = id, pos = pos, began = began, ended = ended };
System.Action<CityBlast.Pt[]> feed = pts => CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt>(pts));
System.Action<CityBlast.Game> mark = g => { var r = rigOf(g); z0 = (float)fZoomT.GetValue(r); yaw0 = (float)fYaw.GetValue(r); pan0 = (float)fPan.GetValue(r); live0 = live(g); stock0 = stockOf(g); };
System.Func<Transform> pauseT = () => CityBlast.UI.root != null ? CityBlast.UI.root.Find("pause") : null;
System.Func<Transform, string, UnityEngine.UI.Button> btnIn = (root, n) => { if (root == null) return null;
  foreach (var b in root.GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == n && b.gameObject.activeInHierarchy && b.IsInteractable()) return b; return null; };
System.Func<Transform, string> texts = t => { if (t == null) return "-"; var s = ""; foreach (var tx in t.GetComponentsInChildren<UnityEngine.UI.Text>(false)) s += (s == "" ? "" : " / ") + tx.text; return s; };
System.Func<string> streakS = () => { var s = CityBlast.Save.D.shop.streak; return "count " + s.count + " step " + s.step + " tried " + s.tried + " failed " + s.failed; };
System.Action clearCards = () => { if (CityBlast.UI.root == null) return;
  foreach (var n in new[] { "offerModal", "dailyModal", "chestModal" }) { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); } };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; sub = 0; CityBlast.Game.FakePts.Clear(); };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true); System.IO.File.Delete("/tmp/cbm/u325-save.txt");
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], a1s = pr.Length > 1 ? pr[1] : "", a2s = pr.Length > 2 ? pr[2] : "";
  string nm = jobs[k];
  // 0: a fresh L13 (new level, no tutorials in the way), every job
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D; d.level = kind == "streak" && a2s == "old" ? IDX + 1 : IDX;
    d.Intro("rotate").f = 1;
    int n = kind == "streak" ? int.Parse(a1s) : 0;
    d.shop.streak = new CityBlast.StreakState { count = n, step = n, mask = n >= 3 ? 1 : 0, setDay = 0, tried = 0, failed = 0 };
    CityBlast.Save.Write(); CityBlast.Game.FakePts.Clear();
    if (k == 0) { var li = CityBlast.App.I.levels[IDX]; W("level " + (IDX + 1) + " = L" + li.slot + " " + li.name + " | UI.Scale " + F3(CityBlast.UI.Scale) + " | screen " + Screen.width + "x" + Screen.height); }
    line = "== " + nm;
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = tJob = now(); stage = 1; return; }
  var g = game();
  if (now() - tJob > 60) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage + " sub " + sub); next(); return; }
  if (stage == 1) {
    if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I)) { return; }
    if (now() - t0 < 1.0) return;
    mEnd.Invoke(g, null);
    if (kind == "streak") { stage = 20; t0 = now(); return; }
    stage = 2; t0 = now(); return; }
  // 2: feed the frames of the job
  if (stage == 2) {
    if (now() - t0 < 0.3) return;
    mark(g);
    if (kind == "tap2" || kind == "jump") {
      float gap = px(a1s); string key = kind + ":" + a1s; int rk; runOf.TryGetValue(key, out rk); runOf[key] = rk + 1;
      var ps = pairs(g, gap);
      if (ps.Count == 0) { check(nm + ": a pair of spots " + F3(gap) + " px apart", false, "none found"); next(); return; }
      var pp = ps[rk % ps.Count]; Vector2 p1 = pp[0], p2 = pp[1], u = (p2 - p1).normalized, nrm = new Vector2(-u.y, u.x);
      line += " | pair " + (rk % ps.Count) + "/" + ps.Count + " @" + F3(p1.x / Screen.width) + "," + F3(p1.y / Screen.height) + " gap " + F3(gap) + " px " + frame(g);
      feed(new[] { P(9101, p1, true, false) });
      feed(new[] { P(9101, p1, false, false), P(9102, p2, true, false) });
      if (kind == "jump") {
        float half = (gap - px(a2s)) * 0.5f;
        feed(new[] { P(9101, p1 + u * half, false, true), P(9102, p2 - u * half, false, true) });
      } else if (a2s == "a") {
        feed(new[] { P(9101, p1 + nrm * 2f + u * 1f, false, true), P(9102, p2, false, false) });
        feed(new[] { P(9102, p2 + nrm * 1f, false, false) });
        feed(new[] { P(9102, p2 + nrm * 2f - u * 2f, false, true) });
      } else if (a2s == "b") {
        feed(new[] { P(9101, p1, false, false), P(9102, p2 - nrm * 2f + u * 2f, false, true) });
        feed(new[] { P(9101, p1 + nrm * 1f, false, false) });
        feed(new[] { P(9101, p1 + nrm * 2f - u * 1f, false, true) });
      } else {
        feed(new[] { P(9101, p1 - u * 2f + nrm * 1f, false, true), P(9102, p2 + u * 2f - nrm * 2f, false, true) });
      }
      stage = 3; t0 = now(); return; }
    if (kind == "swap") {
      var ps = pairs(g, px("40px"));
      if (ps.Count == 0) { check(nm + ": a pair of spots 40 px apart", false, "none found"); next(); return; }
      Vector2 pa = ps[0][0], pb = ps[0][1]; var aa = aim(g, pa); var ab = aim(g, pb); float dab = Vector2.Distance(pa, pb);
      Vector2? pc = null;
      foreach (var q in ps) foreach (var sp in q) {
        if (pc.HasValue) break;
        float dbc = Vector2.Distance(pb, sp);
        if (dbc < px("40pt") || Mathf.Abs(dbc - dab) < px("24pt") || Vector2.Distance(pa, sp) < px("30pt")) continue;
        var ac = aim(g, sp); if (ac == null || aa == null || ab == null || ac[1] == aa[1] || ac[1] == ab[1]) continue;
        if (Vector3.Distance((Vector3)ac[2], (Vector3)aa[2]) < 1.2f || Vector3.Distance((Vector3)ac[2], (Vector3)ab[2]) < 1.2f) continue;
        pc = sp; }
      if (!pc.HasValue) { check(nm + ": a third spot far from the pair", false, "none found"); next(); return; }
      line += " | A-B " + F3(dab) + " px, B-C " + F3(Vector2.Distance(pb, pc.Value)) + " px " + frame(g);
      feed(new[] { P(9101, pa, true, false) });
      feed(new[] { P(9101, pa, false, false), P(9102, pb, true, false) });
      feed(new[] { P(9101, pa + new Vector2(1f, 2f), false, true), P(9102, pb, false, false) });
      feed(new[] { P(9102, pb, false, false), P(9103, pc.Value, true, false) });
      feed(new[] { P(9102, pb + new Vector2(1f, 0f), false, false), P(9103, pc.Value, false, false) });
      feed(new[] { P(9102, pb + new Vector2(2f, 1f), false, true), P(9103, pc.Value + new Vector2(-1f, 2f), false, true) });
      stage = 3; t0 = now(); return; }
    if (kind == "dead") {
      var cam = Camera.main; var pa = new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.42f);
      feed(new[] { P(9101, pa, true, false) }); feed(new[] { P(9101, pa, false, false) }); feed(new[] { P(9101, pa, false, false) });
      stage = 40; t0 = now(); return; }
    if (kind == "pinch") {
      var cam = Camera.main; var c = new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.5f);
      float da = (a1s == "out" ? 50f : 150f) * CityBlast.UI.Scale, db = (a1s == "out" ? 150f : 50f) * CityBlast.UI.Scale;
      line += " | pinch " + a1s + " " + F3(da) + " -> " + F3(db) + " px " + frame(g);
      for (int i = 0; i <= 7; i++) {
        float dd = Mathf.Lerp(da, db, i / 7f); var h = new Vector2(dd * 0.5f, 0f);
        feed(new[] { P(9101, c - h, i == 0, false), P(9102, c + h, i == 0, false) }); }
      var he = new Vector2(db * 0.5f, 0f);
      feed(new[] { P(9101, c - he, false, true), P(9102, c + he, false, true) });
      stage = 5; t0 = now(); return; }
    check(nm + ": known job", false, "unknown"); next(); return; }
  // 3: taps / jump: the frames are used, then 0.6 s more
  if (stage == 3) {
    if (CityBlast.Game.FakePts.Count > 0) { if (now() - t0 > 20) { check(nm + ": frames used", false, CityBlast.Game.FakePts.Count + " left"); next(); } return; }
    if (sub == 0) { sub = 1; t0 = now(); return; }
    if (now() - t0 < 0.6) return;
    string got = "live " + live0 + " -> " + live(g) + " stock " + stock0 + " -> " + stockOf(g) + " fired " + fired(g) + " phase " + g.phase + " | " + frame(g);
    check(nm + ": framing unchanged", sameFrame(g), got);
    if (kind == "tap2") check(nm + ": 2 TNT placed, no BLAST", live(g) == live0 + 2 && stockOf(g) == stock0 - 2 && fired(g) == 0 && g.phase == CityBlast.Game.Phase.Plan, got);
    else if (kind == "swap") check(nm + ": 3 TNT placed, no pinch, no BLAST", live(g) == live0 + 3 && stockOf(g) == stock0 - 3 && fired(g) == 0 && g.phase == CityBlast.Game.Phase.Plan, got);
    else line += " | TNT " + got;
    next(); return; }
  // 5: pinch: zoomT moved the right way, no TNT; then one plain tap places one
  if (stage == 5) {
    if (CityBlast.Game.FakePts.Count > 0) { if (now() - t0 > 20) { check(nm + ": frames used", false, CityBlast.Game.FakePts.Count + " left"); next(); } return; }
    if (sub == 0) { sub = 1; t0 = now(); return; }
    if (now() - t0 < 0.6) return;
    if (sub == 1) {
      float z = zoomOf(g), zMin = (float)fZMin.GetValue(rigOf(g)), zMax = (float)fZMax.GetValue(rigOf(g));
      string got = "zoomT " + F3(z0) + " -> " + F3(z) + " live " + live0 + " -> " + live(g) + " | " + frame(g);
      // already at the limit before the pinch (zMin can be 1 on a tall level): only "it stays at the limit" can be seen
      bool moved = a1s == "out" ? (z < z0 - 0.05f || (z0 <= zMin + 0.001f && z <= zMin + 0.001f)) : (z > z0 + 0.05f || (z0 >= zMax - 0.001f && z >= zMax - 0.001f));
      check(nm + ": zoom " + (a1s == "out" ? "in (zoomT down)" : "out (zoomT up)"), moved, got);
      check(nm + ": no TNT from the pinch", live(g) == live0 && stockOf(g) == stock0, got);
      var ps = pairs(g, 60f);
      if (ps.Count == 0) { check(nm + ": a spot for the tap after", false, "none found"); next(); return; }
      live0 = live(g); stock0 = stockOf(g); var p = ps[0][0];
      feed(new[] { P(9101, p, true, false) }); feed(new[] { P(9101, p + new Vector2(1f, 1f), false, true) });
      sub = 2; t0 = now(); return; }
    check(nm + ": a plain tap after the pinch places 1 TNT", live(g) == live0 + 1 && stockOf(g) == stock0 - 1, "live " + live0 + " -> " + live(g) + " stock " + stock0 + " -> " + stockOf(g));
    next(); return; }
  // 40..: dead. 40: the resting finger's frames used: pause (it lifts unseen: no more frames of it)
  if (stage == 40) {
    if (CityBlast.Game.FakePts.Count > 0) { if (now() - t0 > 20) { check(nm + ": frames used", false, CityBlast.Game.FakePts.Count + " left"); next(); } return; }
    int rid = (int)fDownId.GetValue(g);
    check(nm + ": the resting finger is the first finger", rid == 9101, "downId " + rid + " (not 9101: it began over the UI, pick another spot)");
    mPause.Invoke(g, null);
    if (pauseT() == null) { check(nm + ": paused", false, "no pause card"); next(); return; }
    stage = 41; t0 = now(); return; }
  if (stage == 41) {   // 0.5 s paused, then Resume
    if (now() - t0 < 0.5) return;
    var rb = btnIn(pauseT(), "resume"); if (rb == null) { check(nm + ": Resume", false, "no button"); next(); return; }
    rb.onClick.Invoke(); stage = 42; t0 = now(); return; }
  if (stage == 42) {   // a few frames with no finger, then a new finger drags 120 pt sideways
    if (now() - t0 < 0.4) return;
    int did = (int)fDownId.GetValue(g);
    check(nm + ": the finger that lifted while paused is forgotten", did == int.MinValue, "downId " + did);
    mark(g);
    var cam = Camera.main; var c0 = new Vector2(cam.pixelWidth * 0.35f, cam.pixelHeight * 0.45f); float w = px("120pt");
    feed(new[] { P(9104, c0, true, false) });
    for (int i = 1; i <= 6; i++) feed(new[] { P(9104, c0 + new Vector2(w * i / 6f, 0f), false, false) });
    feed(new[] { P(9104, c0 + new Vector2(w, 0f), false, true) });
    stage = 43; sub = 0; t0 = now(); return; }
  if (stage == 43) {
    if (CityBlast.Game.FakePts.Count > 0) { if (now() - t0 > 20) { check(nm + ": frames used", false, CityBlast.Game.FakePts.Count + " left"); next(); } return; }
    if (sub == 0) { sub = 1; t0 = now(); return; }
    if (now() - t0 < 0.6) return;
    float yaw = (float)fYaw.GetValue(rigOf(g));
    float turned = Mathf.Abs(Mathf.DeltaAngle(yaw0 * Mathf.Rad2Deg, yaw * Mathf.Rad2Deg));
    string got = "yaw " + F3(yaw0) + " -> " + F3(yaw) + " (" + F3(turned) + " deg) live " + live0 + " -> " + live(g) + " stock " + stock0 + " -> " + stockOf(g);
    check(nm + ": a drag after Resume turns the view a quarter", Mathf.Abs(turned - 90f) < 1f, got);
    check(nm + ": no TNT from it", live(g) == live0 && stockOf(g) == stock0, got);
    next(); return; }
  // 20..: streak. 20: spend the try (1 TNT on the plan's first spot + BLAST) unless noblast; Pause 1.5 s later
  if (stage == 20) {
    string how = a2s;
    W(nm + " start " + streakS());
    if (how != "noblast") {
      var kv = g.L.plan[0]; var h = g.sim.blocks[kv.Key]; var nr = kv.Value - h.P; nr.y = 0;
      mPlace.Invoke(g, new object[] { h, kv.Value, nr.sqrMagnitude > 1e-6f ? nr.normalized : Vector3.forward }); mBlast.Invoke(g, null);
      line += " | BLAST " + streakS(); }
    stage = 21; t0 = now(); return; }
  if (stage == 21) {
    if (now() - t0 < 1.5) return;
    if (g.phase == CityBlast.Game.Phase.Done) { check(nm + ": level still on at the Pause", false, "phase Done"); next(); return; }
    CityBlast.App.I.OnBack();   // Android Back = the pause button (Game.Back); a card above the HUD takes Back: then Pause itself
    if (pauseT() == null) { mPause.Invoke(g, null); line += " | (Back did not pause: Game.Pause)"; }
    if (pauseT() == null) { check(nm + ": the pause card", false, "no pause"); next(); return; }
    stage = 22; t0 = now(); return; }
  if (stage == 22) {   // the button of the job (restart for restart, else home)
    if (now() - t0 < 0.4) return;
    string bn = a2s == "restart" ? "restart" : "home"; var pt = pauseT(); var b = btnIn(pt, bn);
    if (b == null) { check(nm + ": pause " + bn + " button", false, "none"); next(); return; }
    int n = int.Parse(a1s); bool warnWanted = n >= 2 && (a2s == "home" || a2s == "restart");
    b.onClick.Invoke();
    var w = pt != null ? pt.Find("streakWarn") : null;
    if (!warnWanted) {
      check(nm + ": no warning, straight on", w == null, w == null ? "none" : "WARNING UP " + texts(w));
      stage = 30; t0 = now(); return; }
    var col = pt.Find("col");
    check(nm + ": warning over the pause card", w != null && col != null && !col.gameObject.activeSelf && (bool)fPaused.GetValue(g),
      (w == null ? "none" : texts(w)) + " | pause panel " + (col == null ? "?" : col.gameObject.activeSelf ? "shown" : "hidden") + " | paused " + fPaused.GetValue(g));
    if (w != null) check(nm + ": its words are the Lose card's", texts(w).Contains("Lose Your Streak?") && texts(w).Contains(n + " wins") && texts(w).Contains("Keep Playing") && texts(w).Contains("Give Up Streak"), texts(w));
    check(nm + ": streak untouched while it shows", CityBlast.Save.D.shop.streak.count == n, streakS());
    if (w == null) { next(); return; }
    stage = 23; sub = 0; t0 = now(); return; }
  if (stage == 23) {   // shot, Keep Playing: back to the pause card
    if (now() - t0 < 0.5) return;
    if (sub == 0) { ScreenCapture.CaptureScreenshot("/tmp/cbm/u325-" + nm.Replace(':', '_') + "-warn.png"); sub = 1; t0 = now(); return; }
    var pt = pauseT(); var w = pt != null ? pt.Find("streakWarn") : null; var kb = btnIn(w, "keep");
    if (kb == null) { check(nm + ": Keep Playing button", false, "none"); next(); return; }
    kb.onClick.Invoke();
    stage = 24; t0 = now(); return; }
  if (stage == 24) {
    if (now() - t0 < 0.4) return;
    var pt = pauseT(); var col = pt != null ? pt.Find("col") : null; var w = pt != null ? pt.Find("streakWarn") : null;
    int n = int.Parse(a1s);
    check(nm + ": Keep Playing = back to the pause card", pt != null && w == null && col != null && col.gameObject.activeSelf && (bool)fPaused.GetValue(g) && CityBlast.Save.D.shop.streak.count == n,
      "pause " + (pt != null) + " warning " + (w != null) + " panel " + (col != null && col.gameObject.activeSelf) + " paused " + fPaused.GetValue(g) + " | " + streakS());
    string bn = a2s == "restart" ? "restart" : "home"; var b = btnIn(pt, bn);
    if (b == null) { check(nm + ": pause " + bn + " again", false, "none"); next(); return; }
    b.onClick.Invoke();
    var w2 = pt.Find("streakWarn");
    check(nm + ": " + bn + " again -> the warning again", w2 != null, w2 == null ? "none" : "up");
    if (w2 == null) { next(); return; }
    stage = 25; t0 = now(); return; }
  if (stage == 25) {   // Give Up Streak
    if (now() - t0 < 0.4) return;
    var pt = pauseT(); var w = pt != null ? pt.Find("streakWarn") : null; var gb = btnIn(w, "giveUp");
    if (gb == null) { check(nm + ": Give Up Streak button", false, "none"); next(); return; }
    gb.onClick.Invoke();
    stage = 30; t0 = now(); return; }
  // 30: where it went and what the streak is now
  if (stage == 30) {
    if (now() - t0 < 1.0 || (bool)fBusy.GetValue(CityBlast.App.I)) { if (now() - t0 > 20) { check(nm + ": left", false, "busy"); next(); } return; }
    int n = int.Parse(a1s); var s = CityBlast.Save.D.shop.streak; string how = a2s;
    bool lost = n >= 2 && (how == "home" || how == "restart");
    if (how == "restart") {
      if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan) { if (now() - t0 < 20) return; }
      check(nm + ": the level again", g != null && g.levelIdx == IDX && pauseT() == null, g == null ? "no game" : "L" + (g.levelIdx + 1) + " " + g.phase + " pause " + (pauseT() != null));
    } else {
      check(nm + ": Home", g == null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible, g == null ? "home " + (CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible) : "still in L" + (g.levelIdx + 1));
    }
    if (lost) check(nm + ": streak given up", s.count == 0 && s.failed == IDX + 1, streakS());
    else check(nm + ": streak kept", s.count == n, streakS());
    clearCards();
    next(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); restore(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
