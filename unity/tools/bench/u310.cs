// U-310 (PREP 316; PREP 319: spots a finger reaches, "pick" / "on" columns; PREP 320: round 2 of the hand, Lead (b) 01/01 16:50):
// the BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets.
// L2 "blast again" lesson. Jobs in /tmp/cbm/u310-jobs.txt, one per line (default list below when the file is missing):
//   hand            wave 1 on the L2 lesson hand (2 taps at Tutor.target, Blast), then the U-310 lesson: wait for the dock line,
//                   tap every spot at Tutor.target (Game.Tap, as a finger), Blast on "Tap BLAST!"; blast 2 not enough -> round 2:
//                   tap its spots, Blast on its "Tap BLAST!" (queue (b): 10/10 win at blast 3 = wave 3 with >= 2 TNT left)
//   max:<n>         the same with Game.AgainMax = n (2, 3: fewer spots)
//   rounds1         the same with Game.AgainRounds = 1 (before (b): after blast 2 only the "Blast again!" pill, then plays on)
//   off:place1      round 1 off the hand: 1 TNT on a part that is no spot, Blast; round 2 (if it comes) on the hand; never stuck
//   off:spray       round 1 off the hand: TNT on random standing parts until none is left, Blast; plays on to the end
//   off:idle        round 1 off the hand: 8 s doing nothing at "Hit what's left!" (the hand must stay), then 2 TNT elsewhere,
//                   Blast; round 2 (if it comes) on the hand
//   off2:place1     round 1 on the hand, round 2 off it: 1 TNT on a part that is no spot, Blast; plays on to the end
//   off2:idle       round 1 on the hand, round 2: 8 s idle at "Hit what's left!" (the hand must stay), then 2 TNT elsewhere, Blast
//   off:blast0      BLAST with no TNT during the dock line (toast, nothing breaks), then follows the hand
//   restart         wave 1 on the hand, lesson up to the first spot, Restart (PlayLevel retry): t2again must stay 0 and the
//                   lesson must come again after wave 1 of the new try (the L2 first-blast hand is done by then: the bench taps
//                   the plan's A posts), then follows the hand
//   won1            wave 1 with the whole web plan (8 TNT, Game.Place): a win at wave 1 must not start the lesson (spots -1, step 0,
//                   t2again 0)
// Every job starts from a save with t2l1 done, t2l2 / t2again / steps not done, rotate done (no "Swipe to turn"), tipL2 not seen.
// The real save (PlayerPrefs string + Save.D) and the statics are put back at the end. Writes /tmp/cbm/u310.txt ("DONE" last
// line), shots /tmp/cbm/u310-<job>-<n>-<step>.png (Game view size: run it at 1080x1920 and again at 1320x2868 for the step shots):
// 1pill, 2spot, 3after1, 4blast (round 1), 6spot2, 7after1r2, 8blast3 (round 2), 5again / 5end (a not-enough wave / the end).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fTutor = tG.GetField("tutor", BF); var fHosts = tG.GetField("againHost", BF); var fCharges = tG.GetField("charges", BF);
var fStock = tG.GetField("stock", BF); var fWave = tG.GetField("wave", BF); var fPct = tG.GetField("pct", BF);
var mTap = tG.GetMethod("Tap", BF); var mBlast = tG.GetMethod("Blast", BF); var mPlace = tG.GetMethod("Place", BF);
string outp = "/tmp/cbm/u310.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
int max0 = CityBlast.Game.AgainMax, keep0 = CityBlast.Game.AgainKeep, rounds0 = CityBlast.Game.AgainRounds, keep20 = CityBlast.Game.AgainKeep2;
float standK0 = CityBlast.Game.AgainStandK;
bool on0 = CityBlast.Game.AgainOn; CityBlast.Game.AgainOn = true;   // build 01/01: the lesson is off in the game until the bench passes
string jf = "/tmp/cbm/u310-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[]{ ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "hand", "hand", "hand", "hand", "hand", "hand", "hand", "hand", "hand", "hand",
      "off:place1", "off:spray", "off:idle", "off2:place1", "off2:idle", "off:blast0", "restart", "won1", "rounds1", "max:2", "max:3" };
