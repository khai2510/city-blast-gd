// U-229 App Store review screenshots: the BODY of an MCP execute_code call, started in EDIT mode (enters and leaves Play by itself). Not in Assets.
// The release build with a live store (Store.asRelease, MockIAP that answers a price per product = the USD of Economy, no ad SDK): no "Sandbox Mock IAP",
// no Remove Ads, no ad buttons. 1320x2868, quality level 2, iPhone safe area on the UI columns (as uxtour.cs).
// -> unity/mac-shots/u229-iap/<store sku>.jpg (full size) for the 15 products of 1.0 + index.md. Progress / result: /tmp/cbm/u229shots.txt, last line DONE or ERR.
// A product is filed under the first picture where its whole card is inside the Shop viewport. The save is put back byte for byte (/tmp/cbm/u229-save.txt meanwhile).
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/u229shots/", log = "/tmp/cbm/u229shots.txt", bak = "/tmp/cbm/u229-save.txt";
if (System.IO.File.Exists(bak)) return "a run died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
const int W = 1320, H = 2868, TOP = 186, BOT = 102;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static;
System.IO.Directory.CreateDirectory(dir); foreach (var f in System.IO.Directory.GetFiles(dir)) System.IO.File.Delete(f);
System.IO.File.WriteAllText(log, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); int q0 = QualitySettings.GetQualityLevel(); bool bg0 = Application.runInBackground;
var iap0 = CityBlast.Services.IAP; var ads0 = CityBlast.Services.Ads; bool rel0 = CityBlast.Store.asRelease;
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
Func<int, int, int, string, CityBlast.SaveData> mk = (lv, coins, n, keys) => {
  var d = new CityBlast.SaveData(); d.level = lv; d.coins = coins; d.tutv = CityBlast.Save.TUT_V; d.shop.pk = new List<int> { 2000, lv };
  foreach (var k in keys.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { CityBlast.SaveData.Set(d.bseen, k, 1); CityBlast.SaveData.Set(d.bst, k, n); }
  foreach (var it in CityBlast.Intros.All) { var m = d.Intro(it.id); m.c = m.f = 1; }
  foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  return d; };
Action<CityBlast.SaveData> use = d => { CityBlast.Save.D = d; CityBlast.Save.Write(); };
Action release = () => {   // the 1.0 build: live store with a USD price per product, no ad SDK
  var m = new CityBlast.MockIAP(); m.label = sku => { var d = CityBlast.Iap.All.Find(x => CityBlast.Screens.StoreSku(x.id) == sku); return d == null ? null : "$" + d.usd.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); };
  CityBlast.Services.IAP = m; CityBlast.Services.Ads = new CityBlast.StubAds();
  typeof(CityBlast.Store).GetMethod("ResetStatics", F).Invoke(null, null); CityBlast.Store.asRelease = true; CityBlast.Store.Init(); };   // ResetStatics clears asRelease
Action<int> level = n => CityBlast.App.I.PlayLevel(n - 1, true, true);
Action<int> place = max => { var g = game(); int c = g.L.plan.Count, done = 0; var fs = tG.GetField("stock", F);
  for (int i = 0; i < c && done < max && (int)fs.GetValue(g) > 0; i++) { var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0;
    if ((bool)tG.GetMethod("Place", F).Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) done++; } };
Action<float, int> lose = (p, coins) => { drop("lose"); CityBlast.Save.D.coins = coins; CityBlast.Hud.I.Coins(coins, true); put("pct", p); put("rescued", false); call("Lose", new object[] { null }); };
Func<bool> plan = () => game() != null && game().phase == CityBlast.Game.Phase.Plan;
Action<float> scroll = y => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = y;
Action<string> offer = id => CityBlast.Screens.I.GetType().GetMethod("ShowOfferModal", F).Invoke(CityBlast.Screens.I, new object[] { new CityBlast.OfferPick { kind = CityBlast.OfferKind.Timed, id = id, secsLeft = 20 * 3600 }, "review" });

