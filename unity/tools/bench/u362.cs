// U-362 (Khai 02/01/2027: "Có hình bàn tay khi mà chọn booster trước khi chơi, không cần cái yếu tố đó"): the BODY of an MCP
// execute_code call (Play mode, App started, Home on screen). Not in Assets. C# 6. The pre-level booster pick with every booster
// opened (bseen), >= 2 in stock and never taught (every "pre_<key>" mark taken out: the old code put its hand on the first such
// tile), lives off. Cases: "hard" and "boss" = the first Hard / Boss level from position 20 on, opened as the game does (Play:
// App.PreWants, Hard / Boss only); "normal" = the first Thường level from 20 on, by a direct Overlays.PreLevel (the game never
// opens it there; QUEUE asks for it). For each: no "hand" object and no "ic-hand" picture under "prelevel"; the tiles' rects
// (slot anchoredPosition / size, screen rect) printed to hold against the shots before (unity/mac-shots/uxtour/04-before-hard.jpg,
// 05-before-boss.jpg: the same layout code, the hand was drawn over it); shot /tmp/cbm/u362-<case>-<w>x<h>.png; tap the first tile
// (check on), again (check off), again (on), then Play: hard / boss = the level starts and that booster's stock is 1 less (held
// for the level), normal = onPlay gets [that key]. Jobs (/tmp/cbm/u362-jobs.txt overrides): size:<w>x<h> / hard / boss / normal.
// The real save (PlayerPrefs string + Save.D) and LivesConfig.On are put back at the end (also on an error). Writes
// /tmp/cbm/u362.txt: "ok" / "FAIL" lines, "OK n" or "FAIL bad/all", "DONE" last.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
if (fGame == null || fBusy == null) return "a private member was renamed: read the GetField lines";
var gvEa = typeof(Editor).Assembly; var gvT = gvEa.GetType("UnityEditor.GameView"); var gvTS = gvEa.GetType("UnityEditor.GameViewSizes"); var gvTZ = gvEa.GetType("UnityEditor.GameViewSize"); var gvTT = gvEa.GetType("UnityEditor.GameViewSizeType");
System.Func<int, int, string> gvSet = (gw, gh) => {
  var sizes = typeof(ScriptableSingleton<>).MakeGenericType(gvTS).GetProperty("instance").GetValue(null, null);
  var grp = gvTS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), at = -1;
  for (int i = 0; i < cnt && at < 0; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)gvTZ.GetProperty("width").GetValue(z, null) == gw && (int)gvTZ.GetProperty("height").GetValue(z, null) == gh) at = i; }
  if (at < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new object[] { System.Activator.CreateInstance(gvTZ, new object[] { System.Enum.Parse(gvTT, "FixedResolution"), gw, gh, "iPhone " + gw + "x" + gh }) }); at = cnt; }
  var gv = EditorWindow.GetWindow(gvT); gvT.GetProperty("selectedSizeIndex", BF).SetValue(gv, at, null); return "size " + gw + "x" + gh + " (index " + at + ")"; };
string outp = "/tmp/cbm/u362.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F1 = v => v.ToString("0.0", inv);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<bool> busy = () => (bool)fBusy.GetValue(CityBlast.App.I);
System.Func<Transform> pre = () => CityBlast.UI.root != null ? CityBlast.UI.root.Find("prelevel") : null;
System.Func<Transform, string, UnityEngine.UI.Button> btn = (t, n) => { if (t == null) return null; foreach (var b in t.GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name == n) return b; return null; };
System.Func<Transform, string, Transform> find = (t, n) => { if (t == null) return null; foreach (var c in t.GetComponentsInChildren<Transform>(true)) if (c.name == n) return c; return null; };
// every hand under the card: an object named "hand" or any Image showing "ic-hand"
System.Func<Transform, string> hands = t => { var s = "";
  foreach (var c in t.GetComponentsInChildren<Transform>(true)) if (c.name == "hand") s += (s == "" ? "" : ", ") + "object " + c.name;
  foreach (var im in t.GetComponentsInChildren<UnityEngine.UI.Image>(true)) if (im.sprite != null && im.sprite.name == "ic-hand") s += (s == "" ? "" : ", ") + "picture on " + im.name;
  return s; };
