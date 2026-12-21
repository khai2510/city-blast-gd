// U-172: the BODY of an execute_code call, started in EDIT mode (enters and leaves Play, swaps the save out and back). Part 1 = the lose cards
// (short + OOPS) of L19-L30: tip text, lines, overlap, plus the 4 opening views of L28. Result /tmp/cbm/u172.txt, pictures /tmp/cbm/u172/.
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/u172/", log = "/tmp/cbm/u172.txt", bak = "/tmp/cbm/uxtour-save.txt";
if (System.IO.File.Exists(bak)) return "a tour died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
const int W = 1320, H = 2868, TOP = 186, BOT = 102;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
System.IO.Directory.CreateDirectory(dir); foreach (var f in System.IO.Directory.GetFiles(dir)) System.IO.File.Delete(f);
System.IO.File.WriteAllText(log, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); int q0 = QualitySettings.GetQualityLevel(); bool bg0 = Application.runInBackground;

// Game view -> 1320 x 2868
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType(); int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == W && (int)tS.GetProperty("height").GetValue(z, null) == H) { gi = i; break; } }
if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { Activator.CreateInstance(tS, new object[] { Enum.Parse(tT, "FixedResolution"), W, H, "iPhone 1320x2868" }) }); gi = cnt; }
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", F); int gi0 = (int)pSel.GetValue(gv, null);

