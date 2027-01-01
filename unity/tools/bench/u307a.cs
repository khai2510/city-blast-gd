// U-307(a) pre-level picks come back when the level is left before the try is spent: the BODY of an MCP execute_code call
// (Play mode, after App started, Home on screen). Not in Assets. C# 6. Runs frame by frame (EditorApplication.update).
// Level: position 27 (L28 Tank Farm: Hard, has a blue building, so a Net pick is paid). Each case starts the level without the pick
// card (noPick), pays the picks as the card does (Game.PrePaid(picks, true)), then leaves one way and reads stock + Save.D.pick.
// Cases: home / restart / back>pause>home / app killed (Save.Load + the relaunch refund, twice) before any BLAST: all back;
// BLAST then home, Ball swing then home, BLAST then killed: nothing back; the L12 card's +3 TNT (PrePaid without fromPick): not held.
// The real save (PlayerPrefs string + Save.D) is put back at the end. Writes /tmp/cbm/u307a.txt: "ok"/"FAIL" lines, "DONE" last.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPaid = tG.GetField("paid", BF); var fSwinging = tG.GetField("swinging", BF);
var mTap = tG.GetMethod("Tap", BF); var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
foreach (var o in new object[] { fGame, fBusy, fPaid, fSwinging, mTap, mPlace, mBlast, mEnd }) if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u307a.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.IO.File.WriteAllText("/tmp/cbm/u307a-save.txt", save0);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want)); };
string[] K = { "wreck", "net", "tnt3" };
System.Func<string> stocks = () => "wreck " + CityBlast.Boosters.Stock("wreck") + " net " + CityBlast.Boosters.Stock("net") + " tnt3 " + CityBlast.Boosters.Stock("tnt3");
System.Func<string> hold = () => { var h = CityBlast.Save.D.pick; return h == null ? "null" : h.keys.Count == 0 ? "empty" : "L" + h.slot + " " + string.Join("+", h.keys.ToArray()); };
System.Action setup = () => { foreach (var k in K) { CityBlast.SaveData.Set(CityBlast.Save.D.bseen, k, 1); CityBlast.SaveData.Set(CityBlast.Save.D.bst, k, 2); }
  CityBlast.Save.D.pick = new CityBlast.PickHold(); CityBlast.Save.Write(); };
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<string, UnityEngine.UI.Button> btn = n => { foreach (var b in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude)) if (b.name == n && b.gameObject.activeInHierarchy && b.interactable) return b; return null; };
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, CityBlast.Member> target = g => { CityBlast.Member best = null; float bd = 1e9f;
  foreach (var b in g.sim.blocks) { if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !g.sim.Standing(b)) continue;
    var s = Camera.main.WorldToScreenPoint(b.P); if (s.z <= 0) continue; float d = Vector2.Distance(new Vector2(s.x, s.y), new Vector2(Screen.width * 0.5f, Screen.height * 0.45f)); if (d < bd) { bd = d; best = b; } }
  return best; };
