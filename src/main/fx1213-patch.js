#!/usr/bin/env node
/* City Blast! MAIN build step "fx1213" (ws-feel FIX-1213, tester 06/12 UX-158, LAST): appends main/fx1213.js inside main(): the mid-level
 * booster card shows and spends the settled coins only (the attempt's pending debris coins set aside). ?fx1213=0 = off.
 *   node main/fx1213-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1213-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1213.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1213): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1205.js -->', 'function bstBuyOpen(k, fromPick)', '// ---- main/fx1202d.js']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1213.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   camera: the post-blast reframe is one glide (rest pose solved in frame 1, eased once)  -> ' + path.basename(OUT));