int k = 0, stage = 0, sub = 0, shot = 0, tries = 0, restarts = 0; double t0 = 0, tJob = 0, tPlan = -1; string line = ""; bool r2 = false;
var inv = System.Globalization.CultureInfo.InvariantCulture;
var rnd = new System.Random(310);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<CityBlast.Game, CityBlast.Tutor> tutorOf = g => fTutor.GetValue(g) as CityBlast.Tutor;
System.Func<CityBlast.Game, Vector2?> tgt = g => { var t = tutorOf(g); return t != null && t.target != null ? t.target() : null; };
System.Func<CityBlast.Game, int> stockOf = g => (int)fStock.GetValue(g);
System.Func<CityBlast.Game, int> live = g => { int n = 0; foreach (var o in (System.Collections.IList)fCharges.GetValue(g)) { var f = o.GetType().GetField("fired"); if (!(bool)f.GetValue(o)) n++; } return n; };
System.Func<CityBlast.Game, string> lastOn = g => { var l = (System.Collections.IList)fCharges.GetValue(g); if (l.Count == 0) return "-";
  var o = l[l.Count - 1]; var m = o.GetType().GetField("host").GetValue(o) as CityBlast.Member; return m == null ? "?" : ((m.d != null ? m.d.bid : "?") + m.i); };
System.Func<string> pillText = () => { if (CityBlast.UI.root == null) return "-"; var s = "";
  foreach (Transform c in CityBlast.UI.root) if (c.name == "moment" && c.gameObject.activeInHierarchy) foreach (var tx in c.GetComponentsInChildren<UnityEngine.UI.Text>()) s += tx.text;
  return s == "" ? "-" : s; };
System.Func<CityBlast.Game, string> hosts = g => { var l = fHosts.GetValue(g) as System.Collections.IList; var s = ""; if (l == null) return "-";
  foreach (var o in l) { var m = (CityBlast.Member)o; s += (s == "" ? "" : ",") + (m.d != null ? m.d.bid : "?") + m.i; } return s == "" ? "none" : s; };
System.Func<CityBlast.Game, string> st = g => "round " + g.AgainRound + " step " + g.AgainStep + " stock " + stockOf(g) + " live " + live(g) + " wave " + fWave.GetValue(g) + " pct " + ((float)fPct.GetValue(g) * 100f).ToString("0.0", inv) + " phase " + g.phase;
System.Action<CityBlast.Game, string> snap = (g, nm) => { ScreenCapture.CaptureScreenshot("/tmp/cbm/u310-" + jobs[k].Replace(':', '_') + "-" + k + "-" + nm + ".png"); };
System.Action<CityBlast.Game, Vector2> tap = (g, p) => mTap.Invoke(g, new object[]{ p });
// a standing part that is no spot, seen on screen (its centre taps onto it)
System.Func<CityBlast.Game, Vector2?> elsewhere = g => {
  var l = fHosts.GetValue(g) as System.Collections.IList; var cam = Camera.main; var cand = new List<Vector2>();
  foreach (var m in g.sim.blocks) {
    if (m.dead || m.anchor || m.keep || m.prop || m.rb == null || !g.sim.Standing(m)) continue;
    if (l != null && l.Contains(m)) continue;
    var s = cam.WorldToScreenPoint(m.P); if (s.z <= 0 || s.x < cam.pixelWidth * 0.08f || s.x > cam.pixelWidth * 0.92f || s.y < cam.pixelHeight * 0.2f || s.y > cam.pixelHeight * 0.85f) continue;
    cand.Add(new Vector2(s.x, s.y)); }
  if (cand.Count == 0) return null; return cand[rnd.Next(cand.Count)]; };