// ---- helpers (Play)
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F); var fBusy = typeof(CityBlast.App).GetField("busy", F);
Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
Action<string, object[]> call = (m, a) => tG.GetMethod(m, F).Invoke(game(), a);
Action<string, object> put = (f, v) => tG.GetField(f, F).SetValue(game(), v);
Func<string, bool> up = n => CityBlast.UI.root != null && CityBlast.UI.root.Find(n) != null;
Action<string, string> click = (screen, btn) => { foreach (var b in CityBlast.UI.root.Find(screen).GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name == btn) { b.onClick.Invoke(); return; } throw new Exception("no button " + btn + " on " + screen); };
Action<string> drop = n => { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); };
// a save: next level index, coins, stock of each opened booster, opened boosters; every lesson done except `lesson`
Func<int, int, int, string, string, CityBlast.SaveData> mk = (lv, coins, n, keys, lesson) => {
  var d = new CityBlast.SaveData(); d.level = lv; d.coins = coins; d.tutv = CityBlast.Save.TUT_V;
  foreach (var k in keys.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { CityBlast.SaveData.Set(d.bseen, k, 1); CityBlast.SaveData.Set(d.bst, k, n); }
  foreach (var it in CityBlast.Intros.All) if (it.id != lesson) { var m = d.Intro(it.id); m.c = m.f = 1; }
  foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  return d; };
Action<CityBlast.SaveData> use = d => { CityBlast.Save.D = d; CityBlast.Save.Write(); };
Action<int> level = n => CityBlast.App.I.PlayLevel(n - 1, true, true);
Action<int, bool> place = (max, stack) => {   // the level's own spots, in order; stack: go round again until the stock is empty
  var g = game(); int c = g.L.plan.Count, done = 0; var fs = tG.GetField("stock", F);
  for (int i = 0; i < (stack ? 200 : c) && done < max && (int)fs.GetValue(g) > 0; i++) { var kv = g.L.plan[i % c]; var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0;
    if ((bool)tG.GetMethod("Place", F).Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) done++; } };
Action<string> boost = key => { call("Chip", new object[] { key }); var g = game(); var kv = g.L.plan[0]; call("UseBoosterAt", new object[] { g.sim.blocks[kv.Key], kv.Value, (Vector2)Camera.main.WorldToScreenPoint(kv.Value) }); };
Action<string, float, int> lose = (why, p, coins) => { drop("lose"); CityBlast.Save.D.coins = coins; CityBlast.Hud.I.Coins(coins, true); put("pct", p); put("rescued", false); call("Lose", new object[] { why }); };
Func<bool> plan = () => game() != null && game().phase == CityBlast.Game.Phase.Plan;
Func<bool> idle = () => !(bool)fBusy.GetValue(CityBlast.App.I);


var tH = typeof(CityBlast.Hud); var tC = tG.GetNestedType("Charge", F);
Func<object, string, object> get = (c, f) => tC.GetField(f, F).GetValue(c);
Action<string> say = s => System.IO.File.AppendAllText(log, s + "\n");
Func<string> hint = () => { var r = (RectTransform)tH.GetField("placeHintR", F).GetValue(CityBlast.Hud.I); var t = (UnityEngine.UI.Text)tH.GetField("placeHintT", F).GetValue(CityBlast.Hud.I);
  var bg = (UnityEngine.UI.Image)typeof(CityBlast.UI).GetField("toastBg", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public).GetValue(null); var tt = (UnityEngine.UI.Text)typeof(CityBlast.UI).GetField("toastT", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public).GetValue(null);
  return "dock=" + (r.gameObject.activeInHierarchy ? "'" + t.text + "'" : "-") + " toast=" + (bg != null && bg.gameObject.activeInHierarchy ? "'" + tt.text + "'" : "-"); };
Func<int[]> tags = () => { int sum = 0, un = 0, big = 0, on = 0, lab = 0; foreach (var c in (System.Collections.IEnumerable)tG.GetField("charges", F).GetValue(game())) { if ((bool)get(c, "fired")) continue; var go = (GameObject)get(c, "go"); if (go == null || !go.activeSelf) continue; un++;
    if (!((Transform)get(c, "art")).gameObject.activeSelf) continue; int n = (int)get(c, "n"); sum += n; if (n > 1) big += n; }
  var R = (List<RectTransform>)tH.GetField("tntTags", F).GetValue(CityBlast.Hud.I); var X1 = (List<UnityEngine.UI.Text>)tH.GetField("tntTagT", F).GetValue(CityBlast.Hud.I);
  for (int i = 0; i < R.Count; i++) if (R[i] != null && R[i].gameObject.activeInHierarchy) { on++; lab += int.Parse(X1[i].text.Substring(1)); }
  return new[] { un, sum, big, lab, on }; };
Func<string> near = () => { var q = new List<Vector2>(); foreach (var c in (System.Collections.IEnumerable)tG.GetField("charges", F).GetValue(game())) if (!(bool)get(c, "fired") && ((Transform)get(c, "art")).gameObject.activeSelf) q.Add((Vector2)get(c, "scr"));
  float d = 1e9f; for (int i = 0; i < q.Count; i++) for (int j = i + 1; j < q.Count; j++) d = Mathf.Min(d, Vector2.Distance(q[i], q[j]) / CityBlast.UI.Scale); return q.Count + " pictures, closest pair " + d.ToString("0.0") + " pt" + (d >= 23.9f ? " OK" : " WRONG"); };
Func<string> tagS = () => { var a = tags(); return a[0] + " TNT, pictures add up to " + a[1] + ", groups " + a[2] + ", labels " + a[3] + " in " + a[4] + (a[0] == a[1] && a[2] == a[3] ? " OK" : " WRONG"); };
Func<float> score = () => game().sim.Score() * 100f;
Vector2 aim = Vector2.zero;
Action aimMid = () => { var g = game(); var cam = Camera.main; var pk = tG.GetMethod("PickAt", F); float best = 1e9f;   // what a player taps: the middle of the building on screen, about a third up
  float want = 0f; foreach (var m in g.sim.blocks) if (!m.anchor && !m.keep && !m.prop) want = Mathf.Max(want, m.P.y); want *= 0.33f; string on = "?"; float hy = 0;
  for (int y = 30; y < 75; y++) for (int x = 44; x <= 56; x += 2) { var s = new Vector2(W * x / 100f, H * y / 100f); var a = new object[] { s, null, null, null }; if (!(bool)pk.Invoke(g, a)) continue; var m = (CityBlast.Member)a[1]; if (m.keep || m.anchor || m.prop) continue;
    var p = (Vector3)a[2]; float d = Mathf.Abs(p.y - want) + Mathf.Abs(x - 50) * 0.1f; if (d < best) { best = d; aim = s; on = m.d.bid + "/" + m.d.key; hy = p.y; } }
  say("  aim " + (aim.x / W).ToString("0.00") + "," + (aim.y / H).ToString("0.00") + " on " + on + " at " + hy.ToString("0.0") + " m"); };
bool watch = false; int wF = 0, wBad = 0, wLast = -1; string wTr = "", wPrev = "", wErr = ""; Action wReset = () => { watch = true; wF = wBad = 0; wTr = wPrev = wErr = ""; };
Action tapAim = () => call("Tap", new object[] { aim });

var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>();
Action<Action, Func<bool>, float, string> S = (a, c, t, n) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); };
var mSeen = tG.GetMethod("SeenAt", F);
Action<string> card = tag => { var r = CityBlast.UI.root.Find("lose"); UnityEngine.UI.Text tp = null, net = null; bool retry = false;
  foreach (var t in r.GetComponentsInChildren<UnityEngine.UI.Text>()) { if (t.name == "tip") tp = t; if (t.text.StartsWith("Use Safety Net")) net = t; if (t.text == "TRY AGAIN") retry = true; }
  Func<string, Rect?> rc = n => { foreach (var q in r.GetComponentsInChildren<RectTransform>()) if (q.name == n) { var v = new Vector3[4]; q.GetWorldCorners(v); return new Rect(v[0].x, v[0].y, v[2].x - v[0].x, v[2].y - v[0].y); } return null; };
  var a = rc("tipBox"); var b = rc("oopsNetRow"); var c = rc("boosterStrip"); var e = rc("retryWrap"); bool clash = false; var L4 = new[] { a, b, c, e };
  for (int x = 0; x < 4; x++) for (int y = x + 1; y < 4; y++) if (L4[x] != null && L4[y] != null) { var p = L4[x].Value; var q = L4[y].Value; if (Mathf.Min(p.yMax, q.yMax) - Mathf.Max(p.yMin, q.yMin) > 1f) clash = true; }
  say(tag + " tip=" + (tp == null ? "NONE" : "'" + tp.text + "' lines " + tp.cachedTextGenerator.lineCount) + " net=" + (net == null ? "-" : "'" + net.text + "'") + " retry=" + retry + " overlap=" + clash); };
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, null);
//CARDS
foreach (var lv in new[] { 19, 20, 22, 26, 28, 30 }) { var l1 = lv;
  S(() => { drop("offerModal"); drop("lose"); use(mk(l1 - 1, 1240, 2, "wreck net", null)); level(l1); }, plan, 1.0f, null);
  S(() => lose(null, 0.6f, 1240), () => up("lose"), 0.9f, null);
  S(() => { UnityEngine.UI.Button x = null; foreach (var b in CityBlast.UI.root.Find("lose").GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name.ToLower().Contains("close") || b.name == "x") x = b; if (x != null) x.onClick.Invoke(); }, null, 0.9f, "s-L" + l1);
  S(() => card("L" + l1 + " short:"), null, 0f, null);
  if (l1 == 19 || l1 == 26 || l1 == 30) {
    S(() => { lose("OOPS!", 0.6f, 1240); }, () => up("lose"), 1.0f, null);
    S(() => { UnityEngine.UI.Button x = null; foreach (var b in CityBlast.UI.root.Find("lose").GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name.ToLower().Contains("close") || b.name == "x") x = b; if (x != null) x.onClick.Invoke(); }, null, 0.9f, "o-L" + l1);
    S(() => card("L" + l1 + " OOPS:"), null, 0f, null); } }
