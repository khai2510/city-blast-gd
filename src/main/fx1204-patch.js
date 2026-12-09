#!/usr/bin/env node
/* City Blast! MAIN build step "fx1204" (FIX-1204, Khai 04/12 camera jolt + hard-level camera, LAST): appends main/fx1204.js inside
 * main(): the post-blast reframe runs at a speed that follows the view (no 8x whip), the hard levels take the CAM-ALL camera (frame.js
 * FIX-1204 a), the F5 (b) correction centres a box that cannot fit (frame.js FIX-1204 b). Camera only. ?fx1204=0 = off.
 * One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1204-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1204-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1204.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1204): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1202a.js -->', 'FX.warpK ? FX.warpK(W2', 'FX4 = Qf.get("fx1204")']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
// TEST build only (env DEV_PICKER=1, the same switch as the level picker; Khai 04/12 "try it as a web artifact and choose"): a small
// panel (top right) that switches the camera live, without URL params: CAM A = v59 as shipped (hard levels on F4, flat front),
// B = this fix (hard levels on the CAM-ALL 3/4 view), C = B with a higher view (pitch 0.36 rad = 20.6 deg instead of 14.9 deg on every
// CAM-ALL level); JOLT FIX ON / OFF = FIX-1204 J1 + J2 and FIX-1203a on / off. The choice is kept in localStorage (window.name as a
// fallback) and applied by a URLSearchParams subclass that adds the matching flags to location.search (a real URL flag still wins);
// a tap saves and reloads. Store builds (DEV_PICKER unset) carry none of this. FIX-1226 (Lead 08/12, Level: TestFlight-style picker
// builds showed CAM C / JOLT FIX, a mis-tap on CAM C reloaded to Home): the panel and its stored flags run only with ?debug=1; a
// DEV_PICKER build without it keeps just the level picker. ?dev=0 (UX-207) also keeps it off even with ?debug=1.
const TESTUI = process.env.DEV_PICKER === '1' ? '<script>/* fx1204 test panel (DEV_PICKER=1 + ?debug=1 only) */(function(){try{var Q=new URLSearchParams(location.search);if(Q.get("debug")!=="1"||Q.get("dev")==="0")return;}catch(e){return;}var K="fx1204t",o={cam:"C",jit:1};' +
  'try{var j=JSON.parse(localStorage.getItem(K)||"null");if(j)o=j;}catch(e){try{var m=/fx1204t=([^;]*)/.exec(window.name||"");if(m)o=JSON.parse(decodeURIComponent(m[1]));}catch(e2){}}' +
  'var F={};if(o.cam==="A")F.fx1204cam="0";if(o.cam==="B")F.campitch="0.26";if(o.cam==="C")F.campitch="0.36";if(!o.jit){F.fx1204jit="0";F.fx1203a="0";}window.__fx1204t={opt:o,flags:F};' +
  'var U=window.URLSearchParams;try{var X=function(i){var u=new U(i);if(typeof i==="string"&&i===location.search)for(var k in F)if(!u.has(k))u.set(k,F[k]);return u;};X.prototype=U.prototype;window.URLSearchParams=X;}catch(e){}' +
  'var save=function(){var s=JSON.stringify(o);try{localStorage.setItem(K,s);}catch(e){}try{window.name=(window.name||"").replace(/fx1204t=[^;]*;?/,"")+"fx1204t="+encodeURIComponent(s)+";";}catch(e){}location.reload();};' +
  'document.addEventListener("DOMContentLoaded",function(){var d=document.createElement("div");d.id="fx4t";d.setAttribute("style","position:fixed;right:6px;top:calc(env(safe-area-inset-top) + 128px);z-index:99998;display:flex;flex-direction:column;gap:6px;font:800 13px system-ui,sans-serif");' +
  'var b=function(t,f){var e=document.createElement("button");e.textContent=t;e.setAttribute("style","min-width:64px;height:40px;border-radius:12px;border:2px solid #1d2a4a;background:rgba(255,246,224,.92);color:#1d2a4a;font:inherit;padding:0 8px");e.onclick=function(ev){ev.stopPropagation();f();};d.appendChild(e);};' +
  'b("CAM "+o.cam,function(){o.cam=o.cam==="A"?"B":o.cam==="B"?"C":"A";save();});b("JOLT FIX "+(o.jit?"ON":"OFF"),function(){o.jit=o.jit?0:1;save();});document.body.appendChild(d);});})();</script>\n' : '';
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1204.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + TESTUI + out.slice(t);
fs.writeFileSync(OUT, out);
console.log((TESTUI ? 'TEST panel (CAM A/B/C, JOLT FIX) + ' : '') + 'ok   camera: reframe speed follows the view, hard levels on CAM-ALL, F5b centres  -> ' + path.basename(OUT));
