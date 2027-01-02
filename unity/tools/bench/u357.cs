// U-357(1) (tester vòng 2-3 bản 110, L7 1/1: "Play On 900" tapped fast, a later tap of the burst put a TNT down; the app closed
// then, the level came back with 2 of the 3 TNT bought): the BODY of an MCP execute_code call (Play mode, App started, Home on
// screen). Not in Assets. C# 6. Level: position 7 (IDX 6, +3 TNT a rescue), 1,000 coins so the green "Play On 900" is there.
// Each job: a fresh try (retry, no pick card); once Plan is up: the lesson hand off (EndTutor), stock 0, Game.pct 0.6 (>= the
// 50 % of U-307(c)), Game.Lose(null) -> the "Continue?" card; after 0.8 s the card's own Play On button (LoseCard.rescue, its
// onClick: playOnTap -> Game.DoRescue, as a tap on it) -> at once: no card, Plan, stock 3, the hold (Save.D.resc) 3 on disk.
// Then the burst: fingers through Game.FakePts (HandleInput -> Finger -> Tap, as u325 / u352), fed one frame at a time (a frame
// is queued only once the last one was read), each tap a new id (as the Input System's touchId) on the screen point of the
// level's first plan part that Aim finds (a tap there places a TNT; where the Play On button sat is logged with what lies
// under it). Jobs (default list; /tmp/cbm/u357-jobs.txt overrides, one per line):
//   tight:<n>  n taps, each a down frame then a lift frame, the next tap's down in the very next frame (no frame between: the
//              closest two taps can be; unguarded, tap 2 is a double tap on tap 1's TNT and fires it, as on the tester's L7)
//   human:<n>  n taps, down 0.08 s, 0.12 s between a lift and the next down (a quick thumb, ~5 taps a second)
//   rest:<n>   as human, with a finger resting on the screen (id 9200, down at the screen's bottom-left from the time the card is
//              up, held through to the reopen): it must not hold the guard on
//   slow:0     no burst: the guard ends by itself RescueTapGap s after the Play On tap
// After the burst: want 0 TNT placed, none fired, Plan, stock 3, the hold 3 on disk (PlayerPrefs, what an app closed now comes
// back to); the guard (Game.rescTapT) off RescueTapGap s after the last burst frame (<= +0.4 s for slow frames); the largest
// gap between burst frames the guard saw under RescueTapGap (else the machine was too slow to test a burst: that line FAILs,
// rerun when it is idle). Then one more tap on the same point after the guard is off: want 1 TNT, stock 2 (taps work as
// before). Then the app "closed and opened again": FakePts cleared, Save.Load() (the save on disk, as at start), PlayLevel:
// want stock = the level's TNT + 3.
// The real save (PlayerPrefs string + Save.D) and Game.FakePts are put back at the end (also on an error). Writes
// /tmp/cbm/u357.txt: "ok"/"FAIL" lines, one "==" line per job, "OK n" or "FAIL bad/all", "DONE" last; shots
// /tmp/cbm/u357-<job #>-<card|burst|tap|reopen>.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPct = tG.GetField("pct", BF); var fStock = tG.GetField("stock", BF); var fCharges = tG.GetField("charges", BF); var fLose = tG.GetField("lose", BF);
var fRescT = tG.GetField("rescTapT", BF); var fGap = tG.GetField("RescueTapGap", BF);
var mLose = tG.GetMethod("Lose", BF); var mEnd = tG.GetMethod("EndTutor", BF); var mAim = tG.GetMethod("Aim", BF); var mPlanHost = tG.GetMethod("PlanHost", BF);
foreach (var o in new object[] { fGame, fBusy, fPct, fStock, fCharges, fLose, fRescT, fGap, mLose, mEnd, mAim, mPlanHost })
  if (o == null) return "a private member was renamed, or the U-357(1) build (Game.rescTapT / RescueTapGap) is not in: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u357.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F2 = v => v.ToString("0.00", inv);
