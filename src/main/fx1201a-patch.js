#!/usr/bin/env node
/* City Blast! MAIN build step "fx1201a" (FIX-1201a, tester round 01/12, LAST, after fx1130a): appends main/fx1201a.js inside main():
 * GD-135 the planning camera's idle sway is held while the player plans (phase "plan"), GD-137 after a blast the refit frames the
 * hero's remains, not the whole lot. Camera only. ?fx1201=0 = off. One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1201a-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1201a-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1201a.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1201a): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/frame.js -->', 'API.refitFocus', 'var updateCamera0 = updateCamera;', 'swayT += rdt;', 'function standing(b)']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1201a.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   GD-135 sway held while planning, GD-137 post-blast refit on the hero remains  -> ' + path.basename(OUT));
