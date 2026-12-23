// U-228 (UX vòng 13, uxtour 09-exploding L14): the BODY of an MCP execute_code call, Play mode, a level open. Read only.
// Says whether a TNT can be left unexploded after a BLAST. Call it (a) during the volley: "volley" True, waiting > 0 is normal
// (20 TNT take ~1.1 s in Volley plan A); (b) once phase is Settle / Plan / Done after that BLAST: "volley" False and
// "left after volley" must be 0 for the TNT of that BLAST (only TNT placed after it may be unfired, and only in Plan).
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var g = UnityEngine.Object.FindAnyObjectByType<CityBlast.Game>();
if (g == null) return "no level open";
var tC = tG.GetNestedType("Charge", BF);
Func<object, string, object> get = (c, f) => tC.GetField(f, BF).GetValue(c);
var vol = tG.GetField("volley", BF).GetValue(g);
bool volleying = vol != null && (int)vol.GetType().GetField("left").GetValue(vol) > 0;
int fired = 0, unfired = 0, orphan = 0, shown = 0;
foreach (var c in (System.Collections.IEnumerable)tG.GetField("charges", BF).GetValue(g))
{
  if ((bool)get(c, "fired")) { fired++; continue; }
  unfired++;
  var host = get(c, "host"); var hgo = host == null ? null : (GameObject)host.GetType().GetField("go").GetValue(host);
  if (hgo == null) orphan++;
  var go = (GameObject)get(c, "go"); if (go != null && go.activeSelf) shown++;
}
string ph = g.phase.ToString();
bool bad = !volleying && unfired > 0 && g.phase != CityBlast.Game.Phase.Plan && g.phase != CityBlast.Game.Phase.Booster;
return "L" + (g.levelIdx + 1) + " phase " + ph + " volley " + volleying + (volleying ? " waiting " + (int)vol.GetType().GetField("left").GetValue(vol) : "")
  + " | fired " + fired + " unfired " + unfired + " (orphan " + orphan + ", shown " + shown + ")"
  + (bad ? " | LEFT AFTER VOLLEY: BUG" : volleying ? " | in volley (normal)" : " | left after volley 0 OK");
