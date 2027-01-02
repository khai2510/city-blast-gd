// U-352 (L1 "One more TNT!": a tap on the hand's fingertip placed nothing and gave no answer; tester bản 110, 02/01, 3/3 fresh
// opens, 1320x2868 too): the BODY of an MCP execute_code call (Play mode, App started, Home on screen). Not in Assets. C# 6.
// Real taps: each finger goes through Game.FakePts (HandleInput -> Finger -> Tap, id 9101: a down frame, then a lift frame at the
// same spot), as u325. Every job is a fresh L1 lesson (t2l1 / tipL1 marks removed, PlayLevel(0) as from Home).
// Jobs in /tmp/cbm/u352-jobs.txt (one per line), else the list below:
//   tip:<W>x<H>[:<where>]  Game view W x H; where = pad (the finger pad, default), top (the very tip) or pivot (the hand's
//                    pivot, the finger's root); the point is read off the hand's RectTransform (ic-hand.png: the pad ~5 pt, the tip
//                    ~7.5 pt above the pivot).
//                    step 0: tap there -> want 1 TNT on plan post 0 (PlanHost 0, the level's plan) within 24 pt of the ring's
//                    centre, step 1.
//                    step 1 ("One more TNT!"): note what a tap there lands on (the old bug: the tower post that carries TNT 1,
//                    dropped by the U-77b rule), tap -> want 2 TNT, the new one (checked apart from Game.lessonRingM, which the fix
//                    itself places on) on a part of plan post 1's building, not TNT 1's part, within 24 pt of the ring's centre as
//                    the tutor draws it, step 3 ("Tap BLAST!"), still Plan (nothing fired, U-292(1)); BLAST -> want WIN (>= 85 %).
//   edge:<k>         1080x1920; step 0 on the ring's centre; step 1 on point k (0-7) round the ring's centre at 0.85 of
//                    Tutor.Inside's radius -> want the new TNT as above, at the ring's centre (a point nearer TNT 1 than the ring's
//                    centre is noted and left: such a tap is a tap on TNT 1). No BLAST.
//   tnt1             1080x1920; step 0 on the finger pad; step 1: a double tap on TNT 1 (down, lift, down, lift in 4 frames in a
//                    row, so the two taps are 2 frames apart) -> want the two taps inside L1's 0.6 s double-tap window (Game.lastTapT
//                    after each; a slower machine tests nothing: that line FAILs, rerun when it is idle), then Plan, 1 TNT, step 1
//                    (U-292(1): the old TNT does not fire); then the finger pad -> 2 TNT, step 3; BLAST -> want WIN.
// The real save (PlayerPrefs string + Save.D), Game.FakePts and the Game view size are put back at the end (also on an error).
// Writes /tmp/cbm/u352.txt: "ok"/"FAIL" lines, "OK n" or "FAIL bad/all", "DONE" last; shots /tmp/cbm/u352-<job #>-<n>.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
var tG = typeof(CityBlast.Game); var tTu = typeof(CityBlast.Tutor);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fTutor = tG.GetField("tutor", BF); var fStep = tG.GetField("lessonStep", BF); var fCharges = tG.GetField("charges", BF);
var fRingM = tG.GetField("lessonRingM", BF); var fPct = tG.GetField("pct", BF); var fStock = tG.GetField("stock", BF);
var fHand = tTu.GetField("hand", BF); var fLastTap = tG.GetField("lastTapT", BF);
var mAim = tG.GetMethod("Aim", BF); var mBlast = tG.GetMethod("Blast", BF); var mPlanHost = tG.GetMethod("PlanHost", BF);
foreach (var o in new object[] { fGame, fBusy, fTutor, fStep, fCharges, fRingM, fPct, fStock, fHand, fLastTap, mAim, mBlast, mPlanHost })
  if (o == null) return "a private member was renamed, or the U-352 build (Game.lessonRingM) is not in: read the GetField / GetMethod lines";
// Game view sizes (as u292 / u229shots)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "Phone " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); };

