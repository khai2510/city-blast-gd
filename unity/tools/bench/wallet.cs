// U-149 (2) + (3): the BODY of an MCP execute_code call (Play mode, on Home). Not in Assets, Unity never compiles it. C# 6.
// Part 1, wallet: win cards (replay, 5/5 chest, streak chests 3 / 5 / 7, x2) and the daily gift; the wallet on screen must end equal to the save, also
// when the player taps to skip, leaves early or has Reduce Motion on. Amounts are typed by hand here, not read from Economy.cs.
// Part 2, calm: which UI objects still move with Reduce Motion on (rm1); rm0 is the control, it must find some. MOVE lines are for reading, not a FAIL.
// The win itself is Game.Win() called in the Plan phase with 95 %: everything after the explosion is the real code, the explosion is not played.
// "taps not by the EventSystem": home<-nothing / skipChest<-nothing come from this file, not the game: in EditorApplication.update Screen is the editor window, so the ray misses
// what lies above it (checked 21/12: inside a player frame the same point hits home). claimDaily<-bg: tapped in the frame the card is made, before layout.
// Result /tmp/cbm/wallet.txt, last line DONE or ERR; pictures of the rm1 screens /tmp/cbm/wallet-*.png. The save is put back byte for byte (also in wallet-save.txt).
if (!EditorApplication.isPlaying || CityBlast.App.I == null || CityBlast.UI.root == null) return "needs Play mode";
string KEY = CityBlast.Save.Key, log = "/tmp/cbm/wallet.txt", bak = "/tmp/cbm/wallet-save.txt";
if (System.IO.File.Exists(bak)) return "a run died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(log, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); var D0 = CityBlast.Save.D; bool bg0 = Application.runInBackground;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F); var fBusy = typeof(CityBlast.App).GetField("busy", F);
var mWin = tG.GetMethod("Win", F); var mLose = tG.GetMethod("Lose", F); var fPct = tG.GetField("pct", F); var mEnd = tG.GetMethod("EndTutor", F); var fHud = typeof(CityBlast.Hud).GetField("coinN", F);
var mDaily = typeof(CityBlast.Screens).GetMethod("OnDailyTap", F); var mChest = typeof(CityBlast.Screens).GetMethod("OnChestTap", F);
foreach (var o in new object[] { fGame, fBusy, mWin, mLose, fPct, mEnd, fHud, mDaily, mChest }) if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";

Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
Func<string, Transform> on = n => CityBlast.UI.root.Find(n);
Action<string> say = s => System.IO.File.AppendAllText(log, s + "\n");
Action clear = () => { foreach (var n in new[] { "cleared", "lose", "mockAdModal", "dailyModal", "offerModal", "chestModal", "dailyGiftCeremony" }) { var t = on(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); } };
Func<string, int> num = s => { int v; return int.TryParse(System.Text.RegularExpressions.Regex.Replace(s ?? "", "[^0-9]", ""), out v) ? v : -1; };
Func<Transform, string, string, UnityEngine.UI.Text> txt = (r, parent, id) => { if (r != null) foreach (var t in r.GetComponentsInChildren<UnityEngine.UI.Text>(true)) if (t.name == id && t.transform.parent.name == parent) return t; return null; };
Func<Transform, string, UnityEngine.UI.Button> btn = (r, id) => { if (r != null) foreach (var b in r.GetComponentsInChildren<UnityEngine.UI.Button>(true)) if (b.name == id) return b; return null; };
// a finger at the middle of `b` (or at `at`): what the EventSystem finds there gets the click. Something else in front = a note, then the button is called directly
int direct = 0; string covered = "";
Action<UnityEngine.UI.Button, Vector2?> tap = (b, at) => {
  if (b == null) throw new Exception("button is not there");
  var es = UnityEngine.EventSystems.EventSystem.current; var rt = (RectTransform)b.transform; GameObject hit = null;
  if (es != null) { var pe = new UnityEngine.EventSystems.PointerEventData(es) { position = at.HasValue ? at.Value : (Vector2)rt.TransformPoint(rt.rect.center), button = UnityEngine.EventSystems.PointerEventData.InputButton.Left };
    var hits = new List<UnityEngine.EventSystems.RaycastResult>(); es.RaycastAll(pe, hits);
    if (hits.Count > 0) hit = UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject);
    if (hit == b.gameObject) { UnityEngine.EventSystems.ExecuteEvents.Execute(hit, pe, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler); return; }
    covered += " " + b.name + "<-" + (hits.Count == 0 ? "nothing" : hits[0].gameObject.name); }
  direct++; b.onClick.Invoke(); };
