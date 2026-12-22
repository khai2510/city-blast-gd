// U-135(6) check: the BODY of an MCP execute_code call (Play mode, plan phase, TNT already placed). Read only: places nothing, saves nothing.
// Every unfired TNT counts in exactly one shown picture (U-203: one picture per stack on one spot; pictures of two spots may sit close). Call it one frame or more after the last TNT.
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var g = UnityEngine.Object.FindAnyObjectByType<CityBlast.Game>();
if (g == null) return "no level open";
var tC = tG.GetNestedType("Charge", BF);
Func<object, string, object> get = (c, f) => tC.GetField(f, BF).GetValue(c);
int unfired = 0, sum = 0; var at = new List<Vector2>(); var line = "";
foreach (var c in (System.Collections.IEnumerable)tG.GetField("charges", BF).GetValue(g))
{
  if ((bool)get(c, "fired")) continue;
  unfired++;
  if (!((Transform)get(c, "art")).gameObject.activeSelf) continue;
  int n = (int)get(c, "n"); sum += n; at.Add((Vector2)get(c, "scr")); line += (line == "" ? "" : " ") + "x" + n;
}
float min = float.MaxValue;
for (int i = 0; i < at.Count; i++) for (int j = i + 1; j < at.Count; j++) min = Mathf.Min(min, Vector2.Distance(at[i], at[j]) / CityBlast.UI.Scale);
return "L" + (g.levelIdx + 1) + ": " + unfired + " TNT, " + at.Count + " pictures (" + line + "), sum " + sum + (sum == unfired ? " OK" : " WRONG") + ", closest pair " + (at.Count > 1 ? min.ToString("0.0") + " pt" + " (U-203: two spots may sit close, not a check any more)" : "-");
