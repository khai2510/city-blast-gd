// U-319 (PREP 321): lives. The BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets. C# 6.
// Load it with the reflection loader (memory: bench-loader-reflection), never paste a long body. Jobs (default: all, in this order;
// or /tmp/cbm/u319-jobs.txt, one per line):
//   logic       Lives.cs alone, explicit clock: +31 min -> +1, +3 h -> exactly 5, clock back 1 day (no error, never negative,
//               waits <= 30 min), capped at 5, Refill, Free +1, Max lowered, LivesConfig.Apply (remote config) / Reset, Clock()
//   l19         L19 (not reached L20): BLAST 1 TNT, lose, Try Again: nothing owed, nothing taken; Home: no lives pill
//   l20lose     L20: the BLAST marks the try; the Lose card (and declining its offer) takes nothing; Try Again: exactly 1
//               gone, 30:00 to the next, one life_lost
//   quitpre     L20, Pause > Home before any BLAST: nothing taken
//   quitpost    L20, BLAST (3 TNT), Pause > Home: 1 taken ("quit")
//   quitrestart L20, BLAST (3 TNT), Pause > Restart: 1 taken, the level again
//   relaunch    L20, BLAST, the save read again as at an app start (Save.Load, no write first: the one at the BLAST, +
//               App.SettleTry("relaunch")): 1 taken; leaving the
//               level after it takes nothing more
//   playonwin   L20, BLAST 1, lose, Play On (the ad rescue), win: nothing taken
//   win         L20, BLAST, win: nothing taken
//   out5        L20 from 5 lives: 5 losses, the 5th Try Again opens More Lives (no new try, the Lose card under it, 0 shown,
//               "Next life in"); its X back to the Lose card; Home: 0 lives, the pill counts down. Shot of the card.
//   homeplay0   0 lives, 899 coins: Home Play opens More Lives (no level); Refill: the coin shortage card, nothing spent, never
//               negative; its X back to More Lives; X: Home. Shot of the card.
//   refill      0 lives, 900 coins: Home Play, Refill: exactly 900 spent, 5 lives, the level starts
//   ad          0 lives: Home Play, Free +1, the mock ad completed: 1 life, the level starts
//   noads       0 lives, no ad ready (Store.asRelease: a store build, rewarded off): More Lives has Refill and no Free +1. Shot
//   back1       1 life, BLAST, lose, Try Again: More Lives; a life comes back while it is open: it shows 1, Refill plays on
//               free (900 kept)
//   restart0    1 life, BLAST: Pause > Restart opens More Lives over the pause card (still paused), its X back there; Restart
//               again, Refill (900): the old try's life taken, then 5, the level again
//   skip0       a beaten L20, 1 life, lose: Next Level opens More Lives; X, Home: 0 lives
//   map         0 lives: City Map, the current node opens More Lives (no level); X: the map
//   regen       0 lives on Home: +31 min (next moved back) -> 1 and 29:00; +3 h more -> exactly 5, "Full"
//   clockback   2 lost, next a day + 30 min away (a clock set back a day): no error, 3 lives, waits <= 30 min
//   pill        the Home pill: hidden before L20 and with LivesConfig.On off; "Full" (tap: no card), 3 lives + timer + "+" (tap:
//               More Lives). Shot of Home.
//   oldsave     a save without "lives" (builds <= 107) loads: full, nothing owed, the rest of it kept
//   lose0       1 life, BLAST, lose, Try Again: More Lives over the Lose card (0). Shot of the card (the 1320 run of out5's shot)
//   size:WxH    the Game view to W x H for the jobs after it (as u312.cs); put back at the end
// Default: size:1080x1920, every job above but lose0, then size:1320x2868 with lose0, homeplay0, pill (the shots at both sizes).
// Boosters are cleared for every job (no Hard-level pick card, no U-323 booster wait), the streak is 0. The real save
// (PlayerPrefs string + Save.D), LivesConfig and the Game view size are put back at the end. Writes /tmp/cbm/u319.txt: "ok"/"FAIL"
// lines, "OK n" or "FAIL bad/all", "DONE" last. Shots: /tmp/cbm/u319-<what>-<W>x<H>.png, W x H = the last size: job (Screen.width
// in an editor callback is the editor window's, build 01/01 19:2x).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fStock = tG.GetField("stock", BF); var fPaused = tG.GetField("paused", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mPause = tG.GetMethod("Pause", BF); var mWin = tG.GetMethod("Win", BF); var mRescue = tG.GetMethod("DoRescue", BF);
foreach (var o in new object[] { fGame, fBusy, fStock, fPaused, mPlace, mBlast, mEnd, mPause, mWin, mRescue })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u319.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool rel0 = CityBlast.Store.asRelease;
System.IO.File.WriteAllText("/tmp/cbm/u319-save.txt", save0);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
string jobName = "";
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + jobName + ": " + name + " | " + got); };
// ---- Game view size (as u312.cs / uxtour.cs)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), gi = -1;
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "u319 " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); gv.Repaint(); };
System.Action sizeBack = () => { pSel.SetValue(gv, gi0, null); gv.Repaint(); };
int viewW = 0, viewH = 0;
System.Func<string> view = () => viewW > 0 ? viewW + "x" + viewH : "view";
string jf = "/tmp/cbm/u319-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "size:1080x1920", "logic", "l19", "l20lose", "quitpre", "quitpost", "quitrestart", "relaunch", "playonwin", "win", "out5",
      "homeplay0", "refill", "ad", "noads", "restart0", "back1", "skip0", "map", "regen", "clockback", "pill", "oldsave",
      "size:1320x2868", "lose0", "homeplay0", "noads", "pill" };
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<bool> busy = () => (bool)fBusy.GetValue(CityBlast.App.I);
System.Func<string, Transform> find = n => CityBlast.UI.root != null ? CityBlast.UI.root.Find(n) : null;
System.Func<Transform, string, UnityEngine.UI.Button> btnIn = (root, n) => { if (root == null) return null;
  foreach (var b in root.GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == n && b.gameObject.activeInHierarchy && b.IsInteractable()) return b; return null; };
