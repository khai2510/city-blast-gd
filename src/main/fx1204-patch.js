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
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1204.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   camera: reframe speed follows the view, hard levels on CAM-ALL, F5b centres  -> ' + path.basename(OUT));
