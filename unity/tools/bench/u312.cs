// U-312 (PREP 320) the card flow, logic part. The BODY of an MCP execute_code call (Play mode, after App started, Home on screen).
// Not in Assets. C# 6. Runs frame by frame (EditorApplication.update).
// (a) "Lose Your Streak?" (the warning when Continue? is turned down with a streak shown) has its own ✕ back to the card it hid:
//     nothing spent, the try goes on, the free ad (rescueRv) and Hold to See are there again (F040). Level: position 14 (new),
//     streak 4 (chest 3 paid), the try spent (Streak tried), Game.pct = 0.70, Game.Lose(null): Continue?, its X -> the warning.
//       warn:coins   1,000 coins, ads on (Editor sandbox): the warning's green button is Play On; ✕ -> Continue? again
//       warn:short   500 coins: Keep Playing; ✕ does the same
//       warn:noads   1,000 coins, no ad (Store.asRelease = true): ✕ -> Continue? (no rescueRv)
//       warn:back    1,000 coins: Android Back (App.OnBack) on the warning = its ✕
//     after each: the X of Continue? again goes straight to the Try Again step (warned once per card, as Keep Playing did) and
//     the streak is given up. Coins, streak and TNT untouched until then.
//       pause:x      Pause > Home with the try spent: the warning over the pause card; ✕ -> the pause card (still paused, streak
//                    kept); Home again, Android Back -> the pause card; Home again, Give Up Streak -> Home, streak 0
// (c) the card that opens by itself on Home: the free Daily Gift before a pack (F036), one card per arrival. Pure logic first
//     (OfferTiming.OnHome on made-up states, as u261), then the real Home (Screens.CheckHomeOffer, as App.Start / GoHome do):
//       home:newday  gift claimable and not opened today, Starter due (10 beaten): Daily Gift, then Starter, then none
//       home:sameday the gift already opened by itself today: Starter, then none
//       home:bought  Starter bought: Daily Gift, then none
//       home:loss    back from a lost level: Daily Gift (as before), then none (no pack after a loss), then (after a win) Starter
//     each arrival: which card is up (dailyModal / offerModal and its pack), never both; closed by Android Back.
//   size:WxH       the Game view to W x H (1080x1920, 1320x2868) for the jobs after it; put back at the end
// The real save (PlayerPrefs string + Save.D), Store.asRelease and the Game view size are put back at the end. Writes
// /tmp/cbm/u312.txt: "ok"/"FAIL" lines, "OK n" or "FAIL bad/all", "DONE" last. Shots /tmp/cbm/u312-<job>-<W>x<H>-<what>.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tSc = typeof(CityBlast.Screens);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPct = tG.GetField("pct", BF); var mLose = tG.GetMethod("Lose", BF); var mEnd = tG.GetMethod("EndTutor", BF); var fLose = tG.GetField("lose", BF);
var fStock = tG.GetField("stock", BF); var fPaused = tG.GetField("paused", BF); var mPause = tG.GetMethod("Pause", BF);
var fDaily = tSc.GetField("dailyModal", BF); var fOffer = tSc.GetField("offerModal", BF); var fOfferId = tSc.GetField("offerModalId", BF);
foreach (var o in new object[] { fGame, fBusy, fPct, mLose, mEnd, fLose, fStock, fPaused, mPause, fDaily, fOffer, fOfferId })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u312.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.IO.File.WriteAllText("/tmp/cbm/u312-save.txt", save0);
bool rel0 = CityBlast.Store.asRelease;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
// ---- Game view size (as tools/bench/uxtour.cs)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), gi = -1;
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { Activator.CreateInstance(tS, new object[] { Enum.Parse(tT, "FixedResolution"), w, h, "u312 " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); gv.Repaint(); };
// ---- (c) pure logic first
{
  long T0 = 1800000000L; int D0 = (int)(T0 / 86400);
  Func<int, bool, bool, int, CityBlast.OfferCtx> ctx = (beaten, gift, afterLoss, sess) => new CityBlast.OfferCtx {
    beaten = beaten, now = T0, day = D0, canSell = true, boostersOpen = 1, piggy = 0, piggyCap = 5000, giftReady = gift, afterLoss = afterLoss, sess = sess };
  Func<CityBlast.OfferPick, string> pk = p => p.kind == CityBlast.OfferKind.None ? "none" : p.kind + (p.id != null ? ":" + p.id : "");
  Func<CityBlast.OfferState, bool[], bool[], string> seq = (s0, gifts, losses) => {
    var s = s0; var r = new List<string>();
    for (int i = 0; i < gifts.Length; i++) { var c = ctx(10, gifts[i], losses[i], 7); r.Add(pk(CityBlast.OfferTiming.OnHome(ref s, ref c))); }
    return string.Join(", ", r.ToArray()); };
  var sNew = new CityBlast.OfferState(); sNew.giftDay = D0 - 1;
  string g1 = seq(sNew, new[] { true, true, false }, new[] { false, false, false });
  check("logic newday: gift, then Starter, then none", g1 == "DailyGift, Timed:starter, none", g1);
  var sSame = new CityBlast.OfferState(); sSame.giftDay = D0;
  string g2 = seq(sSame, new[] { true, true }, new[] { false, false });
  check("logic sameday: Starter, then none", g2 == "Timed:starter, none", g2);
  var sBought = new CityBlast.OfferState(); sBought.giftDay = D0 - 1; sBought.starter.done = true;
  string g3 = seq(sBought, new[] { true, true }, new[] { false, false });
  check("logic bought: gift, then none", g3 == "DailyGift, none", g3);
  var sLoss = new CityBlast.OfferState(); sLoss.giftDay = D0 - 1;
  string g4 = seq(sLoss, new[] { true, true, true }, new[] { true, true, false });
  check("logic loss: gift, none, then (a win) Starter", g4 == "DailyGift, none, Timed:starter", g4);
  var sEarly = new CityBlast.OfferState(); var ce = ctx(4, true, false, 7);
  check("logic 4 beaten: nothing (gift opens by itself from L6)", pk(CityBlast.OfferTiming.OnHome(ref sEarly, ref ce)) == "none", "");
  var sBack = new CityBlast.OfferState(); sBack.giftDay = D0 - 1; sBack.noSellSess = 7;
  string g5 = seq(sBack, new[] { true, true }, new[] { false, false });
  check("logic N7 session (return gift): gift, then none", g5 == "DailyGift, none", g5);
  var sBuy = new CityBlast.OfferState(); sBuy.giftDay = D0 - 1; var cb0 = ctx(10, true, false, 7); cb0.buying = true;
  string g6 = pk(CityBlast.OfferTiming.OnHome(ref sBuy, ref cb0)); string g6b = pk(CityBlast.OfferTiming.OnHome(ref sBuy, ref cb0));
  check("logic purchase waiting: gift (free), then none", g6 + ", " + g6b == "DailyGift, none", g6 + ", " + g6b);
}
const int IDX = 13;   // position 14 (the warning jobs)
string jf = "/tmp/cbm/u312-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "size:1080x1920", "warn:coins", "warn:short", "warn:noads", "warn:back", "pause:x", "home:newday", "home:sameday", "home:bought", "home:loss",
      "size:1320x2868", "warn:coins", "warn:short", "pause:x", "home:newday" };
