#!/usr/bin/env node
/* City Blast! MAIN build step "fx1205" (ws-feel FIX-1205, Khai 04/12 "camera tu nhien rung", LAST): appends main/fx1205.js inside
 * main(): the post-blast reframe is ONE glide (the chain run to rest in its first frame, the drawn pose eased once from the old view to
 * it) instead of a turn that hunts plus two F5 (b) sideways corrections. Camera only. ?fx1205=0 = off.
 * One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1205-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1205-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1205.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1205): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1202a.js -->', '<!-- main/fx1204.js -->', 'FX.warpReady || FX.warpReady(W2)']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1205.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   camera: the post-blast reframe is one glide (rest pose solved in frame 1, eased once)  -> ' + path.basename(OUT));
