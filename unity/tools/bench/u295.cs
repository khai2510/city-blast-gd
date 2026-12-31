// U-295 (L2: one lesson at a time): the BODY of an MCP execute_code call (Play mode, App started, Home on screen).
// Set the Game view size first (1080x1920, then again at 1320x2868). Tutorial marks t2l2/rotate/t2dbl removed, then:
//  job "wait": L2, no touch: every frame log changes of [moment up, swipe count, "Tap to place TNT" line on, tutor up,
//              BLAST sprite + colour]; at 0.5 / 3 / 5.5 / 7 s a line with the hand's lowest edge and the dock top in pt
//              (want gap >= 24) and a screenshot. Want: line OFF while "Swipe to Turn" is up; after the 6 s timeout the
//              TNT hand (tutor) comes; BLAST stays "ui-btn-red-dim" with colour white (no gold/olive) until 2 TNT are in.
//  job "turn": L2 again (marks removed), at 2 s call Game.Turned() (what a real quarter-turn drag calls) -> log the same.
//  job "L3":   L3 (rotate removed, t2dbl kept done) -> "Swipe to Turn" reminder up: line OFF; after 10 s / leaving: line back ON.
// Save put back at the end. Writes /tmp/cbm/u295.txt ("DONE" last line), shots /tmp/cbm/u295-<W>-*.png.
Application.runInBackground = true;
var F = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static;
var tG = typeof(CityBlast.Game); var tH = typeof(CityBlast.Hud); var tM = typeof(CityBlast.Moment);
var fGame = typeof(CityBlast.App).GetField("game", F);
var fTutor = tG.GetField("tutor", F); var fMoment = tG.GetField("moment", F); var mTurned = tG.GetMethod("Turned", F);
var fHintR = tH.GetField("placeHintR", F); var fDock = tH.GetField("dockR", F); var fBImg = tH.GetField("blastImg", F); var fBR = tH.GetField("blastR", F);
var fHand = tM.GetField("hand", F); var fSwCnt = tM.GetField("activeSwipeCount", F);
string outp = "/tmp/cbm/u295.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.AppendAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> Wr = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<double> now = () => EditorApplication.timeSinceStartup;
string tag = Screen.width + "x" + Screen.height;
System.Action<string> shot = n => ScreenCapture.CaptureScreenshot("/tmp/cbm/u295-" + Screen.width + "-" + n + ".png");
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
// pt above the bottom of UI.root for a RectTransform's lowest / highest corner
System.Func<RectTransform, bool, float> edge = (r, low) => { var c = new Vector3[4]; r.GetWorldCorners(c); var root = CityBlast.UI.root; float best = low ? 1e9f : -1e9f;
  foreach (var w in c) { var p = root.InverseTransformPoint(w); float y = p.y + root.rect.height * root.pivot.y; best = low ? Mathf.Min(best, y) : Mathf.Max(best, y); } return best; };
System.Func<CityBlast.Game, string> state = g => {
  var hr = fHintR.GetValue(CityBlast.Hud.I) as RectTransform; var bi = fBImg.GetValue(CityBlast.Hud.I) as UnityEngine.UI.Image; var br = fBR.GetValue(CityBlast.Hud.I) as RectTransform;
  var mo = fMoment.GetValue(g) as CityBlast.Moment;
  return "moment=" + (mo != null) + " swipeCnt=" + fSwCnt.GetValue(null) + " placeHint=" + (hr != null && hr.gameObject.activeInHierarchy)
    + " tutor=" + (fTutor.GetValue(g) != null) + " blast=" + (br != null && br.gameObject.activeInHierarchy ? (bi != null && bi.sprite != null ? bi.sprite.name : "-") + " col " + (bi != null ? ColorUtility.ToHtmlStringRGB(bi.color) : "-") : "off"); };
System.Func<CityBlast.Game, string> geo = g => {
  var mo = fMoment.GetValue(g) as CityBlast.Moment; var dock = fDock.GetValue(CityBlast.Hud.I) as RectTransform; float dockTop = dock != null ? edge(dock, false) : -1f;
  if (mo == null) return "dockTop " + dockTop.ToString("0.0") + " (no moment)";
  var h = fHand.GetValue(mo) as RectTransform; if (h == null) return "dockTop " + dockTop.ToString("0.0") + " (moment, no hand)";
  float lo = edge(h, true); return "handLow " + lo.ToString("0.0") + " dockTop " + dockTop.ToString("0.0") + " gap " + (lo - dockTop).ToString("0.0") + " pt (want >= 24)"; };
System.Action<bool> fresh = l3 => {
  CityBlast.Save.D.intro.RemoveAll(m => m.id == "rotate" || (!l3 && (m.id == "t2l2" || m.id == "t2dbl")));
  if (l3) CityBlast.Save.D.Intro("t2dbl").f = 1;   // L3: only the swipe reminder (the double-tap lesson would end it at the first TNT)
  if (CityBlast.Save.D.level < 3) CityBlast.Save.D.level = 3; CityBlast.Save.Write(); };
var jobs = new List<string> { "wait", "turn", "L3" };
int k = 0, stage = 0; double t0 = now(); string last = ""; var marks = new List<double> { 0.5, 3.0, 5.5, 7.0, 11.0 }; int mi = 0; bool turned = false;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true); Wr("DONE " + tag); EditorApplication.update -= cb; return; }
  string job = jobs[k]; int idx = job == "L3" ? 2 : 1; double dt = now() - t0;
  if (stage == 0) { if (dt < 1.0) return; fresh(job == "L3"); CityBlast.App.I.PlayLevel(idx); Wr("== " + tag + " job " + job + " (L" + (idx + 1) + ")"); stage = 1; t0 = now(); last = ""; mi = 0; turned = false; return; }
  var g = game();
  if (stage == 1) { if (g == null || g.levelIdx != idx || g.sim == null || g.phase != CityBlast.Game.Phase.Plan) { if (dt > 30) { Wr("NOLOAD"); k++; stage = 0; t0 = now(); } return; }
    stage = 2; t0 = now(); return; }
  if (stage == 2) {
    var s = state(g); if (s != last) { Wr("  t " + dt.ToString("0.00") + " " + s); last = s; }
    if (job == "turn" && !turned && dt >= 2.0) { turned = true; mTurned.Invoke(g, null); Wr("  t " + dt.ToString("0.00") + " Turned()"); }
    if (mi < marks.Count && dt >= marks[mi]) { Wr("  @" + marks[mi] + " s " + geo(g)); shot(job + "-" + marks[mi].ToString("0.0")); mi++; }
    if (mi >= marks.Count) { k++; stage = 0; t0 = now(); }
    return; }
  } catch (System.Exception e) { Wr("ERR " + e); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs at " + tag + " -> " + outp;
