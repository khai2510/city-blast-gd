// U-334 (build 01/01 22:0x): joins the 6 frames of a u334.cs strip (/tmp/cbm/u334-<tag>-1..6.png) into one JPG row,
// each frame at FRAME_H px high, to /tmp/cbm/u334-strip-<tag>.jpg. Tags from /tmp/cbm/u334-strip-tags.txt (one per line).
// The BODY of an MCP execute_code call (Edit or Play mode). Not in Assets. C# 6.
const int FRAME_H = 900;
string res = "";
foreach (var tag0 in System.IO.File.ReadAllLines("/tmp/cbm/u334-strip-tags.txt")) {
  string tag = tag0.Trim(); if (tag.Length == 0) continue;
  var frames = new List<Texture2D>();
  for (int i = 1; i <= 6; i++) { string p = "/tmp/cbm/u334-" + tag + "-" + i + ".png"; if (!System.IO.File.Exists(p)) continue;
    var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(System.IO.File.ReadAllBytes(p)); frames.Add(t); }
  if (frames.Count == 0) { res += tag + ": no frames; "; continue; }
  int fw = Mathf.RoundToInt(FRAME_H * (float)frames[0].width / frames[0].height), gap = 8;
  var rt = new RenderTexture(fw, FRAME_H, 0, RenderTextureFormat.ARGB32);
  var outT = new Texture2D(frames.Count * fw + (frames.Count - 1) * gap, FRAME_H, TextureFormat.RGB24, false);
  var bg = new Color32[outT.width * outT.height]; for (int i = 0; i < bg.Length; i++) bg[i] = new Color32(20, 20, 24, 255); outT.SetPixels32(bg);
  var prev = RenderTexture.active;
  for (int i = 0; i < frames.Count; i++) {
    Graphics.Blit(frames[i], rt); RenderTexture.active = rt;
    var tmp = new Texture2D(fw, FRAME_H, TextureFormat.RGB24, false); tmp.ReadPixels(new Rect(0, 0, fw, FRAME_H), 0, 0); tmp.Apply();
    outT.SetPixels(i * (fw + gap), 0, fw, FRAME_H, tmp.GetPixels()); UnityEngine.Object.DestroyImmediate(tmp);
  }
  RenderTexture.active = prev; outT.Apply();
  System.IO.File.WriteAllBytes("/tmp/cbm/u334-strip-" + tag + ".jpg", outT.EncodeToJPG(84));
  res += tag + ": " + frames.Count + " frames " + outT.width + "x" + outT.height + "; ";
  rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(outT); foreach (var f in frames) UnityEngine.Object.DestroyImmediate(f);
}
return res;