Func<Vector2> middle = () => { var r = CityBlast.UI.root; return (Vector2)r.TransformPoint(new Vector3(r.rect.center.x, r.rect.yMin + r.rect.height * 0.55f, 0f)); };

// ---- cases. kind w = win card, d = daily gift, c = calm. step = streak wins before this one (-1 = no streak), gift = daily gifts claimed before
var name = new List<string>(); var kind = new List<char>(); var lvl = new List<int>(); var beaten = new List<int>(); var step = new List<int>(); var rm = new List<bool>(); var act = new List<string>(); var when = new List<float>(); var want = new List<int>(); var plus = new List<int>(); var bar = new List<string>();
Action<string, int, int, int, bool, string, float, int, int, string> W = (n, lv, be, st, r, a, t, wa, pl, ba) => { name.Add(n); kind.Add('w'); lvl.Add(lv); beaten.Add(be); step.Add(st); rm.Add(r); act.Add(a); when.Add(t); want.Add(wa); plus.Add(pl); bar.Add(ba); };
Action<string, int, bool, string, float, int> G = (n, claims, r, a, t, wa) => { name.Add(n); kind.Add('d'); lvl.Add(claims); beaten.Add(10); step.Add(-1); rm.Add(r); act.Add(a); when.Add(t); want.Add(wa); plus.Add(0); bar.Add(""); };
Action<string, bool> Q = (n, r) => { name.Add(n); kind.Add('c'); lvl.Add(10); beaten.Add(9); step.Add(4); rm.Add(r); act.Add(""); when.Add(0); want.Add(0); plus.Add(0); bar.Add(""); };
// every save starts with 1,000 coins. Win pay 20 / Hard 50 / Boss 100; chest 100; streak chests 40 / 60 / 100; x2 adds the win pay once more,
// and the chest too when it opened on this card (U-278(4): x2Pay = level + chest).
// Card texts of the K1 / K2 win card (build 01/01/2027; the bench was written 21/12): the chest bar reads "N/5" (no spaces), and once the
// chest opens it reads the chest's coins ("+100", "+200" after x2) instead of "5/5" (U-278(4)); the card's coin line then jumps to win +
// chest ("+120", U-299(6) F049). The daily gift's day 1 pays 100 since U-146(4) (Khai 22/12; was 40).
W("replay L3", 3, 10, -1, false, "", 0, 1020, 20, "0/5");
W("replay L5, bar at 2", 5, 12, -1, false, "", 0, 1020, 20, "2/5");
W("replay L24 Hard, skip", 24, 26, -1, false, "skip", 0.3f, 1050, 50, "1/5");   // U-318: 8 and 14 are Normal now, 24 stays Hard
W("replay L5 x2", 5, 12, -1, false, "x2", 2.5f, 1040, 40, "2/5");
W("replay L3, reduce motion", 3, 10, -1, true, "", 0, 1020, 20, "0/5");
foreach (var r in new[] { false, true }) {
  string m = r ? ", reduce motion" : "";
  W("L5 chest, opens alone" + m, 5, 4, -1, r, "", 0, 1120, 120, "+100");
  W("L24 Hard, streak 3" + m, 24, 23, 2, r, "", 0, 1090, 50, "4/5");
  W("L10 chest + streak 5" + m, 10, 9, 4, r, "", 0, 1180, 120, "+100");
  W("L12 streak 7" + m, 12, 11, 6, r, "", 0, 1120, 20, "2/5");
  W("L20 Boss, chest + streak 5, x2" + m, 20, 19, 4, r, "x2", r ? 1f : 9f, 1460, 400, "+200"); }