int k = 0, stage = 0, sub = 0, coins0 = 0, viewW = 0, viewH = 0; double t0 = 0, tJob = 0; string line = "";
var want = new List<string>(); var arrivals = new List<bool>();   // home: the cards wanted, afterLoss of each arrival
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<Transform, string, UnityEngine.UI.Button> btnIn = (root, n) => { if (root == null) return null;
  foreach (var b in root.GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == n && b.gameObject.activeInHierarchy && b.IsInteractable()) return b; return null; };
System.Func<Transform, string> texts = t => { if (t == null) return "-"; var s = ""; foreach (var tx in t.GetComponentsInChildren<UnityEngine.UI.Text>(false)) if (!string.IsNullOrEmpty(tx.text)) s += (s == "" ? "" : " / ") + tx.text.Replace("\n", " "); return s; };
System.Func<string> streakS = () => { var s = CityBlast.Save.D.shop.streak; return "count " + s.count + " step " + s.step + " tried " + s.tried + " failed " + s.failed; };
System.Func<Transform> loseT = () => { var g = game(); var lc = g != null ? fLose.GetValue(g) as CityBlast.Overlays.LoseCard : null; return lc != null && lc.r != null ? (Transform)lc.r : null; };
System.Func<Transform> pauseT = () => CityBlast.UI.root != null ? CityBlast.UI.root.Find("pause") : null;
// the size the last size: job set (Screen.width in an editor callback is the editor window's, build 01/01 19:2x: every shot was
// named 2412x1318 and the 1320 jobs wrote over the 1080 shots)
System.Func<string> view = () => viewW > 0 ? viewW + "x" + viewH : "view?";
System.Func<string, string> shotName = (what) => "/tmp/cbm/u312-" + jobs[k].Replace(':', '_') + "-" + view() + "-" + what + ".png";
System.Func<string> cardUp = () => {
  var d = fDaily.GetValue(CityBlast.Screens.I) as RectTransform; var o = fOffer.GetValue(CityBlast.Screens.I) as RectTransform;
  bool dv = d != null && d.gameObject.activeInHierarchy, ov = o != null && o.gameObject.activeInHierarchy;
  if (dv && ov) return "BOTH";
  if (dv) return "daily"; if (ov) return "pack:" + (fOfferId.GetValue(CityBlast.Screens.I) as string ?? "?"); return "none"; };
