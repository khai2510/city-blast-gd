// U-303 (PREP 316, not run yet): the BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets.
// Jobs in /tmp/cbm/u303-jobs.txt, one per line (default list below when the file is missing):
//   swap:<lv>:<ballStock>        (1) Ball 1 swing -> Chip sky -> Chip wreck -> swing 2: swings shown 2,1,1; ONE use spent; with stock 1
//                                    the chip shows "1" (the swing owed) after swing 1 and a tap re-arms (no Get More card)
//   coins:<lv>:<key>             (2) coins 1000, stock 0 -> Chip(key) opens Get More -> "buy": HUD coin text == Save.D.coins at once
//   aim:<lv>:<h>:<side>          (4b) Game.RetAimH = h, RetAimSide = side; 2 swings, each by Game.Tap at the DEFAULT reticle (retW),
//                                    as a new player who taps "Tap to Swing" at once; score after each swing (6 s settle)
//   dent:<lv>:<h>                (4a) one swing at the default reticle with RetAimH = h (0.4 = the old mid-tower aim): kills,
//                                    lastBallDents (chip bursts on dented parts), score; screenshots 0.25 s / 0.6 s after the tap
// Every job starts the level with PlayLevel(lv-1, true, true) (no pick card), bseen 1 for wreck / sky / net. The real save (PlayerPrefs
// string + Save.D) and the two statics are put back at the end. Writes /tmp/cbm/u303.txt ("DONE" last line), shots /tmp/cbm/u303-*.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tH = typeof(CityBlast.Hud);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fArmed = tG.GetField("armed", BF); var fSw = tG.GetField("ballSwings", BF); var fLeft = tG.GetField("ballLeft", BF);
var fSwinging = tG.GetField("swinging", BF); var fRetW = tG.GetField("retW", BF);
var mTap = tG.GetMethod("Tap", BF); var mEnd = tG.GetMethod("EndTutor", BF); var mChip = tG.GetMethod("Chip", BF, null, new[]{ typeof(string) }, null);
var fBadge = tH.GetField("chipBadge", BF); var fCoinN = tH.GetField("coinN", BF);
string outp = "/tmp/cbm/u303.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
float aimH0 = CityBlast.Game.RetAimH, aimS0 = CityBlast.Game.RetAimSide;
string jf = "/tmp/cbm/u303-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[]{ ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "swap:26:2", "swap:26:1", "swap:45:1", "coins:26:wreck", "coins:20:net",
      "dent:26:0.4", "dent:45:0.4", "aim:9:0.4:0", "aim:9:0.1:0", "aim:9:0.1:0.7", "aim:9:0.1:-0.7",
      "aim:14:0.4:0", "aim:14:0.1:0", "aim:20:0.4:0", "aim:20:0.1:0", "aim:26:0.4:0", "aim:26:0.1:0", "aim:45:0.4:0", "aim:45:0.1:0" };
int k = 0, stage = 0, step = 0; double t0 = 0; string line = "";
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<CityBlast.Game, string> snap = g => {
  var bd = fBadge.GetValue(CityBlast.Hud.I) as System.Collections.IDictionary; var bw = bd != null && bd.Contains("wreck") ? bd["wreck"] as UnityEngine.UI.Text : null;
  return "armed=" + (fArmed.GetValue(g) ?? "null") + " swings=" + fSw.GetValue(g) + " ballLeft=" + fLeft.GetValue(g) + " stock=" + CityBlast.Boosters.Stock("wreck")
    + " chip=\"" + (bw == null ? "-" : bw.text) + "\" getmore=" + (CityBlast.UI.root != null && CityBlast.UI.root.Find("getmore") != null); };
