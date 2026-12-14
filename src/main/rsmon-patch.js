#!/usr/bin/env node
/* City Blast! MAIN build step "rsmon" (D-blast-RSMON, Khai 14/12/2026 "Ok triển khai hết", floormen SPEC-RS-ADOPT.md): appends
 * main/rsmon.js inside main(), LAST. Royal-Smash-style monetisation prototype; OFF unless ?rsmon=1.
 * One text anchor ("} // main"), found exactly once, else exit 1 and nothing written.
 *   node main/rsmon-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/rsmon-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.basename(OUT) === 'index.html') { console.error('refusing to write an index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/rsmon.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (rsmon): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/shop.js -->', 'window.__blast.shop = {', 'function bstBuyOpen(', 'var RESCUE_GAP']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'rsmon.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   Royal-Smash-style monetisation prototype (continue 300/700, packs, Crew Rally, Piggy, lives L21+, Daily Gift, Hard 30); ?rsmon=1 only  -> ' + path.basename(OUT));