W("L10 chest + streak 5, 3 taps", 10, 9, 4, false, "taps", 0, 1180, 120, "+100");
W("L10 chest + streak 5, SKIP", 10, 9, 4, false, "skipchest", 0, 1180, 120, "+100");
foreach (var t in new[] { 0.05f, 0.25f, 0.45f, 0.6f, 0.75f }) W("L10 chest + streak 5, tap at " + t, 10, 9, 4, false, "skip", t, 1180, 120, "+100");
W("L12 streak 7, x2 while coins fly", 12, 11, 6, false, "x2", 1.1f, 1140, 40, "2/5");
foreach (var t in new[] { 1.0f, 1.4f, 2.2f }) W("L12 streak 7, Home at " + t, 12, 11, 6, false, "home", t, 1120, 20, null);
W("L12 streak 7, NEXT at 1.1", 12, 11, 6, false, "next", 1.1f, 1120, 20, null);
// daily gift: 100 50 60 70 80 100 (day 1 100 since U-146(4)), day 7 = 1 booster, or 300 coins before the first booster
G("daily 1", 0, false, "", 0, 1100); G("daily 6", 5, false, "", 0, 1100); G("daily 7, Ball open", 6, false, "ball", 0, 1000); G("daily 7, no booster", 6, false, "", 0, 1300);
G("daily 1 in the Shop", 0, false, "shop", 0, 1100); G("daily 1, reduce motion", 0, true, "", 0, 1100); G("daily 1, reduce motion, skip", 0, true, "skip", 0.3f, 1100);
G("daily 1, skip at 0.1", 0, false, "skip", 0.1f, 1100);
for (int i = 0; i < 20; i++) G("daily 6, skip at " + (0.56f + i * 0.021f).ToString("0.000"), 5, false, "skip", 0.56f + i * 0.021f, 1100);   // the coins land about 0.6 to 0.95 s after CLAIM
foreach (var r in new[] { true, false }) foreach (var n in new[] { "home", "daily-card", "daily-open", "chest-popup", "win", "win-x2", "lose" }) Q(n, r);   // U-307(c): "lose" at 62 % (a loss under 50 % has no Continue? card to watch any more)

// ---- run
int k = 0, st0 = 0, lastFrame = -1, taps = 0, bad = 0, frames = 0, errs = 0, prev = -1, moved = 0; float t0 = 0, tOk = -1, tTap = 0; bool acted = false, left = false, ad = false; string note = ""; UnityEngine.UI.Text wal = null;
var pos = new Dictionary<int, Vector3>(); var sca = new Dictionary<int, Vector3>(); var rot = new Dictionary<int, Quaternion>(); var hot = new Dictionary<string, int>(); double start = EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errs < 6) say("CONSOLE " + m); } };
Func<float> now = () => Time.unscaledTime;
Action<bool> use = calm => {
  var d = new CityBlast.SaveData(); d.level = beaten[k]; d.coins = 1000; d.tutv = CityBlast.Save.TUT_V; d.rm = rm[k];
  foreach (var it in CityBlast.Intros.All) { var im = d.Intro(it.id); im.c = im.f = 1; } foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  if (act[k] == "ball") { CityBlast.SaveData.Set(d.bseen, "wreck", 1); CityBlast.SaveData.Set(d.bst, "wreck", 1); }
  CityBlast.Save.D = d; CityBlast.GameClock.Read(); int today = CityBlast.GameClock.Day;
  if (kind[k] == 'd') { d.shop.gift.claims = lvl[k]; d.shop.gift.lastDay = today - 1; }
  if (step[k] >= 0) { d.shop.streak.count = d.shop.streak.step = step[k]; d.shop.streak.mask = step[k] >= 5 ? 3 : step[k] >= 3 ? 1 : 0; d.shop.streak.setDay = today - 1; }
  CityBlast.Save.Write(); CityBlast.App.I.ApplyReduceMotion(); CityBlast.MockAds.ResetSessionForTest(0f, 0); };
