// U-323 (PREP 320): out of TNT with a booster left. The BODY of an MCP execute_code call (Play mode, after App started, Home on
// screen). Not in Assets. C# 6. Level: position 13 (L13, Normal, no unlock card). Each job: a fresh try (retry, no pick card) whose
// stock is set to THREE TNT once it opens, all stacked on tower C's top core block C171 (560 hp: tower C comes down, about 10 %),
// BLAST; the bench watches the wave to its end. (Build 01/01 19:0x: the first bench put ONE TNT on the plan's first spot, pier A7 798 hp;
// every L13 part has >= 560 hp, so nothing broke: every job went WaveDone's "Didn't budge" way and none met BoostStill. Three on
// tower B's pier B77 took the whole level down, 99-100 %, a win.)
//   dud    Ball, the old opening (one TNT on pier A7, nothing breaks): the booster shown with its dock line, and no
//          "Didn't budge. Try another spot." toast (none to try with; it kept the dock line off)
// "Still" = the start of the last run of frames with fewer than 3 bodies faster than 1 m/s (Sim.MovingCount) before the wave ended
// (game time, sim.gameT; real time = EditorApplication.timeSinceStartup). Jobs (default list; /tmp/cbm/u323-jobs.txt overrides):
//   ball   Ball unlocked (2 in stock), Strike locked: the booster shown (Game.BoostWaiting, BoostKey wreck) <= 2 s of game time
//          after still; the ring "boostRing" on the Ball chip; the dock line = "Smash a whole chunk."; the Lose card no sooner
//          than BoostWait s (real) after it and <= 8 s after still; the Ball stock still 2
//   sky    the same with the Strike (Ball locked): "Drop it from the sky."
//   none   nothing unlocked: never back in Plan; the Lose card <= 8 s of game time after still (WaveDone + the U-186 wait)
//   use    Ball: when shown, arm it (Game.Chip) and swing at a standing part (Game.Tap): the ring goes while armed, stock 2 -> 1;
//          after that wave the second swing (owed) is shown again or the level is won; Done within 60 s, never stuck
//   slow   Ball: from shown + 4 s to shown + 8 s (real) one piece of rubble is kept sliding at 0.8 m/s (a slow fall: under the
//          1 m/s of "fast", over the 0.5 m/s of calm; no gravity, no contacts, so nothing stops it): its speed after each step
//          0.5-1 m/s; no card while it slides; the card <= 2 s after it stops (made kinematic where it is)
//   pause  Ball: paused (Back / Game.Pause) from shown + 2 s for 4 s (real), then Resume: the card no sooner than BoostWait s of
//          unpaused time after it was shown
//   armed  (review fix) Ball: armed at shown + 1.5 s and left armed: the card no sooner than BoostWait s after arming; Play On
//          (Game.Rescue, 1,000 coins) puts the Ball down, and a tap on a standing part then places a TNT (no swing, no Ball spent)
//   card   (review fix) Ball: the Get More card opened at shown + 1.5 s (as a 0-stock chip does) and left up 8 s: no Lose card
//          under it; closed by its ✕: the card no sooner than BoostWait s after that
// Every job that ends on the Lose card: the wave it reports is the one of the BLAST (+1 after a Ball swing: "use"), not the
// one WaveEnd opened for the booster (review fix: BoostOver).
// The real save (PlayerPrefs string + Save.D) is put back at the end. Writes /tmp/cbm/u323.txt: "ok"/"FAIL" lines, one "==" line of
// times per job, "OK n" or "FAIL bad/all", "DONE" last. Shots /tmp/cbm/u323-<job>-shown.png (1 s after the booster is shown).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fStock = tG.GetField("stock", BF); var fLose = tG.GetField("lose", BF); var fClear = tG.GetField("clearR", BF); var fPct = tG.GetField("pct", BF);
var fArmed = tG.GetField("armed", BF); var fBallLeft = tG.GetField("ballLeft", BF); var fWave = tG.GetField("wave", BF); var mRescue = tG.GetMethod("Rescue", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mChip = tG.GetMethod("Chip", BF); var mTap = tG.GetMethod("Tap", BF); var mPause = tG.GetMethod("Pause", BF); var mChipScreen = tG.GetMethod("ChipScreen", BF);
var fHintT = typeof(CityBlast.Hud).GetField("placeHintT", BF); var fHintR = typeof(CityBlast.Hud).GetField("placeHintR", BF);
foreach (var o in new object[] { fGame, fBusy, fStock, fLose, fClear, fPct, fArmed, fBallLeft, fWave, mRescue, mPlace, mBlast, mEnd, mChip, mTap, mPause, mChipScreen, fHintT, fHintR })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u323.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.IO.File.WriteAllText("/tmp/cbm/u323-save.txt", save0);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<double, string> F2 = v => v.ToString("0.00", inv);
const int IDX = 12;   // position 13 = L13
string jf = "/tmp/cbm/u323-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "ball", "sky", "none", "use", "slow", "pause", "armed", "card", "dud", "ball" };
int k = 0, stage = 0, sub = 0; double t0 = 0, tJob = 0; string line = "";
double blastS = -1, stillS = -1, stillR = -1, shownS = -1, shownR = -1, cardS = -1, cardR = -1, pushEnd = -1, pausedAt = -1, pausedFor = 0, armR = -1, moreR = -1, moreShutR = -1;
int st0w = 0, st0s = 0, swings = 0, wave0 = 0, live0 = 0, retries = 0; bool shot = false; CityBlast.Member pushed = null; float slideMin = 9f, slideMax = 0f;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<string> stocks = () => "wreck " + CityBlast.Boosters.Stock("wreck") + " sky " + CityBlast.Boosters.Stock("sky");
System.Func<string> hint = () => { var r = fHintR.GetValue(CityBlast.Hud.I) as RectTransform; var t = fHintT.GetValue(CityBlast.Hud.I) as UnityEngine.UI.Text;
  return r == null || t == null || !r.gameObject.activeInHierarchy ? "(off)" : t.text; };
System.Func<Transform> ringT = () => CityBlast.UI.root != null ? CityBlast.UI.root.Find("boostRing") : null;
System.Func<CityBlast.Game, string, Vector2?> chipAt = (g, key) => (Vector2?)mChipScreen.Invoke(g, new object[] { key });
System.Func<Transform> pauseT = () => CityBlast.UI.root != null ? CityBlast.UI.root.Find("pause") : null;
System.Func<Transform, string, UnityEngine.UI.Button> btnIn = (root, n) => { if (root == null) return null;
  foreach (var b in root.GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == n && b.gameObject.activeInHierarchy && b.IsInteractable()) return b; return null; };
System.Func<CityBlast.Game, Vector2?> standing = g => { CityBlast.Member best = null; float bd = 1e9f; var cam = Camera.main;
  foreach (var b in g.sim.blocks) { if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !g.sim.Standing(b)) continue;
    var s = cam.WorldToScreenPoint(b.P); if (s.z <= 0 || s.x < cam.pixelWidth * 0.1f || s.x > cam.pixelWidth * 0.9f || s.y < cam.pixelHeight * 0.25f || s.y > cam.pixelHeight * 0.85f) continue;
    float d = Vector2.Distance(new Vector2(s.x, s.y), new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.5f)); if (d < bd) { bd = d; best = b; } }
  if (best == null) return null; var sp = cam.WorldToScreenPoint(best.P); return new Vector2(sp.x, sp.y); };
