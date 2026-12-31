// U-290 colour check: the BODY of an MCP execute_code call (Play mode, level already open in Plan via App.I.PlayLevel).
// Not in Assets, Unity never compiles it. For the open level: takes up to 8 plain blocks (non-anchor, non-keep, with a renderer),
// reads the colour the player sees (property block _Color if set, else the shared material), damages each to 50 % hp
// (pierce, cause "blast"), reads again -> CIE76 dE (sRGB -> Lab). Then fails 2 of them and compares every new fragment's colour
// with the block's. Physics fields (mass, hp) are printed so a change outside colour would show.
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var g = typeof(CityBlast.App).GetField("game", BF).GetValue(CityBlast.App.I) as CityBlast.Game;
if (g == null || g.sim == null) return "no game";
var sim = g.sim;
System.Func<Color, Vector3> lab = (c) => {
  System.Func<float,float> lin = (u) => u <= 0.04045f ? u / 12.92f : Mathf.Pow((u + 0.055f) / 1.055f, 2.4f);
  float r = lin(c.r), gg = lin(c.g), b = lin(c.b);
  float X = (0.4124f*r + 0.3576f*gg + 0.1805f*b) / 0.95047f, Y = 0.2126f*r + 0.7152f*gg + 0.0722f*b, Z = (0.0193f*r + 0.1192f*gg + 0.9505f*b) / 1.08883f;
  System.Func<float,float> f = (t) => t > 0.008856f ? Mathf.Pow(t, 1f/3f) : 7.787f*t + 16f/116f;
  return new Vector3(116f*f(Y) - 16f, 500f*(f(X) - f(Y)), 200f*(f(Y) - f(Z))); };
System.Func<CityBlast.Member, Color> seen = (m) => {
  var mpb = new MaterialPropertyBlock(); m.mr.GetPropertyBlock(mpb);
  if (!mpb.isEmpty && mpb.HasColor("_Color")) return mpb.GetColor("_Color");
  return m.mr.sharedMaterial != null ? m.mr.sharedMaterial.color : m.color; };
var pick = new List<CityBlast.Member>();
foreach (var m in sim.blocks) { if (m.anchor || m.prop || m.keep || m.dead || m.d == null || m.mr == null || m.def.isVolatile) continue; pick.Add(m); if (pick.Count >= 8) break; }
string s = "L" + (g.levelIdx + 1) + " blocks " + sim.blocks.Count + " picked " + pick.Count + "\n"; float maxDE = 0;
foreach (var m in pick) {
  Color c0 = seen(m); float hp0 = m.hp, mass0 = m.rb != null ? m.rb.mass : -1;
  sim.Damage(m, m.hp - m.d.hp * 0.5f, true, "blast");
  Color c1 = seen(m); float dE = (lab(c0) - lab(c1)).magnitude; maxDE = Mathf.Max(maxDE, dE);
  s += "  " + m.def.key + " hp " + hp0.ToString("0") + "->" + m.hp.ToString("0") + "/" + m.d.hp.ToString("0") + " dmgVis " + m.damagedVis + " mass " + mass0.ToString("0") + "->" + (m.rb != null ? m.rb.mass : -1).ToString("0")
     + " col #" + ColorUtility.ToHtmlStringRGB(c0) + "->#" + ColorUtility.ToHtmlStringRGB(c1) + " dE " + dE.ToString("0.00") + "\n"; }
float maxFrag = 0; int nf = 0;
for (int i = 0; i < 2 && i < pick.Count; i++) {
  var m = pick[i]; Color bc = m.color; int f0 = sim.frags.Count;
  sim.FailMember(m, "blast");
  for (int k = f0; k < sim.frags.Count; k++) { var f = sim.frags[k]; if (f.mr == null) continue; nf++;
    float dE = (lab(bc) - lab(seen(f))).magnitude; maxFrag = Mathf.Max(maxFrag, dE); }
  s += "  fail " + m.def.key + " frags " + (sim.frags.Count - f0) + " block #" + ColorUtility.ToHtmlStringRGB(bc) + (sim.frags.Count > f0 && sim.frags[f0].mr != null ? " frag #" + ColorUtility.ToHtmlStringRGB(seen(sim.frags[f0])) : "") + "\n"; }
return s + "MAX dE damaged " + maxDE.ToString("0.00") + " | frags " + nf + " max dE vs block colour " + maxFrag.ToString("0.00");
