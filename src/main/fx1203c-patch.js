#!/usr/bin/env node
/* City Blast! MAIN build step "fx1203c" (FIX-1203c, Khai D-blast-L14EASE 03/12, LAST): appends main/fx1203c.js inside main():
 * slot 14 Watch Keep (H2, Mac data) opens from the other front corner (level yaw 0.35 -> -0.35), so the keep, not the TNT-proof
 * hall, is nearest, and its lose line is the level's own ftip again; nothing else changes (parts, physics, TNT, the hero).
 * ?fx1203c=0 = off. One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1203c-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1203c-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1203c.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1203c): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1130a.js -->', 'function buildScene(P){', 'var LEVELS']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1203c.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   L14 Watch Keep eased (D-blast-L14EASE)  -> ' + path.basename(OUT));
