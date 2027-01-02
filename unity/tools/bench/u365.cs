// U-365 (b) (PREP 02/01/2027; build 03/01 00:0x: "shoot base", "shoot base2" on one build, "cmp base base2": the noise floor is
// 0.02-0.17 % of the pixels, L1 0.02 L5 0.06 L10 0.17 L12 0.04 L44 0.02, the town's moving cars, people and trees; a look change
// counts above ~0.2 %): the opening picture of a few levels before / after a commit that touches
// Assets/Resources/Shaders (or any other look change), and how much of it changed. The BODY of an MCP execute_code call, loaded
// with the reflection loader (memory bench-loader-reflection). Not in Assets. C# 6.
// Job: the first line of /tmp/cbm/u365-jobs.txt, else "shoot now":
//   shoot <tag> [<pos> ...]   Play mode, App started, Home on screen. Each level (play position; default 1 5 10 12 44, the tester's
//          A/B set of test-20270102-1443.md) fresh, no tutor, in Plan; once the camera has held still 0.5 s (at most 8 s) its view is
//          rendered from Camera.main into a 1080x1920 texture (the 3D view only, no HUD, as clip.cs; the Game view is set to
//          1080x1920 for the run so the rig frames for that shape) -> /tmp/cbm/u365/<tag>/L<pos>.png. A line per level: the slot,
//          the camera position / yaw, the frame's mean colour.
//   cmp <tagA> <tagB> [<pos> ...] [thr=<n>]   any mode (no Play needed): per level the share of pixels whose largest channel
//          difference is > thr (default 12, as that A/B), the mean colour of those pixels in A -> B, their box (x0-x1, y0-y1 in %
//          of the width / height, y from the top), and a mask /tmp/cbm/u365/<A>-<B>-L<pos>.png (changed = red on a dimmed A).
// Noise floor: shoot the same build twice (e.g. "before" and "before2") and cmp them; a look change counts above that.
// A/B of one commit (memory ab-baseline-for-color-fixes): shoot "after" on it; in the worktree `git apply -R` its change,
// refresh_unity, restart Play, shoot "before"; apply it again, refresh, restart Play; then cmp before after.
// Writes /tmp/cbm/u365.txt ("DONE" last). The Game view size and the save go back at the end (also on an error).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var IC = System.Globalization.CultureInfo.InvariantCulture;
string outp = "/tmp/cbm/u365.txt", root = "/tmp/cbm/u365/"; System.IO.Directory.CreateDirectory(root); System.IO.File.WriteAllText(outp, "");
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
string jf = "/tmp/cbm/u365-jobs.txt", line = "shoot now";
if (System.IO.File.Exists(jf)) foreach (var ln in System.IO.File.ReadAllLines(jf)) if (ln.Trim().Length > 0) { line = ln.Trim(); break; }
var arg = line.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
var lv = new List<int>(); int thr = 12;
for (int ai = arg[0] == "cmp" ? 3 : 2; ai < arg.Length; ai++) {
  if (arg[ai].StartsWith("thr=")) thr = int.Parse(arg[ai].Substring(4), IC); else lv.Add(int.Parse(arg[ai], IC)); }
