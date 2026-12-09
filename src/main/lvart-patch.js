#!/usr/bin/env node
/* City Blast! MAIN build step "lvart" (Level Art polish, Khai 08/12, LAST): appends main/lvart.js inside main(): decor-only polish of the
 * approved levels' buildings (member tint, decor colours, decor pieces dropped / added). No body, bond or rule is touched; ?lvart=0 = off.
 *   node main/lvart-patch.js <in.html> <out.html> */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/lvart-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/lvart.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (lvart): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['function l6KdAdd(host, g, c, x, y, z, sx, sy, sz, rx, ry, rz){', 'function buildScene(P){']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'lvart.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   Level Art polish of the approved levels (decor + member tint only)  -> ' + path.basename(OUT));
