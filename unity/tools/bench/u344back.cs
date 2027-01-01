// U-344(1) (PREP 01/01 23:06): Android Back takes the FIRST press on a card. The BODY of an MCP execute_code call (Play mode, Home on
// screen, no level open). Not in Assets. C# 6. Load it with the reflection loader (memory: bench-loader-reflection).
// Build 109 (emulator): the first Back after opening the app did nothing, the second worked, 4/4. The Android keyboard appears in the
// Input System with the first key event, and the first wasPressedThisFrame read of a new control misses a press + release that both
// land in one update (ButtonControl's remark). This bench plays that case in the Editor: for each card a NEW keyboard device
// (InputSystem.AddDevice) gets Escape down and up queued for the same update; the card must go (gone, or renamed "_closing..." by
// Motion.ModalClose) within 0.5 s. Cards: daily (Home DAILY), chest (Home CHEST), getmore (Get More, Ball), coins (Need More Coins),
// streak ("Lose Your Streak?" over the pause card, L20: Back = its ✕ = back to the pause card, Give Up not called).
// Then "twice": Need More Coins over Get More, two taps one frame apart on one (already known) keyboard: only the top card goes
// (one Back per 0.3 s), and one more tap 0.6 s later closes Get More.
// For the run the Input System settings are a copy (all input to the Game view, focus ignored: an MCP session has no focused Game
// view); the project asset is never touched. The save (PlayerPrefs + Save.D) is put back. Writes /tmp/cbm/u344back.txt: ok / FAIL
// lines, "OK n" or "FAIL bad/all", "DONE" last.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tS = typeof(CityBlast.Screens);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPauseR = tG.GetField("pauseR", BF); var mPause = tG.GetMethod("Pause", BF);
var mDaily = tS.GetMethod("OnDailyTap", BF); var mChest = tS.GetMethod("OnChestTap", BF);
foreach (var o in new object[] { fGame, fBusy, fPauseR, mPause, mDaily, mChest }) if (o == null) return "a member was renamed: read the GetField / GetMethod lines";
if (CityBlast.App.I == null || !EditorApplication.isPlaying) return "enter Play first";
string outp = "/tmp/cbm/u344back.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
var set0 = UnityEngine.InputSystem.InputSystem.settings; var setT = UnityEngine.Object.Instantiate(set0);
setT.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
setT.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
UnityEngine.InputSystem.InputSystem.settings = setT;
bool lives0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
// Build 02/01: with no InputSettings asset in the project (the case here) set0 is the Input System's own default instance, and the
// Input System destroys it when setT replaces it, so "settings = set0" threw ArgumentNullException on every update after the last
// check (the callback never came off). Put a fresh default instance back then (the same values); an asset-backed set0 survives.
System.Action restore = () => { PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
  CityBlast.LivesConfig.On = lives0;
  if (set0 != null) UnityEngine.InputSystem.InputSystem.settings = set0;
  else { var setD = ScriptableObject.CreateInstance<UnityEngine.InputSystem.InputSettings>(); setD.hideFlags = HideFlags.HideAndDontSave; UnityEngine.InputSystem.InputSystem.settings = setD; }
  if (setT != null) UnityEngine.Object.DestroyImmediate(setT); };
System.Func<string, Transform> find = n => CityBlast.UI.root != null ? CityBlast.UI.root.Find(n) : null;
// the card is up: found by its name and active (Motion.ModalClose renames a closing card "_closing_<name>")
System.Func<string, bool> upC = n => { var t = find(n); return t != null && t.gameObject.activeInHierarchy; };
var devs = new List<UnityEngine.InputSystem.InputDevice>();
// one Back tap: Escape down and up queued for the same update on keyboard kb
System.Action<UnityEngine.InputSystem.Keyboard> tap = kb => {
  UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.Escape));
  UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState()); };
