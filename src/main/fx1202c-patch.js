#!/usr/bin/env node
/* City Blast! MAIN build step "fx1202c" (FIX-1202c, tester round 02/12, GD-139, LAST, after fx1201b): appends main/fx1202c.js inside main():
 * the low side parts that stood on a camera-facing side of the hero on 3 Market Hall (arcade B), 4 Hop Kiln (cottage C) and
 * 8 Airfield Tower (baggage hall S, wing C) move within the lot (same part, same look; the hero never changes).
 * ?fx1202c=0 = off. One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1202c-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1202c-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1202c.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1202c): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1130a.js -->', 'function buildScene(P){', 'var LEVELS']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1202c.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   GD-139 side parts off the camera front (3 4 8)  -> ' + path.basename(OUT));