System.Func<string> LS = () => { CityBlast.GameClock.Read(); var d = CityBlast.Save.D; long t = CityBlast.GameClock.Now;
  return "lost " + d.lives.lost + " owe " + d.lives.owe + " next " + (d.lives.next == 0 ? "0" : "+" + (d.lives.next - t) + "s")
    + " left " + CityBlast.Lives.Left(ref CityBlast.Save.D.lives, t) + " coins " + d.coins; };
System.Func<long> toNext = () => { CityBlast.GameClock.Read(); return CityBlast.Lives.SecsToNext(ref CityBlast.Save.D.lives, CityBlast.GameClock.Now); };
System.Func<string, int> evN = ev => CityBlast.AnalyticsLog.Count(ev);
System.Func<Transform> pill = () => find("home/col/livesPill");
System.Func<string, string> pillTxt = n => { var p = pill(); var t = p != null ? p.Find(n) : null; var tx = t != null ? t.GetComponent<UnityEngine.UI.Text>() : null; return tx != null ? tx.text : "?"; };
System.Func<string> cardN = () => { var c = find("moreLives"); var tk = c != null ? c.GetComponent<CityBlast.LivesTicker>() : null; return tk != null && tk.n != null ? tk.n.text : "?"; };
System.Func<string> cardTm = () => { var c = find("moreLives"); var tk = c != null ? c.GetComponent<CityBlast.LivesTicker>() : null; return tk != null && tk.tm != null ? tk.tm.text : "?"; };
System.Func<bool> homeUp = () => game() == null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible;
System.Action<string> shotAs = what => ScreenCapture.CaptureScreenshot("/tmp/cbm/u319-" + what + "-" + view() + ".png");
System.Action clearCards = () => { if (CityBlast.UI.root == null) return;
  foreach (var n in new[] { "offerModal", "dailyModal", "chestModal", "moreLives", "coinShortage", "mockAdModal", "getmore", "areaDone" }) {
    var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); } };
// a job's save: level = levels won, lost lives with the next one nextIn s away, coins; no boosters, no streak, no held rescue / pick
System.Action<int, int, long, int> prep = (level, lost, nextIn, coins) => {
  var d = CityBlast.Save.D; d.level = level; d.coins = coins;
  d.bseen.Clear(); d.bst.Clear(); d.Intro("rotate").f = 1;
  d.shop.streak = new CityBlast.StreakState(); d.resc = new CityBlast.RescueHold(); d.pick = new CityBlast.PickHold();
  CityBlast.GameClock.Read();
  d.lives = new CityBlast.LivesState { lost = lost, owe = 0, next = lost > 0 ? CityBlast.GameClock.Now + nextIn : 0 };
  CityBlast.Save.Write(); };
System.Action restore = () => { CityBlast.LivesConfig.Reset(); CityBlast.Store.asRelease = rel0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };

// ---------------------------------------------------------------- steps: each returns true when done (checked every frame)
bool abort = false; CityBlast.Game g0 = null; int n0 = 0, n1 = 0; double tStep = 0;
System.Func<double, System.Func<bool>> Wait = sec => { double t = -1; return () => { if (t < 0) t = now(); return now() - t >= sec; }; };
System.Func<System.Action, System.Func<bool>> Do = a => () => { a(); return true; };
// the level idx is on and in Plan (a NEW try when fresh: not g0) for 1 s, lessons closed
System.Func<int, bool, System.Func<bool>> InLevel = (idx, fresh) => { double t = -1; return () => {
  var g = game(); if (g == null || g.levelIdx != idx || g.phase != CityBlast.Game.Phase.Plan || busy() || (fresh && g == g0)) { t = -1; return false; }
  if (t < 0) t = now(); if (now() - t < 1.0) return false;
  mEnd.Invoke(g, null); return true; }; };
// n TNT in stock, one placed on the first plan spot that takes it, BLAST
System.Func<int, System.Func<bool>> Blast = n => () => {
  var g = game(); if (g == null) { check("a level to BLAST on", false, "none"); abort = true; return true; }
  fStock.SetValue(g, n); bool placed = false;
  foreach (var kv in g.L.plan) {
    var h = g.sim.blocks[kv.Key]; if (h == null || h.dead) continue; var nr = kv.Value - h.P; nr.y = 0;
    if ((bool)mPlace.Invoke(g, new object[] { h, kv.Value, nr.sqrMagnitude > 1e-6f ? nr.normalized : Vector3.forward })) { placed = true; break; } }
  if (!placed) { check("a TNT placed", false, "no plan spot took it"); abort = true; return true; }
  mBlast.Invoke(g, null); return true; };
System.Func<System.Func<bool>> LoseUp = () => { double t = -1; return () => { var g = game(); if (g == null || !g.LoseOpen) { t = -1; return false; }
  if (t < 0) t = now(); return now() - t >= 0.6; }; };
// the Lose card at its Try Again step: its Continue? offer declined with "No thanks" if it came (its X only after 3 s without
// either button: the X of the Try Again step would go Home)
System.Func<System.Func<bool>> Step2 = () => { int tries = 0; double t = -1, t0 = -1; return () => {
  var lr = find("lose"); if (lr == null) return false;
  if (t0 < 0) t0 = now();
  if (btnIn(lr, "retry") != null) return true;
  if (t >= 0 && now() - t < 0.5) return false;
  var no = btnIn(lr, "rescueNo"); if (no == null && now() - t0 > 3.0) no = btnIn(lr, "loseClose");
  if (no != null && tries < 3) { tries++; t = now(); no.onClick.Invoke(); }
  return false; }; };
System.Func<string, string, System.Func<bool>> Press = (card, bn) => () => {
  var c = find(card); var b = btnIn(c, bn);
  if (b == null) { check("button " + card + "/" + bn, false, c == null ? "no " + card : "no " + bn); abort = true; return true; }
  b.onClick.Invoke(); return true; };
System.Func<bool, System.Func<bool>> CardUp = up => () => (find("moreLives") != null) == up;

