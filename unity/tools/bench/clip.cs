// U-124 / U-126 clips: the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it.
// Jobs: /tmp/cbm/clip.txt, one per line "<level> <volley plan A|B|0> <chain 1|0> <out.mp4>". The level's own plan, all in ONE BLAST. 540x960, 60 fps, 12 s, SILENT: the sound track is written but AudioRenderer gave only zeros here on 21/12 (cause not found; the Editor's Mute Audio is lifted while it records).
// The 3D view only (no HUD: the camera is rendered into a texture). Time runs on Time.captureFramerate, so the clip is smooth whatever the Mac does;
// it says nothing about fps. Result: /tmp/cbm/clip-out.txt, last line DONE or ERR. Volley is put back to 'A' / chain on at the end.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string o = "/tmp/cbm/clip-out.txt"; System.IO.File.WriteAllText(o, "");
var jobs = System.IO.File.ReadAllLines("/tmp/cbm/clip.txt"); int k = 0, stage = 0, lastF = -1, n = 0, blastAt = 0; double t0 = 0; float g0 = 0; const int W = 540, H = 960, FPS = 60, LEN = 720; float us = 0, peak = 0; int bad = 0; bool muted = EditorUtility.audioMasterMute;
RenderTexture rt = null; Texture2D tex = null; UnityEditor.Media.MediaEncoder enc = null; int ch = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
System.Action clean = () => { EditorUtility.audioMasterMute = muted; Time.captureFramerate = 0; if (enc != null) { AudioRenderer.Stop(); enc.Dispose(); enc = null; } if (rt != null) { rt.Release(); UnityEngine.Object.DestroyImmediate(rt); rt = null; } if (tex != null) { UnityEngine.Object.DestroyImmediate(tex); tex = null; } CityBlast.Volley.plan = 'A'; CityBlast.Volley.chain = true; };
EditorApplication.CallbackFunction cb = null;
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; clean(); return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (Time.frameCount == lastF) return; lastF = Time.frameCount;
  if (k >= jobs.Length) { clean(); System.IO.File.AppendAllText(o, "DONE\n"); EditorApplication.update -= cb; return; }
  var j = jobs[k].Split(' '); int lv = int.Parse(j[0]);
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv - 1, true, true); t0 = EditorApplication.timeSinceStartup; stage = 1; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv - 1 || g.L == null) return;
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || EditorApplication.timeSinceStartup - t0 < 4) return;
    mEnd.Invoke(g, null); int placed = 0;
    foreach (var kv in g.L.plan) { var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0; if ((bool)mPlace.Invoke(g, new object[]{ m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) placed++; }
    CityBlast.Volley.plan = j[1][0]; CityBlast.Volley.chain = j[2] == "1";
    System.IO.File.AppendAllText(o, jobs[k] + " placed " + placed);
    rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
    var va = new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(FPS), width = W, height = H, includeAlpha = false, bitRateMode = UnityEditor.VideoBitrateMode.Medium };
    var aa = new UnityEditor.Media.AudioTrackAttributes { sampleRate = new UnityEditor.Media.MediaRational(AudioSettings.outputSampleRate), channelCount = (ushort)ch, language = "en" };
    enc = new UnityEditor.Media.MediaEncoder(j[3], va, aa); EditorUtility.audioMasterMute = false; Time.captureFramerate = FPS; AudioRenderer.Start(); n = 0; us = 0; peak = 0; bad = 0; blastAt = 0; stage = 2; return; }
  // stage 2: one player frame = one picture + its sound
  var cam = Camera.main; cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
  var was = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = was; enc.AddFrame(tex);
  int sc = AudioRenderer.GetSampleCountForCaptureFrame() * ch;
  if (sc > 0) { var buf = new Unity.Collections.NativeArray<float>(sc, Unity.Collections.Allocator.Temp); bool ok = AudioRenderer.Render(buf); if (!ok) bad++; for (int i = 0; i < sc; i++) peak = Mathf.Max(peak, Mathf.Abs(buf[i])); enc.AddSamples(buf); buf.Dispose(); }
  n++;
  us += Time.unscaledDeltaTime;
  if (n == 40) { g0 = g.sim.gameT; mBlast.Invoke(g, null); }
  if (n >= LEN) { System.IO.File.AppendAllText(o, " frames " + n + " sound peak " + peak.ToString("0.000") + " bad " + bad + " mute " + EditorUtility.audioMasterMute + " unscaled s " + us.ToString("0.0") + " game s after BLAST " + (g.sim.gameT - g0).ToString("0.00") + " score " + (g.sim.Score() * 100).ToString("0.0") + "\n"); clean(); k++; stage = 0; }
} catch (System.Exception e) { System.IO.File.AppendAllText(o, "ERR " + e + "\n"); EditorApplication.update -= cb; try { clean(); } catch (System.Exception) { } } };
EditorApplication.update += cb; return "on " + jobs.Length;
