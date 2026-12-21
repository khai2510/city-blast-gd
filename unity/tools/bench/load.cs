// Level load time + native leak bench (U-103 / U-104): the BODY of an MCP execute_code call (Play mode, any screen). Not in Assets.
// Writes /tmp/cbm/load.txt, last line DONE (or ERR ...). Plays no TNT, but PlayLevel does open levels: back up the save first.
// Part 1 (U-104): L5, L8, L10, L20, L30, 7 loads each way, cloneDecor off / on in turn; ms = Sim.Build stages + the whole PlayLevel call.
// Part 2 (U-103): visits the same 5 levels twice, counts, visits them 10 more times, counts again; every delta must be 0.
Application.runInBackground = true;
string o = "/tmp/cbm/load.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(o, "");
int[] lv = { 4, 7, 9, 19, 29 }; const int REP = 7;   // level indices (slot - 1)
int step = 0, wait = 0, lastFrame = -1; int[] n0 = null; var ms = new List<float[]>();
EditorApplication.CallbackFunction cb = null;
// not FindFirstObjectByType: the old level's Game is still there until the end of the frame
var gf = typeof(CityBlast.App).GetField("game", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
System.Func<int[]> count = () => new[] { Resources.FindObjectsOfTypeAll<Material>().Length, Resources.FindObjectsOfTypeAll<Mesh>().Length,
  Resources.FindObjectsOfTypeAll<Texture2D>().Length, Resources.FindObjectsOfTypeAll<PhysicsMaterial>().Length, Resources.FindObjectsOfTypeAll<GameObject>().Length };
System.Func<int, float> play = idx => { var w = System.Diagnostics.Stopwatch.StartNew(); CityBlast.App.I.PlayLevel(idx, true, true); return (float)w.Elapsed.TotalMilliseconds; };
int T1 = lv.Length * REP * 2, T2 = T1 + lv.Length * 2, T3 = T2 + lv.Length * 2;
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); if (Time.frameCount == lastFrame) return; lastFrame = Time.frameCount;
  if (wait-- > 0) return; wait = 6;   // let Destroy() and the backdrop's skin pass of the last level finish
  if (step < T1) {
    int li = step / (REP * 2), k = step % (REP * 2); bool on = k % 2 == 1; CityBlast.Sim.cloneDecor = on;
    float all = play(lv[li]); var s = ((CityBlast.Game)gf.GetValue(CityBlast.App.I)).sim;
    if (k == 0) ms.Clear(); ms.Add(new[] { on ? 1f : 0f, all, s.msBodies, s.msDecor, s.msBonds, s.msSettle });
    if (k == REP * 2 - 1) for (int c = 0; c < 2; c++) {
      string line = "L" + (lv[li] + 1) + (c == 1 ? " clone" : " old  ") + " median ms:"; string[] nm = { "", "PlayLevel", "bodies", "decor", "bonds", "settle" };
      for (int f = 1; f < 6; f++) { var v = new List<float>(); foreach (var a in ms) if ((int)a[0] == c) v.Add(a[f]); v.Sort(); line += " " + nm[f] + " " + v[v.Count / 2].ToString("0.0"); }
      System.IO.File.AppendAllText(o, line + "\n"); }
    step++; return; }
  CityBlast.Sim.cloneDecor = true;
  if (step == T2 && n0 == null) { n0 = count(); return; }
  if (step < T3) { play(lv[step % lv.Length]); step++; return; }
  var n1 = count();
  System.IO.File.AppendAllText(o, "delta after 10 loads: Material " + (n1[0] - n0[0]) + " Mesh " + (n1[1] - n0[1]) + " Texture2D " + (n1[2] - n0[2]) + " PhysicsMaterial " + (n1[3] - n0[3]) + " GameObject " + (n1[4] - n0[4])
    + " (total " + n1[0] + " / " + n1[1] + " / " + n1[2] + " / " + n1[3] + " / " + n1[4] + ")\nDONE\n");
  EditorApplication.update -= cb;
  } catch (System.Exception e) { CityBlast.Sim.cloneDecor = true; System.IO.File.AppendAllText(o, "ERR " + e + "\n"); EditorApplication.update -= cb; } };
EditorApplication.update += cb; return "on";
