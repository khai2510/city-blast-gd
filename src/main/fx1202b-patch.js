#!/usr/bin/env node
/* City Blast! MAIN build step "fx1202b" (FIX-1202b, tester round 02/12, group A screen fixes, LAST): appends main/fx1202b.js inside main():
 * UX-143 the blue-building fail card's tick reads its limit ("5%"), UX-145 Settings > Reduce motion survives a reload (the save loader
 * reads save.rm: the one line added next to save.music, behind ?fx1202b=0), UX-147 Try Again hides the fail card before the level builds,
 * UX-146 the Map plate's painted ribbon / Play button / tab bar are covered (sea patch, mirrored terrain; no new art), UX-149 stronger
 * Map pressed state, UX-150 "Get more" short of coins: price only + the cant shake, UX-151 the sheet hides under "Get more" and the card
 * fades out, UX-153 Settings keeps its top edge under the Restart confirm + "Confirm boosters", UX-154 a boss node under Play is lifted
 * clear, UX-138 Settings toggles are role="switch" with aria-checked.
 * ?fx1202b=0 = off (today's behaviour). Two text anchors, each found exactly once, else exit 1 and nothing written.
 *   node main/fx1202b-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/fx1202b-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/fx1202b.js -->', A = '\n} // main\n';
// UX-145: the base save loader drops save.rm (written by Settings > Reduce motion, never read back): read it with the other fields
const RM = '      if(typeof s.music === "boolean") save.music = s.music;\n';
const RM2 = RM + '      if(s.rm === true && !/[?&]fx1202b=0(&|$)/.test(location.search)) save.rm = true;   // FIX-1202b UX-145 (main/fx1202b-patch.js)\n';
if (src.includes(MARK)) { console.error('already patched (fx1202b): ' + IN); process.exit(1); }
for (const [a, nm] of [[A, '} // main'], [RM, 'save.music loader line']]) { const n = src.split(a).length - 1;
  if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "' + nm + '"'); process.exit(1); } }
if (src.indexOf(RM) > src.indexOf('function jApplyReduced(){')) { console.error('the save loader is no longer before jApplyReduced()'); process.exit(1); }
for (const need of ['<!-- main/fx1201b.js -->', 'function goNext(){', 'function bstBuyOpen(k, fromPick){', 'id="bbBuy"', 'id="rmPass"', 'id="resetAsk"', 'id="bconfTog"', 'id="cmPlay"', 'r18prot', '.cant.shake{animation:cantShake']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
let out = src.replace(RM, RM2).replace(A, '\n' + fs.readFileSync(path.join(__dirname, 'fx1202b.js'), 'utf8').replace(/\s+$/, '') + A);
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   UX-143 tick 5%, UX-145 rm read back, UX-147 card off on Try Again, UX-146 plate bands, UX-149 press, UX-150/151 Get more, UX-153 Settings, UX-154 boss, UX-138 switches  -> ' + path.basename(OUT));
