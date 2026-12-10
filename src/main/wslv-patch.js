#!/usr/bin/env node
/* City Blast! MAIN build step "wslv" (Level WS 04/12, LAST): appends main/wslv.js inside main(): slots 1-10 tuned to STANDARD-1204
 * (city-blast/levels-gd/WS-TUNE-1-10 round 3): TNT and hero size per level name. ?wslv=0 = off. One text anchor, found exactly once, else exit 1 and nothing written.
 *   node main/wslv-patch.js <in.html> <out.html>
 * Never writes games/blast/index.html. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT] = process.argv.slice(2);
if (!IN || !OUT) { console.error('usage: node main/wslv-patch.js <in.html> <out.html>'); process.exit(2); }
if (path.resolve(OUT) === path.resolve(__dirname, '..', 'index.html')) { console.error('refusing to write games/blast/index.html'); process.exit(2); }
const src = fs.readFileSync(IN, 'utf8'), MARK = '<!-- main/wslv.js -->', A = '\n} // main\n';
if (src.includes(MARK)) { console.error('already patched (wslv): ' + IN); process.exit(1); }
const n = src.split(A).length - 1;
if (n !== 1) { console.error((n ? 'DUPLICATE (' + n + ')' : 'MISSING') + ' anchor "} // main"'); process.exit(1); }
for (const need of ['<!-- main/fx1203c.js -->', 'function buildScene(P){', 'var LEVELS']) if (!src.includes(need)) { console.error('MISSING engine text: ' + need); process.exit(1); }
const t = src.indexOf('<title>'); if (t < 0) { console.error('no <title>'); process.exit(1); }
const HERO = fs.readFileSync(path.join(__dirname, 'wslv-hero.js'), 'utf8').replace(/\s+$/, '');
const LANES = ['a', 'b', 'c', 'd'].map(function(l){ return fs.readFileSync(path.join(__dirname, 'wslv-lane-' + l + '.js'), 'utf8').replace(/\s+$/, ''); }).join('\n');
let out = src.replace(A, '\n' + HERO + '\n' + LANES + '\n' + fs.readFileSync(path.join(__dirname, 'wslv.js'), 'utf8').replace(/\s+$/, '') + A);
// Lịch mở khoá v2 (Khai 04/12): the intro cards follow the new stage plan (brick 11, blue building 15, concrete 21, Ball taught on 9). The
// schedule lives inside the intro closure, so its slot lookup reads the Level table first (?wslv=0 = the old slots).
const IA = 'INTRO_SCHED.forEach(function(e){ var a = LV7O.introAt(e.id);';
const ni = out.split(IA).length - 1;
if (ni !== 1) { console.error((ni ? 'DUPLICATE (' + ni + ')' : 'MISSING') + ' intro anchor'); process.exit(1); }
out = out.replace(IA, 'INTRO_SCHED.forEach(function(e){ var a = (new URLSearchParams(location.search).get("wslv") !== "0" && ({ brick:11, keep:15, concrete:21, wreck:9, rotate:(new URLSearchParams(location.search).get("fx1287") === "1" ? 6 : 0) })[e.id]) || LV7O.introAt(e.id);');
// FIX-1287 (Feel 10/12, lane C ff2e47b friction #2 "no cue to rotate", L5 barn / L6 back row / L7 hidden stack): the "Turn the view"
//   swipe lesson follows its OLD level through the reorder (LV7O.introAt -> slot 16), so an L1-10 player never meets it though L6/L7
//   need turning. ?fx1287=1 pins it to slot 6 (MATERIAL-CURVE "Rotate (blast the back)"); OFF by default: the v2 schedule is Khai's.
out = out.slice(0, t) + MARK + out.slice(t);
fs.writeFileSync(OUT, out);
console.log('ok   slots 1-10 tuned (WS-TUNE-1-10 round 3)  -> ' + path.basename(OUT));