System.Func<CityBlast.Game, bool> idle = g => g.phase == CityBlast.Game.Phase.Plan && !(bool)fSwinging.GetValue(g);
System.Func<CityBlast.Game, Vector2?> retScreen = g => { var o = fRetW.GetValue(g); if (o == null) return null; var s = Camera.main.WorldToScreenPoint((Vector3)o); if (s.z <= 0) return null; return new Vector2(s.x, s.y); };
System.Action<CityBlast.Game> tapRet = g => { var p = retScreen(g); if (p.HasValue) mTap.Invoke(g, new object[]{ p.Value }); };
System.Func<string, UnityEngine.UI.Button> btnIn = n => { var r = CityBlast.UI.root != null ? CityBlast.UI.root.Find("getmore") : null; if (r == null) return null;
  foreach (var b in r.GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == n && b.interactable) return b; return null; };
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; step = 0; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    CityBlast.Game.RetAimH = aimH0; CityBlast.Game.RetAimSide = aimS0;
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0]; int lv = int.Parse(pr[1]);
  if (stage == 0) {
    foreach (var bk in new[]{ "wreck", "sky", "net" }) CityBlast.SaveData.Set(CityBlast.Save.D.bseen, bk, 1);
    if (kind == "swap") { CityBlast.SaveData.Set(CityBlast.Save.D.bst, "wreck", int.Parse(pr[2])); CityBlast.SaveData.Set(CityBlast.Save.D.bst, "sky", 1); }
    if (kind == "coins") { CityBlast.SaveData.Set(CityBlast.Save.D.bst, pr[2], 0); CityBlast.Save.D.coins = 1000; }
    if (kind == "aim" || kind == "dent") {
      CityBlast.SaveData.Set(CityBlast.Save.D.bst, "wreck", 2);
      CityBlast.Game.RetAimH = float.Parse(pr[2], inv); CityBlast.Game.RetAimSide = kind == "aim" ? float.Parse(pr[3], inv) : 0f; }
    CityBlast.Save.Write();
    CityBlast.App.I.PlayLevel(lv - 1, true, true); t0 = now(); stage = 1; line = "== " + jobs[k]; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv - 1 || g.sim == null) { if (now() - t0 > 40) { line += " NOLOAD"; next(); } return; }
  if (stage == 1) { if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 2.5) { if (now() - t0 > 40) { line += " NOPLAN"; next(); } return; }
    if (mEnd != null) mEnd.Invoke(g, null); stage = 2; step = 0; t0 = now(); line += " | plan " + snap(g) + " coins " + CityBlast.Save.D.coins; return; }
  if (kind == "swap") {
    // build 01/01: after swing 2 the level may end (a big fall, OOPS / win): wait only for the swing, not for Plan
    bool ready = step == 5 ? !(bool)fSwinging.GetValue(g) : idle(g);
    if (!ready) { if (now() - t0 > 30) { line += " TIMEOUT phase " + g.phase; next(); } return; }
    if (now() - t0 < 0.5) return;
    if (step == 0) { mChip.Invoke(g, new object[]{ "wreck" }); line += " | chip wreck: " + snap(g); }
    else if (step == 1) { tapRet(g); line += " | swing1"; }
    else if (step == 2) { line += " | after swing1: " + snap(g); mChip.Invoke(g, new object[]{ "sky" }); line += " | chip sky: " + snap(g); }
    else if (step == 3) { mChip.Invoke(g, new object[]{ "wreck" }); line += " | chip wreck again: " + snap(g) + " (want swings=1, no getmore)"; ScreenCapture.CaptureScreenshot("/tmp/cbm/u303-" + jobs[k].Replace(':', '_') + "-rearm.png"); }
    else if (step == 4) { tapRet(g); line += " | swing2"; }
    else { int want = int.Parse(pr[2]) - 1; line += " | after swing2: " + snap(g) + " -> " + (CityBlast.Boosters.Stock("wreck") == want ? "OK one use spent" : "FAIL stock " + CityBlast.Boosters.Stock("wreck") + " want " + want); next(); return; }
    step++; t0 = now(); return; }
  if (kind == "coins") {
    if (now() - t0 < 0.5) return;
    // build 01/01: the Editor's mock rewarded ad made the empty chip open the ad ("▶+1"), not Get More: mark it used this try
    if (step == 0) { g.MarkRvBoosterUsed(); mChip.Invoke(g, new object[]{ pr[2] }); step = 1; t0 = now(); return; }
    if (step == 1) { var b = btnIn("buy"); if (b == null) { if (now() - t0 > 5) { line += " NO GETMORE"; next(); } return; }
      b.onClick.Invoke(); var ct = fCoinN.GetValue(CityBlast.Hud.I) as UnityEngine.UI.Text;
      line += " | bought: save " + CityBlast.Save.D.coins + " hud \"" + (ct == null ? "-" : ct.text) + "\" -> " + (ct != null && ct.text == CityBlast.Save.D.coins.ToString("N0") ? "OK" : "FAIL") + " stock " + CityBlast.Boosters.Stock(pr[2]);
      ScreenCapture.CaptureScreenshot("/tmp/cbm/u303-" + jobs[k].Replace(':', '_') + ".png"); next(); return; }
    return; }
  // aim / dent: swing at the default reticle
  if (step == 0) { if (!idle(g) || now() - t0 < 0.5) return; mChip.Invoke(g, new object[]{ "wreck" }); step = 1; t0 = now(); return; }
  // build 01/01: swing 2 waits until swing 1's fall is over (Plan again, reticle back), up to 25 s; it gave up after 3 s
  if (step == 1 || step == 4) { if (now() - t0 < 0.3) return; var p = idle(g) ? retScreen(g) : null; if (!p.HasValue) { if (now() - t0 > (step == 4 ? 25 : 3)) { line += " NO RETICLE phase " + g.phase; next(); } return; }
    var rw = (Vector3)fRetW.GetValue(g);
    line += " | aim" + (step == 1 ? 1 : 2) + " y " + rw.y.ToString("0.0", inv) + " @ " + (p.Value.x / Camera.main.pixelWidth).ToString("0.00", inv) + "," + (p.Value.y / Camera.main.pixelHeight).ToString("0.00", inv);
    if (step == 1) ScreenCapture.CaptureScreenshot("/tmp/cbm/u303-" + jobs[k].Replace(':', '_') + "-aim.png");
    tapRet(g); step++; t0 = now(); return; }
  if (step == 2) { if (now() - t0 < 0.25) return; if (kind == "dent") ScreenCapture.CaptureScreenshot("/tmp/cbm/u303-" + jobs[k].Replace(':', '_') + "-hit025.png"); step = 3; return; }
  if (step == 3) {
    if (kind == "dent" && now() - t0 > 0.6 && now() - t0 < 0.7) ScreenCapture.CaptureScreenshot("/tmp/cbm/u303-" + jobs[k].Replace(':', '_') + "-hit060.png");
    if (now() - t0 < 6.0) return;
    line += " kills " + g.lastBallKills + " dents " + g.lastBallDents + " e " + g.lastBallEnergy.ToString("0.00", inv) + " score " + (g.sim.Score() * 100f).ToString("0.0", inv);
    if (kind == "dent" || g.phase == CityBlast.Game.Phase.Done || (string)fArmed.GetValue(g) != "wreck") { line += " phase " + g.phase; next(); return; }
    step = 4; t0 = now(); return; }
  if (step == 5) { if (now() - t0 < 6.0) return;
    line += " kills " + g.lastBallKills + " dents " + g.lastBallDents + " score " + (g.sim.Score() * 100f).ToString("0.0", inv) + " phase " + g.phase; next(); return; }
  } catch (System.Exception e) { W("ERR " + jobs[k] + " " + e); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " -> " + outp;
