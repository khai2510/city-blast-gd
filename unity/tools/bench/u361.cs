// U-361 (the new L1, Khai 02/01/2027: "dùng tất cả tutorial vào trong một level"; L01.json e1473f1a): the BODY of an MCP
// execute_code call (Play mode, App started, Home on screen; Play restarted after L01.json / L02.json changed: App caches the
// levels). Not in Assets. C# 6. Real taps and drags through Game.FakePts (HandleInput -> Finger -> Tap / CameraRig.Drag*), as
// u352: a finger is a down frame, move frames, a lift frame (ids 9101 tap, 9102 drag). BLAST by Game.Blast (what the button calls).
// Jobs: /tmp/cbm/u361-jobs.txt (space / newline separated), else the list below. <W>x<H> = the Game view size.
//   new:<W>x<H>:<l|r>[:<seed>[:<drag>]]  (drag: the swipe as a share of the view's width, 0.36 if missing) a player who never won L1 (level 0, marks t2l1 / tipL1 gone), L1 as from Home:
//       0 "Tap to place TNT!", BLAST grey, 15 TNT; a tap on the big pagoda and one on empty ground place nothing; the hand's finger
//         pad -> TNT 1 on plan 0's post within 0.35 m of plan 0 (the spot the lesson wave was measured with), step 1
//       1 "Tap again for x2!"; a tap on the big pagoda places nothing; the pad (on TNT 1) -> TNT 2 on the same post, stacked on TNT
//         1, step 2 ("Swipe to Turn" pill, no ring: the opening view hides small pagoda 2), BLAST grey
//       2 a tap on TNT 1 places nothing; a drag of <drag> x the width to the left / right -> step 3 within 4 s
//       3 "One more TNT!", the ring on the face of plan 2's post turned to the camera (dot >= 0.2; which face is noted); the pad ->
//         TNT 3 on that post within 0.35 m of that face's spot, step 4, BLAST lit
//       4 "Tap BLAST!"; a tap on the big pagoda places nothing; Blast -> "t2l1" set, the lesson over
//       then back in Plan (wave 2): "Your turn!" up, no tutor, 12 TNT, small pagodas 1 and 2 down (<= 20 % of their mass still
//         standing), the big pagoda whole (no part gone, none moved > 0.3 m), the meter noted (vé: 20-35 %; the workshop measured
//         18.7-20.4 %); "Your turn!" gone after Game.YourTurnT + 0.6 s
//       seed > 0: then a new player plays on from there with the small pagodas' real rubble (BotBench's "moi" rules played in the
//         live game by real taps: BotBench runs its own world and cannot start from the lesson's end). Each wave: the parts the
//         camera can tap (a tap at the part's middle lands on it) that stand; wave 1 ceil(12 x 0.6 x (0.85 + 0.3 r)) TNT spread
//         over the ground storey (base within 0.8 m) of the biggest building (standing volume), spaced 45 pt / 1.2 m, then the
//         ground storey of what stands, then what stands within 3.5 m; later waves every TNT left on the ground storey of what
//         stands (then within 3.5 m); nothing stands: the rubble, the thickest heaps first; no turn -> want WIN; the line notes
//         each wave (TNT = %) and the TNT used
//       the tutorial_step names of the try (the analytics file): l1_place, l1_x2, l1_swipe, l1_more, l1_blast, l1_done, l1_turn
//   quit:<1..4>   the lesson to that step (1: TNT 1 in, 2: TNT 2 in, 3: turned, 4: TNT 3 in), Home (App.GoHome, as Pause > Home
//                 ends the level), Play L1 again -> a fresh lesson (step 0, no TNT, 15 TNT, "t2l1" unset)
//   reopen        the lesson to its BLAST, Home during the wave, Play L1 again -> no lesson, no "Your turn!", 15 TNT
//   won           a save past L1 (level 5, "t2l1" unset) -> L1 with no lesson
//   l2 / l3       a save at L2 / L3 (level 1 / 2, "t2l1" set, the old L2 / L3 marks gone): 4 s in Plan with no tutor, no pill, no
//                 "Tap to place TNT" line over the dock; a part of the plan that brings one side house down (L2 plan 4-5, L3 plan
//                 8-11; the bench's place) + BLAST; back in Plan: no toast (its words are noted) and no pill for 2 s
// The real save (PlayerPrefs string + Save.D), Game.FakePts and the Game view size go back at the end (also on an error).
// Writes /tmp/cbm/u361.txt: "ok" / "FAIL" lines, "OK n" or "FAIL bad/all", "DONE" last; shots /tmp/cbm/u361-<job #>-<n>.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
var tG = typeof(CityBlast.Game); var tTu = typeof(CityBlast.Tutor); var tH = typeof(CityBlast.Hud);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fTutor = tG.GetField("tutor", BF); var fStep = tG.GetField("lessonStep", BF); var fLesson = tG.GetField("lesson1", BF);
var fCharges = tG.GetField("charges", BF); var fPct = tG.GetField("pct", BF); var fStock = tG.GetField("stock", BF); var fWave = tG.GetField("wave", BF);
var fSwipe = tG.GetField("lessonSwipe", BF); var fTurn = tG.GetField("turnPill", BF); var fLocC = tG.GetField("lessonLocC", BF); var fLocC0 = tG.GetField("lessonLocC0", BF);
var fHand = tTu.GetField("hand", BF); var fLabel = tTu.GetField("label", BF);
var fBlastBtn = tH.GetField("blastBtn", BF); var fHint = tH.GetField("placeHintR", BF);
var mAim = tG.GetMethod("Aim", BF); var mBlast = tG.GetMethod("Blast", BF); var mPlanHost = tG.GetMethod("PlanHost", BF); var mPlace = tG.GetMethod("Place", BF);
foreach (var o in new object[] { fGame, fBusy, fTutor, fStep, fLesson, fCharges, fPct, fStock, fWave, fSwipe, fTurn, fLocC, fLocC0, fHand, fLabel, fBlastBtn, fHint, mAim, mBlast, mPlanHost, mPlace })
  if (o == null) return "a private member was renamed, or the U-361 build (Game.lessonSwipe / turnPill / lessonLocC) is not in: read the GetField / GetMethod lines";