System.Action clearCards = () => { if (CityBlast.UI.root == null) return;
  foreach (var n in new[] { "offerModal", "dailyModal", "chestModal", "areaComplete" }) { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); }
  fDaily.SetValue(CityBlast.Screens.I, null); fOffer.SetValue(CityBlast.Screens.I, null); };
System.Action restore = () => { CityBlast.Store.asRelease = rel0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; sub = 0; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); if (game() != null) CityBlast.App.I.GoHome(0, true, true); clearCards(); pSel.SetValue(gv, gi0, null); gv.Repaint();
    System.IO.File.Delete("/tmp/cbm/u312-save.txt");
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], arg = pr.Length > 1 ? pr[1] : ""; string nm = jobs[k] + "#" + k;
  if (now() - tJob > 90 && stage > 0) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage + " sub " + sub); if (game() != null) CityBlast.App.I.GoHome(0, true, true); next(); return; }
  // ---- size
  if (kind == "size") {
    if (stage == 0) { var wh = arg.Split('x'); viewW = int.Parse(wh[0]); viewH = int.Parse(wh[1]); setSize(viewW, viewH); t0 = tJob = now(); stage = 1; return; }
    if (now() - t0 < 1.2) return;
    W("== " + nm + " view " + view() + " (camera " + (Camera.main != null ? Camera.main.pixelWidth + "x" + Camera.main.pixelHeight : "-") + ")"); next(); return; }
  // ---- 0: a fresh start
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D;
    CityBlast.Store.asRelease = kind == "warn" && arg == "noads";
    line = "== " + nm + " view " + view();
    if (kind == "home") {
      if (game() != null) { CityBlast.App.I.GoHome(0, true, true); return; }
      clearCards(); CityBlast.Screens.I.areaPending = 0;
      CityBlast.GameClock.Read(); int day = CityBlast.GameClock.Day;
      d.level = 10; CityBlast.SaveData.Set(d.bseen, "wreck", 1);
      d.shop.pk = new List<int> { 0, 10 }; d.shop.txn = new List<string>(); d.shop.starter = false; d.shop.starterT = 0;   // no purchase, piggy empty
      d.shop.offer = new CityBlast.OfferState();
      d.shop.offer.giftDay = arg == "sameday" ? day : day - 1;
      if (arg == "bought") d.shop.offer.starter.done = true;
      d.shop.gift = new CityBlast.DailyState { claims = 2, lastDay = day - 1 };   // claimable today
      CityBlast.Save.Write();
      want.Clear(); arrivals.Clear();
      if (arg == "newday") { want.AddRange(new[] { "daily", "pack:starter", "none" }); arrivals.AddRange(new[] { false, false, false }); }
      else if (arg == "sameday") { want.AddRange(new[] { "pack:starter", "none" }); arrivals.AddRange(new[] { false, false }); }
      else if (arg == "bought") { want.AddRange(new[] { "daily", "none" }); arrivals.AddRange(new[] { false, false }); }
      else { want.AddRange(new[] { "daily", "none", "pack:starter" }); arrivals.AddRange(new[] { true, true, false }); }
      CityBlast.Save.D.shop.sess++;   // a new app start (packs: one per session)
      sub = 0; stage = 60; t0 = tJob = now(); return; }
    d.level = IDX; d.Intro("rotate").f = 1;
    coins0 = kind == "warn" && arg == "short" ? 500 : 1000; d.coins = coins0;
    d.shop.streak = new CityBlast.StreakState { count = 4, step = 4, mask = 1, setDay = 0, tried = 0, failed = 0 };
    CityBlast.Save.Write();
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = tJob = now(); stage = 1; return; }
  var g = game();
  // ---- 1: the level is on: the try spent, then the Lose card (warn) or the pause card (pause)
  if (stage == 1) {
    if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || now() - t0 < 1.0) return;
    mEnd.Invoke(g, null);
    var st = CityBlast.Save.D.shop.streak; st.tried = IDX + 1; CityBlast.Save.D.shop.streak = st; CityBlast.Save.Write();   // as the first BLAST does (Streak.Used)
    if (kind == "pause") { mPause.Invoke(g, null); stage = 20; t0 = now(); return; }
    fPct.SetValue(g, 0.70f); mLose.Invoke(g, new object[] { null }); stage = 2; t0 = now(); return; }
  // ---- warn
  if (stage == 2) {   // Continue?, then its X
    if (now() - t0 < 0.8) return;
    var lr = loseT(); string tx = texts(lr);
    check(nm + ": Continue? first", lr != null && tx.Contains("Continue?"), tx.Length > 300 ? tx.Substring(0, 300) : tx);
    var x = btnIn(lr, "loseClose"); if (x == null) { check(nm + ": the X of Continue?", false, "none"); CityBlast.App.I.GoHome(0, true, true); next(); return; }
    x.onClick.Invoke(); stage = 3; t0 = now(); return; }
  if (stage == 3) {   // the warning: its buttons, its ✕, a shot
    if (now() - t0 < 0.6) return;
    var lr = loseT(); var w = lr != null ? lr.Find("streakWarn") : null; var stg = lr != null ? lr.Find("col/loseStage") : null;
    string tx = texts(w);
    check(nm + ": the warning over Continue? (hidden)", w != null && stg != null && !stg.gameObject.activeSelf, (w == null ? "no warning" : tx) + " | stage " + (stg == null ? "?" : stg.gameObject.activeSelf ? "shown" : "hidden"));
    if (w == null) { CityBlast.App.I.GoHome(0, true, true); next(); return; }
    bool po = arg != "short";
    check(nm + ": green button = " + (po ? "Play On 900" : "Keep Playing"), po ? (tx.Contains("Play On") && tx.Contains("900") && !tx.Contains("Keep Playing")) : (tx.Contains("Keep Playing") && !tx.Contains("Play On")), tx);
    var xb = btnIn(w, "closeX");
    check(nm + ": its own ✕", xb != null, xb == null ? "none" : "up");
    ScreenCapture.CaptureScreenshot(shotName("warn"));
    if (xb == null) { CityBlast.App.I.GoHome(0, true, true); next(); return; }
    stage = 4; t0 = now(); return; }
  if (stage == 4) {   // ✕ (or Android Back)
    if (now() - t0 < 0.5) return;
    var lr = loseT(); var w = lr != null ? lr.Find("streakWarn") : null;
    if (arg == "back") { CityBlast.App.I.OnBack(); line += " | Back"; } else { btnIn(w, "closeX").onClick.Invoke(); line += " | ✕"; }
    stage = 5; t0 = now(); return; }
  if (stage == 5) {   // back on Continue?: nothing spent, the try goes on
    if (now() - t0 < 0.6) return;
    var lr = loseT(); var w = lr != null ? lr.Find("streakWarn") : null; var stg = lr != null ? lr.Find("col/loseStage") : null; var hold = lr != null ? lr.Find("col/hold") : null;
    string tx = texts(lr); var s = CityBlast.Save.D.shop.streak;
    check(nm + ": back on Continue?", lr != null && w == null && stg != null && stg.gameObject.activeSelf && tx.Contains("Continue?") && g != null && g.phase == CityBlast.Game.Phase.Done,
      "warning " + (w != null) + " stage " + (stg != null && stg.gameObject.activeSelf) + " | " + (tx.Length > 240 ? tx.Substring(0, 240) : tx));
    check(nm + ": Hold to See back", hold != null && hold.gameObject.activeSelf, hold == null ? "none" : hold.gameObject.activeSelf ? "shown" : "hidden");
    bool rv = btnIn(lr, "rescueRv") != null;
    check(nm + ": the free ad " + (arg == "noads" ? "absent (no ad)" : "there"), rv == (arg != "noads"), "rescueRv " + rv + " | rescue " + (btnIn(lr, "rescue") != null));
    check(nm + ": nothing spent, the try goes on", CityBlast.Save.D.coins == coins0 && s.count == 4 && s.failed == 0 && s.tried == IDX + 1,
      "coins " + CityBlast.Save.D.coins + " (was " + coins0 + ") | " + streakS());
    ScreenCapture.CaptureScreenshot(shotName("back"));
    stage = 6; t0 = now(); return; }
  if (stage == 6) {   // the X again: straight to Try Again (warned once), the streak given up
    if (now() - t0 < 0.5) return;
    var x = btnIn(loseT(), "loseClose"); if (x == null) { check(nm + ": the X again", false, "none"); CityBlast.App.I.GoHome(0, true, true); next(); return; }
    x.onClick.Invoke(); stage = 7; t0 = now(); return; }
  if (stage == 7) {
    if (now() - t0 < 0.6) return;
    var lr = loseT(); var w = lr != null ? lr.Find("streakWarn") : null; string tx = texts(lr); var s = CityBlast.Save.D.shop.streak;
    check(nm + ": X again -> Try Again, no second warning", w == null && tx.Contains("Try Again"), "warning " + (w != null) + " | " + (tx.Length > 200 ? tx.Substring(0, 200) : tx));
    check(nm + ": then the streak is given up", s.count == 0 && s.failed == IDX + 1 && CityBlast.Save.D.coins == coins0, streakS() + " coins " + CityBlast.Save.D.coins);
    CityBlast.App.I.GoHome(0, true, true); next(); return; }
  // ---- pause
  if (stage == 20) {   // Home on the pause card -> the warning over it
    if (now() - t0 < 0.5) return;
    var pt = pauseT(); var hb = btnIn(pt, "home"); if (hb == null) { check(nm + ": pause Home", false, pt == null ? "no pause card" : "no button"); CityBlast.App.I.GoHome(0, true, true); next(); return; }
    hb.onClick.Invoke();
    var w = pt.Find("streakWarn"); var col = pt.Find("col"); var xb = btnIn(w, "closeX");
    check(nm + ": " + (sub == 0 ? "" : "again: ") + "the warning over the pause card, its ✕", w != null && col != null && !col.gameObject.activeSelf && xb != null, (w == null ? "no warning" : texts(w)) + " | closeX " + (xb != null));
    if (w == null || xb == null) { CityBlast.App.I.GoHome(0, true, true); next(); return; }
    if (sub == 0) ScreenCapture.CaptureScreenshot(shotName("pausewarn"));
    stage = 21; t0 = now(); return; }
  if (stage == 21) {   // sub 0: ✕; sub 1: Android Back; sub 2: Give Up Streak
    if (now() - t0 < 0.5) return;
    var pt = pauseT(); var w = pt != null ? pt.Find("streakWarn") : null;
    if (sub == 0) { btnIn(w, "closeX").onClick.Invoke(); line += " | ✕"; }
    else if (sub == 1) { CityBlast.App.I.OnBack(); line += " | Back"; }
    else { var gb = btnIn(w, "giveUp"); if (gb == null) { check(nm + ": Give Up Streak", false, "none"); CityBlast.App.I.GoHome(0, true, true); next(); return; } gb.onClick.Invoke(); stage = 23; t0 = now(); return; }
    stage = 22; t0 = now(); return; }
  if (stage == 22) {
    if (now() - t0 < 0.5) return;
    var pt = pauseT(); var w = pt != null ? pt.Find("streakWarn") : null; var col = pt != null ? pt.Find("col") : null;
    check(nm + ": " + (sub == 0 ? "✕" : "Back") + " = back to the pause card, still paused, streak kept",
      pt != null && w == null && col != null && col.gameObject.activeSelf && g != null && (bool)fPaused.GetValue(g) && CityBlast.Save.D.shop.streak.count == 4,
      "pause " + (pt != null) + " warning " + (w != null) + " panel " + (col != null && col.gameObject.activeSelf) + " | " + streakS());
    sub++; stage = 20; t0 = now(); return; }
  if (stage == 23) {   // gone Home, the streak given up
    if (now() - t0 < 1.0 || (bool)fBusy.GetValue(CityBlast.App.I)) return;
    var s = CityBlast.Save.D.shop.streak;
    check(nm + ": Give Up Streak -> Home, streak 0", game() == null && CityBlast.Screens.I.HomeVisible && s.count == 0 && s.failed == IDX + 1, "home " + CityBlast.Screens.I.HomeVisible + " | " + streakS());
    clearCards(); next(); return; }
  // ---- home: arrival sub, which card is up, a shot, closed by Back; the next arrival
  if (stage == 60) {
    if (now() - t0 < 0.4) return;
    if (sub >= want.Count) { line += " | arrivals " + sub; clearCards(); next(); return; }
    CityBlast.Screens.I.CheckHomeOffer(arrivals[sub]);
    stage = 61; t0 = now(); return; }
  if (stage == 61) {
    if (now() - t0 < 0.9) return;
    string up = cardUp();
    check(nm + ": arrival " + (sub + 1) + (arrivals[sub] ? " (after a loss)" : "") + " -> " + want[sub], up == want[sub], up);
    if (up != "none") ScreenCapture.CaptureScreenshot(shotName("arrival" + (sub + 1)));
    stage = 62; t0 = now(); return; }
  if (stage == 62) {
    if (now() - t0 < 0.5) return;
    if (cardUp() != "none") { CityBlast.App.I.OnBack(); }
    stage = 63; t0 = now(); return; }
  if (stage == 63) {
    if (now() - t0 < 0.6) return;
    string up = cardUp();
    if (up != "none") { line += " | (Back left " + up + ": dropped)"; clearCards(); }
    if (arrivals[sub] && sub + 1 < arrivals.Count && !arrivals[sub + 1]) line += " | (a win)";
    sub++; stage = 60; t0 = now(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); restore(); pSel.SetValue(gv, gi0, null); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