string outp = "/tmp/cbm/u352.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F1 = v => v.ToString("0.0", inv);
System.Func<Vector2, string> V = v => "(" + F1(v.x) + ", " + F1(v.y) + ")";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, CityBlast.Tutor> tutorOf = g => fTutor.GetValue(g) as CityBlast.Tutor;
System.Func<CityBlast.Game, int> stepOf = g => (int)fStep.GetValue(g);
System.Func<CityBlast.Game, List<object>> liveCh = g => { var l = new List<object>(); foreach (var c in (System.Collections.IList)fCharges.GetValue(g)) if (!(bool)c.GetType().GetField("fired").GetValue(c)) l.Add(c); return l; };
System.Func<CityBlast.Game, int> firedN = g => { int n = 0; foreach (var c in (System.Collections.IList)fCharges.GetValue(g)) if ((bool)c.GetType().GetField("fired").GetValue(c)) n++; return n; };
System.Func<object, CityBlast.Member> hostOf = c => c.GetType().GetField("host").GetValue(c) as CityBlast.Member;
System.Func<object, Vector3> worldOf = c => (Vector3)c.GetType().GetField("world").GetValue(c);
System.Func<Vector3, Vector2> scr = w => { var s = Camera.main.WorldToScreenPoint(w); return new Vector2(s.x, s.y); };
System.Func<CityBlast.Member, string> nameOf = m => m == null ? "nothing" : "#" + m.i + " " + (m.d != null ? m.d.bid : "?") + (m.anchor ? " (base)" : "");
System.Func<CityBlast.Game, int, CityBlast.Member> planHost = (g, pi) => mPlanHost.Invoke(g, new object[] { pi }) as CityBlast.Member;
System.Func<CityBlast.Game, Vector2, CityBlast.Member> aimAt = (g, s) => { var a = new object[] { s, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(g, a); return a[1] as CityBlast.Member; };
System.Func<CityBlast.Game, Vector2?> ringAt = g => { var t = tutorOf(g); return t != null && t.target != null ? t.target() : null; };
// a point of the hand on screen: overlay canvas, world = screen pixels (the hand's local frame carries its pulse and flips)
System.Func<CityBlast.Game, string, Vector2?> handAt = (g, spot) => {
  var t = tutorOf(g); if (t == null) return null; var h = fHand.GetValue(t) as RectTransform;
  if (h == null || !h.gameObject.activeInHierarchy) return null;
  var lp = spot == "pivot" ? Vector3.zero : spot == "top" ? new Vector3(0f, 7.5f, 0f) : new Vector3(0f, 5f, 0f);
  var w = h.TransformPoint(lp); return new Vector2(w.x, w.y); };
System.Func<float, float> pt = px => px / CityBlast.UI.Scale;
System.Action<Vector2> tap = p => {
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9101, pos = p, began = true, ended = false } });
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9101, pos = p, began = false, ended = true } }); };
// a double tap: down, lift, down, lift in 4 frames in a row (the two Tap calls are 2 frames apart, the least a finger can make)
System.Action<Vector2> tapTwice = p => { tap(p); tap(p); };
System.Action fresh = () => {
  CityBlast.Save.D.intro.RemoveAll(m => m.id == "t2l1" || m.id == "tipL1");
  if (CityBlast.Save.D.level < 3) CityBlast.Save.D.level = 3;
  CityBlast.Save.Write(); };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); pSel.SetValue(gv, gi0, null); };

string jf = "/tmp/cbm/u352-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "tip:1080x1920", "tip:1080x2400", "tip:1320x2868", "tip:1320x2868:top", "tip:1080x2400:pivot", "tnt1",
      "edge:0", "edge:1", "edge:2", "edge:3", "edge:4", "edge:5", "edge:6", "edge:7" };