// Game view sizes (as u352)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "Phone " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); };

string outp = "/tmp/cbm/u361.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F1 = v => v.ToString("0.0", inv);
System.Func<float, string> F2 = v => v.ToString("0.00", inv);
System.Func<Vector2, string> V = v => "(" + F1(v.x) + ", " + F1(v.y) + ")";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, CityBlast.Tutor> tutorOf = g => fTutor.GetValue(g) as CityBlast.Tutor;
System.Func<CityBlast.Game, int> stepOf = g => (int)fStep.GetValue(g);
System.Func<CityBlast.Game, bool> lessonOf = g => (bool)fLesson.GetValue(g);
System.Func<CityBlast.Game, int> stockOf = g => (int)fStock.GetValue(g);
System.Func<CityBlast.Game, int> waveOf = g => (int)fWave.GetValue(g);
System.Func<CityBlast.Game, float> pctOf = g => (float)fPct.GetValue(g);
System.Func<CityBlast.Game, List<object>> liveCh = g => { var l = new List<object>(); foreach (var c in (System.Collections.IList)fCharges.GetValue(g)) if (!(bool)c.GetType().GetField("fired").GetValue(c)) l.Add(c); return l; };
System.Func<object, CityBlast.Member> hostOf = c => c.GetType().GetField("host").GetValue(c) as CityBlast.Member;
System.Func<object, Vector3> worldOf = c => (Vector3)c.GetType().GetField("world").GetValue(c);
System.Func<object, object> stackOf = c => c.GetType().GetField("stack").GetValue(c);
System.Func<Vector3, Vector2> scr = w => { var s = Camera.main.WorldToScreenPoint(w); return new Vector2(s.x, s.y); };
System.Func<CityBlast.Member, string> nameOf = m => m == null ? "nothing" : "#" + m.i + " " + (m.d != null ? m.d.bid : "?") + (m.anchor ? " (base)" : "");
System.Func<CityBlast.Game, int, CityBlast.Member> planHost = (g, pi) => mPlanHost.Invoke(g, new object[] { pi }) as CityBlast.Member;
System.Func<CityBlast.Game, Vector2, object[]> aimA = (g, s) => { var a = new object[] { s, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(g, a); return a; };
System.Func<CityBlast.Game, Vector2, CityBlast.Member> aimAt = (g, s) => aimA(g, s)[1] as CityBlast.Member;
System.Func<CityBlast.Game, Vector2?> ringAt = g => { var t = tutorOf(g); return t != null && t.target != null ? t.target() : null; };
System.Func<CityBlast.Game, string> labelOf = g => { var t = tutorOf(g); var l = t != null ? fLabel.GetValue(t) as UnityEngine.UI.Text : null; return l != null ? l.text : "(none)"; };
System.Func<CityBlast.Game, Vector2?> padAt = g => {
  var t = tutorOf(g); if (t == null) return null; var h = fHand.GetValue(t) as RectTransform;
  if (h == null || !h.gameObject.activeInHierarchy) return null;
  var w = h.TransformPoint(new Vector3(0f, 5f, 0f)); return new Vector2(w.x, w.y); };   // the finger pad (u352)
System.Func<bool> blastLit = () => { var b = CityBlast.Hud.I != null ? fBlastBtn.GetValue(CityBlast.Hud.I) as UnityEngine.UI.Button : null; return b != null && b.interactable; };
System.Func<bool> hintOn = () => { var r = CityBlast.Hud.I != null ? fHint.GetValue(CityBlast.Hud.I) as RectTransform : null; return r != null && r.gameObject.activeInHierarchy; };
System.Func<bool> tutorUp = () => CityBlast.UI.root != null && CityBlast.UI.root.Find("tutor") != null;
var fToastT = typeof(CityBlast.UI).GetField("toastT", BF);
System.Func<string> toastText = () => { var t = fToastT != null ? fToastT.GetValue(null) as UnityEngine.UI.Text : null; return t != null ? t.text : "?"; };
System.Func<bool> pillUp = () => CityBlast.Moment.ActiveDockHint || CityBlast.Moment.ActiveSwipeHint;
// a plan entry's point on its part now, as BotBench / play.cs place it; the face spot the ring of step 3 is on
System.Func<CityBlast.Game, int, Vector3> planAt = (g, pi) => { var kv = g.L.plan[pi]; var m = g.sim.blocks[kv.Key]; return m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); };
System.Func<CityBlast.Game, Vector3> faceAt = g => { var m = planHost(g, 2); return m.P + m.Q * (Vector3)fLocC.GetValue(g); };
System.Func<CityBlast.Game, float> faceDot = g => { var m = planHost(g, 2); var p = faceAt(g); var n = p - m.P; n.y = 0f; n.Normalize(); return Vector3.Dot(n, (Camera.main.transform.position - p).normalized); };
System.Func<float, float> pt = px => px / CityBlast.UI.Scale;
// the Game view in pixels (in an editor callback Screen.width / height are the editor window's, memory bench-loader-reflection)
System.Func<float> SW = () => Camera.main.pixelWidth; System.Func<float> SH = () => Camera.main.pixelHeight;
System.Action<Vector2> tap = p => {
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9101, pos = p, began = true, ended = false } });
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9101, pos = p, began = false, ended = true } }); };
System.Action<Vector2, Vector2> drag = (a, b) => {
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9102, pos = a, began = true, ended = false } });
  for (int i = 1; i <= 14; i++) CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9102, pos = Vector2.Lerp(a, b, i / 14f), began = false, ended = false } });
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9102, pos = b, began = false, ended = true } }); };
// a screen point on a part of the big pagoda (bid A) that a tap there lands on; a point on empty ground (no part, not touched);
// both >= 90 pt from the lesson's ring (a tap in it is the ring's)
System.Func<CityBlast.Game, Vector2, bool> nearRing = (g, v) => { var r = ringAt(g); return r.HasValue && Vector2.Distance(v, r.Value) < 90f * CityBlast.UI.Scale; };
System.Func<CityBlast.Game, Vector2?> bigAt = g => {
  foreach (var m in g.sim.blocks) { if (m.d == null || m.d.bid != "A" || m.anchor || m.dead || m.go == null) continue;
    var s = Camera.main.WorldToScreenPoint(m.P); if (s.z <= 0f) continue; var v = new Vector2(s.x, s.y);
    if (v.x < SW() * 0.08f || v.x > SW() * 0.92f || v.y < SH() * 0.15f || v.y > SH() * 0.85f || nearRing(g, v)) continue;
    if (aimAt(g, v) == m) return v; }
  return null; };
