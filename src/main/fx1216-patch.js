#!/usr/bin/env node
/* City Blast! MAIN build step "fx1216" (ws-feel FIX-1216 + FIX-1217, tester UX 07/12, LAST): appends main/fx1216.js inside main(): the Wrecking
 * Ball booster is taken at its first swing, not when armed (?fx1216=0); a tap on a disabled Upgrades button shakes it + the existing toast (?fx1217=0).
 *   node main/fx1216-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1216-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1216.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1216): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1205.js -->', 'function ballThrow(h)', 'class="pb2 maxd"']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
// FIX-1228 (Lead 08/12 from Art QA, iPhone SE Home: a blurred strip down both sides). ulLay fits the Home / Map plate (864 x 1536) to the
// SAFE height, so on SE (?sa=20: 647 px safe of 667) it is 364 px wide on a 375 px screen: 5.5 px of the blurred fill each side. When the
// plate falls short of the width by less than 32 px it now covers the width (s = W / 864, top still at the inset; the extra ~20 px at
// the bottom go under the tab bar, which covers the plate's painted bar there). Wider gaps (tablets) keep the blurred fill. ?fx1228=0.
const FIT_OLD = 'var s = (H - st - sb)/1536, X = (W - 864*s)/2, Y = st, e = X < 0 ? -X/s + 10 : 0;';
const FIT_NEW = 'var s = (H - st - sb)/1536; try{ if(new URLSearchParams(location.search).get("fx1228") !== "0" && W > 864*s && W - 864*s < 32) s = W/864; }catch(e28){} /* FIX-1228 */ var X = (W - 864*s)/2, Y = st, e = X < 0 ? -X/s + 10 : 0;';
if (src.split(FIT_OLD).length !== 2) { console.error('MISSING / DUPLICATE ulLay fit line (FIX-1228)'); process.exit(1); }
// FIX-1232: the fast-forward rate of the physics loop (base + the fps overlay's copy) reads window.__ffK (3 when unset = as before),
// so the settle tail can run at 6x while only a few pieces still rock (fx1216.js); the loop's own cap (MAX_STEPS*3 steps / frame) stays.
const FF_OLD = 'ts*(ffwd ? 3 : 1)', FF_NEW = 'ts*(ffwd ? (window.__ffK || 3) : 1)';
if (src.split(FF_OLD).length < 2) { console.error('MISSING ff rate text (FIX-1232)'); process.exit(1); }
// FIX-1238: chargeFace's "never under 34 px" floor for the TNT marker was capped at x2.2, so on today's far cameras (L7: 5 px base) the
// marker stayed 10-16 px tall. The floor and the cap read window.__tntMin / __tntCap (fx1216.js sets them; unset = 34 / 2.2 as before).
const TF_OLD = 'if(hp < 34) m.scale.multiplyScalar(Math.min(2.2, 34/hp));', TF_NEW = 'if(hp < (window.__tntMin || 34)) m.scale.multiplyScalar(Math.min(window.__tntCap || 2.2, (window.__tntMin || 34)/hp));   /* FIX-1238 */';
if (src.split(TF_OLD).length !== 2) { console.error('MISSING / DUPLICATE chargeFace min-size line (FIX-1238)'); process.exit(1); }
// FIX-1239: the base auto-countdown when the last TNT is placed (its "tap a charge to stop the fuse" toast is hidden by levels6 and tap2
// removed the stop) is skipped while window.__noAuto(levelIdx) says so (fx1216.js: every level but L1, which has no BLAST button).
const AU_OLD = 'if(L6.notes) toast("All set! Tap a charge to stop the fuse"); startCountdown(true); }', AU_NEW = 'if(window.__noAuto && window.__noAuto(levelIdx)){ window.__noAutoN = (window.__noAutoN || 0) + 1; } else { if(L6.notes) toast("All set! Tap a charge to stop the fuse"); startCountdown(true); } }   /* FIX-1239 */';
if (src.split(AU_OLD).length !== 2) { console.error('MISSING / DUPLICATE the last-TNT auto countdown (FIX-1239)'); process.exit(1); }
// FIX-1255 (Lead 10/12, testers 37-58 "no win screen"): the win moment (uiclean: CLEARED + coin fly, then Home) holds 3.0 s instead of
// 2.0 s; ?uichome=<ms> still wins, ?fx1255=0 = 2.0 s as before.
const WH_OLD = 'var UIC_HOME_MS = Math.max(800, +(QS.get("uichome") || 2000));', WH_NEW = 'var UIC_HOME_MS = Math.max(800, +(QS.get("uichome") || (QS.get("fx1255") === "0" ? 2000 : 3000)));';
if (src.split(WH_OLD).length !== 2) { console.error('MISSING / DUPLICATE the win-moment hold (FIX-1255)'); process.exit(1); }
// FIX-1275: expose the Feel Q4 scorch decal adder (render-only) to fx1216.js
const SC_OLD = 'function scAdd(o, R){', SC_NEW = 'window.__scAdd = function(o, R){ try{ scAdd(o, R); }catch(e){} }; function scAdd(o, R){';
if (src.split(SC_OLD).length !== 2) { console.error('MISSING / DUPLICATE scAdd (FIX-1275)'); process.exit(1); }
let out = src.split(FF_OLD).join(FF_NEW).replace(TF_OLD, TF_NEW).replace(AU_OLD, AU_NEW).replace(WH_OLD, WH_NEW).replace(SC_OLD, SC_NEW).replace(FIT_OLD, FIT_NEW).replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1216.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   camera: the post-blast reframe is one glide (rest pose solved in frame 1, eased once)  -> ' + path.basename(OUT));