System.Action setSave = () => {
  var d = CityBlast.Save.D; d.level = System.Math.Max(d.level, 2);
  d.Intro("t2l1").f = 1; d.Intro("t2l2").f = 0; d.Intro("t2again").f = 0; d.Intro("steps").f = 0;
  d.Intro("rotate").f = 1; var tp = d.Intro("tipL2"); tp.c = 0; tp.f = 0; CityBlast.Save.Write(); };
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; sub = 0; shot = 0; tries = 0; restarts = 0; r2 = false; tPlan = -1; };
System.Action<CityBlast.Game> result = g => {
  line += " | END " + st(g) + " t2again " + CityBlast.Save.D.Intro("t2again").f + " steps " + CityBlast.Save.D.Intro("steps").f + " spots " + g.lastAgainSpots + " spots2 " + g.lastAgainSpots2 + " pick [" + g.lastAgainPick + "]"; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    CityBlast.Game.AgainMax = max0; CityBlast.Game.AgainKeep = keep0; CityBlast.Game.AgainRounds = rounds0; CityBlast.Game.AgainKeep2 = keep20;
    CityBlast.Game.AgainStandK = standK0; CityBlast.Game.AgainOn = on0;
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0]; string mode = pr.Length > 1 ? pr[1] : "";
  // off = round 1 off the hand, off2 = round 2 off the hand (round 1 on it)
  bool offNow = (kind == "off" && !r2) || (kind == "off2" && r2);
  if (stage == 0) {
    setSave(); CityBlast.Game.AgainMax = kind == "max" ? int.Parse(mode) : max0; CityBlast.Game.AgainRounds = kind == "rounds1" ? 1 : rounds0;
    CityBlast.App.I.PlayLevel(1, true, true); t0 = tJob = now(); stage = 1; sub = 0; r2 = false; line = "== " + jobs[k]; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (now() - tJob > 170) { line += " TIMEOUT " + (g != null ? st(g) : "nogame"); next(); return; }
  if (g == null || g.levelIdx != 1 || g.sim == null) { if (now() - t0 > 40) { line += " NOLOAD"; next(); } return; }
  // 1: wave 1. The L2 first-blast hand (t2l2 not done) is tapped twice, then Blast; restart's second try and won1 place by hand.
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 0.6) return;
    if (kind == "won1") {
      foreach (var kv in g.L.plan) { if (kv.Key < 0 || kv.Key >= g.sim.blocks.Count) continue; var m = g.sim.blocks[kv.Key]; mPlace.Invoke(g, new object[]{ m, kv.Value, Vector3.back }); }
      line += " | plan placed live " + live(g); mBlast.Invoke(g, null); stage = 5; t0 = now(); return; }
    if (live(g) >= 2) { line += " | w1 live " + live(g) + " stock " + stockOf(g); mBlast.Invoke(g, null); stage = 2; sub = 0; tries = 0; t0 = now(); return; }
    var p = tgt(g);
    if (!p.HasValue) {   // no hand (the second try of restart): the plan's two A posts
      var h = g.sim.blocks[g.L.plan[live(g)].Key]; var s = Camera.main.WorldToScreenPoint(h.P); p = new Vector2(s.x, s.y); }
    if (now() - t0 < 0.6) return;   // one tap per 0.6 s (two quick taps on one spot would be a double tap = BLAST)
    if (++tries > 8) { line += " | W1 NOT PLACED " + st(g); next(); return; }
    tap(g, p.Value); t0 = now(); return; }
  // 2: the wave ends; the dock line, then the spots (a job can act off the hand here)
  if (stage == 2) {
    if (g.phase == CityBlast.Game.Phase.Done) { line += " | w1 ended Done (no lesson)"; result(g); next(); return; }
    if (g.AgainStep == 2 && sub == 0) { sub = 1; line += " | pill \"" + pillText() + "\" after " + (now() - t0).ToString("0.0", inv) + " s " + st(g); snap(g, "1pill");
      if (kind == "off" && mode == "blast0") { mBlast.Invoke(g, null); line += " | blast0 -> " + st(g); } return; }
    if (g.AgainStep == 3) { line += " | spots " + hosts(g) + " (" + g.lastAgainSpots + ") pick [" + g.lastAgainPick + "] " + st(g); snap(g, "2spot"); stage = 3; sub = 0; shot = 0; tries = 0; t0 = now(); return; }
    if (g.AgainStep == 4) { line += " | no spots -> step 4 " + st(g); stage = 4; t0 = now(); return; }
    if (now() - t0 > 30) { line += " | NO LESSON " + st(g); result(g); next(); } return; }
  // 3: "Hit what's left!" (round 1, or round 2 when r2)
  if (stage == 3) {
    if (g.phase != CityBlast.Game.Phase.Plan) { line += " | left Plan at step 3 " + st(g); stage = 5; t0 = now(); return; }
    if (g.AgainStep == 4) { line += " | -> Tap BLAST! " + st(g); snap(g, r2 ? "8blast3" : "4blast"); stage = 4; t0 = now(); return; }
    if (now() - t0 < 0.6) return;
    if (kind == "restart" && restarts == 0) {
      restarts = 1; line += " | RESTART at " + st(g) + " t2again " + CityBlast.Save.D.Intro("t2again").f;
      CityBlast.App.I.PlayLevel(1, true); stage = 1; sub = 0; tries = 0; t0 = now(); return; }
    if (offNow && mode == "idle" && sub < 2) {
      if (sub == 0) { sub = 1; t0 = now(); return; }
      if (now() - t0 < 8) return;
      line += " | idle 8 s: hand " + (tgt(g).HasValue ? "up" : "GONE") + " " + st(g); snap(g, r2 ? "7idle2" : "3idle"); sub = 2; t0 = now(); return; }
    if (offNow && (mode == "place1" || mode == "spray" || mode == "idle")) {
      var e = elsewhere(g);
      int want = mode == "place1" ? 1 : mode == "idle" ? 2 : 99;
      if (e.HasValue && stockOf(g) > 0 && tries < want) { tap(g, e.Value); tries++; t0 = now(); return; }
      line += " | off " + mode + " placed " + tries + " -> Blast " + st(g); mBlast.Invoke(g, null); stage = 5; t0 = now(); return; }
    var p3 = tgt(g);
    if (!p3.HasValue) { if (now() - t0 > 6) { line += " | spot TARGET NONE " + st(g); mBlast.Invoke(g, null); stage = 5; t0 = now(); } return; }
    int before = live(g); tap(g, p3.Value); shot++;
    line += " | " + (r2 ? "r2tap" : "tap") + shot + " @" + (p3.Value.x / Camera.main.pixelWidth).ToString("0.00", inv) + "," + (p3.Value.y / Camera.main.pixelHeight).ToString("0.00", inv) + (live(g) > before ? " placed on " + lastOn(g) : " NOT PLACED");
    if (shot == 1) snap(g, r2 ? "7after1r2" : "3after1");
    if (shot > 8) { line += " | TOO MANY TAPS " + st(g); mBlast.Invoke(g, null); stage = 5; } t0 = now(); return; }
  // 4: "Tap BLAST!"
  if (stage == 4) {
    if (now() - t0 < 0.8) return;
    line += " | " + (r2 ? "blast3" : "blast2") + " with stock " + stockOf(g) + " live " + live(g); mBlast.Invoke(g, null); stage = 5; t0 = now(); return; }
  // 5: the result. Round 1's BLAST not enough -> round 2's spots (step 3 again, round 2): back to stage 3 on them. Otherwise not
  // enough with TNT left: note the "Blast again!" pill once, then play on (random standing parts) to the end
  if (stage == 5) {
    if (g.phase == CityBlast.Game.Phase.Done) { if (now() - t0 < 1.5) return; snap(g, "5end"); result(g); next(); return; }
    if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 1.2) { if (g.phase != CityBlast.Game.Phase.Plan) tPlan = -1; return; }
    if (tPlan < 0) tPlan = now();
    if (!r2 && g.AgainRound >= 2 && g.AgainStep == 1 && now() - tPlan < 4) return;   // round 2 waits for the still world (<= 1.5 s)
    if (!r2 && g.AgainRound >= 2 && g.AgainStep == 3) {
      r2 = true; line += " | ROUND 2 spots " + hosts(g) + " (" + g.lastAgainSpots2 + ") pick [" + g.lastAgainPick + "] " + st(g); snap(g, "6spot2");
      stage = 3; sub = 0; shot = 0; tries = 0; t0 = now(); return; }
    if (sub == 0) { sub = 1; line += " | not enough: " + st(g) + " pill \"" + pillText() + "\""; snap(g, "5again"); t0 = now(); return; }
    if (sub > 30) { line += " | STUCK? " + st(g); result(g); next(); return; }
    var e5 = elsewhere(g); sub++;
    if (e5.HasValue && stockOf(g) > 0 && live(g) < 3) { tap(g, e5.Value); t0 = now() - 0.9; return; }
    if (live(g) > 0) { line += " | play on blast " + st(g); mBlast.Invoke(g, null); t0 = now(); return; }
    line += " | nothing left to place " + st(g); result(g); next(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); CityBlast.Game.AgainOn = on0; CityBlast.Game.AgainRounds = rounds0; EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " -> " + outp;
