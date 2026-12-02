#!/usr/bin/env node
/* City Blast! MAIN build step "fx1202d" (FIX-1202d, tester round 02/12, booster and coin bugs, LAST): appends main/fx1202d.js inside main():
 * U-3 coins earned during an attempt stay pending until its result card (never saved, taken back when the attempt is left without
 * a result), U-2 a live Sky Strike keeps the world stepping (the levels6 rest freeze no longer strands it) + a safety end (cancel and
 * refund before impact, resolve after) when its game time stalls, U-4 a tap on a picked, paid, armed Safety Net keeps it on.
 * ?fx1202d=0 = off (today's behaviour). One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1202d-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1202d-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1202d.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1202d): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/polish.js -->', 'function addCoins(v, audible){', 'function writeSave(){', 'function skyStrike(b, pt){', 'function skyResolve(w){', 'function bstTapBtn(k){', 'function bstLevelStart(){', 'l6Frozen = false', 'function goHome(){', 'gamePaused = true']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1202d.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   U-3 pending level coins, U-2 sky strike never stranded, U-4 picked net stays on  -> ' + path.basename(OUT));