//END
// L28: what a player who follows the tip sees and can tap in the 4 views
S(() => { drop("lose"); use(mk(27, 1240, 0, "", null)); level(28); }, plan, 1.8f, "v0");
Action scan = () => { var g = game(); tG.GetMethod("CollectSeen", F).Invoke(g, tG.GetMethod("CollectSeen", F).GetParameters().Length == 0 ? null : new object[] { new Vector2(W / 2f, H / 2f) });
  var seenN = new SortedDictionary<string, int>(); var pk = tG.GetMethod("PickAt", F);
  for (int y = 20; y < 75; y++) for (int x = 3; x < 98; x += 1) { var a = new object[] { new Vector2(W * x / 100f, H * y / 100f), null, null, null }; if (!(bool)pk.Invoke(g, a)) continue; var m = (CityBlast.Member)a[1]; if (m == null || m.P.y > 9f) continue; string kx = m.d.bid + "/" + m.d.key + "#" + m.i; int v; seenN.TryGetValue(kx, out v); seenN[kx] = v + 1; }
  string z = ""; foreach (var kv in seenN) if (kv.Key.StartsWith("P/") || kv.Key.StartsWith("WT/")) z += " " + kv.Key + ":" + kv.Value; say("  low parts tappable:" + z); };
S(() => scan(), null, 0f, null);
foreach (var q in new[] { 1, 2, 3 }) { var q1 = q;
  S(() => { var r = UnityEngine.Object.FindAnyObjectByType<CityBlast.CameraRig>(); var f = typeof(CityBlast.CameraRig).GetField("baseYaw", F); f.SetValue(r, (float)f.GetValue(r) + Mathf.PI / 2f); }, null, 1.6f, "v" + q1);
  S(() => { say("view " + q1); scan(); }, null, 0f, null); }
