#!/usr/bin/env node
/* City Blast! MAIN build step "fx1202a" (FIX-1202a, tester round 02/12, LAST, after fx1202d and fx1202c): appends main/fx1202a.js inside main():
 * the view is still whenever a tap can place TNT: UX-144 the opening turn runs with the zoom-in and planning opens once it is over,
 * the post-blast reframe settles in ~0.5 s and taps wait for it; UX-152 Reduce Motion = final view, reframe by cut; UX-147 Try Again
 * opens in the final view; GD-141 every wave plans on the first wave's sway phase. Camera / tap timing only. ?fx1202a=0 = off.
 * One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1202a-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1202a-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1202a.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1202a): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/frame.js -->', '<!-- main/fx1201a.js -->', 'API.fx2 = null; API.fx2S = function()', 'fx2Open(S); return true; };', 'API.eatTap = function()', 'function stepBuild(rdt)', 'presettleLeft', 'buildDur', 'swayT += rdt;']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1202a.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   UX-144 still view at every tap (opening + reframe), UX-152 RM cut, UX-147 retry final view, GD-141 one sway phase  -> ' + path.basename(OUT));