System.Func<RectTransform, string> scr = rt => { var c = new Vector3[4]; rt.GetWorldCorners(c); return "(" + F1(c[0].x) + ", " + F1(c[0].y) + ")-(" + F1(c[2].x) + ", " + F1(c[2].y) + ")"; };
System.Action restore = () => { CityBlast.LivesConfig.On = livesOn0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
// the levels: the first Hard / Boss / Thường from position 20 on
int iHard = -1, iBoss = -1, iNorm = -1; var lv = CityBlast.App.I.levels;
for (int i = 19; i < lv.Count; i++) { var li = lv[i]; if (li.boss) { if (iBoss < 0) iBoss = i; } else if (li.hard) { if (iHard < 0) iHard = i; } else if (iNorm < 0) iNorm = i; }
W("levels: hard = position " + (iHard + 1) + ", boss = position " + (iBoss + 1) + ", normal = position " + (iNorm + 1) + " (of " + lv.Count + ")");
string jf = "/tmp/cbm/u362-jobs.txt";
var jobs = new List<string>((System.IO.File.Exists(jf) ? System.IO.File.ReadAllText(jf) : "size:1320x2868 hard boss normal size:1080x1920 hard boss normal")
  .Split(new[] { ' ', '\n', '\r', '\t' }, System.StringSplitOptions.RemoveEmptyEntries));
int k = 0, stage = 0, idx = -1, st0 = 0; double t0 = 0, tJob = 0; string key = null; List<string> picksN = null; bool closedN = false;
System.Action next = () => { k++; stage = 0; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { restore(); if (!busy()) CityBlast.App.I.GoHome(0, true, true); W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], nm = jobs[k];
  double dt = now() - t0;
  if (kind == "size") {
    if (stage == 0) { var wh = pr[1].Split('x'); W("-- " + gvSet(int.Parse(wh[0]), int.Parse(wh[1]))); t0 = now(); stage = 1; return; }
    if (dt >= 1.0) next(); return; }
  if (stage > 0 && now() - tJob > 60) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage); if (pre() != null) { var cx = btn(pre(), "closeX"); if (cx != null) cx.onClick.Invoke(); } stage = 9; t0 = now(); return; }
  // 0: home, the save made up, the card opened
  if (stage == 0) {
    if (busy()) return;
    idx = kind == "hard" ? iHard : kind == "boss" ? iBoss : kind == "normal" ? iNorm : -2;
    if (idx == -2) { check(nm + ": a known job", false, "unknown"); next(); return; }
    if (idx < 0) { W("-- " + nm + ": no such level from position 20 on, skipped"); next(); return; }
    var d = CityBlast.Save.D; d.level = Mathf.Max(d.level, idx);
    foreach (var b in CityBlast.Boosters.Pick) { CityBlast.SaveData.Set(d.bseen, b.key, 1); if (CityBlast.Boosters.Stock(b.key) < 2) CityBlast.Boosters.Add(b.key, 2 - CityBlast.Boosters.Stock(b.key)); }
    d.intro.RemoveAll(m => m.id != null && m.id.StartsWith("pre_"));
    CityBlast.Save.Write();
    key = null; st0 = 0; picksN = null; closedN = false;
    if (kind == "normal") CityBlast.App.I.StartCoroutine(CityBlast.Overlays.PreLevel(idx + 1, false, p => picksN = p, () => closedN = true, true));
    else CityBlast.App.I.PlayLevel(idx);
    t0 = tJob = now(); stage = 1; return; }
  var card = pre();
  // 1: the card up (+0.8 s: its pop-in over): no hand, the tiles, a shot
  if (stage == 1) {
    if (card == null || dt < 0.8) { if (dt > 8) { check(nm + ": the pick card comes up", false, "no \"prelevel\" (PreWants false? position " + (idx + 1) + ")"); stage = 9; t0 = now(); } return; }
    var li = lv[idx];
    // the booster to pick: the first tile on this card that is open and in stock (no Net tile without a blue building)
    foreach (var b in CityBlast.Boosters.Pick) if (key == null && btn(card, "t-" + b.key) != null && CityBlast.Boosters.Unlocked(b.key) && CityBlast.Boosters.Stock(b.key) > 0) key = b.key;
    st0 = key != null ? CityBlast.Boosters.Stock(key) : 0;
    W("== " + nm + " @ position " + (idx + 1) + " = L" + li.slot + " " + li.name + " (hard " + li.hard + ", boss " + li.boss + ") | screen " + Screen.width + "x" + Screen.height + " | first booster " + key + " x" + st0);
    string h = hands(card);
    check(nm + ": no teach hand on the pick card (every booster untaught)", h == "", h == "" ? "none" : h);
    foreach (var b in CityBlast.Boosters.Pick) {
      var s = find(card, "s-" + b.key) as RectTransform;
      W("   tile " + b.key + ": " + (s == null ? "none (no Net tile without a blue building)" : "slot at (" + F1(s.anchoredPosition.x) + ", " + F1(s.anchoredPosition.y) + ") size " + F1(s.sizeDelta.x) + " x " + F1(s.sizeDelta.y) + ", screen " + scr(s))); }
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u362-" + kind + "-" + Screen.width + "x" + Screen.height + ".png");
    if (key == null) { check(nm + ": a booster to pick", false, "none unlocked with stock"); stage = 9; t0 = now(); return; }
    var tb = btn(card, "t-" + key); if (tb == null) { check(nm + ": tile t-" + key, false, "missing"); stage = 9; t0 = now(); return; }
    tb.onClick.Invoke(); t0 = now(); stage = 2; return; }
  // 2 / 3 / 4: on, off, on again (the row is built anew on each tap)
  if (stage >= 2 && stage <= 4) {
    if (dt < 0.35) return;
    bool on = find(btn(card, "t-" + key) != null ? btn(card, "t-" + key).transform : null, "selCheck") != null;
    bool want = stage != 3;
    check(nm + ": tap " + (stage - 1) + " on " + key + " -> " + (want ? "picked (check)" : "not picked"), on == want, on ? "check shown" : "no check");
    if (stage == 4) { var pb = btn(card, "play"); if (pb == null) { check(nm + ": Play", false, "no play button"); stage = 9; t0 = now(); return; } pb.onClick.Invoke(); t0 = now(); stage = 5; return; }
    var tb = btn(card, "t-" + key); if (tb != null) tb.onClick.Invoke();
    t0 = now(); stage++; return; }
  // 5: Play: normal = onPlay got [key]; hard / boss = the level started, key held for it
  if (stage == 5) {
    if (kind == "normal") {
      if (picksN == null && !closedN && dt < 5) return;
      check(nm + ": Play gives the pick", picksN != null && picksN.Count == 1 && picksN[0] == key, picksN == null ? (closedN ? "closed" : "nothing") : string.Join(",", picksN.ToArray()));
      stage = 9; t0 = now(); return; }
    var g = game();
    if ((g == null || g.levelIdx != idx || busy() || card != null) && dt < 12) return;
    int st1 = CityBlast.Boosters.Stock(key);
    check(nm + ": Play starts the level with " + key + " held", g != null && g.levelIdx == idx && card == null && st1 == st0 - 1, "level " + (g != null ? g.levelIdx + 1 : -1) + " | card " + (card != null ? "still up" : "gone") + " | " + key + " " + st0 + " -> " + st1);
    stage = 9; t0 = now(); return; }
  // 9: back home for the next case
  if (stage == 9) {
    if (dt < 0.3) return;
    if (pre() != null) { var cx = btn(pre(), "closeX"); if (cx != null) cx.onClick.Invoke(); t0 = now(); return; }
    if (busy()) return;
    var g = game(); if (g != null) CityBlast.App.I.GoHome(0, true, true);
    stage = 10; t0 = now(); return; }
  if (stage == 10) { if (dt < 1.5 || busy()) return; next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
