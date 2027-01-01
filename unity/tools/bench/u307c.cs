// U-307(c) a deep loss (< 50 % shown) goes straight to Try Again: the BODY of an MCP execute_code call (Play mode, after App
// started, Home on screen). Not in Assets. C# 6. Runs frame by frame (EditorApplication.update). Level: position 14 (F013: 17 % on
// L14 was asked for 900 coins), 1,000 coins so Play On 900 is affordable. Each case: start, Game.pct = x, Game.Lose(reason), read
// the texts of the Lose card on the next frame: "Continue?" (the rescue step) or the Try Again step, and whether Play On is there.
// Cases: 17 %, 49.5 % (shows 49), 49.99 % (shows 49), 50 % (shows 50), 70 %, and OOPS at 70 % (never a rescue, as before).
// The real save (PlayerPrefs string + Save.D) is put back at the end. Writes /tmp/cbm/u307c.txt ("DONE" last) + shots u307c-*.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPct = tG.GetField("pct", BF); var mLose = tG.GetMethod("Lose", BF); var mEnd = tG.GetMethod("EndTutor", BF); var fLose = tG.GetField("lose", BF);
foreach (var o in new object[] { fGame, fBusy, fPct, mLose, mEnd, fLose }) if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u307c.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want)); };
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
const int IDX = 13;   // position 14
var pcts = new float[] { 0.17f, 0.495f, 0.4999f, 0.50f, 0.70f, 0.70f };
var reasons = new string[] { null, null, null, null, null, "OOPS!" };
var wants = new string[] { "try", "try", "try", "continue", "continue", "try" };
int ci = 0, stage = 0; double t0 = 0;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (ci >= pcts.Length) {
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true, true); W((bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all)); W("DONE"); EditorApplication.update -= cb; return; }
  string tag = (reasons[ci] != null ? "oops-" : "") + Mathf.RoundToInt(pcts[ci] * 1000f);
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    CityBlast.Save.D.coins = 1000; CityBlast.Save.Write();
    CityBlast.App.I.PlayLevel(IDX, true, true); t0 = now(); stage = 1; return; }
  var g = game();
  if (stage == 1) {
    if (g == null || g.levelIdx != IDX || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I)) { if (now() - t0 > 30) { W("NOLOAD"); ci++; stage = 0; } return; }
    mEnd.Invoke(g, null); fPct.SetValue(g, pcts[ci]); mLose.Invoke(g, new object[] { reasons[ci] }); t0 = now(); stage = 2; return; }
  if (stage == 2) {
    if (now() - t0 < 0.8) return;   // the card's first layout and pop-in
    var lc = fLose.GetValue(g) as CityBlast.Overlays.LoseCard;
    var texts = new List<string>();
    if (lc != null && lc.r != null) foreach (var t in lc.r.GetComponentsInChildren<UnityEngine.UI.Text>(false)) if (!string.IsNullOrEmpty(t.text)) texts.Add(t.text.Replace("\n", " "));
    string joined = string.Join(" | ", texts.ToArray());
    bool cont = joined.Contains("Continue?"), playOn = joined.Contains("Play On"), tryAgain = joined.Contains("Try Again");
    W("== " + tag + " shown " + CityBlast.UI.PctInt(pcts[ci]) + "% coins " + CityBlast.Save.D.coins + " :: " + (joined.Length > 400 ? joined.Substring(0, 400) : joined));
    string got = cont ? "continue" : tryAgain ? "try" : "none";
    check(tag + ": first step", got, wants[ci]);
    if (wants[ci] == "try") check(tag + ": no Play On on it", playOn.ToString(), "False");
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u307c-" + tag + ".png");
    t0 = now(); stage = 3; return; }
  if (stage == 3) { if (now() - t0 < 0.4) return; CityBlast.App.I.GoHome(0, true, true); t0 = now(); stage = 4; return; }
  if (stage == 4) { if (now() - t0 < 0.3) return; ci++; stage = 0; return; }
  } catch (System.Exception e) { W("ERR " + e); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + pcts.Length + " cases -> " + outp;