System.Func<Vector2, string> V = v => "(" + v.x.ToString("0", inv) + ", " + v.y.ToString("0", inv) + ")";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, int> liveN = gm => { int n = 0; foreach (var c in (System.Collections.IList)fCharges.GetValue(gm)) if (!(bool)c.GetType().GetField("fired").GetValue(c)) n++; return n; };
System.Func<CityBlast.Game, int> firedN = gm => { int n = 0; foreach (var c in (System.Collections.IList)fCharges.GetValue(gm)) if ((bool)c.GetType().GetField("fired").GetValue(c)) n++; return n; };
System.Func<CityBlast.Game, int> stockOf = gm => (int)fStock.GetValue(gm);
System.Func<CityBlast.Member, string> nameOf = m => m == null ? "nothing" : "#" + m.i + " " + (m.d != null ? m.d.bid : "?") + (m.anchor ? " (base)" : "");
System.Func<CityBlast.Game, Vector2, CityBlast.Member> aimAt = (gm, s) => { var a = new object[] { s, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(gm, a); return a[1] as CityBlast.Member; };
// the hold on disk: what an app closed now reads at start
System.Func<int> diskHold = () => { var sv = PlayerPrefs.GetString(CityBlast.Save.Key, ""); if (sv == "") return -1; var sd = JsonUtility.FromJson<CityBlast.SaveData>(sv); return sd != null && sd.resc != null ? sd.resc.tnt : -1; };
System.Func<int> diskSlot = () => { var sv = PlayerPrefs.GetString(CityBlast.Save.Key, ""); if (sv == "") return -1; var sd = JsonUtility.FromJson<CityBlast.SaveData>(sv); return sd != null && sd.resc != null ? sd.resc.slot : -1; };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
const int IDX = 6;   // position 7

// the fingers, fed one frame at a time (queued only when the last frame was read): taps = x, y, down s (0 = one frame),
// s from the last lift (0 = the next frame); the resting finger (id 9200) is in every frame while restOn
var taps = new List<float[]>();
int tapI = 0, tapSt = 0, tapId = 0; double tapT = 0;
bool restOn = false, restBegun = false, tapsRead = true; Vector2 restP = new Vector2(30f, 30f);
System.Action feed = () => {
  if (CityBlast.Game.FakePts.Count > 0) return;
  tapsRead = tapI >= taps.Count;   // the queue is empty: every frame queued so far was read; true = no tap frame left to send
  var fr = new List<CityBlast.Pt>();
  if (restOn) { fr.Add(new CityBlast.Pt { id = 9200, pos = restP, began = !restBegun, ended = false }); restBegun = true; }
  if (tapI < taps.Count)
  {
    var tq = taps[tapI]; var tp = new Vector2(tq[0], tq[1]);
    if (tapSt == 0) { if (now() - tapT >= tq[3]) { tapId = 9101 + tapI; fr.Add(new CityBlast.Pt { id = tapId, pos = tp, began = true, ended = false }); tapSt = 1; tapT = now(); } }
    else { bool up = now() - tapT >= tq[2]; fr.Add(new CityBlast.Pt { id = tapId, pos = tp, began = false, ended = up }); if (up) { tapSt = 0; tapT = now(); tapI++; } }
  }
  if (fr.Count > 0) CityBlast.Game.FakePts.Enqueue(fr);
};
System.Func<bool> fed = () => tapsRead && tapI >= taps.Count;   // every tap frame sent and read (a resting-finger frame may be queued)

string jf = "/tmp/cbm/u357-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "tight:10", "human:10", "rest:10", "slow:0" };
int k = 0, stage = 0, lt = 0, nTap = 0; double t0 = now(), tJob = now(); string line = "", kind = "";
Vector2 tapP = Vector2.zero; float lastRt = -1f, maxGap = 0f, gap = 0f;
System.Action<string> shot = n => ScreenCapture.CaptureScreenshot("/tmp/cbm/u357-" + k + "-" + n + ".png");
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; t0 = now(); tJob = now(); CityBlast.Game.FakePts.Clear(); taps.Clear(); tapI = 0; tapSt = 0; restOn = false; restBegun = false; tapsRead = true; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true);
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); kind = pr[0]; nTap = pr.Length > 1 ? int.Parse(pr[1]) : 0;
  string nm = "[" + k + "] " + jobs[k];
  double dt = now() - t0;
  var g = game();
  if (stage > 0 && now() - tJob > 90) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage); next(); return; }
  if (stage >= 2 && stage <= 5) feed();
  // the guard's stamps: the largest step between two of them = the largest gap between burst frames it saw
  if (g != null && stage >= 3 && stage <= 4) { float rt = (float)fRescT.GetValue(g); if (rt >= 0f && rt != lastRt) { if (lastRt >= 0f) maxGap = Mathf.Max(maxGap, rt - lastRt); lastRt = rt; } }
  // 0: a fresh try, 1,000 coins, no hold
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    CityBlast.Save.D.coins = 1000; CityBlast.Save.D.resc = new CityBlast.RescueHold(); CityBlast.Save.Write(); CityBlast.Game.FakePts.Clear();
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = tJob = now(); stage = 1; line = "== " + nm; return; }
  // 1: Plan up, the camera settled: the tap point, then lost at 60 % with no TNT left
  if (stage == 1) {
    if (g == null || g.levelIdx != IDX || g.sim == null || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I)) { if (dt > 30) { check(nm + ": the level opens", false, "no Plan after 30 s"); next(); } return; }
    if (dt < 1.5) return;
    mEnd.Invoke(g, null); lt = stockOf(g);
    CityBlast.Member hm = null; tapP = Vector2.zero;
    for (int i = 0; i < 8 && hm == null; i++) {
      var ph = mPlanHost.Invoke(g, new object[] { i }) as CityBlast.Member;
      if (ph == null || ph.go == null) continue;
      var sp = Camera.main.WorldToScreenPoint(ph.go.transform.position); var sp2 = new Vector2(sp.x, sp.y);
      if (sp.z > 0f && aimAt(g, sp2) != null) { hm = aimAt(g, sp2); tapP = sp2; } }
    if (hm == null) { tapP = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); hm = aimAt(g, tapP); }
    line += " | slot " + g.L.slot + " level TNT " + lt + " | tap point " + V(tapP) + " on " + nameOf(hm);
    if (hm == null) { check(nm + ": a point on the town to tap", false, "none found"); next(); return; }
    fStock.SetValue(g, 0); fPct.SetValue(g, 0.6f); mLose.Invoke(g, new object[] { null });
    if (kind == "rest") restOn = true;
    gap = (float)fGap.GetValue(null); t0 = now(); stage = 2; return; }
  // 2: the "Continue?" card up: its own Play On button
  if (stage == 2) {
    var lc = fLose.GetValue(g) as CityBlast.Overlays.LoseCard;
    if (dt < 0.8 || lc == null || lc.r == null || lc.rescue == null) { if (dt > 8) { check(nm + ": the Continue? card with Play On", false, "lose " + (lc != null) + " rescue " + (lc != null && lc.rescue != null)); next(); } return; }
    var br = (RectTransform)lc.rescue.transform; var bw = br.TransformPoint(br.rect.center); var bs = new Vector2(bw.x, bw.y);   // overlay canvas: world = screen pixels
    line += " | Play On at " + V(bs) + ", under it " + nameOf(aimAt(g, bs));
    shot("card");
    lc.rescue.onClick.Invoke();
    var lc2 = fLose.GetValue(g) as CityBlast.Overlays.LoseCard; var rh = CityBlast.Save.D.resc;
    check(nm + ": Play On 900 -> no card, Plan, stock 3, hold 3 (save and disk)", lc2 == null && g.phase == CityBlast.Game.Phase.Plan && stockOf(g) == 3 && rh != null && rh.tnt == 3 && rh.slot == g.L.slot && diskHold() == 3 && diskSlot() == g.L.slot,
      "card " + (lc2 != null) + " phase " + g.phase + " stock " + stockOf(g) + " hold " + (rh != null ? rh.tnt + " @" + rh.slot : "none") + " disk " + diskHold() + " @" + diskSlot());
    lastRt = (float)fRescT.GetValue(g); maxGap = 0f;
    check(nm + ": the guard is on from the Play On tap", lastRt >= 0f, "rescTapT " + F2(lastRt));
    taps.Clear(); tapI = 0; tapSt = 0; tapT = now();
    bool tight = kind == "tight";
    for (int i = 0; i < nTap; i++) taps.Add(new float[] { tapP.x, tapP.y, tight ? 0f : 0.08f, tight ? 0f : (i == 0 ? 0.1f : 0.12f) });
    t0 = now(); stage = 3; return; }
  // 3: the burst is fed
  if (stage == 3) { if (!fed()) return; t0 = now(); stage = 4; return; }
  // 4: the guard ends by itself (no burst finger down for RescueTapGap s)
  if (stage == 4) {
    float rtNow = (float)fRescT.GetValue(g);
    if (rtNow >= 0f) { if (dt > 5) { check(nm + ": the guard ends", false, "still on 5 s after the burst (rescTapT " + F2(rtNow) + ", now " + F2(Time.unscaledTime) + ")"); next(); } return; }
    float off = Time.unscaledTime - lastRt;
    shot("burst");
    check(nm + ": " + nTap + " taps on the town right after Play On -> 0 TNT placed, none fired, Plan, stock 3", liveN(g) == 0 && firedN(g) == 0 && g.phase == CityBlast.Game.Phase.Plan && stockOf(g) == 3,
      "live " + liveN(g) + " fired " + firedN(g) + " phase " + g.phase + " stock " + stockOf(g));
    check(nm + ": the hold on disk still 3 (an app closed now gets 3 back)", diskHold() == 3 && diskSlot() == g.L.slot, "disk " + diskHold() + " @" + diskSlot());
    if (nTap > 0) check(nm + ": one burst for the guard (largest gap between its frames < RescueTapGap " + F2(gap) + " s; else the machine was too slow: rerun when idle)", maxGap < gap, "largest gap " + F2(maxGap) + " s");
    check(nm + ": the guard ends RescueTapGap s after the last burst frame (+0.4 s for slow frames)" + (restOn ? ", a finger resting on the screen" : ""), off >= gap - 0.05f && off <= gap + 0.4f, "off " + F2(off) + " s after it");
    line += " | largest burst gap " + F2(maxGap) + " s, guard off " + F2(off) + " s after the last burst frame";
    taps.Add(new float[] { tapP.x, tapP.y, 0.08f, 0f }); t0 = now(); stage = 5; return; }
  // 5: one tap after the guard: a TNT as before
  if (stage == 5) {
    if (!fed() || dt < 0.5) return;
    shot("tap");
    check(nm + ": a tap after the guard places a TNT (1 TNT, stock 2)", liveN(g) == 1 && firedN(g) == 0 && stockOf(g) == 2, "live " + liveN(g) + " fired " + firedN(g) + " stock " + stockOf(g));
    // the app closed and opened again: nothing of this try's memory, the save on disk read as at start
    restOn = false; CityBlast.Game.FakePts.Clear(); CityBlast.Save.Load();
    check(nm + ": reopen: the hold read back from disk is 3", CityBlast.Save.D.resc != null && CityBlast.Save.D.resc.tnt == 3, "hold " + (CityBlast.Save.D.resc != null ? CityBlast.Save.D.resc.tnt.ToString() : "none"));
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = now(); stage = 6; return; }
  // 6: the level again: its TNT + the 3 bought
  if (stage == 6) {
    if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || dt < 1.0) { if (dt > 30) { check(nm + ": the level opens again", false, "no Plan after 30 s"); next(); } return; }
    shot("reopen");
    check(nm + ": reopened -> stock = level TNT " + lt + " + 3", stockOf(g) == lt + 3, "stock " + stockOf(g));
    t0 = now(); stage = 7; return; }
  if (stage == 7) { if (dt < 0.5) return; next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