System.Func<CityBlast.Game, CityBlast.Member> rubble = g => {
  foreach (var f in g.sim.frags) if (f.rb != null && !f.rb.isKinematic) return f;
  foreach (var b in g.sim.blocks) if (b.rb != null && !b.anchor && !b.keep && !b.rb.isKinematic && (b.dead || !g.sim.Standing(b))) return b;
  return null; };
System.Action restore = () => { PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; sub = 0; retries = 0; };
// the opening is physics: once in about 12 (build 01/01 19:2x) the top of C took the rest down, a win (99.7 %). A win out of TNT is
// the game's right call and says nothing of the booster wait: the job is played again, at most twice; three wins in a row FAIL
System.Func<CityBlast.Game, bool> again = g => { if (retries >= 2) return false; retries++;
  W(line + " | the opening won (" + F2((float)fPct.GetValue(g) * 100) + " %): the job again"); line = ""; stage = 0; sub = 0; return true; };
System.Action<CityBlast.Game, string> ends = (g, nm) => {
  // the card came: the times of this job
  float pct = (float)fPct.GetValue(g); bool won = fClear.GetValue(g) != null; bool lost = fLose.GetValue(g) != null;
  line += " | END " + (won ? "WIN" : lost ? "LOSE card" : "Done?") + " pct " + F2(pct * 100) + " calm " + F2(g.sim.calmSteps * g.L.dt) + " s | " + stocks();
  line += " | blast->still " + F2(stillS - blastS) + " s, still->shown " + (shownS >= 0 ? F2(shownS - stillS) : "-") + " s (game), shown->card " + (shownR >= 0 ? F2(cardR - shownR) : "-") + " s (real), still->card " + F2(cardS - stillS) + " s (game) / " + F2(cardR - stillR) + " s (real)";
};
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true); System.IO.File.Delete("/tmp/cbm/u323-save.txt");
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  string nm = jobs[k] + "#" + k; string job = jobs[k];
  bool ballJob = job == "ball" || job == "use" || job == "slow" || job == "pause" || job == "armed" || job == "card" || job == "dud";
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D;
    CityBlast.SaveData.Set(d.bseen, "wreck", ballJob ? 1 : 0); CityBlast.SaveData.Set(d.bst, "wreck", ballJob ? 2 : 0);
    CityBlast.SaveData.Set(d.bseen, "sky", job == "sky" ? 1 : 0); CityBlast.SaveData.Set(d.bst, "sky", job == "sky" ? 2 : 0);
    CityBlast.SaveData.Set(d.bseen, "net", 0);
    foreach (var kk in new[] { "wreck", "sky", "net" }) { var mk = d.Intro(kk); mk.c = 1; mk.f = 1; }
    d.Intro("rotate").f = 1; d.pick = new CityBlast.PickHold(); CityBlast.Save.Write();
    st0w = CityBlast.Boosters.Stock("wreck"); st0s = CityBlast.Boosters.Stock("sky");
    blastS = stillS = stillR = shownS = shownR = cardS = cardR = pushEnd = pausedAt = armR = moreR = moreShutR = -1; pausedFor = 0; swings = 0; shot = false; pushed = null; slideMin = 9f; slideMax = 0f;
    if (k == 0) { var li = CityBlast.App.I.levels[IDX]; W("level " + (IDX + 1) + " = L" + li.slot + " " + li.name + " | BoostStill " + CityBlast.Game.BoostStill + " BoostWait " + CityBlast.Game.BoostWait + " BoostCalmMax " + CityBlast.Game.BoostCalmMax); }
    line = "== " + nm;
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = tJob = now(); stage = 1; return; }
  var g = game();
  if (now() - tJob > 150) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage + (g != null ? " phase " + g.phase + " shown " + g.BoostWaiting : "")); next(); return; }
  if (g == null || g.levelIdx != IDX || g.sim == null) { return; }
  // 1: open, one TNT, BLAST
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || now() - t0 < 1.0) return;
    mEnd.Invoke(g, null);
    if (job == "dud") {   // one TNT on the plan's first spot (pier A7, 798 hp): nothing breaks, WaveDone's "Didn't budge" path
      fStock.SetValue(g, 1); CityBlast.Hud.I.SetTnt(1);
      var kv = g.L.plan[0]; var h = g.sim.blocks[kv.Key]; var nr = kv.Value - h.P; nr.y = 0;
      mPlace.Invoke(g, new object[] { h, kv.Value, nr.sqrMagnitude > 1e-6f ? nr.normalized : Vector3.forward });
    } else {   // three TNT stacked on tower C's top core block C171 (560 hp, ~220 a TNT): the top breaks, the towers stand
      fStock.SetValue(g, 3); CityBlast.Hud.I.SetTnt(3);
      var h = g.sim.blocks[171]; var pt = h.P + new Vector3(0f, 0f, -h.half.z);
      for (int n = 0; n < 3; n++) mPlace.Invoke(g, new object[] { h, pt, Vector3.back });
    }
    line += " | chips wreck " + (chipAt(g, "wreck").HasValue ? "on" : "off") + " sky " + (chipAt(g, "sky").HasValue ? "on" : "off") + " | stock " + fStock.GetValue(g);
    mBlast.Invoke(g, null); blastS = g.sim.gameT; wave0 = (int)fWave.GetValue(g); stage = 2; t0 = now(); return; }
  // 2: the wave: track "still" until the level is back in Plan (the booster shown) or Done (a card)
  if (stage == 2) {
    if (g.phase == CityBlast.Game.Phase.Plan) {
      if (!g.BoostWaiting) { check(nm + ": back in Plan only with the booster shown", false, "Plan, not shown, stock " + fStock.GetValue(g)); next(); return; }
      shownS = g.sim.gameT; shownR = now(); if (stillS < 0) { stillS = shownS; stillR = shownR; }
      string wantKey = job == "sky" ? "sky" : "wreck";
      check(nm + ": shown <= 2 s (game) after still", job != "none" && shownS - stillS <= 2.0, "still->shown " + F2(shownS - stillS) + " s game (hold began " + F2(g.lastBoostLowT - blastS) + " s after BLAST)");
      check(nm + ": the booster shown", g.BoostKey == wantKey, "BoostKey " + (g.BoostKey ?? "null") + " want " + wantKey);
      stage = 3; sub = 0; t0 = now(); return; }
    if (g.phase == CityBlast.Game.Phase.Done) {
      cardS = g.sim.gameT; cardR = now(); if (stillS < 0) { stillS = cardS; stillR = cardR; }
      ends(g, nm);
      bool won = fClear.GetValue(g) != null;
      if (won) { if (again(g)) return; check(nm + ": a loss with the opening (3 wins in a row: pick another spot)", false, "WON"); next(); return; }
      if (job == "none") {
        check(nm + ": no booster: the Lose card <= 8 s (game) after still", cardS - stillS <= 8.0, "still->card " + F2(cardS - stillS) + " s game / " + F2(cardR - stillR) + " s real");
        check(nm + ": no booster: never shown", shownS < 0, "shown " + (shownS >= 0));
      } else check(nm + ": a booster left: shown before any card", false, "the Lose card came with " + stocks() + " (chips wreck " + (chipAt(g, "wreck").HasValue ? "on" : "off") + " sky " + (chipAt(g, "sky").HasValue ? "on" : "off") + ")");
      next(); return; }
    // from the fall on (Settle / Booster, where WaveDone runs): the 3-2-1 and the blast itself are not "still"
    bool falling = g.phase == CityBlast.Game.Phase.Settle || g.phase == CityBlast.Game.Phase.Booster;
    int mv = g.sim.MovingCount();
    if (!falling || mv >= 3) { stillS = -1; stillR = -1; } else if (stillS < 0) { stillS = g.sim.gameT; stillR = now(); }
    return; }
  // 3: the booster is shown; the job's doings; the card
  if (stage == 3) {
    double since = now() - shownR - pausedFor;   // unpaused real time since shown
    if (g.phase == CityBlast.Game.Phase.Done) {
      cardS = g.sim.gameT; cardR = now(); ends(g, nm);
      bool won = fClear.GetValue(g) != null;
      if (job == "use") {
        check(nm + ": used: one Ball use spent", CityBlast.Boosters.Stock("wreck") == st0w - 1, stocks() + " (swings " + swings + ")");
        check(nm + ": used: ends (win or card), never stuck", true, won ? "WIN" : "card");
        if (!won) check(nm + ": the wave reported = the swing's", (int)fWave.GetValue(g) == wave0 + 1, "wave " + fWave.GetValue(g) + " (BLAST " + wave0 + ")");
        next(); return; }
      if (won) { if (again(g)) return; check(nm + ": a loss with the opening (3 wins in a row: pick another spot)", false, "WON while shown"); next(); return; }
      check(nm + ": the wave reported = the BLAST's", (int)fWave.GetValue(g) == wave0, "wave " + fWave.GetValue(g) + " (BLAST " + wave0 + ")");
      if (job == "card") check(nm + ": no Lose card under Get More; BoostWait s after it closed", moreShutR > 0 && cardR - moreShutR >= CityBlast.Game.BoostWait - 0.3,
        moreShutR < 0 ? "the card came while Get More was up (" + F2(cardR - moreR) + " s after it opened)" : "closed->card " + F2(cardR - moreShutR) + " s");
      if (job == "armed") {
        check(nm + ": armed: no card before BoostWait after arming", armR > 0 && cardR - armR >= CityBlast.Game.BoostWait - 0.3, "armed->card " + F2(cardR - armR) + " s, armed now " + (fArmed.GetValue(g) ?? "null"));
        CityBlast.Save.D.coins = System.Math.Max(CityBlast.Save.D.coins, 1000);
        mRescue.Invoke(g, null);   // the Lose card's Play On
        check(nm + ": Play On puts the Ball down", fArmed.GetValue(g) == null && g.phase == CityBlast.Game.Phase.Plan && (int)fStock.GetValue(g) > 0,
          "armed " + (fArmed.GetValue(g) ?? "null") + " phase " + g.phase + " stock " + fStock.GetValue(g));
        live0 = 0; foreach (var o in (System.Collections.IList)g.GetType().GetField("charges", BF).GetValue(g)) if (!(bool)o.GetType().GetField("fired").GetValue(o)) live0++;
        stage = 50; t0 = now(); return; }
      check(nm + ": no booster lost", CityBlast.Boosters.Stock("wreck") == st0w && CityBlast.Boosters.Stock("sky") == st0s, stocks());
      double minWait = CityBlast.Game.BoostWait - 0.3;
      check(nm + ": no card before BoostWait", cardR - shownR - pausedFor >= minWait, "shown->card " + F2(cardR - shownR) + " s real, paused " + F2(pausedFor) + " s");
      if (job == "ball" || job == "sky" || job == "dud") check(nm + ": the card <= 8 s after still", (shownS - stillS) + (cardR - shownR) <= 8.0, "still->shown " + F2(shownS - stillS) + " s game + shown->card " + F2(cardR - shownR) + " s real");
      if (job == "slow") check(nm + ": not while the rubble slides, <= 2 s after it stops", pushEnd > 0 && cardR >= pushEnd - 0.05 && cardR - pushEnd <= 2.0, "card " + F2(cardR - pushEnd) + " s after the slide stopped");
      if (job == "pause") check(nm + ": the clock waited while paused", pausedFor >= 3.5 && cardR - shownR >= CityBlast.Game.BoostWait + pausedFor - 0.5, "shown->card " + F2(cardR - shownR) + " s real, paused " + F2(pausedFor) + " s");
      next(); return; }
    if (g.phase != CityBlast.Game.Phase.Plan) {   // a booster went off (use)
      if (job != "use") { check(nm + ": stays in Plan while shown", false, "phase " + g.phase); next(); return; }
      if (sub == 1) { sub = 2; swings++; line += " | swing " + swings + " phase " + g.phase + " shown " + g.BoostWaiting + " " + stocks(); }
      return; }
    // in Plan, shown
    if (!shot && now() - shownR > 1.0) {
      shot = true; ScreenCapture.CaptureScreenshot("/tmp/cbm/u323-" + nm.Replace('#', '-') + "-shown.png");
      var rt = ringT(); string want = job == "sky" ? "Drop it from the sky." : "Smash a whole chunk.";
      if (fArmed.GetValue(g) == null) {
        check(nm + ": the ring on the chip", rt != null && rt.gameObject.activeInHierarchy, rt == null ? "no boostRing" : "boostRing up");
        check(nm + ": the dock line", hint() == want, "\"" + hint() + "\"");
        if (job == "dud") check(nm + ": no \"Didn't budge. Try another spot.\" (no TNT left to try with)", !CityBlast.UI.ToastActive, "toast " + CityBlast.UI.ToastActive);
      } }
    if (job == "use" && sub == 0 && now() - shownR > 1.5) { mChip.Invoke(g, new object[] { "wreck" }); sub = 10; t0 = now(); return; }
    if (job == "use" && sub == 10) {   // a few frames later (BoostStep runs in Game.Update)
      if (now() - t0 < 0.4) return;
      var rt = ringT(); string armed = fArmed.GetValue(g) as string;
      check(nm + ": armed: ring off, dock line says what to tap", armed == "wreck" && (rt == null || !rt.gameObject.activeInHierarchy) && g.BoostWaiting && hint() == "Tap to Swing",
        "armed " + (armed ?? "null") + " ring " + (rt != null) + " shown " + g.BoostWaiting + " line \"" + hint() + "\"");
      var p = standing(g); if (!p.HasValue) { check(nm + ": a standing part to swing at", false, "none"); next(); return; }
      mTap.Invoke(g, new object[] { p.Value }); sub = 1; return; }
    if (job == "use" && sub == 2) {   // back in Plan after the swing: the owed swing shown again (or the card / a win later)
      sub = 3; line += " | after swing 1: shown " + g.BoostWaiting + " key " + (g.BoostKey ?? "null") + " ballLeft " + fBallLeft.GetValue(g) + " armed " + (fArmed.GetValue(g) ?? "null") + " line \"" + hint() + "\"";
      check(nm + ": after the swing (one owed): shown again", g.BoostWaiting && g.BoostKey == "wreck", "shown " + g.BoostWaiting + " key " + (g.BoostKey ?? "null"));
      shownR = now(); shownS = g.sim.gameT; return; }
    if (job == "armed" && armR < 0 && since >= 1.5) { mChip.Invoke(g, new object[] { "wreck" }); armR = now(); line += " | armed " + (fArmed.GetValue(g) ?? "null"); return; }
    if (job == "card" && moreR < 0 && since >= 1.5) { CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); moreR = now(); line += " | Get More " + (CityBlast.UI.root.Find("getmore") != null ? "up" : "NOT UP"); return; }
    if (job == "card" && moreR > 0 && moreShutR < 0 && now() - moreR >= 8.0) {
      var gm = CityBlast.UI.root.Find("getmore"); var xb = btnIn(gm, "closeX");
      if (xb == null) { check(nm + ": Get More's ✕", false, gm == null ? "no card" : "no closeX"); next(); return; }
      xb.onClick.Invoke(); moreShutR = now(); line += " | Get More closed"; return; }
    // (build 01/01 19:1x) the piece glides with no gravity and no contacts: pushed along the ground it met a wall or friction
    // and stopped within the frame, so the world was calm under the bench's push and the card came 1.8 s into the "slide"
    if (job == "slow" && since >= 4.0 && (pushEnd < 0 || now() < pushEnd)) {
      if (pushEnd < 0) { pushEnd = now() + 4.0; pushed = null; line += " | slide"; }
      else if (pushed != null && pushed.rb != null) { float sp = pushed.rb.linearVelocity.magnitude; slideMin = Mathf.Min(slideMin, sp); slideMax = Mathf.Max(slideMax, sp); }
      if (pushed == null || pushed.rb == null) {
        pushed = rubble(g); line += " " + (pushed != null ? (pushed.d != null ? pushed.d.bid : "?") + pushed.i : "NONE");
        if (pushed == null) { check(nm + ": a piece of rubble to slide", false, "none"); next(); return; }
        pushed.rb.useGravity = false; pushed.rb.detectCollisions = false; }
      pushed.rb.WakeUp(); pushed.rb.linearVelocity = new Vector3(0.8f, 0f, 0f); pushed.rb.angularVelocity = Vector3.zero;
      return; }
    if (job == "slow" && pushEnd > 0 && now() >= pushEnd && pushed != null && pushed.rb != null && !pushed.rb.isKinematic) {
      pushed.rb.linearVelocity = Vector3.zero; pushed.rb.isKinematic = true;   // stopped where it is
      line += " | slide speed " + F2(slideMin) + "-" + F2(slideMax) + " m/s";
      check(nm + ": the piece slid slowly (0.5-1 m/s after each step)", slideMin >= 0.5f && slideMax <= 1.0f, F2(slideMin) + "-" + F2(slideMax) + " m/s");
      return; }
    if (job == "pause" && pausedAt < 0 && since >= 2.0) {
      CityBlast.App.I.OnBack(); if (pauseT() == null) mPause.Invoke(g, null);
      if (pauseT() == null) { check(nm + ": paused", false, "no pause card"); next(); return; }
      pausedAt = now(); return; }
    if (job == "pause" && pausedAt > 0 && pauseT() != null) {
      if (now() - pausedAt < 4.0) return;
      var rb = btnIn(pauseT(), "resume"); if (rb == null) { check(nm + ": Resume", false, "no button"); next(); return; }
      rb.onClick.Invoke(); pausedFor = now() - pausedAt; line += " | paused " + F2(pausedFor) + " s"; return; }
    if (since > CityBlast.Game.BoostWait + CityBlast.Game.BoostCalmMax + 6.0 + (job == "card" ? 9.5 : job == "armed" ? 1.5 : 0.0)) { check(nm + ": the card came", false, "still shown after " + F2(since) + " s, calm " + F2(g.sim.calmSteps * g.L.dt)); next(); return; }
    return; }
  // 50 (armed): after Play On, a tap on a standing part places a TNT: no swing, no Ball spent
  if (stage == 50) {
    if (now() - t0 < 0.6) return;
    if (sub != 51) { var p = standing(g); if (!p.HasValue) { check(nm + ": a standing part to tap", false, "none"); next(); return; }
      mTap.Invoke(g, new object[] { p.Value }); sub = 51; t0 = now(); return; }
    int lv = 0; foreach (var o in (System.Collections.IList)g.GetType().GetField("charges", BF).GetValue(g)) if (!(bool)o.GetType().GetField("fired").GetValue(o)) lv++;
    check(nm + ": after Play On a tap is a TNT", lv == live0 + 1 && g.phase == CityBlast.Game.Phase.Plan && CityBlast.Boosters.Stock("wreck") == st0w,
      "live TNT " + live0 + " -> " + lv + " phase " + g.phase + " " + stocks());
    next(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); restore(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