// what a picture holds: Shop cards fully inside the viewport; else the product named by the step. Plus words that must never show.
Func<RectTransform, Rect> scr = r => { var c = new Vector3[4]; r.GetWorldCorners(c); var cv = r.GetComponentInParent<Canvas>().rootCanvas; var cam = cv.renderMode == RenderMode.ScreenSpaceOverlay ? null : cv.worldCamera;
  Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, c[0]), b = RectTransformUtility.WorldToScreenPoint(cam, c[2]); return Rect.MinMaxRect(a.x, a.y, b.x, b.y); };
Func<string> bad = () => { string s = ""; foreach (var t in CityBlast.UI.root.GetComponentsInChildren<UnityEngine.UI.Text>()) if (t.text.Contains("Sandbox") || t.text.Contains("Mock") || t.text.Contains("Remove Ads") || t.text.Contains("₫") || t.text.StartsWith("Free +")) s += "[" + t.text + "]"; return s; };
Func<List<string>> inShop = () => { var o = new List<string>(); var sh = CityBlast.UI.root.Find("shop"); if (sh == null) return o; var sr = sh.GetComponentInChildren<UnityEngine.UI.ScrollRect>(); var vp = scr(sr.viewport != null ? sr.viewport : (RectTransform)sr.transform);
  foreach (var t in sh.GetComponentsInChildren<RectTransform>()) if (t.name.StartsWith("iap_")) { var r = scr(t); if (r.yMin >= vp.yMin - 1 && r.yMax <= vp.yMax + 1 && r.width > 1) { string id = t.name.Substring(4); o.Add(id == "piggy" ? "piggy_bank" : id); } } return o; };

var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>(); var P = new List<string>();
Action<Action, Func<bool>, float, string, string> S = (a, c, t, n, p) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); P.Add(p); };
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, null, null);
S(() => { release(); drop("offerModal"); use(mk(19, 700, 1, "wreck net")); CityBlast.App.I.GoHome(0); CityBlast.Screens.I.ShowShop(); }, null, 1.9f, "shop-1", "shop");
S(() => scroll(0.75f), null, 0.4f, "shop-2", "shop");
S(() => scroll(0.5f), null, 0.4f, "shop-3", "shop");
S(() => scroll(0.25f), null, 0.4f, "shop-4", "shop");
S(() => scroll(0f), null, 0.4f, "shop-5", "shop");
S(() => { drop("shop"); CityBlast.Screens.I.ShowHome(); drop("offerModal"); offer("progress_1"); }, () => up("offerModal"), 0.7f, "offer-progress1", "progress_1");
S(() => { drop("offerModal"); offer("progress_2"); }, () => up("offerModal"), 0.7f, "offer-progress2", "progress_2");
S(() => { drop("offerModal"); use(mk(13, 120, 2, "wreck")); level(14); }, plan, 0.6f, null, null);
S(() => { place(3); call("Blast", null); }, null, 4.2f, null, null);
S(() => lose(0.78f, 120), () => up("lose"), 1.1f, "lose-rescue-pack", "rescue_pack");
S(() => click("lose", "nextOffer"), null, 0.8f, "lose-rescue-mega", "rescue_mega");