// ---------------------------------------------------------------- jobs
System.Func<string, List<System.Func<bool>>> build = name => {
  var L = new List<System.Func<bool>>();
  var D = (System.Func<CityBlast.SaveData>)(() => CityBlast.Save.D);
  if (name.StartsWith("size:")) {
    var wh = name.Substring(5).Split('x'); int sw, sh;
    if (wh.Length != 2 || !int.TryParse(wh[0], out sw) || !int.TryParse(wh[1], out sh)) { L.Add(Do(() => check("a size W x H", false, name))); return L; }
    L.Add(Do(() => { viewW = sw; viewH = sh; setSize(sw, sh); })); L.Add(Wait(1.2));
    L.Add(Do(() => W("   view " + view() + " (camera " + (Camera.main != null ? Camera.main.pixelWidth + "x" + Camera.main.pixelHeight : "-") + ")")));
    return L; }
  if (name == "lose0") {
    L.Add(Do(() => { prep(19, 4, 1000, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1)); L.Add(LoseUp()); L.Add(Step2());
    L.Add(Do(() => { g0 = game(); })); L.Add(Press("lose", "retry")); L.Add(Wait(0.8));
    L.Add(Do(() => { var g = game();
      check("the last life spent, Try Again: More Lives over the Lose card, 0", find("moreLives") != null && g == g0 && g != null && g.LoseOpen && cardN() == "0" && D().lives.lost == 4 && D().lives.owe == 20,
        "card " + (find("moreLives") != null) + " n " + cardN() + " | " + LS());
      shotAs("card-lose"); }));
    L.Add(Wait(0.3)); L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6)); L.Add(Press("lose", "loseClose")); L.Add(Wait(1.0));
    L.Add(Do(() => { clearCards(); check("Home: 0 lives", homeUp() && D().lives.lost == 5 && D().lives.owe == 0, LS()); }));
    return L; }
  if (name == "logic") {
    L.Add(Do(() => {
      CityBlast.LivesConfig.Reset(); long T = 1800000000L; var s = new CityBlast.LivesState();
      check("full save: 5 lives, no clock", CityBlast.Lives.Count(ref s, T) == 5 && CityBlast.Lives.Left(ref s, T) == 5 && CityBlast.Lives.SecsToNext(ref s, T) == 0 && s.next == 0, "count " + CityBlast.Lives.Count(ref s, T));
      check("L19 not active, L20 active, replays after it active", !CityBlast.Lives.Active(18) && CityBlast.Lives.Active(19) && CityBlast.Lives.Active(40), "18 " + CityBlast.Lives.Active(18) + " 19 " + CityBlast.Lives.Active(19));
      check("spend marks the try once", CityBlast.Lives.Spend(ref s, 20, T) && s.owe == 20 && s.at == T && !CityBlast.Lives.Spend(ref s, 20, T) && CityBlast.Lives.Left(ref s, T) == 4 && CityBlast.Lives.Count(ref s, T) == 5, "owe " + s.owe);
      check("a won try costs nothing", CityBlast.Lives.Won(ref s) && s.owe == 0 && CityBlast.Lives.Count(ref s, T) == 5, "owe " + s.owe);
      CityBlast.Lives.Spend(ref s, 20, T);
      check("settle takes 1, clock 30:00", CityBlast.Lives.Settle(ref s, T) == 20 && s.lost == 1 && s.owe == 0 && s.next == T + 1800 && CityBlast.Lives.SecsToNext(ref s, T) == 1800, "lost " + s.lost + " next +" + (s.next - T));
      check("settle with nothing owed takes nothing", CityBlast.Lives.Settle(ref s, T) == 0 && s.lost == 1, "lost " + s.lost);
      check("+31 min -> +1 (full, clock stops)", CityBlast.Lives.Count(ref s, T + 31 * 60) == 5 && s.next == 0, "lost " + s.lost + " next " + s.next);
      s = new CityBlast.LivesState();
      for (int i = 0; i < 5; i++) { CityBlast.Lives.Spend(ref s, 20, T); CityBlast.Lives.Settle(ref s, T); }
      check("5 losses: 0 lives, blocks, 30:00", CityBlast.Lives.Count(ref s, T) == 0 && CityBlast.Lives.Blocks(ref s, 19, T) && !CityBlast.Lives.Blocks(ref s, 18, T) && CityBlast.Lives.SecsToNext(ref s, T) == 1800, "lost " + s.lost);
      CityBlast.Lives.Spend(ref s, 20, T); CityBlast.Lives.Settle(ref s, T);
      check("a 6th settle never goes past 5 lost", s.lost == 5 && s.next == T + 1800, "lost " + s.lost + " next +" + (s.next - T));
      var s2 = s; check("+31 min -> 1, 29:00", CityBlast.Lives.Count(ref s2, T + 31 * 60) == 1 && CityBlast.Lives.SecsToNext(ref s2, T + 31 * 60) == 29 * 60, "count " + CityBlast.Lives.Count(ref s2, T + 31 * 60));
      s2 = s; check("+3 h -> exactly 5", CityBlast.Lives.Count(ref s2, T + 3 * 3600) == 5 && s2.next == 0, "count " + CityBlast.Lives.Count(ref s2, T + 3 * 3600));
      s2 = s; check("+2 h 29 min -> 4 (one per 30 min)", CityBlast.Lives.Count(ref s2, T + 2 * 3600 + 29 * 60) == 4, "count " + CityBlast.Lives.Count(ref s2, T + 2 * 3600 + 29 * 60));
      s2 = s; check("+100 days -> 5, never more", CityBlast.Lives.Count(ref s2, T + 100L * 86400) == 5, "count " + CityBlast.Lives.Count(ref s2, T + 100L * 86400));
      s2 = s; long back = T - 86400; int cBack = CityBlast.Lives.Count(ref s2, back); long wb = CityBlast.Lives.SecsToNext(ref s2, back);
      check("clock back 1 day: no error, never negative, waits <= 30 min", cBack == 0 && s2.lost == 5 && wb > 0 && wb <= 1800, "count " + cBack + " wait " + wb);
      check("... and the next life 30 min after that", CityBlast.Lives.Count(ref s2, back + 1800) == 1, "count " + CityBlast.Lives.Count(ref s2, back + 1800));
      s2 = new CityBlast.LivesState(); CityBlast.Lives.Spend(ref s2, 20, T); CityBlast.Lives.Settle(ref s2, T + 600);
      check("spent at T, left 10 min later: its clock ran from the BLAST (20:00 left)", s2.lost == 1 && s2.next == T + 1800 && CityBlast.Lives.SecsToNext(ref s2, T + 600) == 1200 && s2.at == 0, "next +" + (s2.next - T));
      s2 = new CityBlast.LivesState(); CityBlast.Lives.Spend(ref s2, 20, T); int l3 = CityBlast.Lives.Left(ref s2, T + 3 * 3600); CityBlast.Lives.Settle(ref s2, T + 3 * 3600);
      check("app closed 3 h after a BLAST: that life is back already (5, no clock)", l3 == 5 && CityBlast.Lives.Count(ref s2, T + 3 * 3600) == 5 && s2.next == 0 && s2.owe == 0, "left before " + l3 + " lost " + s2.lost);
      s2 = new CityBlast.LivesState(); CityBlast.Lives.Spend(ref s2, 20, T + 86400); CityBlast.Lives.Settle(ref s2, T);
      check("a BLAST time ahead of the clock (set back): counted from now", s2.lost == 1 && s2.next == T + 1800, "next +" + (s2.next - T));
      s2 = new CityBlast.LivesState { lost = 4, owe = 20, at = T - 600, next = T + 60 };
      check("1 life, try owed, clock running: 0 left, the next in 1 min (the owed one queues)", CityBlast.Lives.Left(ref s2, T) == 0 && CityBlast.Lives.SecsToNext(ref s2, T) == 60 && s2.owe == 20, "left " + CityBlast.Lives.Left(ref s2, T));
      s2 = new CityBlast.LivesState { lost = -3, owe = 0, next = 0 }; check("a bad save (lost < 0) reads as full", CityBlast.Lives.Count(ref s2, T) == 5, "lost " + s2.lost);
      s2 = new CityBlast.LivesState { lost = 3, owe = 20, next = T + 100 }; CityBlast.Lives.Refill(ref s2);
      check("Refill: 5, nothing owed, no clock", CityBlast.Lives.Count(ref s2, T) == 5 && s2.owe == 0 && s2.next == 0, "lost " + s2.lost);
      s2 = new CityBlast.LivesState { lost = 4, owe = 20, next = T + 600 };
      check("1 life with the try owed: 0 left", CityBlast.Lives.Left(ref s2, T) == 0 && CityBlast.Lives.SecsToNext(ref s2, T) == 600, "left " + CityBlast.Lives.Left(ref s2, T));
      CityBlast.Lives.AddOne(ref s2, T);
      check("Free +1 after the owed one: 1 life, clock kept", CityBlast.Lives.Count(ref s2, T) == 1 && s2.owe == 0 && s2.next == T + 600, "lost " + s2.lost + " next +" + (s2.next - T));
      s2 = new CityBlast.LivesState { lost = 1, owe = 0, next = T + 60 }; CityBlast.Lives.AddOne(ref s2, T);
      check("Free +1 to full stops the clock", CityBlast.Lives.Count(ref s2, T) == 5 && s2.next == 0, "lost " + s2.lost);
      s2 = new CityBlast.LivesState(); CityBlast.Lives.AddOne(ref s2, T); check("Free +1 when full: still 5", CityBlast.Lives.Count(ref s2, T) == 5, "lost " + s2.lost);
      s2 = new CityBlast.LivesState { lost = 0, owe = 20, next = 0 }; check("full with the try owed: 30:00 once it is taken", CityBlast.Lives.SecsToNext(ref s2, T) == 1800, "wait " + CityBlast.Lives.SecsToNext(ref s2, T));
      check("Clock", CityBlast.Lives.Clock(1704) == "28:24" && CityBlast.Lives.Clock(1800) == "30:00" && CityBlast.Lives.Clock(5) == "00:05" && CityBlast.Lives.Clock(3723) == "1:02:03" && CityBlast.Lives.Clock(-3) == "00:00",
        CityBlast.Lives.Clock(1704) + " " + CityBlast.Lives.Clock(1800) + " " + CityBlast.Lives.Clock(5) + " " + CityBlast.Lives.Clock(3723) + " " + CityBlast.Lives.Clock(-3));
      CityBlast.LivesConfig.Max = 3; s2 = new CityBlast.LivesState { lost = 5, owe = 0, next = T + 100 };
      check("Max lowered to 3: 0 of 3, not -2", CityBlast.Lives.Count(ref s2, T) == 0 && s2.lost == 3, "lost " + s2.lost);
      CityBlast.LivesConfig.Reset();
      CityBlast.LivesConfig.Apply(new Dictionary<string, object> { { "lives_on", false }, { "lives_max", 7L }, { "lives_regen_min", 20.0 }, { "lives_from_level", "25" }, { "lives_refill_coins", 0L } });
      check("remote config: on / max / minutes / level set, a bad price kept", !CityBlast.LivesConfig.On && CityBlast.LivesConfig.Max == 7 && CityBlast.LivesConfig.RegenSec == 1200 && CityBlast.LivesConfig.FromLevel == 25 && CityBlast.LivesConfig.RefillCoins == 900,
        "on " + CityBlast.LivesConfig.On + " max " + CityBlast.LivesConfig.Max + " sec " + CityBlast.LivesConfig.RegenSec + " from " + CityBlast.LivesConfig.FromLevel + " coins " + CityBlast.LivesConfig.RefillCoins);
      check("off: no level needs a life", !CityBlast.Lives.Active(40) && !CityBlast.Lives.Blocks(ref s, 40, T), "active " + CityBlast.Lives.Active(40));
      CityBlast.LivesConfig.Apply(new Dictionary<string, object> { { "lives_max", 99L }, { "lives_regen_min", 2.5 } });
      check("out of range / not whole: kept", CityBlast.LivesConfig.Max == 7 && CityBlast.LivesConfig.RegenSec == 1200, "max " + CityBlast.LivesConfig.Max + " sec " + CityBlast.LivesConfig.RegenSec);
      CityBlast.LivesConfig.Reset();
      check("Reset: the build's numbers", CityBlast.LivesConfig.On && CityBlast.LivesConfig.Max == 5 && CityBlast.LivesConfig.RegenSec == 1800 && CityBlast.LivesConfig.FromLevel == 20 && CityBlast.LivesConfig.RefillCoins == 900, "max " + CityBlast.LivesConfig.Max);
    }));
    return L; }
  if (name == "l19") {
    L.Add(Do(() => { prep(18, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(18, true, true); }));
    L.Add(InLevel(18, false)); L.Add(Blast(1));
    L.Add(Do(() => check("the BLAST on L19 owes nothing", D().lives.owe == 0, LS())));
    L.Add(LoseUp()); L.Add(Step2());
    L.Add(Do(() => { g0 = game(); n0 = evN("life_lost"); })); L.Add(Press("lose", "retry")); L.Add(InLevel(18, true));
    L.Add(Do(() => check("Try Again on L19 takes nothing", D().lives.lost == 0 && D().lives.owe == 0 && evN("life_lost") == n0, LS())));
    L.Add(Do(() => CityBlast.App.I.GoHome(0, true, true))); L.Add(Wait(0.4));
    L.Add(Do(() => { var p = pill(); check("no lives pill before L20", p != null && !p.gameObject.activeInHierarchy, p == null ? "no pill" : "active " + p.gameObject.activeInHierarchy); }));
    return L; }
  if (name == "l20lose") {
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1));
    L.Add(Do(() => check("the first BLAST on L20 marks the try", D().lives.owe == 20 && D().lives.lost == 0, LS())));
    L.Add(LoseUp());
    L.Add(Do(() => check("the Lose card up: nothing taken yet (Play On first)", D().lives.owe == 20 && D().lives.lost == 0, LS())));
    L.Add(Step2());
    L.Add(Do(() => check("its offer declined: still nothing taken", D().lives.owe == 20 && D().lives.lost == 0, LS())));
    L.Add(Do(() => { g0 = game(); n0 = evN("life_lost"); })); L.Add(Press("lose", "retry")); L.Add(InLevel(19, true));
    L.Add(Do(() => { long w = toNext();
      check("Try Again: exactly 1 gone, ~30:00 to the next (counted from the BLAST), one life_lost", D().lives.lost == 1 && D().lives.owe == 0 && w > 1500 && w <= 1800 && evN("life_lost") == n0 + 1, LS() + " wait " + w + " life_lost +" + (evN("life_lost") - n0)); }));
    return L; }
  if (name == "quitpre" || name == "quitpost") {
    bool post = name == "quitpost";
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false));
    if (post) L.Add(Blast(3));
    L.Add(Do(() => { n0 = evN("life_lost"); mPause.Invoke(game(), null); })); L.Add(Wait(0.4));
    L.Add(Press("pause", "home")); L.Add(Wait(1.0));
    L.Add(Do(() => {
      if (post) check("Pause > Home after a BLAST: 1 gone (quit)", homeUp() && D().lives.lost == 1 && D().lives.owe == 0 && evN("life_lost") == n0 + 1, LS() + " home " + homeUp());
      else check("Pause > Home before any BLAST: nothing", homeUp() && D().lives.lost == 0 && D().lives.owe == 0 && evN("life_lost") == n0, LS() + " home " + homeUp()); }));
    return L; }
  if (name == "quitrestart") {
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(3));
    L.Add(Do(() => { g0 = game(); n0 = evN("life_lost"); mPause.Invoke(game(), null); })); L.Add(Wait(0.4));
    L.Add(Press("pause", "restart")); L.Add(InLevel(19, true));
    L.Add(Do(() => check("Pause > Restart after a BLAST: 1 gone, the level again", D().lives.lost == 1 && D().lives.owe == 0 && evN("life_lost") == n0 + 1, LS())));
    return L; }
  if (name == "relaunch") {
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1));
    L.Add(Do(() => {
      n0 = evN("life_lost");
      CityBlast.Save.Load();   // the save as the next app start reads it (as Game.TrySpent wrote it at the BLAST)
      check("the save written at the BLAST kept the owed try and its time", D().lives.owe == 20 && D().lives.lost == 0 && D().lives.at > 0, LS());
      CityBlast.App.I.SettleTry("relaunch");   // App.Awake
      check("app start: exactly 1 gone", D().lives.lost == 1 && D().lives.owe == 0 && evN("life_lost") == n0 + 1, LS());
      CityBlast.App.I.GoHome(0, true, true);
      check("leaving that level after it: nothing more", D().lives.lost == 1 && evN("life_lost") == n0 + 1, LS()); }));
    return L; }
  if (name == "playonwin" || name == "win") {
    bool po = name == "playonwin";
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; n0 = evN("life_lost"); CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1));
    if (po) {
      L.Add(LoseUp());
      L.Add(Do(() => mRescue.Invoke(game(), new object[] { true }))); L.Add(Wait(0.3));
      L.Add(Do(() => { var g = game(); check("Play On: the same try goes on, nothing taken", g != null && !g.LoseOpen && g.phase == CityBlast.Game.Phase.Plan && D().lives.owe == 20 && D().lives.lost == 0, LS() + " phase " + (g != null ? g.phase.ToString() : "-")); }));
    }
    L.Add(Do(() => mWin.Invoke(game(), null)));
    L.Add(Do(() => check(po ? "won after Play On: nothing owed" : "a win: nothing owed", D().lives.owe == 0 && D().lives.lost == 0, LS())));
    L.Add(Do(() => CityBlast.App.I.GoHome(0, true, true))); L.Add(Wait(0.3));
    L.Add(Do(() => check("Home after the win: still 5", D().lives.lost == 0 && evN("life_lost") == n0, LS())));
    return L; }
  if (name == "out5") {
    L.Add(Do(() => { prep(19, 0, 0, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    for (int i = 1; i <= 5; i++) {
      int ii = i;
      L.Add(InLevel(19, ii > 1)); L.Add(Blast(1)); L.Add(LoseUp()); L.Add(Step2());
      L.Add(Do(() => { g0 = game(); })); L.Add(Press("lose", "retry"));
      if (ii < 5) { L.Add(InLevel(19, true)); L.Add(Do(() => check("loss " + ii + " + Try Again: " + (5 - ii) + " left", D().lives.lost == ii && D().lives.owe == 0, LS()))); }
    }
    L.Add(Wait(0.8));
    L.Add(Do(() => { var g = game();
      check("the 5th Try Again: More Lives, no new try, the Lose card under it", find("moreLives") != null && g == g0 && g != null && g.LoseOpen, "card " + (find("moreLives") != null) + " same try " + (g == g0));
      check("it shows 0 and the wait", cardN() == "0" && cardTm().StartsWith("Next life in ") && D().lives.lost == 4 && D().lives.owe == 20, "n " + cardN() + " tm " + cardTm() + " | " + LS());
      check("it has Refill and Free +1", btnIn(find("moreLives"), "refill") != null && btnIn(find("moreLives"), "lifeAd") != null, "refill " + (btnIn(find("moreLives"), "refill") != null) + " ad " + (btnIn(find("moreLives"), "lifeAd") != null));
      shotAs("card-lose"); }));
    L.Add(Wait(0.3)); L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
    L.Add(Do(() => { var g = game(); check("its X: back to the Lose card", find("moreLives") == null && g != null && g.LoseOpen, "card " + (find("moreLives") != null) + " lose " + (g != null && g.LoseOpen)); }));
    L.Add(Press("lose", "loseClose")); L.Add(Wait(1.2));
    L.Add(Do(() => { clearCards(); CityBlast.Screens.I.Refresh(); var p = pill();
      check("Home: 0 lives, the pill counts down", homeUp() && D().lives.lost == 5 && D().lives.owe == 0 && p != null && p.gameObject.activeInHierarchy && pillTxt("ic/n") == "0" && pillTxt("tm").Contains(":") && p.Find("plus").gameObject.activeSelf,
        LS() + " pill " + pillTxt("ic/n") + " / " + pillTxt("tm")); }));
    return L; }
  if (name == "homeplay0" || name == "refill" || name == "ad") {
    int coins = name == "homeplay0" ? 899 : name == "refill" ? 900 : 0;
    L.Add(Do(() => { prep(19, 5, 1000, coins); g0 = null; CityBlast.App.I.GoHome(0, true, true); clearCards(); })); L.Add(Wait(0.5));
    L.Add(Press("home", "play")); L.Add(Wait(0.7));
    L.Add(Do(() => { check("Home Play with 0 lives: More Lives, no level", find("moreLives") != null && game() == null && cardN() == "0", "card " + (find("moreLives") != null) + " level " + (game() != null) + " n " + cardN());
      if (name == "homeplay0") shotAs("card-home"); n0 = evN("lives_refill"); n1 = evN("life_ad"); }));
    if (name == "homeplay0") {
      L.Add(Press("moreLives", "refill")); L.Add(Wait(0.7));
      L.Add(Do(() => check("Refill short of coins: the coin shortage card, nothing spent", find("coinShortage") != null && D().coins == 899 && D().lives.lost == 5 && evN("lives_refill") == n0, LS())));
      L.Add(Press("coinShortage", "closeX")); L.Add(Wait(0.6));
      L.Add(Do(() => check("its X: back to More Lives", find("coinShortage") == null && find("moreLives") != null, "shortage " + (find("coinShortage") != null) + " card " + (find("moreLives") != null))));
      L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
      L.Add(Do(() => check("X: Home, coins never below 0", find("moreLives") == null && homeUp() && D().coins == 899 && D().lives.lost == 5, LS())));
    } else if (name == "refill") {
      L.Add(Press("moreLives", "refill")); L.Add(InLevel(19, false));
      L.Add(Do(() => check("Refill: exactly 900 spent, 5 lives, the level on", D().coins == 0 && D().lives.lost == 0 && D().lives.owe == 0 && evN("lives_refill") == n0 + 1 && find("moreLives") == null, LS())));
      L.Add(Do(() => CityBlast.App.I.GoHome(0, true, true))); L.Add(Wait(0.3));
      L.Add(Do(() => check("left before a BLAST: still 5", D().lives.lost == 0, LS())));
    } else {
      L.Add(Press("moreLives", "lifeAd")); L.Add(Wait(0.6));
      L.Add(Do(() => check("Free +1: the (mock) ad", find("mockAdModal") != null, "ad " + (find("mockAdModal") != null))));
      L.Add(Press("mockAdModal", "completeAd")); L.Add(InLevel(19, false));
      L.Add(Do(() => check("the ad watched: 1 life, the level on", D().lives.lost == 4 && D().lives.owe == 0 && evN("life_ad") == n1 + 1 && find("moreLives") == null, LS())));
      L.Add(Do(() => CityBlast.App.I.GoHome(0, true, true)));
    }
    return L; }
  if (name == "noads") {
    L.Add(Do(() => { prep(19, 5, 1000, 1200); g0 = null; CityBlast.Store.asRelease = true; CityBlast.App.I.GoHome(0, true, true); clearCards(); })); L.Add(Wait(0.5));
    L.Add(Press("home", "play")); L.Add(Wait(0.7));
    L.Add(Do(() => { var c = find("moreLives"); bool adNode = false;
      if (c != null) foreach (var t in c.GetComponentsInChildren<Transform>(true)) if (t.name == "lifeAd" || t.name == "rvWrap") adNode = true;
      check("no ad ready (store build, rewarded off): More Lives with Refill, no Free +1", c != null && btnIn(c, "refill") != null && !adNode && game() == null,
        "card " + (c != null) + " refill " + (c != null && btnIn(c, "refill") != null) + " ad " + adNode);
      shotAs("card-noads"); }));
    L.Add(Wait(0.3)); L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
    L.Add(Do(() => { CityBlast.Store.asRelease = rel0; check("X: Home", find("moreLives") == null && homeUp(), "home " + homeUp()); }));
    return L; }
  if (name == "back1") {
    L.Add(Do(() => { prep(19, 4, 1000, 900); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1)); L.Add(LoseUp()); L.Add(Step2());
    L.Add(Do(() => { g0 = game(); })); L.Add(Press("lose", "retry")); L.Add(Wait(0.8));
    L.Add(Do(() => { check("0 left: More Lives over the Lose card", find("moreLives") != null && game() == g0, LS());
      CityBlast.GameClock.Read(); D().lives.next = CityBlast.GameClock.Now - 1; n0 = evN("lives_refill"); n1 = evN("life_lost"); }));   // a life comes back while it is open
    L.Add(Wait(1.2)); L.Add(Do(() => check("the card shows it", cardN() == "1", "n " + cardN() + " tm " + cardTm())));
    L.Add(Press("moreLives", "refill")); L.Add(InLevel(19, true));
    L.Add(Do(() => check("Refill with a life back: the level goes on free (900 kept), the old try's life taken", D().coins == 900 && D().lives.lost == 4 && D().lives.owe == 0 && evN("lives_refill") == n0 && evN("life_lost") == n1 + 1, LS())));
    return L; }
  if (name == "restart0") {
    L.Add(Do(() => { prep(19, 4, 1000, 900); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(3));
    L.Add(Do(() => { g0 = game(); mPause.Invoke(game(), null); })); L.Add(Wait(0.4));
    L.Add(Press("pause", "restart")); L.Add(Wait(0.7));
    L.Add(Do(() => check("Restart with the last life spent: More Lives over the pause card", find("moreLives") != null && find("pause") != null && game() == g0 && (bool)fPaused.GetValue(g0) && D().lives.lost == 4 && D().lives.owe == 20, LS())));
    L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
    L.Add(Do(() => check("its X: the pause card, still paused", find("moreLives") == null && find("pause") != null && game() == g0 && (bool)fPaused.GetValue(g0), "pause " + (find("pause") != null))));
    L.Add(Press("pause", "restart")); L.Add(Wait(0.7));
    L.Add(Do(() => { n0 = evN("life_lost"); n1 = evN("lives_refill"); check("Restart again: More Lives again", find("moreLives") != null, "card " + (find("moreLives") != null)); }));
    L.Add(Press("moreLives", "refill")); L.Add(InLevel(19, true));
    L.Add(Do(() => check("Refill: the old try's life taken first, then 5, 900 spent, the level again", D().lives.lost == 0 && D().lives.owe == 0 && D().coins == 0 && evN("life_lost") == n0 + 1 && evN("lives_refill") == n1 + 1, LS())));
    return L; }
  if (name == "skip0") {
    L.Add(Do(() => { prep(25, 4, 1000, 0); g0 = null; CityBlast.App.I.PlayLevel(19, true, true); }));
    L.Add(InLevel(19, false)); L.Add(Blast(1));
    L.Add(Do(() => check("a replay of a beaten level owes too", D().lives.owe == 20, LS())));
    L.Add(LoseUp()); L.Add(Step2());
    L.Add(Do(() => { g0 = game(); })); L.Add(Press("lose", "skip")); L.Add(Wait(0.7));
    L.Add(Do(() => check("Next Level with the last life spent: More Lives, no level", find("moreLives") != null && game() == g0, LS())));
    L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6)); L.Add(Press("lose", "loseClose")); L.Add(Wait(1.2));
    L.Add(Do(() => { clearCards(); check("Home: 0 lives", homeUp() && D().lives.lost == 5 && D().lives.owe == 0, LS()); }));
    return L; }
  if (name == "map") {
    L.Add(Do(() => { prep(19, 5, 1000, 0); g0 = null; CityBlast.App.I.GoHome(0, true, true); clearCards(); CityBlast.Screens.I.ShowMap(); })); L.Add(Wait(0.9));
    L.Add(Do(() => { var m = find("map"); var b = btnIn(m, "node19");
      if (b == null && m != null) foreach (var x in m.GetComponentsInChildren<UnityEngine.UI.Button>(false)) { int ni; if (x.name.StartsWith("node") && int.TryParse(x.name.Substring(4), out ni) && ni <= 19 && x.IsInteractable()) { b = x; break; } }
      if (b == null) { check("a map node", false, "none"); abort = true; return; }
      b.onClick.Invoke(); }));
    L.Add(Wait(0.7));
    L.Add(Do(() => check("a map node with 0 lives: More Lives, no level", find("moreLives") != null && game() == null, "card " + (find("moreLives") != null))));
    L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
    L.Add(Do(() => { var m = find("map"); check("X: the map", find("moreLives") == null && m != null && m.gameObject.activeSelf, "map " + (m != null && m.gameObject.activeSelf)); CityBlast.App.I.GoHome(0, true, true); }));
    return L; }
  if (name == "regen") {
    L.Add(Do(() => { prep(19, 5, 1800, 0); g0 = null; CityBlast.App.I.GoHome(0, true, true); clearCards(); CityBlast.Screens.I.Refresh(); })); L.Add(Wait(0.4));
    L.Add(Do(() => check("0 lives on the pill", pillTxt("ic/n") == "0" && pillTxt("tm").Contains(":"), pillTxt("ic/n") + " / " + pillTxt("tm"))));
    L.Add(Do(() => { D().lives.next -= 31 * 60; CityBlast.Screens.I.Refresh(); long w = toNext();
      check("+31 min: 1 life, 29:00 to the next", D().lives.lost == 4 && pillTxt("ic/n") == "1" && w > 29 * 60 - 20 && w <= 29 * 60, LS() + " pill " + pillTxt("ic/n") + " / " + pillTxt("tm")); }));
    L.Add(Do(() => { D().lives.next -= 3 * 3600; CityBlast.Screens.I.Refresh(); var p = pill();
      check("+3 h more: exactly 5, Full, no +", D().lives.lost == 0 && D().lives.next == 0 && pillTxt("ic/n") == "5" && pillTxt("tm") == "Full" && p != null && !p.Find("plus").gameObject.activeSelf, LS() + " pill " + pillTxt("ic/n") + " / " + pillTxt("tm")); }));
    return L; }
  if (name == "clockback") {
    L.Add(Do(() => { prep(19, 2, 1800, 0); g0 = null; CityBlast.App.I.GoHome(0, true, true); clearCards(); }));
    L.Add(Do(() => { CityBlast.GameClock.Read(); D().lives.next = CityBlast.GameClock.Now + 1800 + 86400; CityBlast.Screens.I.Refresh(); long w = toNext();
      check("a clock set back a day: no error, 3 lives, waits <= 30 min", D().lives.lost == 2 && w > 0 && w <= 1800 && pillTxt("ic/n") == "3", LS() + " wait " + w + " pill " + pillTxt("tm")); }));
    return L; }
  if (name == "pill") {
    L.Add(Do(() => { prep(18, 0, 0, 0); g0 = null; CityBlast.App.I.GoHome(0, true, true); clearCards(); CityBlast.Screens.I.Refresh(); })); L.Add(Wait(0.3));
    L.Add(Do(() => { var p = pill(); check("before L20: no pill", p != null && !p.gameObject.activeInHierarchy, p == null ? "no pill" : "active"); }));
    L.Add(Do(() => { prep(19, 0, 0, 0); CityBlast.Screens.I.Refresh(); var p = pill();
      check("L20 reached: 5, Full, no +", p != null && p.gameObject.activeInHierarchy && pillTxt("ic/n") == "5" && pillTxt("tm") == "Full" && !p.Find("plus").gameObject.activeSelf, pillTxt("ic/n") + " / " + pillTxt("tm")); }));
    L.Add(Press("home/col", "livesPill")); L.Add(Wait(0.5));
    L.Add(Do(() => check("a tap when full: no card", find("moreLives") == null, "card " + (find("moreLives") != null))));
    L.Add(Do(() => { prep(19, 2, 1500, 1200); CityBlast.Screens.I.Refresh(); var p = pill();
      check("3 lives: the wait and +", p != null && pillTxt("ic/n") == "3" && pillTxt("tm").Contains(":") && p.Find("plus").gameObject.activeSelf, pillTxt("ic/n") + " / " + pillTxt("tm")); }));
    L.Add(Wait(1.0)); L.Add(Do(() => shotAs("home")));
    L.Add(Wait(0.3)); L.Add(Press("home/col", "livesPill")); L.Add(Wait(0.7));
    L.Add(Do(() => { check("a tap when not full: More Lives with 3", find("moreLives") != null && cardN() == "3", "n " + cardN() + " tm " + cardTm()); shotAs("card-pill"); }));
    L.Add(Wait(0.3)); L.Add(Press("moreLives", "closeX")); L.Add(Wait(0.6));
    L.Add(Do(() => { prep(19, 5, 1000, 0); CityBlast.LivesConfig.On = false; CityBlast.Screens.I.Refresh(); var p = pill();
      check("LivesConfig.On off (0 lives): no pill, Play never asks", p != null && !p.gameObject.activeInHierarchy && !CityBlast.App.OutOfLives(), "active " + (p != null && p.gameObject.activeInHierarchy));
      CityBlast.LivesConfig.Reset(); CityBlast.Screens.I.Refresh(); }));
    return L; }
  if (name == "oldsave") {
    L.Add(Do(() => {
      var dd = JsonUtility.FromJson<CityBlast.SaveData>(d0); dd.level = 23; dd.coins = 4321; dd.lives = new CityBlast.LivesState { lost = 3, owe = 7, next = 123 };
      string j = JsonUtility.ToJson(dd);
      string j2 = System.Text.RegularExpressions.Regex.Replace(j, ",\"lives\":\\{[^}]*\\}", "");
      check("the save has lives; the old one has not", j.Contains("\"lives\":{") && !j2.Contains("\"lives\""), j2.Length + " chars");
      var o = JsonUtility.FromJson<CityBlast.SaveData>(j2);
      check("an old save reads as full, nothing owed", o.lives.lost == 0 && o.lives.owe == 0 && o.lives.next == 0, "lost " + o.lives.lost);
      PlayerPrefs.SetString(key0, j2); CityBlast.Save.Load(); CityBlast.GameClock.Read();
      check("Save.Load of it: full, the rest kept", CityBlast.Lives.Left(ref CityBlast.Save.D.lives, CityBlast.GameClock.Now) == 5 && CityBlast.Save.D.level == 23 && CityBlast.Save.D.coins == 4321, LS() + " level " + CityBlast.Save.D.level);
    }));
    return L; }
  L.Add(Do(() => { check("a known job", false, name); }));
  return L; };

// ---------------------------------------------------------------- run
int k = 0; List<System.Func<bool>> steps = null; int si = 0;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (steps == null) {
    if (k >= jobs.Count) {
      restore(); clearCards(); CityBlast.App.I.GoHome(0, true, true); sizeBack(); System.IO.File.Delete("/tmp/cbm/u319-save.txt");
      W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
    if (busy()) return;
    jobName = jobs[k]; W("== " + jobName + " (view " + view() + ")"); abort = false; CityBlast.Store.asRelease = rel0; CityBlast.LivesConfig.Reset();   // a job stopped midway leaves nothing set
    steps = build(jobName); si = 0; tStep = now(); return; }
  if (now() - tStep > 120) { check("step " + si + " in time", false, "TIMEOUT | " + LS()); abort = true; }
  if (!abort && si < steps.Count && steps[si]()) { si++; tStep = now(); }
  if (abort || si >= steps.Count) {
    clearCards(); if (game() != null) CityBlast.App.I.GoHome(0, true, true);
    steps = null; k++; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); restore(); sizeBack(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