System.Func<UnityEngine.InputSystem.Keyboard> freshKb = () => { var kb = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("u344kb" + devs.Count); devs.Add(kb); return kb; };
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
var jobs = new List<string> { "daily", "chest", "getmore", "coins", "streak", "twice" };
int k = 0, stage = 0; double t0 = 0, tJob = 0, gapR = 0; bool goCalled = false; UnityEngine.InputSystem.Keyboard kb1 = null; string card = "";
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    foreach (var dv in devs) if (dv.added) UnityEngine.InputSystem.InputSystem.RemoveDevice(dv);
    restore(); CityBlast.App.I.GoHome(0, true, true);
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  string job = jobs[k];
  if (now() - tJob > 60 && stage > 0) { check(job, false, "TIMEOUT stage " + stage); k++; stage = 0; return; }
  // 0: open the card
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    tJob = now(); goCalled = false;
    if (job == "streak") { CityBlast.App.I.PlayLevel(19, true, true); stage = 10; t0 = now(); return; }
    if (game() != null) { CityBlast.App.I.GoHome(0, true, true); return; }   // Home first (a level left from the job before)
    if (CityBlast.Screens.I == null || !CityBlast.Screens.I.HomeVisible) { CityBlast.Screens.I.ShowHome(); return; }
    foreach (var n in new[] { "dailyModal", "chestModal", "getmore", "coinShortage", "offerModal" }) { var t = find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); }
    if (job == "daily") { mDaily.Invoke(CityBlast.Screens.I, null); card = "dailyModal"; }
    else if (job == "chest") { mChest.Invoke(CityBlast.Screens.I, null); card = "chestModal"; }
    else if (job == "getmore") { CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); card = "getmore"; }
    else if (job == "coins") { CityBlast.Overlays.CoinShortage(900, "Wrecking Ball", null); card = "coinShortage"; }
    else { CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); CityBlast.Overlays.CoinShortage(900, "Wrecking Ball", null); card = "coinShortage"; }
    stage = 1; t0 = now(); return; }
  // 10 / 11: L20 open, Pause, then "Lose Your Streak?" over the pause card
  if (stage == 10) {
    var g = game(); if (g == null || g.levelIdx != 19 || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || now() - t0 < 1.0) return;
    mPause.Invoke(g, null); stage = 11; t0 = now(); return; }
  if (stage == 11) {
    var g = game(); var pr = g != null ? fPauseR.GetValue(g) as RectTransform : null; if (pr == null) { if (now() - t0 > 5) { check("streak: pause card", false, "no pauseR"); k++; stage = 0; } return; }
    if (now() - t0 < 0.5) return;
    CityBlast.Overlays.PauseStreakWarn(pr, 3, () => { goCalled = true; }); card = "streakWarn"; stage = 1; t0 = now(); return; }
  // 1: the card has settled (0.7 s): the tap
  if (stage == 1) {
    if (now() - t0 < 0.7) return;
    bool isUp = job == "streak" ? (game() != null && fPauseR.GetValue(game()) != null && ((RectTransform)fPauseR.GetValue(game())).Find("streakWarn") != null) : upC(card);
    if (!isUp) { check(job + ": card up", false, card + " not found"); k++; stage = 0; return; }
    if (job == "twice") { kb1 = freshKb(); tap(kb1); stage = 5; t0 = now(); return; }
    tap(freshKb()); stage = 2; t0 = now(); return; }
  // 2: one Back on a new keyboard: the card goes within 0.5 s
  if (stage == 2) {
    if (job == "streak") {
      var g = game(); var pr = g != null ? fPauseR.GetValue(g) as RectTransform : null;
      bool warnUp = pr != null && pr.Find("streakWarn") != null && pr.Find("streakWarn").gameObject.activeInHierarchy;
      if (warnUp && now() - t0 < 0.5) return;
      var col = pr != null ? pr.Find("col") : null;
      check("streak: first Back on a new keyboard closes Lose Your Streak?", !warnUp, warnUp ? "still up after 0.5 s" : "gone");
      check("streak: back to the pause card (its panel shown again), Give Up not called", col != null && col.gameObject.activeInHierarchy && !goCalled, "col " + (col != null && col.gameObject.activeInHierarchy) + " go " + goCalled);
      k++; stage = 0; return; }
    bool stillUp = upC(card);
    if (stillUp && now() - t0 < 0.5) return;
    check(job + ": first Back on a new keyboard closes " + card, !stillUp, stillUp ? "still up after 0.5 s" : "gone");
    k++; stage = 0; return; }
  // 5-7 twice: second tap one frame later -> only the top card goes; a third tap 0.6 s later closes Get More
  if (stage == 5) { gapR = now() - t0; tap(kb1); stage = 6; t0 = now(); return; }   // the next editor tick = the next frame
  if (stage == 6) {
    if (now() - t0 < 0.25) return;
    if (gapR < 0.2) check("twice: two taps a frame apart close ONE card", !upC("coinShortage") && upC("getmore"), "coinShortage " + upC("coinShortage") + " getmore " + upC("getmore") + ", frames " + gapR.ToString("0.000") + " s apart");
    else W("skip twice (one card): the frames were " + gapR.ToString("0.00") + " s apart (machine load), over the 0.3 s of one Back");
    if (upC("coinShortage")) { var t = find("coinShortage"); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); }
    stage = 7; t0 = now(); return; }
  if (stage == 7) { if (now() - t0 < 0.6) return; tap(kb1); stage = 8; t0 = now(); return; }
  if (stage == 8) {
    if (upC("getmore") && now() - t0 < 0.5) return;
    check("twice: a tap 0.6 s later closes Get More", !upC("getmore"), upC("getmore") ? "still up" : "gone");
    k++; stage = 0; return; }
  } catch (System.Exception e) { EditorApplication.update -= cb; W("ERR " + e);
    try { foreach (var dv in devs) if (dv.added) UnityEngine.InputSystem.InputSystem.RemoveDevice(dv); restore(); } catch (System.Exception e2) { W("ERR restore " + e2.Message); } }
};
EditorApplication.update += cb;
return "u344back on: " + jobs.Count + " jobs; read /tmp/cbm/u344back.txt";
