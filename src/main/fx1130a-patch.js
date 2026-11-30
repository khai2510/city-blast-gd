#!/usr/bin/env node
/* City Blast! MAIN build step "fx1130a" (FIX-1130a, tester round 30/11, LAST, after polish2): appends main/fx1130a.js inside main():
 * GD-126 the POLISH2-dressed side buildings that stood in the camera-front sector of 11 / 51 / 52 / 55 move to the flank or back of
 * the lot (same part, same look; only with POLISH2 on), GD-127 L9 Boiler Stack opens on the other 45-degree side (chimney in front).
 * ?fx1130=0 = off. One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1130a-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1130a-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1130a.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1130a): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/polish2.js -->', 'function buildScene(P){', 'var LEVELS']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1130a.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   GD-126 side buildings off the camera front (11 51 52 55), GD-127 L9 opening side  -> ' + path.basename(OUT));
