// U-188 (build 23/12 06:1x), U-223 (build 23/12 12:3x: swing waits 2 s, prints kills/energy of the U-223 arc): Ball through the player's path. The BODY of an MCP execute_code call (Play mode); not in Assets.
// Jobs: /tmp/cbm/ball-jobs.txt "<level>:<sx>,<sy>[;<sx>,<sy>...][:shot]" (screen fractions of the Game view, one swing each, 6 s apart).
// Each swing: Boosters.Add("wreck", 1) + Chip("wreck") when not armed (one Ball = 2 swings), Tap(screen). Prints dead members per building 0.3 s after the hit and 6 s after
// the last swing, plus score. Results /tmp/cbm/ball-out.txt, DONE at the end. Back up the save first (booster stock changes).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mChip = tG.GetMethod("Chip", BF, null, new[]{ typeof(string) }, null); var mTap = tG.GetMethod("Tap", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string outp = "/tmp/cbm/ball-out.txt"; System.IO.File.WriteAllText(outp, "");
var jobs = new List<string>(System.IO.File.ReadAllText("/tmp/cbm/ball-jobs.txt").Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
int k = 0, stage = 0, sw = 0; double t0 = 0; string log = "";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game, string> bld = (g) => {
  var tot = new SortedDictionary<string,int>(); var dn = new Dictionary<string,int>();
  foreach (var b in g.sim.blocks) { if (b.anchor || b.prop || b.d == null) continue; string q = b.keep ? "KEEP" : b.d.bid; if (string.IsNullOrEmpty(q)) q = "?";
    int v; tot.TryGetValue(q, out v); tot[q] = v+1; if (b.dead || b.spawn.y - b.P.y > 1.5f) { dn.TryGetValue(q, out v); dn[q] = v+1; } }
  string s = ""; foreach (var kv in tot) { int v; dn.TryGetValue(kv.Key, out v); s += " " + kv.Key + ":" + v + "/" + kv.Value; } return s; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false;
  if (k >= jobs.Count) { System.IO.File.AppendAllText(outp, "DONE\n"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); var pts = pr[1].Split(';'); string shot = pr.Length > 2 ? pr[2] : "";
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv-1, true, true); t0 = now(); stage = 1; sw = 0; log = ""; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv-1 || g.L == null) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOLOAD\n"); k++; stage = 0; } return; }
  if (stage == 1) {   // swing sw when in Plan
    if (g.phase != CityBlast.Game.Phase.Plan || now()-t0 < (sw == 0 ? 2.5 : 6)) { if (now()-t0 > 40) { log += " NOPLAN"; stage = 3; } return; }
    if (sw == 0 && mEnd != null) mEnd.Invoke(g, null);
    if (sw == 0 && shot != "") ScreenCapture.CaptureScreenshot("/tmp/cbm/"+shot+"-plan.png");
    if (sw > 0) log += " | after"+sw+" "+(g.sim.Score()*100).ToString("0.0")+bld(g);
    if (sw >= pts.Length) { stage = 3; return; }
    if ((string)tG.GetField("armed", BF).GetValue(g) != "wreck") { CityBlast.Boosters.Add("wreck", 1); mChip.Invoke(g, new object[]{ "wreck" }); }   // one Ball = 2 swings: re-arm only when spent
    var xy = pts[sw].Split(','); var cam = Camera.main;
    var scr = new Vector2(float.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture) * cam.pixelWidth, float.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture) * cam.pixelHeight);
    mTap.Invoke(g, new object[]{ scr }); sw++; t0 = now(); stage = 2; log += " swing"+sw+"@"+pts[sw-1]+" phase "+g.phase; return; }
  if (stage == 2) { if (now()-t0 < 2.0) return; log += " hit+2 kills "+g.lastBallKills+" e "+g.lastBallEnergy.ToString("0.00")+bld(g); if (shot != "") ScreenCapture.CaptureScreenshot("/tmp/cbm/"+shot+"-s"+sw+".png"); stage = 1; return; }
  if (stage == 3) { System.IO.File.AppendAllText(outp, jobs[k]+" score "+(g.sim.Score()*100).ToString("0.0")+" keepHit "+(g.sim.Collateral()*100).ToString("0.0")+bld(g)+" ||"+log+"\n"); k++; stage = 0; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR "+e+"\n"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count;