Action win = () => { var g = game(); mEnd.Invoke(g, null); if (step[k] >= 0) CityBlast.Save.D.shop.streak.tried = lvl[k]; fPct.SetValue(g, 0.95f); mWin.Invoke(g, null); };
Func<bool> ready = () => { var g = game(); return g != null && g.levelIdx == lvl[k] - 1 && g.phase == CityBlast.Game.Phase.Plan && !(bool)fBusy.GetValue(CityBlast.App.I) && now() - t0 > 0.5f; };
Func<int> disk = () => JsonUtility.FromJson<CityBlast.SaveData>(PlayerPrefs.GetString(KEY, "{}")).coins;
Func<UnityEngine.UI.Text> homeN = () => txt(CityBlast.Screens.I.HomeCoinPill.parent, "coinPill", "n");
Action<string> done = extra => { bool ok = note == ""; if (!ok) bad++; say((ok ? "ok   " : "FAIL ") + name[k] + " | save " + CityBlast.Save.D.coins + (extra == "" ? "" : " | " + extra) + (ok ? "" : " |" + note)); k++; st0 = 0; };
Action reset = () => { taps = 0; prev = -1; tOk = -1; tTap = 0; acted = left = ad = false; note = ""; wal = null; frames = 0; moved = 0; pos.Clear(); sca.Clear(); rot.Clear(); hot.Clear(); };
EditorApplication.CallbackFunction cb = null;
Action<string> finish = why => {
  EditorApplication.update -= cb; Application.logMessageReceived -= onLog;
  if (EditorApplication.isPlaying) { try { clear(); CityBlast.Save.D = D0; CityBlast.App.I.ApplyReduceMotion(); CityBlast.App.I.GoHome(0, false, true); } catch (Exception e) { say("cleanup: " + e.Message); } }
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save(); Application.runInBackground = bg0;
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  say("save same " + same + ", console errors " + errs + ", taps not by the EventSystem " + direct + (covered == "" ? "" : " (" + covered.Trim() + ")") + ", " + (EditorApplication.timeSinceStartup - start).ToString("0") + " s");
  say(why != null ? "ERR " + why : "DONE " + (bad == 0 ? "all ok" : bad + " FAIL")); };
