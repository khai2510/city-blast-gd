// U-134 UX tour: the BODY of an MCP execute_code call, started in EDIT mode (it enters and leaves Play by itself). Not in Assets. Ran 21/12.
// 26 screens at 1320x2868 -> unity/mac-shots/uxtour/NN-name.jpg (half size, <= 500 KB) + index.md. Progress / result: /tmp/cbm/uxtour.txt, last line DONE or ERR.
// Quality level 2 (what the phones run). iPhone safe area (62 pt top, 34 pt bottom) is put on the UI columns only: the 3D framing and the toasts do not know it.
// The player's save is swapped for made-up ones and put back byte for byte; until then it is also in /tmp/cbm/uxtour-save.txt. Old pictures are only replaced by a full set.
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/uxtour/", log = "/tmp/cbm/uxtour.txt", bak = "/tmp/cbm/uxtour-save.txt";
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

// ---- the tour: do, wait until (or null), then `sec` later the picture `name` (null = none), what it shows
var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>(); var X = new List<string>();
Action<Action, Func<bool>, float, string, string> S = (a, c, t, n, x) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); X.Add(x); };
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, "00-home-offer", "Home vừa mở, gói tự chào");
S(() => { drop("offerModal"); drop("dailyModal"); }, null, 0.3f, "01-home", "Home, màn kế là L14");   // U-344(3): no card left on Home
S(() => typeof(CityBlast.Screens).GetMethod("OnDailyTap", F).Invoke(CityBlast.Screens.I, null), null, 0.4f, "02-daily-gift", "Vừa bấm DAILY (+100)");
S(() => { drop("dailyModal"); typeof(CityBlast.Screens).GetMethod("OnChestTap", F).Invoke(CityBlast.Screens.I, null); }, null, 0.4f, "03-chest", "Vừa bấm CHEST ở Home");
S(() => drop("chestModal"), idle, 0.05f, null, null);
S(() => { drop("dailyModal"); drop("offerModal"); }, null, 1.8f, null, null);   // the toast goes away
S(() => CityBlast.App.I.PlayLevel(23), () => up("prelevel"), 0.8f, "04-before-hard", "Trước màn Hard L24, có Ball");   // U-318: L14 is Normal now (no pick card)
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null, null);
S(() => { use(mk(19, 1240, 2, "wreck net", null)); CityBlast.App.I.PlayLevel(19); }, () => up("prelevel"), 0.8f, "05-before-boss", "Trước màn Boss L20, có Ball + Net");
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null, null);
S(() => { use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 1.8f, "06-level-start", "L14 vừa vào, chưa đặt bom");
S(() => place(99, false), null, 0.6f, "07-many-tnt", "L14 đã đặt đủ bom theo lời giải");
S(() => place(99, true), null, 0.5f, "08-no-tnt-left", "L14 hết bom trong kho, chưa bấm BLAST");
S(() => call("Blast", null), () => game().phase == CityBlast.Game.Phase.Boom, 0.55f, "09-exploding", "Đang nổ");
S(() => { use(mk(4, 240, 0, "", null)); level(5); }, plan, 0.6f, null, null);
S(() => { place(99, false); call("Blast", null); }, () => game().phase == CityBlast.Game.Phase.Done, 0.3f, "10-win-a", "Thắng L5 thật, thẻ vừa hiện");
S(null, null, 0.8f, "11-win-b", "Thẻ thắng, đang chạy số (rương 5/5)");
S(null, null, 2.2f, "12-win-c", "Rương 5/5, chờ chạm mở");
S(null, null, 5.2f, "12b-win-d", "Rương tự mở, xu về ví, thẻ thắng đã yên");
S(() => { drop("cleared"); use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 0.6f, null, null);
S(() => { place(3, false); call("Blast", null); }, null, 4.2f, null, null);
S(() => lose(null, 0.42f, 1240), null, 1.1f, "13-lose", "Thua xa (thẻ gọi thẳng, 42 % đặt tay)");
S(() => lose(null, 0.78f, 1240), null, 1.1f, "14-continue-coins", "Mời chơi tiếp, đủ xu (78 % đặt tay)");
S(() => lose(null, 0.78f, 120), null, 1.1f, "15-continue-pack", "Mời chơi tiếp, thiếu xu: gói bán (78 % đặt tay)");
S(() => { drop("lose"); use(mk(18, 640, 1, "wreck net", null)); level(19); }, plan, 0.6f, null, null);
S(() => { place(2, false); call("Blast", null); }, null, 4.2f, null, null);
S(() => lose("OOPS!", 0.78f, 640), null, 1.1f, "16-oops", "OOPS L19 (thẻ gọi thẳng, 78 % đặt tay)");
S(() => { drop("lose"); use(mk(30, 640, 2, "wreck net sky", null)); level(20); }, plan, 0.8f, null, null);
S(() => call("Chip", new object[] { "net" }), null, 0.5f, "17-net", "Bật Safety Net ở L20");
S(() => { call("Chip", new object[] { "net" }); boost("wreck"); }, null, 0.62f, "18-ball", "Wrecking Ball lúc chạm toà");
S(() => level(20), plan, 0.8f, null, null);
S(() => boost("sky"), null, 0.85f, "19-strike", "Sky Strike lúc chạm toà");
S(() => { use(mk(19, 700, 1, "wreck net", null)); CityBlast.App.I.GoHome(0); CityBlast.Screens.I.ShowShop(); }, null, 1.9f, "20-shop-top", "Shop, đầu trang (Sky Strike chưa mở)");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0.5f, null, 0.4f, "21-shop-middle", "Shop, giữa trang");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0f, null, 0.4f, "22-shop-bottom", "Shop, cuối trang");
S(() => { use(mk(13, 1240, 0, "wreck", null)); CityBlast.Screens.I.ShowHome(); CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); }, null, 0.7f, "23-get-more", "Hết booster, mời mua thêm");
S(() => { drop("getmore"); use(mk(8, 240, 0, "", "wreck")); CityBlast.App.I.PlayLevel(8); }, () => up("unlock"), 1.0f, "24-unlock-booster", "Mở khoá Wrecking Ball ở L9");
S(() => click("unlock", "claim"), idle, 0.2f, null, null);
S(() => { use(mk(3, 120, 0, "", "brick")); CityBlast.App.I.PlayLevel(3); }, () => up("newcard"), 1.0f, "25-new-material", "Thẻ vật liệu mới (Brick) ở L4");
S(() => click("newcard", "ok"), idle, 0.1f, null, null);

