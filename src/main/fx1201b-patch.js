#!/usr/bin/env node
/* City Blast! MAIN build step "fx1201b" (FIX-1201b, tester round 01/12, group A screen fixes, LAST): appends main/fx1201b.js inside main():
 * UX-132 the fail card's tick carries its goal ("85%", the HUD's tick label style), UX-134 Map nodes get a >= 49 px invisible hit area,
 * UX-135 pressed state on cleared / locked Map nodes + a visible sideways shake on a locked one (none with Reduce Motion), UX-133 the
 * "Get more" card's pack size moves from the buy button onto the art as a count badge (the button = coin + price).
 * ?fx1201b=0 = off (today's look). One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/fx1201b-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1201b-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1201b.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (fx1201b): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/polish.js -->', 'function bstBuyOpen(k, fromPick){', 'id="bbBuy"', 'id="rmPass"', '$$("cmWorld").addEventListener("click"', '.cmN.shake{animation:cantShake']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1201b.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   UX-132 fail tick label, UX-134 map hit area, UX-135 map press / lock shake, UX-133 Get more badge  -> ' + path.basename(OUT));