cb = () => { try {
  if (!EditorApplication.isPlaying) { finish("Play was stopped at " + (k < name.Count ? name[k] : "the end")); return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (Time.frameCount == lastFrame) return; lastFrame = Time.frameCount;
  if (k >= name.Count) { finish(null); return; }
  char q = kind[k]; string a = act[k]; bool level = q == 'w' || name[k].StartsWith("win") || name[k] == "lose";
  if (st0 == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    reset(); clear(); use(false); t0 = now();
    if (level) CityBlast.App.I.PlayLevel(lvl[k] - 1, true, true); else { CityBlast.App.I.GoHome(0, false, true); if (a == "shop") CityBlast.Screens.I.ShowShop(); }
    st0 = 1; return; }
  if (now() - t0 > 40) { note += " stuck in stage " + st0; done(""); return; }
  if (st0 == 1) {
    if (level ? !ready() : now() - t0 < 0.5f) return;
    if (q == 'w') { win(); wal = txt(on("cleared"), "coinPill", "n"); int paid = want[k] - (a == "x2" ? plus[k] / 2 : 0);
      if (CityBlast.Save.D.coins != paid) note += " paid to " + CityBlast.Save.D.coins + ", want " + paid; if (disk() != paid) note += " on disk " + disk(); if (wal == null) throw new Exception("no wallet on the win card");
      if (!rm[k] && num(wal.text) != 1000) note += " wallet starts at " + wal.text; }
    else if (q == 'd') { mDaily.Invoke(CityBlast.Screens.I, null); tap(btn(on("dailyModal"), "claimDaily"), null); if (CityBlast.Save.D.coins != want[k]) note += " paid to " + CityBlast.Save.D.coins + ", want " + want[k]; if (disk() != want[k]) note += " on disk " + disk();
      if (a == "ball" && CityBlast.SaveData.Get(CityBlast.Save.D.bst, "wreck") != 2) note += " Ball " + CityBlast.SaveData.Get(CityBlast.Save.D.bst, "wreck"); }
    else { string n = name[k];
      if (n == "daily-card" || n == "daily-open") mDaily.Invoke(CityBlast.Screens.I, null); if (n == "daily-open") tap(btn(on("dailyModal"), "claimDaily"), null);
      if (n == "chest-popup") mChest.Invoke(CityBlast.Screens.I, null); if (n.StartsWith("win")) win(); if (n == "lose") { var g = game(); mEnd.Invoke(g, null); fPct.SetValue(g, 0.62f); mLose.Invoke(g, new object[] { null }); } }
    t0 = now(); st0 = 2; return; }
  float t = now() - t0;
  if (q == 'd') {
    if (a == "skip" && !acted && t >= when[k]) { acted = true; var c = on("dailyGiftCeremony"); if (c == null) note += " the gift was gone before the tap"; else tap(btn(c, "blocker"), middle()); }
    if (t < 2.4f) return;
    if (on("dailyGiftCeremony") != null) note += " the gift never closed";
    var w = a == "shop" ? txt(on("shop"), "coinPill", "n") : homeN(); if (w == null) note += " no wallet"; else if (num(w.text) != CityBlast.Save.D.coins) note += " wallet shows " + w.text;
    done(""); return; }
  if (q == 'c' && st0 == 2) {   // every RectTransform against itself one frame earlier, in its parent's space (a child of a moving parent is not counted)
    frames++; if (frames < 4) return;
    if (name[k] == "win-x2" && !acted && t > (rm[k] ? 0.6f : 1.6f)) { acted = true; tap(btn(on("cleared"), "claim2x"), null); }
    if (acted && !ad) { var c = btn(on("mockAdModal"), "completeAd"); if (c != null) { ad = true; c.onClick.Invoke(); } }
    foreach (var r in CityBlast.UI.root.GetComponentsInChildren<RectTransform>()) { int id = r.GetHashCode(); Vector3 p;
      if (pos.TryGetValue(id, out p)) { float dp = (r.localPosition - p).magnitude, ds = (r.localScale - sca[id]).magnitude, dr = Quaternion.Angle(r.localRotation, rot[id]);
        if (dp > 0.05f || ds > 0.0005f || dr > 0.05f) { moved++; string path = r.name; var up = r.parent; for (int i = 0; i < 2 && up != null && up != CityBlast.UI.root; i++, up = up.parent) path = up.name + "/" + path; path = System.Text.RegularExpressions.Regex.Replace(path, "[0-9]+", "#"); int c; hot.TryGetValue(path, out c); hot[path] = c + 1; } }
      pos[id] = r.localPosition; sca[id] = r.localScale; rot[id] = r.localRotation; }
    if (t < 4f) return;
    string top = string.Join(", ", hot.OrderByDescending(h => h.Value).Take(12).Select(h => h.Key + " x" + h.Value).ToArray());
    if (rm[k]) ScreenCapture.CaptureScreenshot("/tmp/cbm/wallet-" + name[k] + ".png"); else if (moved == 0) { bad++; say("FAIL control found nothing on " + name[k]); }
    say((moved > 0 ? "MOVE " : "calm ") + "rm" + (rm[k] ? 1 : 0) + " " + name[k] + " | " + frames + " frames, " + moved + " moves" + (top == "" ? "" : ": " + top));
    st0 = 3; return; }
  // the win card
  if (st0 == 2) {
    var card = on("cleared"); if (card == null) throw new Exception("the win card is gone");
    int v = num(wal.text), save = CityBlast.Save.D.coins;
    if (v < prev) note += " wallet went down " + prev + " > " + v; if (v > save) note += " wallet above the save: " + v; prev = v;
    var cer = card.Find("chestOpenCeremony");
    if (!acted && a != "" && (a == "taps" || a == "skipchest" ? cer != null : t >= when[k])) {
      if (a == "taps") { if (tTap == 0) tTap = t; if (t - tTap > 0.35f) { tTap = t; tap(btn(cer, "blocker"), middle()); if (++taps == 4) acted = true; } }
      else if (a == "skipchest") { if (tTap == 0) tTap = t; if (t - tTap > 0.4f) { acted = true; tap(btn(cer, "skipChest"), null); } }
      else if (a == "x2") { if (cer == null) { acted = true; tap(btn(card, "claim2x"), null); } }
      else if (a == "skip") { acted = true; tap(card.Find("blocker").GetComponent<UnityEngine.UI.Button>(), middle()); }
      else { acted = left = true; tap(btn(card, a), null); t0 = now(); st0 = 3; return; } }
    if (a == "x2" && acted && !ad) { var c = btn(on("mockAdModal"), "completeAd"); if (c != null) { ad = true; c.onClick.Invoke(); } return; }
    if (a == "taps" && cer == null && taps > 0) acted = true;
    bool still = (a == "" || acted) && cer == null && v == save && (a != "x2" || ad);
    if (!still) tOk = -1; else if (tOk < 0) tOk = t;
    if (tOk < 0 ? t < 16f : t - tOk < 1.5f) return;
    if (save != want[k]) note += " save " + save + ", want " + want[k]; if (disk() != save) note += " on disk " + disk(); if (v != save) note += " wallet stays at " + wal.text;
    var cn = txt(card, "coinStage", "n"); if (cn == null || num(cn.text) != plus[k]) note += " card shows " + (cn == null ? "nothing" : cn.text) + ", want +" + plus[k];
    var cr = txt(card, "chestWrap", "cr"); if (cr == null || cr.text != bar[k]) note += " chest bar " + (cr == null ? "nothing" : cr.text) + ", want " + bar[k];
    foreach (var b in new[] { "next", "home" }) { var x = btn(card, b); if (x == null || x.transform.lossyScale.x < 0.5f * CityBlast.UI.root.lossyScale.x) note += " " + b + " cannot be seen"; }
    tTap = tOk < 0 ? t : tOk; tap(btn(card, "home"), null); t0 = now(); st0 = 3; return; }
  // stage 3: the wallet of the next screen
  if (q != 'c') {
    if (t < 1.2f) return;
    if (a == "next") { var g = game(); if (g == null || g.levelIdx != lvl[k]) return; var h = (UnityEngine.UI.Text)fHud.GetValue(CityBlast.Hud.I); if (num(h.text) != CityBlast.Save.D.coins) note += " HUD shows " + h.text; }
    else { if (!CityBlast.Screens.I.HomeVisible) note += " Home did not open"; var h = homeN(); if (h == null || num(h.text) != CityBlast.Save.D.coins) note += " Home shows " + (h == null ? "nothing" : h.text); }
    if (CityBlast.Save.D.coins != want[k]) note += " save " + CityBlast.Save.D.coins + ", want " + want[k];
    done(left ? "left at " + when[k] : "wallet right after " + tTap.ToString("0.0") + " s"); return; }
  if (t > 4.3f) { k++; st0 = 0; }   // calm: the picture is written at the end of the frame
} catch (Exception e) { finish("" + (e.InnerException ?? e) + " at " + (k < name.Count ? name[k] : "?")); } };
System.IO.File.WriteAllText(bak, orig); Application.runInBackground = true; Application.logMessageReceived += onLog; EditorApplication.update += cb;
return name.Count + " cases started; wait for DONE in " + log;
