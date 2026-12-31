// U-293 (sound round 2): the BODY of an MCP execute_code call (Play mode, App started, Home on screen). Not in Assets.
// For each level of LV: a big BLAST = the whole plan in one wave + every TNT left stacked on the plan's spots, run twice:
//   run "off" = AudioLimiter.on false (the mix as it was: "before"), run "on" = limiter on ("after").
// Per run, from BLAST to +7 s: mix peak before / after the limiter (AudioLimiter meters, dBFS), samples over -1 dBFS,
//   min limiter gain, AudioListener.GetOutputData peak (cross-check, after the limiter), most pool voices at once, material
//   starts dropped by the 3-per-150-ms rule, bucket drops, music duck: ms to reach -11 dB and ms back to -1 dB, FPS.
// Then the switches: Sound off during a BLAST -> voices still playing next frame (want 0); Music off -> ms until music volume
//   < 0.01 (want <= 200); both put back. Save put back at the end. Writes /tmp/cbm/u293.txt ("DONE" last line).
Application.runInBackground = true;
var F = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
int[] LV = { 8, 15, 31, 41 };
var tG = typeof(CityBlast.Game); var tA = typeof(CityBlast.AudioMan);
var fGame = typeof(CityBlast.App).GetField("game", F);
var mBlast = tG.GetMethod("Blast", F); var mPlace = tG.GetMethod("Place", F); var mEnd = tG.GetMethod("EndTutor", F); var fStock = tG.GetField("stock", F);
var fPool = tA.GetField("pool", F); var fMusA = tA.GetField("musA", F);
string outp = "/tmp/cbm/u293.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
CityBlast.Save.D.mute = false; CityBlast.Save.D.music = true;
System.Action<string> Wr = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<float, string> db = v => v <= 1e-6f ? "-inf" : (20f * Mathf.Log10(v)).ToString("0.00");
var A = CityBlast.AudioMan.I; var Lm = A.limiter;
Wr("u293 outputSampleRate " + AudioSettings.outputSampleRate + " limiter " + (Lm != null));
var buf = new float[1024];
Wr("editor audio muted (GetOutputData reads 0 then) " + EditorUtility.audioMasterMute);
int li = 0, run = 0, stage = 0, placedN = 0; double t0 = now(), tB = 0; int frames = 0;
float gopk = 0; int maxV = 0, mat0 = 0, lim0 = 0; double duckIn = -1, duckOut = -1; bool wasDucked = false;
System.Func<int> voices = () => { int n = 0; foreach (var s in (AudioSource[])fPool.GetValue(A)) if (s != null && s.isPlaying) n++; return n; };
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, int> placeAll = g => {
  int placed = 0;
  for (int pass = 0; pass < 8; pass++) {
    for (int i = 0; i < g.L.plan.Count; i++) {
      if ((int)fStock.GetValue(g) <= 0) return placed;
      var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
      var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
      if ((bool)mPlace.Invoke(g, new object[] { m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++;
    }
    if (pass == 0 && g.L.plan.Count == 0) break;
  }
  return placed; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  var g = game(); double dt = now() - t0;
  System.Action<int> next = s => { stage = s; t0 = now(); };
  if (stage == 0) { if (li >= LV.Length) { next(20); return; } CityBlast.App.I.PlayLevel(LV[li] - 1, true, true); next(1); return; }
  if (stage == 1) {
    if (g == null || g.levelIdx != LV[li] - 1 || g.sim == null || g.phase != CityBlast.Game.Phase.Plan) { if (dt > 60) { Wr("L" + LV[li] + " NOLOAD"); li++; next(0); } return; }
    if (dt < 2.5) return;
    if (mEnd != null) mEnd.Invoke(g, null);
    Lm.on = run == 1; Lm.ResetMeters(); int placed = placeAll(g); placedN = placed; next(3); return; }
  // build 01/01: the bench puts every TNT in ONE frame, so 12+ "place" sounds start on the same sample (in phase, +19.6 dBFS):
  //   a player cannot do that. Wait for them to ring out, then meter the BLAST alone.
  if (stage == 3) {
    if (dt < 2.5) return; int placed = placedN;
    Wr("L" + LV[li] + " run " + (run == 1 ? "on" : "off") + " placed " + placed + " TNT (plan " + g.L.plan.Count + ")");
    Wr("  (bench only: all placed in one frame, place sounds peak in " + db(Lm.peakIn) + " out " + db(Lm.peakOut) + " dBFS)");
    Lm.on = run == 1; Lm.ResetMeters(); gopk = 0; maxV = 0; mat0 = A.matDropped; lim0 = A.limited; duckIn = -1; duckOut = -1; wasDucked = false; frames = 0;
    mBlast.Invoke(g, null); tB = now(); next(2); return; }
  if (stage == 2) {
    frames++;
    for (int c = 0; c < 2; c++) { AudioListener.GetOutputData(buf, c); for (int i = 0; i < buf.Length; i++) { float a = Mathf.Abs(buf[i]); if (a > gopk) gopk = a; } }
    int v = voices(); if (v > maxV) maxV = v;
    float d = A.DuckDb, tt = (float)(now() - tB);
    if (duckIn < 0 && d <= -11f) { duckIn = tt; wasDucked = true; }
    if (wasDucked && duckOut < 0 && d >= -1f) duckOut = tt;
    if (now() - tB < 7.0) return;
    Wr("  peak in " + db(Lm.peakIn) + " dBFS, out " + db(Lm.peakOut) + " dBFS, overs " + Lm.overs + ", min gain " + db(Lm.minGain) + " dB, GetOutputData " + db(gopk)
      + " | voices max " + maxV + " | mat dropped " + (A.matDropped - mat0) + ", bucket+mat limited " + (A.limited - lim0)
      + " | duck -11 dB at " + (duckIn < 0 ? "never" : (duckIn * 1000).ToString("0") + " ms") + (duckOut < 0 ? "" : ", back to -1 dB at " + (duckOut * 1000).ToString("0") + " ms (from BLAST)")
      + " | fps " + (frames / 7.0).ToString("0.0") + " phase " + (g != null ? g.phase.ToString() : "?"));
    Lm.on = true;
    run++; if (run > 1) { run = 0; li++; } next(0); return; }
  // switches: L8 again, BLAST, Sound off 1 s after
  if (stage == 20) { CityBlast.App.I.PlayLevel(LV[0] - 1, true, true); next(21); return; }
  if (stage == 21) {
    if (g == null || g.levelIdx != LV[0] - 1 || g.sim == null || g.phase != CityBlast.Game.Phase.Plan) { if (dt > 60) { Wr("switch NOLOAD"); next(30); } return; }
    if (dt < 2.5) return; if (mEnd != null) mEnd.Invoke(g, null); placeAll(g); mBlast.Invoke(g, null); next(22); return; }
  if (stage == 22) { if (dt < 1.0) return; Wr("Sound off: voices playing before " + voices()); CityBlast.Save.D.mute = true; next(23); return; }
  if (stage == 23) { if (dt < 0.05) return; Wr("  voices playing after 1 frame+ " + voices() + " (want 0)"); next(24); return; }
  if (stage == 24) { if (dt < 1.0) return; CityBlast.Save.D.mute = false; CityBlast.Save.D.music = false; next(25); return; }
  if (stage == 25) { var mu = (AudioSource)fMusA.GetValue(A); if (mu.volume >= 0.01f && dt < 3) return; Wr("Music off: music volume < 0.01 after " + (dt * 1000).ToString("0") + " ms (want <= 200)"); CityBlast.Save.D.music = true; next(26); return; }
  if (stage == 26) { var mu = (AudioSource)fMusA.GetValue(A); if (dt < 1.0) return; Wr("Music on: volume after 1 s " + mu.volume.ToString("0.000") + " playing " + mu.isPlaying); next(30); return; }
  if (stage == 30) {
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); Lm.on = true;
    Wr("DONE"); EditorApplication.update -= cb; return; }
  } catch (System.Exception e) { Wr("EXC " + e); Lm.on = true; EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "u293 started";
