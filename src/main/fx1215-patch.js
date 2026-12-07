#!/usr/bin/env node
/* City Blast! MAIN build step "fx1215" (ws-feel FIX-1215, tester 07/12 P1, LAST): appends main/fx1215.js inside main(): on the result screen the
 * in-level Pause button is hidden and takes no taps, so the fail card's Home (parked in its slot by polish UX-54) gets the tap. ?fx1215=0 = off.
 *   node main/fx1215-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1215-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1215.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1215): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1205.js -->', 'id="rHome"', 'function hudSlot()']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1215.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   camera: the post-blast reframe is one glide (rest pose solved in frame 1, eased once)  -> ' + path.basename(OUT));