// ---- run
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null; var sec = new List<string>();
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {   // back in Edit mode: first the save, then everything else
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  System.IO.File.AppendAllText(log, "save same " + same + ", console errors " + errs + "\n" + errTxt + string.Join(" ", sec.ToArray()) + "\n" + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE\n" : "ERR " + fail + "\n")); };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; t0 = now(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at step " + step; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.UI.root != null) foreach (var c in CityBlast.UI.root.GetComponentsInChildren<CityBlast.SafeColumnFitter>()) { var r = (RectTransform)c.transform;
    if (r.anchorMax.y > 0.999f) { r.anchorMin = new Vector2(r.anchorMin.x, (float)BOT / H); r.anchorMax = new Vector2(r.anchorMax.x, 1f - (float)TOP / H); } }
  if (watch && game() != null && Time.frameCount != wLast) { wLast = Time.frameCount; var a = tags(); wF++; if (a[0] != a[1] || a[2] != a[3]) { wBad++; if (wErr.Length < 400) wErr += "\n  bad " + game().phase + " " + tagS(); } var z = " " + a[3]; if (z != wPrev) { wPrev = z; wTr += z; } }
  if (step > 0) { drop("dailyModal"); drop("offerModal"); }
  if (step < 0) { step = 0; t0 = now(); if (A[0] != null) A[0](); return; }
  if (tOk < 0) { if (C[step] == null || C[step]()) tOk = now(); else if (now() - t0 > 30) throw new Exception("step " + step + " (" + N[step] + ") never came up"); else return; }
  if (now() - tOk < T[step]) return;
  if (N[step] != null) { ScreenCapture.CaptureScreenshot(dir + N[step] + ".png"); sec.Add(N[step].Substring(0, 2) + ":" + (now() - start).ToString("0.0")); }
  step++; tOk = -1; t0 = now();
  if (step >= A.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  // the picture is taken at the end of this frame: the next action waits for the next one
  var act = A[step]; int fr = Time.frameCount; if (act != null) { EditorApplication.CallbackFunction go = null; int mine = step; tOk = double.MaxValue;
    go = () => { if (EditorApplication.isPlaying && Time.frameCount <= fr + 1) { EditorApplication.QueuePlayerLoopUpdate(); return; } EditorApplication.update -= go; if (stage != 1 || step != mine) return; tOk = -1; t0 = now();
      try { act(); } catch (Exception e) { fail = "step " + mine + ": " + (e.InnerException ?? e); stage = 2; EditorApplication.isPlaying = false; } };
    EditorApplication.update += go; }
} catch (Exception e) { fail = "" + (e.InnerException ?? e); if (stage < 2) { stage = 2; EditorApplication.isPlaying = false; } else { stage = 3; EditorApplication.update -= cb; System.IO.File.AppendAllText(log, "ERR " + fail + "\n"); } } };
System.IO.File.WriteAllText(bak, orig);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(mk(13, 1240, 2, "wreck", null))); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); pSel.SetValue(gv, gi, null); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;
return "started";