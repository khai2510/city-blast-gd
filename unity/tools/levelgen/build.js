#!/usr/bin/env node
/* U-42: put the remade L1-5 (unity/levels-gd/U1..U5) into a built web game, so the U-32 exporter dumps them for Unity.
 *   node src/tools/build-main.js /tmp/game.html                     (the main web build; needs python3 with Pillow)
 *   node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u.html [slots csv, default: every slot in levels.js]
 *   node unity/tools/levelgen/check.js /tmp/game-u.html 1            (stand / plan / lesson / pad / counts; exit 1 on a fail)
 *   EXPORT_OUT=<dir> node unity/tools/export-levels.js /tmp/game-u.html 1   (Playwright: see unity/README.md §4)
 * Two inserts, nothing else changes: g7u.js inside the g7 engine closure (before `LV7.L = function(){ return LEVELS; };`), and
 * after the final play order (g7hard/order-end.js) LEVELS[slot - 1] = the new level for each slot. city-blast/ is never written. */
'use strict';
const fs = require('fs'), path = require('path');
const [IN, OUT, SL] = process.argv.slice(2);
if(!IN || !OUT){ console.error('usage: build.js <built game.html> <out.html> [slots csv]'); process.exit(2); }
const DEFS = require('./levels.js');
const slots = SL ? SL.split(',').map(Number) : Object.keys(DEFS).map(Number);
slots.forEach(s => { if(!DEFS[s]) { console.error('build.js: no level for slot ' + s + ' in levels.js'); process.exit(2); } });
let html = fs.readFileSync(IN, 'utf8');
const once = (mark, what) => { const n = html.split(mark).length - 1; if(n !== 1) { console.error('build.js: marker for ' + what + ' found ' + n + ' times (want 1): the build changed'); process.exit(1); } };
const M1 = '  LV7.L = function(){ return LEVELS; };', M2 = '})(); }catch(e){ console.error("g7hard/order-end.js", e); }';
once(M1, 'g7 engine end'); once(M2, 'play order end');
const g7u = fs.readFileSync(path.join(__dirname, 'g7u.js'), 'utf8');
const put = {}; slots.forEach(s => { put[s] = DEFS[s]; });
const data = '\n// ---- unity/tools/levelgen/build.js (U-42): the remade slots ' + slots.join(',') + ' (play order is final here)\n' +
  'try{ (function(){ var U = ' + JSON.stringify(put) + '; Object.keys(U).forEach(function(s){ LEVELS[+s - 1] = U[s]; }); window.__u42 = Object.keys(U).map(Number); })(); }catch(e){ console.error("u42 levels", e); }\n';
html = html.replace(M1, g7u + '\n' + M1).replace(M2, M2 + data);
fs.writeFileSync(OUT, html);
console.log('build.js: ' + path.basename(OUT) + ' slots ' + slots.map(s => s + ' "' + DEFS[s].name + '"').join(', '));
