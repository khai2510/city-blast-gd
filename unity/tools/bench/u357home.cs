// U-357(4) (tester bản 110, 1/1: Home after the last level read "Streak 2 · +40", with no level left to win): the BODY of an MCP
// execute_code call (Play mode, App started). Not in Assets. C# 6. Each job sets the save's level and a 2-win streak whose next
// chest (at 3) pays 40 (StreakState count 2, step 2, no chest paid), opens Home (App.GoHome, no offer), and after 1.5 s reads the
// streak pill under the Play button (Screens.home > "playStreakPill": its text "t", its coin "ic") and the Play button's line:
//   normal   level = position 20 (a level to play): want "Streak 2 · +40" with the coin (as before)
//   past     level = the number of levels (past the last one: "New Levels Soon"): want "Streak 2", no coin
// The real save (PlayerPrefs string + Save.D) is put back at the end (also on an error). Writes /tmp/cbm/u357home.txt: "ok"/"FAIL"
// lines, "OK n" or "FAIL bad/all", "DONE" last; shots /tmp/cbm/u357home-<job>.png (the after / before pair for the report).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var fHome = typeof(CityBlast.Screens).GetField("home", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
foreach (var o in new object[] { fHome, fBusy }) if (o == null) return "a private member was renamed: read the GetField lines";
string outp = "/tmp/cbm/u357home.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action restore = () => { PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
var jobs = new List<string> { "normal", "past" };
string goal = "Streak 2 · +40";
int k = 0, stage = 0; double t0 = now();
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    restore(); CityBlast.App.I.GoHome(0, true, true);
    W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  string job = jobs[k]; double dt = now() - t0;
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    int nl = CityBlast.App.I.levels.Count;
    CityBlast.Save.D.level = job == "past" ? nl : Mathf.Min(19, nl - 1);
    CityBlast.Save.D.shop.streak = new CityBlast.StreakState { count = 2, step = 2 };
    CityBlast.Save.Write();
    CityBlast.App.I.GoHome(0, false, true); t0 = now(); stage = 1; return; }
  if (stage == 1) {
    if (dt < 1.5) return;
    var home = fHome.GetValue(CityBlast.Screens.I) as RectTransform;
    Transform pill = null;
    if (home != null) foreach (var tr in home.GetComponentsInChildren<Transform>(true)) if (tr.name == "playStreakPill") { pill = tr; break; }
    var txT = pill != null ? pill.Find("t") : null; var icT = pill != null ? pill.Find("ic") : null;
    var tx = txT != null ? txT.GetComponent<UnityEngine.UI.Text>() : null;
    string txt = tx != null ? tx.text : "(no text)";
    bool on = pill != null && pill.gameObject.activeInHierarchy, coin = icT != null && icT.gameObject.activeSelf;
    string play = "";
    if (home != null) foreach (var pt in home.GetComponentsInChildren<UnityEngine.UI.Text>(false)) if (pt.text.StartsWith("Level ") || pt.text == "New Levels Soon") { play = pt.text; break; }
    string got = "level " + CityBlast.Save.D.level + "/" + CityBlast.App.I.levels.Count + " play '" + play + "' pill " + (on ? "on" : "off") + " '" + txt + "' coin " + (coin ? "on" : "off");
    if (job == "past") check("past the last level: 'Streak 2', no goal, no coin", on && txt == "Streak 2" && !coin && play == "New Levels Soon", got);
    else check("a level to play: '" + goal + "' with the coin (as before)", on && txt == goal && coin && play.StartsWith("Level "), got);
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u357home-" + job + ".png");
    t0 = now(); stage = 2; return; }
  if (stage == 2) { if (dt < 0.6) return; k++; stage = 0; return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