const int IDX = 26;   // position 27
// case: picks, how to leave
var cases = new List<string[]> {
  new[] { "home",       "wreck,net,tnt3", "2 2 2" },
  new[] { "restart",    "wreck,net,tnt3", "2 2 2" },
  new[] { "backpause",  "wreck,net,tnt3", "2 2 2" },
  new[] { "killed",     "wreck,net,tnt3", "2 2 2" },
  new[] { "blasthome",  "net,tnt3",       "2 1 1" },
  new[] { "swinghome",  "wreck",          "1 2 2" },
  new[] { "blastkilled","wreck,tnt3",     "1 2 1" },
  new[] { "l12card",    "tnt3",           "2 2 1" },
};
int ci = 0, stage = 0; double t0 = 0;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (ci >= cases.Count) {
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true, true); System.IO.File.Delete("/tmp/cbm/u307a-save.txt");
    W((bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all)); W("DONE"); EditorApplication.update -= cb; return; }
  var c = cases[ci]; string how = c[0]; var picks = new List<string>(c[1].Split(','));
  var wantS = c[2].Split(' '); string want = "wreck " + wantS[0] + " net " + wantS[1] + " tnt3 " + wantS[2];
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    setup(); var li = CityBlast.App.I.levels[IDX];
    if (ci == 0) W("level " + (IDX + 1) + " = L" + li.slot + " " + li.name + " hard " + li.hard + " boss " + li.boss);
    W("== " + how + " picks " + c[1]);
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = now(); stage = 1; return; }
  var g = game();
  if (stage == 1) {
    if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I)) { if (now() - t0 > 30) { W("NOLOAD " + how); ci++; stage = 0; } return; }
    mEnd.Invoke(g, null);
    g.PrePaid(picks, how != "l12card");
    var paid = fPaid.GetValue(g) as Dictionary<string, int>; int pc = 0; if (paid != null) foreach (var kv in paid) pc += kv.Value;
    W("paid     " + stocks() + " | hold " + hold() + " | credits " + pc);
    check(how + ": hold after the pick", hold(), how == "l12card" ? "empty" : "L" + g.L.slot + " " + string.Join("+", picks.ToArray()));
    t0 = now(); stage = 2; return; }
  if (stage == 2) {
    if (how == "home") { CityBlast.App.I.GoHome(0, true, true); stage = 9; t0 = now(); return; }
    if (how == "restart") { CityBlast.App.I.PlayLevel(IDX, true, true); stage = 8; t0 = now(); return; }
    if (how == "backpause") { CityBlast.App.I.OnBack(); stage = 3; t0 = now(); return; }
    if (how == "killed") {   // the app dies here: the next launch loads the save and gives back what is held (App.Awake)
      CityBlast.Save.Load(); int n1 = CityBlast.Boosters.RefundPick("relaunch"), n2 = CityBlast.Boosters.RefundPick("relaunch");
      check("killed: refunds at relaunch, then again", n1 + " then " + n2, "3 then 0");
      CityBlast.App.I.GoHome(0, true, true); stage = 9; t0 = now(); return; }
    if (how == "l12card") { CityBlast.App.I.GoHome(0, true, true); stage = 9; t0 = now(); return; }
    if (how == "swinghome") {
      var m = target(g); if (m == null) { W("no target"); ci++; stage = 0; return; }
      var s = Camera.main.WorldToScreenPoint(m.P); mTap.Invoke(g, new object[] { new Vector2(s.x, s.y) });
      stage = 4; t0 = now(); return; }
    // blasthome / blastkilled: one TNT on the solution's first spot, BLAST
    var kvp = g.L.plan[0]; var h = g.sim.blocks[kvp.Key]; var nrm = kvp.Value - h.P; nrm.y = 0;
    mPlace.Invoke(g, new object[] { h, kvp.Value, nrm.sqrMagnitude > 1e-6f ? nrm.normalized : Vector3.forward }); mBlast.Invoke(g, null);
    stage = 4; t0 = now(); return; }
  if (stage == 3) {   // Back opened Pause: its Home button
    var b = btn("home"); if (b == null) { if (now() - t0 > 5) { W("NO PAUSE HOME"); ci++; stage = 0; } return; }
    b.onClick.Invoke(); stage = 9; t0 = now(); return; }
  if (stage == 4) {   // after the BLAST / swing: held picks used up
    if (now() - t0 < 1.0) return;
    check(how + ": hold after the try is spent", hold(), "empty");
    if (how == "blastkilled") { CityBlast.Save.Load(); check("blastkilled: refund at relaunch", "" + CityBlast.Boosters.RefundPick("relaunch"), "0"); }
    if (g != null && (bool)fSwinging.GetValue(g) && now() - t0 < 12) return;
    CityBlast.App.I.GoHome(0, true, true); stage = 9; t0 = now(); return; }
  if (stage == 8) {   // restart: the new try has no credits, the stock is back
    if (g == null || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I)) { if (now() - t0 > 30) { W("NO RESTART"); ci++; stage = 0; } return; }
    var paid = fPaid.GetValue(g) as Dictionary<string, int>; int pc = 0; if (paid != null) foreach (var kv in paid) pc += kv.Value;
    check("restart: credits in the new try", "" + pc, "0");
    CityBlast.App.I.GoHome(0, true, true); stage = 9; t0 = now(); return; }
  if (stage == 9) {
    if (now() - t0 < 0.3) return;
    check(how + ": stock after leaving", stocks(), want);
    check(how + ": hold after leaving", hold(), "empty");
    // Pause > Home goes through Home's own offer check: a card it opened is not this bench's business
    foreach (var n in new[] { "offerModal", "dailyModal", "chestModal" }) { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); }
    ci++; stage = 0; return; }
  } catch (System.Exception e) { W("ERR " + e); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + cases.Count + " cases -> " + outp;
