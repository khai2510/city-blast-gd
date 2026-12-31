// U-270 blind-play driver: the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it.
// Plays like a person: taps go through Game.Aim on SCREEN points (never L.plan / L.sol). Commands: write ONE line to
// /tmp/u270/cmd.txt "<seq> <verb> [args]"; the driver runs it once, appends "ACK <seq> ..." to /tmp/u270/out.txt and saves
// /tmp/u270/s<seq>.png (what the player sees). Verbs:
//   load <lv>            open level lv (retry, no pick), wait for Plan; prints frame (viewport box of every non-anchor block)
//   stand                wait in Plan until sim gameT >= 10 s; prints bonds alive and per-building down counts
//   tap fx,fy fx,fy ..   screen fractions, origin top-left of the screenshot; each one goes Aim -> Place
//   blast [net]          (net = arm the Safety Net for this BLAST, like the chip) fire, wait for the next Plan or the end
//   turn <+1|-1>         a quarter-turn swipe of the camera
//   end                  close the level (GoHome) and put the save back (backed up at the first command)
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var fWave = tG.GetField("wave", BF); var fStock = tG.GetField("stock", BF);
var mPlace = tG.GetMethod("Place", BF); var mAim = tG.GetMethod("Aim", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var fNet = tG.GetField("netOn", BF); var fRig = tG.GetField("rig", BF);
string dir = "/tmp/u270/"; System.IO.Directory.CreateDirectory(dir);
string outp = dir + "out.txt", cf = dir + "cmd.txt", bak = dir + "save.bak";
if (!System.IO.File.Exists(bak)) System.IO.File.WriteAllText(bak, PlayerPrefs.GetString(CityBlast.Save.Key, ""));
string lastCmd = System.IO.File.Exists(cf) ? System.IO.File.ReadAllText(cf) : "";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game, string> bld = (g) => {
  var tot = new SortedDictionary<string,int>(); var dn = new Dictionary<string,int>();
  foreach (var b in g.sim.blocks) { if (b.anchor || b.prop || b.d == null) continue; string q = b.keep ? "KEEP" : b.d.bid; if (string.IsNullOrEmpty(q)) q = "?";
    int v; tot.TryGetValue(q, out v); tot[q] = v+1; if (b.dead || b.spawn.y - b.P.y > 1.5f) { dn.TryGetValue(q, out v); dn[q] = v+1; } }
  string s = ""; foreach (var kv in tot) { int v; dn.TryGetValue(kv.Key, out v); s += " " + kv.Key + ":" + v + "/" + kv.Value; } return s; };
System.Func<CityBlast.Game, string> st = (g) => "wave " + fWave.GetValue(g) + " tnt " + fStock.GetValue(g) + " score " + (g.sim.Score()*100).ToString("0.0")
  + " k " + (g.sim.Collateral()*100).ToString("0.0") + " phase " + g.phase + bld(g);
string seq = "", verb = ""; string[] args = new string[0]; int stage = 0; double t0 = 0; int w0 = 0;
EditorApplication.CallbackFunction cb = null;
System.Action<string> ack = (s) => { System.IO.File.AppendAllText(outp, "ACK " + seq + " " + verb + " " + s + "\n"); ScreenCapture.CaptureScreenshot(dir + "s" + seq + ".png"); stage = 0; };
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (stage == 0) {
    string c = System.IO.File.Exists(cf) ? System.IO.File.ReadAllText(cf) : "";
    if (c == lastCmd || !c.EndsWith("\n")) return;
    lastCmd = c; var p = c.Trim().Split(' '); seq = p[0]; verb = p.Length > 1 ? p[1] : ""; args = new string[System.Math.Max(0, p.Length - 2)];
    System.Array.Copy(p, 2, args, 0, args.Length); stage = 1; t0 = now(); w0 = g == null ? 0 : (int)fWave.GetValue(g);
    if (verb == "load") { CityBlast.App.I.PlayLevel(int.Parse(args[0]) - 1, true, true); return; }
    if (verb == "end") { if (g != null) CityBlast.App.I.GoHome(0, false, true); PlayerPrefs.SetString(CityBlast.Save.Key, System.IO.File.ReadAllText(bak)); PlayerPrefs.Save(); CityBlast.Save.Load(); ack("save restored " + PlayerPrefs.GetString(CityBlast.Save.Key, "").Length); EditorApplication.update -= cb; return; }
    return; }
  if (verb == "load") {
    if (g == null || g.levelIdx != int.Parse(args[0]) - 1 || g.L == null || g.phase != CityBlast.Game.Phase.Plan || (int)fWave.GetValue(g) < 1 || now() - t0 < 2.5) { if (now() - t0 > 60) ack("NOLOAD"); return; }
    if (mEnd != null) mEnd.Invoke(g, null);
    var cam = Camera.main; float x0=9,x1=-9,y0=9,y1=-9;
    foreach (var m in g.sim.blocks) { if (m.anchor || m.go == null) continue; foreach (var r in m.go.GetComponentsInChildren<Renderer>()) { var b = r.bounds;
      for (int i=0;i<8;i++){ var v = cam.WorldToViewportPoint(new Vector3((i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z)); x0=Mathf.Min(x0,v.x);x1=Mathf.Max(x1,v.x);y0=Mathf.Min(y0,v.y);y1=Mathf.Max(y1,v.y);} } }
    ack("cam " + cam.pixelWidth + "x" + cam.pixelHeight + " x " + x0.ToString("0.000") + ".." + x1.ToString("0.000") + " y " + y0.ToString("0.000") + ".." + y1.ToString("0.000") + " bonds " + g.sim.alivBonds + " | " + st(g)); return; }
  if (g == null) { ack("NOGAME"); return; }
  if (verb == "stand") { if (g.sim.gameT < 10 && now() - t0 < 60) return; ack("gameT " + g.sim.gameT.ToString("0.0") + " bonds " + g.sim.alivBonds + " | " + st(g)); return; }
  if (verb == "turn") { var rig = fRig.GetValue(g); var fy = rig.GetType().GetField("baseYaw", BF); fy.SetValue(rig, (float)fy.GetValue(rig) + int.Parse(args[0]) * Mathf.PI / 2);
    if (stage == 1) { stage = 2; t0 = now(); return; } if (now() - t0 < 1.2) return; ack(st(g)); return; }
  if (verb == "tap") { var cam = Camera.main; int ok = 0; string miss = "";
    foreach (var a in args) { var xy = a.Split(','); var sp = new Vector2(float.Parse(xy[0]) * cam.pixelWidth, (1f - float.Parse(xy[1])) * cam.pixelHeight);
      var oa = new object[]{ sp, null, null, null, null }; mAim.Invoke(g, oa); var m = oa[1] as CityBlast.Member;
      if (m != null && (bool)mPlace.Invoke(g, new object[]{ m, (Vector3)oa[2], (Vector3)oa[3] })) ok++; else miss += " " + a + (m == null ? "(air)" : m.keep ? "(keep)" : "(no)"); }
    ack("placed " + ok + "/" + args.Length + (miss != "" ? " miss" + miss : "") + " | " + st(g)); return; }
  if (verb == "blast") {
    if (stage == 1) { if (args.Length > 0 && args[0] == "net") fNet.SetValue(g, true); mBlast.Invoke(g, null); stage = 2; t0 = now(); return; }
    int w = (int)fWave.GetValue(g);
    if (g.phase == CityBlast.Game.Phase.Done) { if (stage == 2) { stage = 3; t0 = now(); return; } if (now() - t0 < 1.5) return;
      float s = g.sim.Score(), k = g.sim.Collateral(); ack((s >= g.L.target && k <= g.L.keepMax ? "WIN" : k > g.L.keepMax ? "OOPS" : "LOSE") + " | " + st(g)); return; }
    if (g.phase == CityBlast.Game.Phase.Plan && w > w0) { ack("next | " + st(g)); return; }
    if (now() - t0 > 120) ack("TIMEOUT | " + st(g)); return; }
  ack("unknown verb");
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR " + e + "\n"); stage = 0; }
};
EditorApplication.update += cb;
return "u270 on, save " + PlayerPrefs.GetString(CityBlast.Save.Key, "").Length;