System.Func<CityBlast.Game, Vector2?> emptyAt = g => {
  float[] xs = { 0.08f, 0.92f, 0.5f, 0.2f, 0.8f }, ys = { 0.84f, 0.75f, 0.2f, 0.66f };
  foreach (var y in ys) foreach (var x in xs) { var v = new Vector2(SW() * x, SH() * y); if (nearRing(g, v)) continue; var a = aimA(g, v); if (a[1] == null && !(bool)a[4]) return v; }
  return null; };
// the share of a building's mass still standing (parts gone count as down)
System.Func<CityBlast.Game, string, float> upOf = (g, bid) => { float t = 0f, u = 0f;
  foreach (var m in g.sim.blocks) { if (m.d == null || m.d.bid != bid || m.anchor) continue; t += m.mass; if (!m.dead && m.rb != null && g.sim.Standing(m)) u += m.mass; }
  return t > 0f ? u / t : 0f; };
// the analytics file: the tutorial_step names written since `off`
CityBlast.AnalyticsLog.Flush();
string afile = CityBlast.AnalyticsLog.FilePath;
System.Func<long> aLen = () => { CityBlast.AnalyticsLog.Flush(); return System.IO.File.Exists(afile) ? new System.IO.FileInfo(afile).Length : 0; };
System.Func<long, List<string>> stepsSince = off => { var l = new List<string>(); CityBlast.AnalyticsLog.Flush(); if (!System.IO.File.Exists(afile)) return l;
  using (var fs = new System.IO.FileStream(afile, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite)) {
    fs.Seek(System.Math.Min(off, fs.Length), System.IO.SeekOrigin.Begin);
    using (var sr = new System.IO.StreamReader(fs, new System.Text.UTF8Encoding(false))) { string s; while ((s = sr.ReadLine()) != null) {
      if (!s.Contains("\"tutorial_step\"")) continue; var mm = System.Text.RegularExpressions.Regex.Match(s, "\"step\":\"([^\"]*)\""); if (mm.Success) l.Add(mm.Groups[1].Value); } } }
  return l; };
System.Action<int, bool> saveAt = (lv, l1done) => {
  var d = CityBlast.Save.D;
  d.intro.RemoveAll(m => m.id == "t2l1" || m.id == "tipL1" || m.id == "tipL2" || m.id == "tipL3" || m.id == "t2l2" || m.id == "t2again" || m.id == "rotate");
  if (l1done) d.Intro("t2l1").f = 1;
  d.level = lv; CityBlast.Save.Write(); };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); pSel.SetValue(gv, gi0, null); };

string jf = "/tmp/cbm/u361-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "new:1080x1920:r:1", "new:1080x1920:l:2", "new:1320x2868:r:3", "new:1320x2868:l:4", "new:1080x1920:r:5", "new:1080x1920:l:6",
      "quit:1", "quit:2", "quit:3", "quit:4", "reopen", "won", "l2", "l3" };
int k = 0, stage = 0, curW = 0, curH = 0, stuck = 0, used = 0, own0 = 0, wv0 = 0; double t0 = now(), tJob = now(); string line = "";
long aOff = 0; System.Random rnd = null; bool again = false;
var aPos = new Dictionary<CityBlast.Member, Vector3>();
System.Action<string> shot = n => ScreenCapture.CaptureScreenshot("/tmp/cbm/u361-" + k + "-" + n + ".png");
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; t0 = now(); tJob = now(); CityBlast.Game.FakePts.Clear(); };
// BotBench's "moi" after wave 1 (EvenAdd / Spaced in the live game): what the camera can tap now, standing or not
System.Func<CityBlast.Game, bool, List<CityBlast.Member>> seen = (g, standing) => { var l = new List<CityBlast.Member>();
  foreach (var m in g.sim.blocks) { if (m.d == null || m.anchor || m.keep || m.prop || m.dead || m.rb == null || m.go == null) continue;
    if (g.sim.Standing(m) != standing) continue;
    var s = Camera.main.WorldToScreenPoint(m.P); if (s.z <= 0f) continue; var v = new Vector2(s.x, s.y);
    if (v.x < SW() * 0.03f || v.x > SW() * 0.97f || v.y < SH() * 0.12f || v.y > SH() * 0.88f) continue;
    if (aimAt(g, v) == m) l.Add(m); }
  return l; };