int k = 0, stage = 0, curW = 0, curH = 0; double t0 = now(), tJob = now(); string line = "";
Vector2 tnt1S = Vector2.zero; CityBlast.Member ring1M = null; Vector2 ring1S = Vector2.zero;
Vector2 ring0S = Vector2.zero; CityBlast.Member tnt1M = null; float tapA = float.NaN;   // step 0's ring, TNT 1's part, the 1st tap's time
System.Action<string> shot = n => ScreenCapture.CaptureScreenshot("/tmp/cbm/u352-" + k + "-" + n + ".png");
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; t0 = now(); tJob = now(); CityBlast.Game.FakePts.Clear(); };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true);
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], a1 = pr.Length > 1 ? pr[1] : "", a2 = pr.Length > 2 ? pr[2] : "";
  string nm = "[" + k + "] " + jobs[k];
  int wantW = 1080, wantH = 1920;
  if (kind == "tip") { var wh = a1.Split('x'); wantW = int.Parse(wh[0]); wantH = int.Parse(wh[1]); }
  string spot = kind == "tip" && a2 != "" ? a2 : "pad";
  double dt = now() - t0;
  var g = game();
  if (stage > 0 && now() - tJob > 90) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage); next(); return; }
  // 0: the Game view size of the job, then a fresh L1 lesson from Home
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    if (curW != wantW || curH != wantH) { setSize(wantW, wantH); curW = wantW; curH = wantH; t0 = now(); stage = -1; return; }
    fresh(); CityBlast.Game.FakePts.Clear();
    CityBlast.App.I.PlayLevel(0); t0 = tJob = now(); stage = 1; line = "== " + nm; return; }
  if (stage == -1) { if (dt < 1.5) return; stage = 0; return; }   // the size takes a few frames
  // 1: the lesson is up ("Tap to place TNT!"), the camera settled: the step-0 tap
  if (stage == 1) {
    if (g == null || g.levelIdx != 0 || g.sim == null || g.phase != CityBlast.Game.Phase.Plan || tutorOf(g) == null || !ringAt(g).HasValue || !handAt(g, "pad").HasValue) {
      if (dt > 30) { check(nm + ": the L1 lesson comes up", false, "no Plan / tutor after 30 s"); next(); } return; }
    if (dt < 1.2) return;
    if (stepOf(g) != 0 || liveCh(g).Count != 0) { check(nm + ": a fresh lesson", false, "step " + stepOf(g) + " live " + liveCh(g).Count); next(); return; }
    var r0 = ringAt(g).Value; var pa = planHost(g, 0); var pb = planHost(g, 1); ring0S = r0;
    var p = kind == "tip" || kind == "tnt1" ? handAt(g, spot).Value : r0;
    line += " | cam " + Camera.main.pixelWidth + "x" + Camera.main.pixelHeight + " UI.Scale " + F1(CityBlast.UI.Scale) + " | plan posts " + nameOf(pa) + " / " + nameOf(pb)
      + " | step0 ring " + V(r0) + ", tap " + V(p) + " = " + F1(pt(Vector2.Distance(p, r0))) + " pt off, lands on " + nameOf(aimAt(g, p));
    shot("0"); tap(p); t0 = now(); stage = 2; return; }
  // 2: TNT 1 in, on the ring's part; the ring moves on ("One more TNT!")
  if (stage == 2) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.6) return;
    var l = liveCh(g); var pa = planHost(g, 0);
    float off1 = l.Count > 0 ? pt(Vector2.Distance(scr(worldOf(l[0])), ring0S)) : 999f;
    check(nm + ": step 0 tap -> 1 TNT on plan post 0 within 24 pt of the ring's centre, step 1", l.Count == 1 && hostOf(l[0]) == pa && off1 < 24f && stepOf(g) == 1,
      "live " + l.Count + (l.Count > 0 ? " on " + nameOf(hostOf(l[0])) + " " + F1(off1) + " pt off the ring's centre" : "") + " step " + stepOf(g));
    if (l.Count != 1 || stepOf(g) != 1) { next(); return; }
    t0 = now(); stage = 3; return; }
  // 3: the step-1 tap (or the double tap on TNT 1 first)
  if (stage == 3) {
    if (dt < 0.5) return;
    var r1n = ringAt(g); var padN = handAt(g, spot);
    if (!r1n.HasValue || !padN.HasValue) { check(nm + ": the 'One more TNT!' ring and hand", false, "ring " + r1n.HasValue + " hand " + padN.HasValue); next(); return; }
    var l = liveCh(g); ring1S = r1n.Value; ring1M = fRingM.GetValue(g) as CityBlast.Member; tnt1S = scr(worldOf(l[0]));
    var t1host = hostOf(l[0]); tnt1M = t1host; var t = tutorOf(g); float inR = (t.radius + 16f) * CityBlast.UI.Scale;
    Vector2 p = padN.Value;
    if (kind == "edge") { float an = int.Parse(a1) * Mathf.PI / 4f; p = ring1S + new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * inR * 0.85f; }
    var lands = aimAt(g, p);
    line += " | step1 ring " + V(ring1S) + " on " + nameOf(ring1M) + (ring1M == planHost(g, 1) ? " (plan post 1)" : " (NOT plan post 1)") + ", TNT 1 " + F1(pt(Vector2.Distance(ring1S, tnt1S))) + " pt away (want >= 60)"
      + " | tap " + V(p) + " = " + F1(pt(Vector2.Distance(p, ring1S))) + " pt off the centre (Inside " + F1(pt(inR)) + " pt), " + F1(pt(Vector2.Distance(p, tnt1S))) + " pt off TNT 1, lands on " + nameOf(lands)
      + (lands != null && lands == t1host ? " = TNT 1's post (the old bug: dropped, no sound)" : "");
    shot("1");
    if (kind == "edge" && Vector2.Distance(p, tnt1S) < Vector2.Distance(p, ring1S)) { check(nm + ": edge point nearer TNT 1 than the ring's centre (a tap on TNT 1): left", true, "skipped"); next(); return; }
    if (kind == "tnt1") { tapA = float.NaN; tapTwice(tnt1S); t0 = now(); stage = 30; return; }
    tap(p); t0 = now(); stage = 4; return; }
  // 30: the 1st tap of the double tap is in (2 of its 4 frames left): its time, as Tap stamped it
  if (stage == 30) {
    int left = CityBlast.Game.FakePts.Count;
    if (left > 2 && dt < 10) return;
    if (left == 2) tapA = (float)fLastTap.GetValue(g);
    t0 = now(); stage = 31; return; }
  if (stage == 31) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.7) return;
    // the 2nd tap stamps lastTapT too (a double tap that fired sets it to -9): the gap must be inside L1's 0.6 s window, else
    // the two taps were two slow taps and the check below tested nothing
    float tapB = (float)fLastTap.GetValue(g), gap = tapB - tapA; int fired = firedN(g);
    check(nm + ": the two taps on TNT 1 are a double tap (inside L1's 0.6 s window; else rerun on an idle machine)", fired > 0 || (!float.IsNaN(tapA) && gap < 0.6f),
      float.IsNaN(tapA) ? "the 1st tap's time was not seen" : "gap " + gap.ToString("0.00", inv) + " s");
    check(nm + ": double tap on TNT 1 on 'One more TNT!' -> nothing fires (U-292(1))", g.phase == CityBlast.Game.Phase.Plan && liveCh(g).Count == 1 && fired == 0 && stepOf(g) == 1,
      "phase " + g.phase + " live " + liveCh(g).Count + " fired " + fired + " step " + stepOf(g));
    var padN = handAt(g, "pad"); if (!padN.HasValue) { check(nm + ": the hand after the double tap", false, "none"); next(); return; }
    tap(padN.Value); t0 = now(); stage = 4; return; }
  // 4: TNT 2 in where the ring is, nothing fired, "Tap BLAST!". Checked apart from Game.lessonRingM (the fix places on it): the
  // building of plan post 1 (the lesson's 2nd ring is on it, SecondLessonPoint may take another ground post of it), not TNT 1's
  // part (no stack), within 24 pt of the ring's centre as the tutor drew it at step 1
  if (stage == 4) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.6) return;
    var l = liveCh(g); var h2 = l.Count > 1 ? hostOf(l[1]) : null; var p1 = planHost(g, 1);
    float off2 = l.Count > 1 ? pt(Vector2.Distance(scr(worldOf(l[1])), ring1S)) : 999f;
    bool atRing = h2 != null && h2 != tnt1M && p1 != null && p1.d != null && h2.d != null && h2.d.bid == p1.d.bid && off2 < 24f;
    bool ok = g.phase == CityBlast.Game.Phase.Plan && firedN(g) == 0 && l.Count == 2 && atRing && stepOf(g) == 3;
    check(nm + ": step 1 tap -> 2nd TNT on plan post 1's building, not TNT 1's part, within 24 pt of the ring's centre, step 3, nothing fired", ok,
      "phase " + g.phase + " live " + l.Count + " fired " + firedN(g) + (h2 != null ? " TNT 2 on " + nameOf(h2) + (h2 == ring1M ? " (= lessonRingM)" : " (NOT lessonRingM)") + ", " + F1(off2) + " pt off the ring's centre" : "") + " step " + stepOf(g));
    shot("2");
    if (!ok || kind == "edge") { next(); return; }
    mBlast.Invoke(g, null); t0 = now(); stage = 5; return; }
  // 5: the BLAST of the lesson: want WIN
  if (stage == 5) {
    if (g.phase != CityBlast.Game.Phase.Done && dt < 40) return;
    float pc = (float)fPct.GetValue(g), cl = (float)tG.GetField("coll", BF).GetValue(g);   // pct and coll are 0-1 fractions, as L.target / L.keepMax
    check(nm + ": BLAST -> WIN (>= 85 %)", g.phase == CityBlast.Game.Phase.Done && pc >= g.L.target && cl <= g.L.keepMax,
      "phase " + g.phase + " pct " + F1(pc * 100f) + " % (target " + F1(g.L.target * 100f) + ") coll " + F1(cl * 100f) + " % (max " + F1(g.L.keepMax * 100f) + ")");
    shot("3"); t0 = now(); stage = 6; return; }
  if (stage == 6) { if (dt < 1.0) return; next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on -> " + outp;