if (lv.Count == 0) lv.AddRange(new[] { 1, 5, 10, 12, 44 });
System.Func<string, Texture2D> load = path => { if (!System.IO.File.Exists(path)) return null; var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(System.IO.File.ReadAllBytes(path)); return t; };
if (arg[0] == "cmp") {
  if (arg.Length < 3) { W("cmp needs two tags"); W("DONE"); return "cmp needs two tags"; }
  string a = arg[1], b = arg[2]; int bad = 0;
  W("cmp " + a + " " + b + " thr " + thr);
  foreach (int pos in lv) {
    var ta = load(root + a + "/L" + pos + ".png"); var tb = load(root + b + "/L" + pos + ".png");
    if (ta == null || tb == null || ta.width != tb.width || ta.height != tb.height) { W("L" + pos + " MISSING or size differs"); bad++;
      if (ta != null) UnityEngine.Object.DestroyImmediate(ta); if (tb != null) UnityEngine.Object.DestroyImmediate(tb); continue; }
    var pa = ta.GetPixels32(); var pb = tb.GetPixels32(); int w = ta.width, h = ta.height, n = 0;
    long ar = 0, ag = 0, ab = 0, br = 0, bg = 0, bb = 0; int x0 = w, x1 = -1, y0 = h, y1 = -1;
    var mask = new Color32[pa.Length];
    for (int i = 0; i < pa.Length; i++) {
      var ca = pa[i]; var cb2 = pb[i];
      int d = Mathf.Max(Mathf.Abs(ca.r - cb2.r), Mathf.Max(Mathf.Abs(ca.g - cb2.g), Mathf.Abs(ca.b - cb2.b)));
      if (d > thr) { n++; ar += ca.r; ag += ca.g; ab += ca.b; br += cb2.r; bg += cb2.g; bb += cb2.b;
        int x = i % w, y = i / w; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y;
        mask[i] = new Color32(255, 0, 0, 255); }
      else { byte v = (byte)((ca.r + ca.g + ca.b) / 6); mask[i] = new Color32(v, v, v, 255); } }
    string s = "L" + pos + " changed " + (100.0 * n / pa.Length).ToString("0.00", IC) + " %";
    if (n > 0) s += " mean " + (ar / n) + "," + (ag / n) + "," + (ab / n) + " -> " + (br / n) + "," + (bg / n) + "," + (bb / n)
      + " box x " + (100f * x0 / w).ToString("0", IC) + "-" + (100f * x1 / w).ToString("0", IC) + " y " + (100f * (h - 1 - y1) / h).ToString("0", IC) + "-" + (100f * (h - 1 - y0) / h).ToString("0", IC) + " %";
    W(s);
    var tm = new Texture2D(w, h, TextureFormat.RGBA32, false); tm.SetPixels32(mask); tm.Apply();
    System.IO.File.WriteAllBytes(root + a + "-" + b + "-L" + pos + ".png", tm.EncodeToPNG());
    UnityEngine.Object.DestroyImmediate(tm); UnityEngine.Object.DestroyImmediate(ta); UnityEngine.Object.DestroyImmediate(tb); }
  W("DONE"); return "cmp " + lv.Count + " levels, " + bad + " missing";
}
if (arg[0] != "shoot" || arg.Length < 2) { W("unknown job: " + line); W("DONE"); return "unknown job: " + line; }
if (!EditorApplication.isPlaying) { W("shoot needs Play mode"); W("DONE"); return "shoot needs Play mode"; }
string tag = arg[1]; string dir = root + tag + "/"; System.IO.Directory.CreateDirectory(dir);
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", BF); var mEnd = tG.GetMethod("EndTutor", BF);
if (fGame == null) return "App.game was renamed";
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
// ---- Game view size (as u334.cs)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), gi = -1;
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "u365 " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); gv.Repaint(); };
const int RW = 1080, RH = 1920;
RenderTexture rt = null; Texture2D tex = null;
System.Action clean = () => {
  if (rt != null) { rt.Release(); UnityEngine.Object.DestroyImmediate(rt); rt = null; } if (tex != null) { UnityEngine.Object.DestroyImmediate(tex); tex = null; }
  pSel.SetValue(gv, gi0, null); gv.Repaint();
  CityBlast.LivesConfig.On = livesOn0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
setSize(RW, RH);
int k = 0, stage = 0, lastF = -1; double t0 = 0, still0 = 0; Vector3 camP = Vector3.zero; Quaternion camQ = Quaternion.identity;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
    if (!EditorApplication.isPlaying) { clean(); EditorApplication.update -= cb; return; }
    EditorApplication.isPaused = false;
    if (Time.frameCount == lastF) return; lastF = Time.frameCount;
    if (k >= lv.Count) { CityBlast.App.I.GoHome(0, true, true); clean(); W("DONE"); EditorApplication.update -= cb; return; }
    int pos = lv[k];
    if (stage == 0) { if (now() - t0 < 1.0 && k > 0) return;
      var sd = CityBlast.Save.D; sd.level = Mathf.Max(sd.level, pos); CityBlast.Save.Write();
      CityBlast.App.I.PlayLevel(pos - 1, true, true); t0 = now(); stage = 1; return; }
    var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
    if (g == null || g.levelIdx != pos - 1 || g.L == null) { if (now() - t0 > 60) { W("L" + pos + " NOLOAD"); k++; stage = 0; } return; }
    var cam = Camera.main;
    if (stage == 1) {   // in Plan, then wait for a still camera
      if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 1.5) { if (now() - t0 > 45) { W("L" + pos + " NOPLAN"); k++; stage = 0; t0 = now(); } return; }
      if (mEnd != null) mEnd.Invoke(g, null);
      camP = cam.transform.position; camQ = cam.transform.rotation; still0 = now(); t0 = now(); stage = 2; return; }
    if (stage == 2) {
      if ((cam.transform.position - camP).sqrMagnitude > 1e-6f || Quaternion.Angle(cam.transform.rotation, camQ) > 0.01f) { camP = cam.transform.position; camQ = cam.transform.rotation; still0 = now(); }
      if (now() - still0 < 0.5 && now() - t0 < 8.0) return;
      if (rt == null) { rt = new RenderTexture(RW, RH, 24) { antiAliasing = 4 }; tex = new Texture2D(RW, RH, TextureFormat.RGBA32, false); }
      cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
      var was = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, RW, RH), 0, 0); tex.Apply(); RenderTexture.active = was;
      System.IO.File.WriteAllBytes(dir + "L" + pos + ".png", tex.EncodeToPNG());
      var px = tex.GetPixels32(); long r = 0, gg = 0, bb = 0; foreach (var c in px) { r += c.r; gg += c.g; bb += c.b; }
      W("L" + pos + " slot " + g.L.slot + " cam " + cam.transform.position.x.ToString("0.00", IC) + "," + cam.transform.position.y.ToString("0.00", IC) + "," + cam.transform.position.z.ToString("0.00", IC)
        + " yaw " + cam.transform.eulerAngles.y.ToString("0.0", IC) + (now() - t0 >= 8.0 ? " (camera never still)" : "")
        + " mean " + (r / px.Length) + "," + (gg / px.Length) + "," + (bb / px.Length) + " -> " + dir + "L" + pos + ".png");
      k++; stage = 0; t0 = now(); return; }
  } catch (System.Exception e) { W("ERR " + e); clean(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "shoot " + tag + " " + lv.Count + " levels";