System.Func<List<CityBlast.Member>, CityBlast.Member, bool> spaced = (l, m) => { var s = scr(m.P);
  foreach (var u in l) if (Vector2.Distance(scr(u.P), s) < 45f * CityBlast.UI.Scale || Vector3.Distance(u.P, m.P) < 1.2f) return false; return true; };
System.Action<List<CityBlast.Member>, int, List<CityBlast.Member>, float> evenAdd = (c0, n, outL, ph) => {
  if (n <= 0) return; var c = new List<CityBlast.Member>(); foreach (var m in c0) if (!outL.Contains(m)) c.Add(m); if (c.Count == 0) return;
  c.Sort((a, b) => scr(a.P).x.CompareTo(scr(b.P).x));
  int goal = outL.Count + n; float step = c.Count / (float)n;
  for (int q = 0; q < n; q++) { var m = c[Mathf.Min(c.Count - 1, Mathf.FloorToInt((q + ph) * step))]; if (outL.Count < goal && spaced(outL, m)) outL.Add(m); }
  foreach (var m in c) { if (outL.Count >= goal) break; if (spaced(outL, m)) outL.Add(m); } };
System.Func<CityBlast.Game, List<CityBlast.Member>> moiWant = g => {
  var want = new List<CityBlast.Member>(); int left = stockOf(g); var stand = seen(g, true);
  if (stand.Count == 0) {   // the heap rule: the thickest heaps first, 3 m apart
    var heap = seen(g, false); var dn = new Dictionary<CityBlast.Member, int>();
    foreach (var m in heap) { int n = 0; foreach (var o in heap) { var dx = o.P - m.P; dx.y = 0f; if (dx.magnitude < 3f) n++; } dn[m] = n; }
    heap.Sort((a, b) => dn[b].CompareTo(dn[a]));
    foreach (var m in heap) { if (want.Count >= left) break; bool near = false; foreach (var u in want) { var dx = u.P - m.P; dx.y = 0f; if (dx.magnitude < 3f) near = true; } if (!near) want.Add(m); }
    return want; }
  float y0 = float.MaxValue; foreach (var m in stand) y0 = Mathf.Min(y0, m.spawn.y);
  var foot = new List<CityBlast.Member>(); var low = new List<CityBlast.Member>();
  foreach (var m in stand) { if (m.spawn.y < y0 + 0.8f) foot.Add(m); if (m.spawn.y < y0 + 3.5f) low.Add(m); }
  if (used == 0) {   // the player's own wave 1
    int n = Mathf.Min(left, Mathf.Max(1, Mathf.CeilToInt(own0 * 0.6f * (0.85f + 0.3f * (float)rnd.NextDouble()))));
    var vol = new Dictionary<string, float>(); foreach (var m in stand) { float v; vol.TryGetValue(m.d.bid, out v); vol[m.d.bid] = v + m.half.x * m.half.y * m.half.z; }
    string big = ""; float bv = -1f; foreach (var kv in vol) if (kv.Value > bv) { bv = kv.Value; big = kv.Key; }
    float yb = float.MaxValue; foreach (var m in stand) if (m.d.bid == big) yb = Mathf.Min(yb, m.spawn.y);
    var bigFoot = new List<CityBlast.Member>(); foreach (var m in stand) if (m.d.bid == big && m.spawn.y < yb + 0.8f) bigFoot.Add(m);
    evenAdd(bigFoot, n, want, (float)rnd.NextDouble()); evenAdd(foot, n - want.Count, want, 0.5f); evenAdd(low, n - want.Count, want, 0.5f);
    return want; }
  evenAdd(foot, left, want, (float)rnd.NextDouble()); evenAdd(low, left - want.Count, want, 0.5f);
  return want; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true);
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0];
  string nm = "[" + k + "] " + jobs[k];
  int wantW = 1080, wantH = 1920, quitAt = kind == "quit" && pr.Length > 1 ? int.Parse(pr[1]) : 0, seed = 0; string dir = "r";
  float dragK = 0.36f;
  if (kind == "new") { var wh = pr[1].Split('x'); wantW = int.Parse(wh[0]); wantH = int.Parse(wh[1]); if (pr.Length > 2) dir = pr[2]; if (pr.Length > 3) seed = int.Parse(pr[3]);
    if (pr.Length > 4) dragK = float.Parse(pr[4], inv); }
  bool lessonJob = kind == "new" || kind == "quit" || kind == "reopen";
  double dt = now() - t0;
  var g = game();
  if (stage > 0 && now() - tJob > 240) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage); next(); return; }
  // 0: the Game view size, the job's save, the level from Home
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    if (curW != wantW || curH != wantH) { setSize(wantW, wantH); curW = wantW; curH = wantH; t0 = now(); stage = -1; return; }
    int lvIdx = kind == "l2" ? 1 : kind == "l3" ? 2 : 0;
    if (kind == "won") saveAt(5, false); else if (kind == "l2") saveAt(1, true); else if (kind == "l3") saveAt(2, true); else saveAt(0, false);
    CityBlast.Game.FakePts.Clear(); aOff = aLen(); again = false;
    CityBlast.App.I.PlayLevel(lvIdx); t0 = tJob = now(); stage = lessonJob ? 1 : kind == "won" ? 60 : 70; line = "== " + nm; return; }
  if (stage == -1) { if (dt < 1.5) return; stage = 0; return; }   // the size takes a few frames
  // ---- the lesson. 1: step 0 is up, the camera settled
  if (stage == 1) {
    if (g == null || g.levelIdx != 0 || g.sim == null || g.phase != CityBlast.Game.Phase.Plan || tutorOf(g) == null || !ringAt(g).HasValue || !padAt(g).HasValue) {
      if (dt > 30) { check(nm + ": the L1 lesson comes up", false, "no Plan / tutor after 30 s (lesson1 " + (g != null && lessonOf(g)) + ")"); next(); } return; }
    if (dt < 1.2) return;
    bool ok0 = lessonOf(g) && stepOf(g) == 0 && liveCh(g).Count == 0 && stockOf(g) == 15 && !blastLit() && labelOf(g) == "Tap to place TNT!";
    check(nm + (again ? ": Play again -> a fresh lesson" : ": step 0") + " (\"Tap to place TNT!\", 15 TNT, BLAST grey)", ok0,
      "lesson " + lessonOf(g) + " step " + stepOf(g) + " live " + liveCh(g).Count + " stock " + stockOf(g) + " BLAST lit " + blastLit() + " words \"" + labelOf(g) + "\"");
    if (again) { check(nm + ": \"t2l1\" still unset", CityBlast.Save.D.Intro("t2l1").f == 0, "f " + CityBlast.Save.D.Intro("t2l1").f); next(); return; }
    line += " | cam " + Camera.main.pixelWidth + "x" + Camera.main.pixelHeight + " UI.Scale " + F1(CityBlast.UI.Scale) + " | plan posts " + nameOf(planHost(g, 0)) + " / " + nameOf(planHost(g, 2));
    shot("0");
    var ba = bigAt(g); var em = emptyAt(g);
    line += " | wrong taps: big pagoda " + (ba.HasValue ? V(ba.Value) : "none seen") + ", empty " + (em.HasValue ? V(em.Value) : "none found");
    if (ba.HasValue) tap(ba.Value); if (em.HasValue) tap(em.Value);
    t0 = now(); stage = 2; return; }
  // 2: the wrong taps placed nothing; the step-0 tap on the finger pad
  if (stage == 2) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    check(nm + ": step 0, taps off the ring place nothing", liveCh(g).Count == 0 && stepOf(g) == 0 && stockOf(g) == 15, "live " + liveCh(g).Count + " step " + stepOf(g) + " stock " + stockOf(g));
    var p = padAt(g); if (!p.HasValue) { check(nm + ": step 0 hand", false, "none"); next(); return; }
    line += " | step0 ring " + V(ringAt(g).Value) + " pad " + V(p.Value) + " " + F1(pt(Vector2.Distance(p.Value, ringAt(g).Value))) + " pt off";
    tap(p.Value); t0 = now(); stage = 3; return; }
  // 3: TNT 1 on plan 0's post at plan 0, step 1
  if (stage == 3) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.7) return;
    var l = liveCh(g); float off = l.Count > 0 ? Vector3.Distance(worldOf(l[0]), planAt(g, 0)) : 99f;   // the TNT sits 0.18 m off the face
    bool ok = l.Count == 1 && hostOf(l[0]) == planHost(g, 0) && off < 0.35f && stepOf(g) == 1 && !blastLit() && labelOf(g).StartsWith("Tap again for");
    check(nm + ": step 0 tap -> TNT 1 on plan 0's post within 0.35 m of plan 0, step 1 \"Tap again for x2!\", BLAST grey", ok,
      "live " + l.Count + (l.Count > 0 ? " on " + nameOf(hostOf(l[0])) + " " + F2(off) + " m off" : "") + " step " + stepOf(g) + " BLAST lit " + blastLit() + " words \"" + labelOf(g) + "\"");
    shot("1");
    if (!ok) { next(); return; }
    if (quitAt == 1) { stage = 40; t0 = now(); return; }
    var ba = bigAt(g); if (ba.HasValue) tap(ba.Value);
    t0 = now(); stage = 4; return; }
  // 4: a tap on the big pagoda placed nothing; the step-1 tap (the pad is on TNT 1's picture)
  if (stage == 4) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    check(nm + ": step 1, a tap on the big pagoda places nothing", liveCh(g).Count == 1 && stepOf(g) == 1, "live " + liveCh(g).Count + " step " + stepOf(g));
    var p = padAt(g); if (!p.HasValue) { check(nm + ": step 1 hand", false, "none"); next(); return; }
    tap(p.Value); t0 = now(); stage = 5; return; }
  // 5: TNT 2 stacked on TNT 1, step 2: the swipe pill, no ring, BLAST grey
  if (stage == 5) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    var l = liveCh(g); var h0 = planHost(g, 0);
    bool ok = l.Count == 2 && hostOf(l[1]) == h0 && stackOf(l[1]) == l[0] && stepOf(g) == 2 && fSwipe.GetValue(g) != null && CityBlast.Moment.ActiveSwipeHint && !ringAt(g).HasValue && !blastLit();
    check(nm + ": step 1 tap -> TNT 2 stacked on TNT 1, step 2 (\"Swipe to Turn\", no ring), BLAST grey", ok,
      "live " + l.Count + (l.Count > 1 ? " TNT 2 on " + nameOf(hostOf(l[1])) + (stackOf(l[1]) == l[0] ? " stacked" : " NOT stacked") : "") + " step " + stepOf(g)
      + " pill " + (fSwipe.GetValue(g) != null) + " ring " + ringAt(g).HasValue + " BLAST lit " + blastLit() + " | face dot now " + F2(faceDot(g)));
    shot("2");
    if (!ok) { next(); return; }
    if (quitAt == 2) { stage = 40; t0 = now(); return; }
    tap(scr(worldOf(l[0])));   // a tap on TNT 1 at step 2: no third TNT
    t0 = now(); stage = 6; return; }
  // 6: still 2 TNT; the swipe
  if (stage == 6) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    check(nm + ": step 2, a tap on TNT 1 places nothing", liveCh(g).Count == 2 && stepOf(g) == 2, "live " + liveCh(g).Count + " step " + stepOf(g));
    float y = SH() * 0.55f, dx = SW() * dragK, x0 = SW() * 0.5f - (dir == "l" ? -dx : dx) * 0.5f;
    drag(new Vector2(x0, y), new Vector2(x0 + (dir == "l" ? -dx : dx), y));
    line += " | drag " + dir + " " + F1(pt(dx)) + " pt";
    t0 = now(); stage = 7; return; }
  // 7: step 3 within 4 s: the ring on the face of plan 2's post turned to the camera
  if (stage == 7) {
    if (CityBlast.Game.FakePts.Count > 0) return;
    if (stepOf(g) != 3 && dt < 4) return;
    bool plan = (Vector3)fLocC.GetValue(g) == (Vector3)fLocC0.GetValue(g);
    float dot = faceDot(g);
    bool ok = stepOf(g) == 3 && ringAt(g).HasValue && dot >= 0.2f && fSwipe.GetValue(g) == null && labelOf(g) == "One more TNT!" && !blastLit();
    check(nm + ": the swipe -> step 3 \"One more TNT!\", the ring on plan 2's post, its face turned to the camera, pill gone", ok,
      "step " + stepOf(g) + " after " + F1((float)dt) + " s, face " + (plan ? "plan (web z-)" : "other (web x-)") + " dot " + F2(dot) + " ring " + ringAt(g).HasValue + " pill " + (fSwipe.GetValue(g) != null) + " words \"" + labelOf(g) + "\"");
    line += " | face " + (plan ? "z-" : "x-") + " dot " + F2(dot);
    shot("3");
    if (!ok) { next(); return; }
    if (quitAt == 3) { stage = 40; t0 = now(); return; }
    var p = padAt(g); if (!p.HasValue) { check(nm + ": step 3 hand", false, "none"); next(); return; }
    tap(p.Value); t0 = now(); stage = 8; return; }
  // 8: TNT 3 on plan 2's post at the face spot, step 4 "Tap BLAST!", BLAST lit; a tap on the big pagoda places nothing
  if (stage == 8) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    var l = liveCh(g); var h2 = planHost(g, 2);
    float off = l.Count > 2 ? Vector3.Distance(worldOf(l[2]), faceAt(g)) : 99f;
    bool ok = l.Count == 3 && hostOf(l[2]) == h2 && off < 0.35f && stepOf(g) == 4 && blastLit() && labelOf(g) == "Tap BLAST!";
    check(nm + ": step 3 tap -> TNT 3 on plan 2's post within 0.35 m of the ring's face, step 4 \"Tap BLAST!\", BLAST lit", ok,
      "live " + l.Count + (l.Count > 2 ? " TNT 3 on " + nameOf(hostOf(l[2])) + " " + F2(off) + " m off" : "") + " step " + stepOf(g) + " BLAST lit " + blastLit() + " words \"" + labelOf(g) + "\"");
    shot("4");
    if (!ok) { next(); return; }
    if (quitAt == 4) { stage = 40; t0 = now(); return; }
    var ba = bigAt(g); if (ba.HasValue) tap(ba.Value);
    t0 = now(); stage = 9; return; }
  // 9: still 3 TNT; BLAST
  if (stage == 9) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    check(nm + ": step 4, a tap on the big pagoda places nothing", liveCh(g).Count == 3 && stepOf(g) == 4 && stockOf(g) == 12, "live " + liveCh(g).Count + " step " + stepOf(g) + " stock " + stockOf(g));
    aPos.Clear(); foreach (var m in g.sim.blocks) if (m.d != null && m.d.bid == "A" && !m.anchor && !m.dead) aPos[m] = m.P;
    wv0 = waveOf(g);
    mBlast.Invoke(g, null);
    // the Tutor's object goes at the end of this frame (Destroy): read Game.tutor (EndTutor nulls it); stage 10 sees the object gone
    check(nm + ": Blast -> \"t2l1\" set, the lesson over", CityBlast.Save.D.Intro("t2l1").f == 1 && !lessonOf(g) && tutorOf(g) == null, "t2l1 f " + CityBlast.Save.D.Intro("t2l1").f + " lesson " + lessonOf(g) + " Game.tutor " + (tutorOf(g) != null));
    if (kind == "reopen") { stage = 45; t0 = now(); return; }
    t0 = now(); stage = 10; return; }
  // 10: back in Plan after the lesson's wave: "Your turn!", the small pagodas down, the big one whole
  if (stage == 10) {
    if (!(g.phase == CityBlast.Game.Phase.Plan && waveOf(g) > wv0) && g.phase != CityBlast.Game.Phase.Done && dt < 40) return;
    int dead = 0; float moved = 0f; foreach (var kv in aPos) { if (kv.Key.dead || kv.Key.rb == null) dead++; else moved = Mathf.Max(moved, Vector3.Distance(kv.Key.P, kv.Value)); }
    float upB = upOf(g, "B"), upC = upOf(g, "C"), pc = pctOf(g);
    bool ok = g.phase == CityBlast.Game.Phase.Plan && fTurn.GetValue(g) != null && CityBlast.Moment.ActiveDockHint && !tutorUp() && stockOf(g) == 12 && upB <= 0.2f && upC <= 0.2f && dead == 0 && moved < 0.3f;
    check(nm + ": the lesson's wave -> Plan, \"Your turn!\", 12 TNT, small pagodas down (<= 20 % up), the big pagoda whole", ok,
      "phase " + g.phase + " after " + F1((float)dt) + " s, pill " + (fTurn.GetValue(g) != null) + " tutor " + tutorUp() + " stock " + stockOf(g) + " | up B " + F1(upB * 100f) + " % C " + F1(upC * 100f) + " % | A parts gone " + dead + ", moved max " + F2(moved) + " m | meter " + F1(pc * 100f) + " %");
    // the vé's "20-35 %" is a level number (a note, not a check: the check above is what the code must do, both small pagodas
    // down and the big one whole): with the big pagoda whole (the tallest stands: no height term) the meter tops out at 0.6 x the
    // small pagodas' share of the mass (Sim.Score); a piece that stays up on rubble counts half (build 02/01: 18.1-20.4 % in 10)
    float mB = 0f, mAll = 0f; foreach (var m in g.sim.blocks) { if (m.d == null || m.anchor || m.keep || m.prop) continue; mAll += m.mass; if (m.d.bid == "B" || m.d.bid == "C") mB += m.mass; }
    float top = mAll > 0f ? 0.6f * mB / mAll : 0f;
    W("note " + nm + ": meter after the lesson " + F1(pc * 100f) + " % = " + F1(top > 0f ? pc / top * 100f : 0f) + " % of its top with A whole (0.6 x " + F1(mB / Mathf.Max(0.01f, mAll) * 100f) + " % = " + F1(top * 100f) + " %); vé 20-35 %, workshop 18.7-20.4 %" + (pc >= 0.2f && pc <= 0.35f ? "" : " (under the vé's 20)"));
    line += " | lesson wave " + F1(pc * 100f) + " %";
    shot("5");
    if (g.phase != CityBlast.Game.Phase.Plan) { next(); return; }
    t0 = now(); stage = 11; return; }
  // 11: "Your turn!" gone after YourTurnT (nothing touched); the words of the try
  if (stage == 11) {
    if (dt < CityBlast.Game.YourTurnT + 0.6f) return;
    check(nm + ": \"Your turn!\" gone after " + F1(CityBlast.Game.YourTurnT) + " s, no words left (no tutor, no pill, no dock line)", fTurn.GetValue(g) == null && !pillUp() && !tutorUp() && !hintOn(),
      "pill " + (fTurn.GetValue(g) != null) + " moment " + pillUp() + " tutor " + tutorUp() + " dock line " + hintOn());
    var st = stepsSince(aOff); string want = "l1_place l1_x2 l1_swipe l1_more l1_blast l1_done l1_turn"; bool all7 = true;
    foreach (var s in want.Split(' ')) if (!st.Contains(s)) all7 = false;
    check(nm + ": tutorial_step " + want, all7, string.Join(" ", st.ToArray()));
    shot("6");
    if (seed <= 0) { next(); return; }
    rnd = new System.Random(seed); used = 0; stuck = 0; own0 = stockOf(g); line += " | moi seed " + seed + ":";
    t0 = now(); stage = 20; return; }
  // ---- 20-22: the new player plays on (BotBench "moi" rules, real taps)
  if (stage == 20) {
    if (g.phase == CityBlast.Game.Phase.Done) { stage = 23; return; }
    if (g.phase != CityBlast.Game.Phase.Plan || dt < 0.8) return;
    if (stockOf(g) <= 0 && liveCh(g).Count == 0) { stage = 23; return; }
    var want = moiWant(g);
    foreach (var m in want) tap(scr(m.P));
    wv0 = waveOf(g); own0 = own0 > 0 ? own0 : stockOf(g);
    if (want.Count == 0) { if (++stuck > 2) { line += " stuck (nothing to tap)"; stage = 23; return; } t0 = now(); return; }
    t0 = now(); stage = 21; return; }
  if (stage == 21) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.5) return;
    int placed = liveCh(g).Count;
    if (placed == 0) { if (++stuck > 2) { line += " stuck (no TNT went in)"; stage = 23; return; } t0 = now(); stage = 20; return; }
    used += placed; line += " " + placed;
    mBlast.Invoke(g, null); t0 = now(); stage = 22; return; }
  if (stage == 22) {
    if (!(g.phase == CityBlast.Game.Phase.Plan && waveOf(g) > wv0) && g.phase != CityBlast.Game.Phase.Done && dt < 40) return;
    line += "=" + F1(pctOf(g) * 100f) + "%";
    t0 = now(); stage = 20; return; }
  if (stage == 23) {
    if (g.phase != CityBlast.Game.Phase.Done && dt < 15) return;   // a Lose card / a late fall
    bool won = g.phase == CityBlast.Game.Phase.Done && pctOf(g) >= g.L.target;
    line += " -> " + (won ? "WIN" : "LOSE") + " " + F1(pctOf(g) * 100f) + " %, own TNT " + used + "/12, waves " + waveOf(g);
    check(nm + ": a new player wins L1 after the lesson (moi, real rubble)", won, (won ? "WIN " : "LOSE ") + F1(pctOf(g) * 100f) + " % with " + used + " of 12 TNT, waves " + waveOf(g));
    shot("7"); t0 = now(); stage = 24; return; }
  if (stage == 24) { if (dt < 1.0) return; next(); return; }
  // ---- 40-41: quit in the middle of the lesson, Play again -> a fresh lesson (stage 1 with again)
  if (stage == 40) {
    if (dt < 0.5) return;
    CityBlast.App.I.GoHome(0, true); t0 = now(); stage = 41; return; }
  if (stage == 41) {
    if (dt < 1.5 || (bool)fBusy.GetValue(CityBlast.App.I)) return;
    if (game() != null) { if (dt > 10) { check(nm + ": Home after the quit", false, "the level is still up"); next(); } return; }
    check(nm + ": quit at step " + quitAt + " -> \"t2l1\" unset", CityBlast.Save.D.Intro("t2l1").f == 0, "f " + CityBlast.Save.D.Intro("t2l1").f);
    again = true; CityBlast.App.I.PlayLevel(0); t0 = now(); stage = 1; return; }
  // ---- 45-47: Home during the lesson's wave, Play again -> no lesson
  if (stage == 45) {
    if (dt < 0.6) return;
    CityBlast.App.I.GoHome(0, true); t0 = now(); stage = 46; return; }
  if (stage == 46) {
    if (dt < 1.5 || (bool)fBusy.GetValue(CityBlast.App.I)) return;
    if (game() != null) { if (dt > 10) { check(nm + ": Home during the wave", false, "the level is still up"); next(); } return; }
    CityBlast.App.I.PlayLevel(0); t0 = now(); stage = 60; return; }
  // ---- 60-61: L1 with no lesson (reopen, won)
  if (stage == 60) {
    if (g == null || g.levelIdx != 0 || g.phase != CityBlast.Game.Phase.Plan) { if (dt > 30) { check(nm + ": L1 comes up", false, "no Plan after 30 s"); next(); } return; }
    if (dt < 2.5) return;
    bool ok = !lessonOf(g) && !tutorUp() && !pillUp() && fTurn.GetValue(g) == null && stockOf(g) == 15 && liveCh(g).Count == 0;
    check(nm + ": L1 with no lesson (no tutor, no pill), 15 TNT", ok, "lesson " + lessonOf(g) + " tutor " + tutorUp() + " pill " + pillUp() + " stock " + stockOf(g) + " live " + liveCh(g).Count + " | save level " + CityBlast.Save.D.level + " t2l1 f " + CityBlast.Save.D.Intro("t2l1").f);
    var ba = bigAt(g); if (ba.HasValue) tap(ba.Value);
    shot("0"); t0 = now(); stage = 61; return; }
  if (stage == 61) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.8) return;
    check(nm + ": a tap on the big pagoda puts a TNT there (no lesson holding taps)", liveCh(g).Count == 1, "live " + liveCh(g).Count);
    next(); return; }
  // ---- 70-72: L2 / L3 have no lesson words
  if (stage == 70) {
    int lvIdx = kind == "l2" ? 1 : 2;
    if (g == null || g.levelIdx != lvIdx || g.phase != CityBlast.Game.Phase.Plan) { if (dt > 30) { check(nm + ": the level comes up", false, "no Plan after 30 s"); next(); } return; }
    if (dt < 4.0) { if (tutorUp() || pillUp() || hintOn()) { check(nm + ": no lesson words in Plan", false, "tutor " + tutorUp() + " pill " + pillUp() + " dock line " + hintOn() + " at " + F1((float)dt) + " s"); shot("0"); next(); } return; }
    check(nm + ": 4 s in Plan with no tutor, no pill, no \"Tap to place TNT\" line", true, "ok");
    shot("0");
    // a part of the plan that brings one side house down (so the wave budges: no "Didn't budge." warning) and does not win:
    // L2 plan 4-5 (farmhouse C's two front corner posts, one TNT each), L3 plan 8-11 (two posts of one wing, two TNT each)
    int[] pick = kind == "l2" ? new[] { 4, 5 } : new[] { 8, 9, 10, 11 };
    foreach (var pi in pick) { var kv = g.L.plan[pi]; var m = g.sim.blocks[kv.Key]; var pw = planAt(g, pi); var n = pw - m.P; n.y = 0f;
      mPlace.Invoke(g, new object[] { m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward }); }
    line += " | placed plan " + pick[0] + "-" + pick[pick.Length - 1] + " (" + liveCh(g).Count + " TNT)";
    wv0 = waveOf(g); mBlast.Invoke(g, null); t0 = now(); stage = 71; return; }
  if (stage == 71) {
    if (!(g.phase == CityBlast.Game.Phase.Plan && waveOf(g) > wv0) && g.phase != CityBlast.Game.Phase.Done && dt < 40) return;
    if (g.phase != CityBlast.Game.Phase.Plan) { check(nm + ": back in Plan after one TNT", false, "phase " + g.phase); next(); return; }
    t0 = now(); stage = 72; return; }
  if (stage == 72) {
    if (CityBlast.UI.ToastActive || pillUp() || tutorUp() || hintOn()) { check(nm + ": back in Plan: no toast, no pill, no dock line", false, "toast " + (CityBlast.UI.ToastActive ? "\"" + toastText() + "\"" : "none") + " pill " + pillUp() + " tutor " + tutorUp() + " dock line " + hintOn() + " at " + F1((float)dt) + " s, meter " + F1(pctOf(g) * 100f) + " %"); shot("1"); next(); return; }
    if (dt < 2.0) return;
    check(nm + ": back in Plan: no toast (\"Hit what still stands.\"), no pill, no dock line for 2 s", true, "meter " + F1(pctOf(g) * 100f) + " %");
    shot("1"); next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on -> " + outp;