// ---- run
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null; var sec = new List<string>();
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {   // back in Edit mode: first the save, then everything else
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  if (fail == null) {
    string dst = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../mac-shots/uxtour")); System.IO.Directory.CreateDirectory(dst);
    var small = new Dictionary<string, byte[]>(); string rows = ""; int big = 0;
    for (int i = 0; i < N.Count; i++) { if (N[i] == null) continue;
      var tx = new Texture2D(2, 2); tx.LoadImage(System.IO.File.ReadAllBytes(dir + N[i] + ".png")); if (tx.width != W || tx.height != H) fail = N[i] + " is " + tx.width + "x" + tx.height;
      var rt = RenderTexture.GetTemporary(W / 2, H / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); tx.filterMode = FilterMode.Bilinear; Graphics.Blit(tx, rt);
      var pa = RenderTexture.active; RenderTexture.active = rt; var o = new Texture2D(W / 2, H / 2, TextureFormat.RGB24, false); o.ReadPixels(new Rect(0, 0, W / 2, H / 2), 0, 0); o.Apply(); RenderTexture.active = pa; RenderTexture.ReleaseTemporary(rt);
      int q = 88; var jpg = o.EncodeToJPG(q); while (jpg.Length > 500 * 1024 && q > 50) { q -= 8; jpg = o.EncodeToJPG(q); }
      big = Mathf.Max(big, jpg.Length); small[N[i]] = jpg; rows += "| " + N[i] + ".jpg | " + X[i] + " |\n"; UnityEngine.Object.DestroyImmediate(tx); UnityEngine.Object.DestroyImmediate(o); }
    if (fail == null) {
      foreach (var f in System.IO.Directory.GetFiles(dst, "*.jpg")) System.IO.File.Delete(f);
      foreach (var kv in small) System.IO.File.WriteAllBytes(System.IO.Path.Combine(dst, kv.Key + ".jpg"), kv.Value);
      string head = "?"; try { var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("/usr/bin/git", "rev-parse --short HEAD") { WorkingDirectory = Application.dataPath, RedirectStandardOutput = true, UseShellExecute = false }); head = p.StandardOutput.ReadToEnd().Trim(); p.WaitForExit(); } catch (Exception) { }
      System.IO.File.WriteAllText(System.IO.Path.Combine(dst, "index.md"), "# Bộ chụp UX (`unity/tools/bench/uxtour.cs`)\n\n- Commit `" + head + "`, chụp " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ", " + W + "×" + H + " (ảnh lưu 1/2), quality level 2 như iPhone, " + errs + " lỗi Console, save " + (same ? "trả lại đúng" : "KHÔNG khớp") + ".\n"
        + "- Vùng an toàn iPhone (trên 62 pt, dưới 34 pt) chỉ áp cho cột UI. Khung hình 3D và toast chưa tính vùng này: đừng chấm lỗi khung từ bộ này.\n- Editor có mua hàng và quảng cáo GIẢ, nên thẻ thắng/thua có nút quảng cáo và giá `$`. Bản lên máy chưa có SDK thì các nút đó ẩn.\n- Mọi save trong bộ này là save tạm dựng tay.\n\n| Ảnh | Màn hình |\n| --- | --- |\n" + rows); }
    System.IO.File.AppendAllText(log, "biggest " + big / 1024 + " KB\n"); }
  System.IO.File.AppendAllText(log, "save same " + same + ", console errors " + errs + "\n" + errTxt + string.Join(" ", sec.ToArray()) + "\n" + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE\n" : "ERR " + fail + "\n")); };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; t0 = now(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at step " + step; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.UI.root != null) foreach (var c in CityBlast.UI.root.GetComponentsInChildren<CityBlast.SafeColumnFitter>()) { var r = (RectTransform)c.transform;
    if (r.anchorMax.y > 0.999f) { r.anchorMin = new Vector2(r.anchorMin.x, (float)BOT / H); r.anchorMax = new Vector2(r.anchorMax.x, 1f - (float)TOP / H); } }
  if (step > 5) { drop("dailyModal"); drop("offerModal"); }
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
// U-344(3) (F084): since U-312(c) the free Daily Gift opens by itself first on an arrival, so 00 and 01 both showed it. The first save
// marks today's gift as already shown (OfferTiming.OnHome, giftDay = GameClock.Day for a fresh clock): the first arrival opens the pack
// as before (00), 01 is Home with no card, 02 opens the gift with its button (still claimable: giftDay is not the claim)
var s0 = mk(13, 1240, 2, "wreck", null);
s0.shop.offer.giftDay = CityBlast.GuardedClock.Day(DateTimeOffset.UtcNow.ToUnixTimeSeconds(), (int)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalSeconds);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(s0)); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); pSel.SetValue(gv, gi, null); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;
return "tour started: " + N.Count(n => n != null) + " pictures; wait for DONE in " + log;