// ---- run (same frame logic as uxtour.cs)
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null;
var seen = new Dictionary<string, string>(); var leak = new List<string>();
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  CityBlast.Services.IAP = iap0; CityBlast.Services.Ads = ads0; CityBlast.Store.asRelease = rel0; typeof(CityBlast.Store).GetMethod("ResetStatics", F).Invoke(null, null);
  var want = CityBlast.Iap.All.Where(d => !CityBlast.Store.NotSoldLive(d.id)).Select(d => d.id).ToList();
  var miss = want.Where(id => !seen.ContainsKey(id)).ToList();
  if (fail == null && miss.Count > 0) fail = "no picture for " + string.Join(" ", miss.ToArray());
  if (fail == null && leak.Count > 0) fail = "forbidden words: " + string.Join(" ", leak.ToArray());
  if (fail == null) {
    string dst = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../mac-shots/u229-iap")); System.IO.Directory.CreateDirectory(dst);
    foreach (var f in System.IO.Directory.GetFiles(dst, "*.jpg")) System.IO.File.Delete(f);
    var jp = new Dictionary<string, byte[]>(); string rows = "";
    foreach (var id in want) { string shot = seen[id];
      if (!jp.ContainsKey(shot)) { var tx = new Texture2D(2, 2); tx.LoadImage(System.IO.File.ReadAllBytes(dir + shot + ".png")); if (tx.width != W || tx.height != H) fail = shot + " is " + tx.width + "x" + tx.height; jp[shot] = tx.EncodeToJPG(92); UnityEngine.Object.DestroyImmediate(tx); }
      string sku = CityBlast.Screens.StoreSku(id); System.IO.File.WriteAllBytes(System.IO.Path.Combine(dst, sku + ".jpg"), jp[shot]); rows += "| `" + sku + "` | " + CityBlast.Iap.Get(id).name + " | " + shot + " | " + jp[shot].Length / 1024 + " KB |\n"; }
    System.IO.File.WriteAllText(System.IO.Path.Combine(dst, "index.md"), "# Ảnh nộp Apple duyệt IAP iOS 1.0 (U-229, `unity/tools/bench/u229shots.cs`)\n\n- Chụp " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ", " + W + "×" + H + " JPG 92, quality level 2, " + errs + " lỗi Console, save " + (same ? "trả lại đúng" : "KHÔNG khớp") + ".\n"
      + "- Bản phát hành với store sống (giá USD của Economy thay cho giá App Store thật), không SDK quảng cáo: không có Sandbox/Mock, Remove Ads, nút quảng cáo. Save dựng tay (L20, 700 xu; Lose: L14, 120 xu).\n- Mỗi gói một file theo product ID; gói cùng một trang Shop dùng chung ảnh.\n\n| Product ID | Gói | Ảnh gốc | Cỡ |\n| --- | --- | --- | --- |\n" + rows); }
  System.IO.File.AppendAllText(log, "save same " + same + ", console errors " + errs + "\n" + errTxt + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE\n" : "ERR " + fail + "\n")); };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; t0 = now(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at step " + step; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.UI.root != null) foreach (var c in CityBlast.UI.root.GetComponentsInChildren<CityBlast.SafeColumnFitter>()) { var r = (RectTransform)c.transform;
    if (r.anchorMax.y > 0.999f) { r.anchorMin = new Vector2(r.anchorMin.x, (float)BOT / H); r.anchorMax = new Vector2(r.anchorMax.x, 1f - (float)TOP / H); } }
  if (step > 0) drop("dailyModal");
  if (step < 0) { step = 0; t0 = now(); if (A[0] != null) A[0](); return; }
  if (tOk < 0) { if (C[step] == null || C[step]()) tOk = now(); else if (now() - t0 > 30) throw new Exception("step " + step + " (" + N[step] + ") never came up"); else return; }
  if (now() - tOk < T[step]) return;
  if (N[step] != null) { ScreenCapture.CaptureScreenshot(dir + N[step] + ".png"); string b = bad(); if (b.Length > 0) leak.Add(N[step] + b);
    var ids = P[step] == "shop" ? inShop() : new List<string> { P[step] }; foreach (var id in ids) if (!seen.ContainsKey(id)) seen[id] = N[step];
    System.IO.File.AppendAllText(log, N[step] + ": " + string.Join(" ", ids.ToArray()) + "\n"); }
  step++; tOk = -1; t0 = now();
  if (step >= A.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  var act = A[step]; int fr = Time.frameCount; if (act != null) { EditorApplication.CallbackFunction go = null; int mine = step; tOk = double.MaxValue;
    go = () => { if (EditorApplication.isPlaying && Time.frameCount <= fr + 1) { EditorApplication.QueuePlayerLoopUpdate(); return; } EditorApplication.update -= go; if (stage != 1 || step != mine) return; tOk = -1; t0 = now();
      try { act(); } catch (Exception e) { fail = "step " + mine + ": " + (e.InnerException ?? e); stage = 2; EditorApplication.isPlaying = false; } };
    EditorApplication.update += go; }
} catch (Exception e) { fail = "" + (e.InnerException ?? e); if (stage < 2) { stage = 2; EditorApplication.isPlaying = false; } else { stage = 3; EditorApplication.update -= cb; System.IO.File.AppendAllText(log, "ERR " + fail + "\n"); } } };
System.IO.File.WriteAllText(bak, orig);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(mk(19, 700, 1, "wreck net"))); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); pSel.SetValue(gv, gi, null); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;
return "started: " + N.Count(n => n != null) + " pictures; wait for DONE in " + log;
