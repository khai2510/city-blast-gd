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
const DEFS = Object.assign({}, require('./levels.js'));
// U-301 (L51-L100): one file per level, lv/L<slot>.js = module.exports = { ...level }, so several designers can work at once
const LV = path.join(__dirname, 'lv'), want = SL ? SL.split(',').map(Number) : null;
if(fs.existsSync(LV)) fs.readdirSync(LV).forEach(f => { const m = /^L(\d+)\.js$/.exec(f); if(m && (!want || want.indexOf(+m[1]) >= 0)) DEFS[+m[1]] = require('./lv/' + f); });
// U-112: VARIANT=<name> puts a trial variant (levels-v2.js) in its slot instead of the real level (export it with EXPORT_OUT, not over Lxx.json)
if(process.env.VARIANT){ const V = require('./levels-v2.js').VARIANTS[process.env.VARIANT]; if(!V){ console.error('build.js: no variant ' + process.env.VARIANT + ' in levels-v2.js VARIANTS'); process.exit(2); } Object.assign(DEFS, V); }
const slots = SL ? SL.split(',').map(Number) : Object.keys(DEFS).map(Number);
slots.forEach(s => { if(!DEFS[s]) { console.error('build.js: no level for slot ' + s + ' in levels.js'); process.exit(2); } });
let html = fs.readFileSync(IN, 'utf8');
const once = (mark, what) => { const n = html.split(mark).length - 1; if(n !== 1) { console.error('build.js: marker for ' + what + ' found ' + n + ' times (want 1): the build changed'); process.exit(1); } };
const M1 = '  LV7.L = function(){ return LEVELS; };', M2 = '})(); }catch(e){ console.error("g7hard/order-end.js", e); }';
once(M1, 'g7 engine end'); once(M2, 'play order end');
let g7u = fs.readFileSync(path.join(__dirname, 'g7u.js'), 'utf8');
// U-301: a level may bring its own building kinds: L.kits = ['K51-bakery.js'], files next to it in lv/ (V5_PARTS.g7uXxx = function(P){...}), same scope as g7u.js
const kits = new Set(); slots.forEach(s => (DEFS[s].kits || []).forEach(k => kits.add(k))); kits.forEach(k => { g7u += '\n' + fs.readFileSync(path.join(LV, k), 'utf8'); });
const put = {}; slots.forEach(s => { put[s] = DEFS[s]; });
const data = '\n// ---- unity/tools/levelgen/build.js (U-42): the remade slots ' + slots.join(',') + ' (play order is final here)\n' +
  'try{ (function(){ var U = ' + JSON.stringify(put) + '; Object.keys(U).forEach(function(s){ LEVELS[+s - 1] = U[s]; }); window.__u42 = Object.keys(U).map(Number); })(); }catch(e){ console.error("u42 levels", e); }\n' +
  // U-70 (Khai 18/12: sturdier buildings, more bombs): L.u70 = { hp: k, bond: k } scales every member's hp and every bond's capacities
  // (t / s / m / c, not the stiffness) right after the level is built, the same as BotBench.hpMul / bondMul on Unity. Done on the
  // web page so check.js / spread.js measure it and export-levels.js writes the scaled numbers (Unity reads them, no C# change).
  // Needs ?debug=1 (window.__blastI), as every levelgen tool runs.
  'try{ (function hook(){ var t = window.__blast && window.__blast.test, I = window.__blastI; if(!t || !I) return setTimeout(hook, 30); if(t.__u70) return; t.__u70 = 1;\n' +
  // U-98 (22/12): a builder may tag a member b.hpK (a visibly harder pier, e.g. the stone-faced keep piers of L8): its hp is scaled
  // here, AFTER the base rule (v15-base pierTnt) has set the pier hp at level start, so the tag survives into the export.
  '  var p0 = t.play; t.play = function(){ var r = p0.apply(this, arguments), L = t.level(), u = L && L.u70, nk = 0;\n' +
  '    I.blocks().forEach(function(b){ if(!b.hpK || b.anchor || !(b.hp < 1e8)) return; b.hp *= b.hpK; if(b.hp0 != null) b.hp0 *= b.hpK; b.hpK = 0; nk++; });\n' +
  '    window.__u98 = nk;\n' +
  // U-236 L48 (Lead 01/01 07:0x, FAIL test-20270101-0640): L.jointK = [{ bid, floorMax (default 0), k, t / s / m (default k), skip: [keys] }]
  // scales the tension / shear / moment capacity (not crush, not the stiffness) of the bonds INSIDE one building whose lower block is on
  // floor <= floorMax (the foot: base-pier, pier-deck, deck-first storey), skipping bonds that touch a skipped member key. A stacked blast
  // pushes a fat pier by its face area and snapped the foot bonds while the pier still stood (bondBreaks1s moment 3): with stronger foot
  // bonds the building falls only when the pier is really gone (a dead member breaks its bonds whatever their capacity).
  '    var J = L && L.jointK, nj = 0; if(J) J.forEach(function(j){ var fm = j.floorMax == null ? 0 : j.floorMax, sk = j.skip || [];\n' +
  '      var kt = j.t || j.k || 1, ks = j.s || j.k || 1, km = j.m || j.k || 1;\n' +
  '      I.links().forEach(function(l){ var a = l.a, b = l.b; if(!l.cap || !a || !b || String(a.bid) !== String(j.bid) || String(b.bid) !== String(j.bid)) return;\n' +
  '        if(Math.min(a.floor || 0, b.floor || 0) > fm || sk.indexOf(a.key) >= 0 || sk.indexOf(b.key) >= 0) return;\n' +
  '        l.cap.t *= kt; l.cap.s *= ks; l.cap.m *= km; nj++; }); });\n' +
  '    window.__u236j = nj; if(!u) return r;\n' +
  '    var h = u.hp || 1, k = u.bond || 1, nb = 0, nl = 0;\n' +
  '    if(h !== 1) I.blocks().forEach(function(b){ if(b.anchor || b.prop || !(b.hp < 1e8)) return; b.hp *= h; if(b.hp0 != null) b.hp0 *= h; nb++; });\n' +
  '    if(k !== 1) I.links().forEach(function(l){ if(!l.cap) return; l.cap.t *= k; l.cap.s *= k; l.cap.m *= k; l.cap.c *= k; nl++; });\n' +
  '    window.__u70 = { slot: L.name, hp: h, bond: k, blocks: nb, links: nl }; return r; }; })(); }catch(e){ console.error("u70 hook", e); }\n';
// U-83 (19/12): the part-scoped selector "<bid>:<sel>" (v5Select) only took a one-letter bid, so "M2:z+" / "G1:z+" / "W1:z-" fell
// through to the plain selector (axis "M"/"G"/"W": the lowest-z uprights of EVERY building, i.e. the wrong building) in L.sol, check.js
// plan, spread.js and the exporter's sol positions. Take a letter + digits too (bids A..Z, M1, W2, ...).
const M3 = 'var sc = /^([A-Z]):(.+)$/.exec(sel);';
once(M3, 'part-scoped selector');
html = html.replace(M1, () => g7u + '\n' + M1).replace(M2, () => M2 + data).replace(M3, 'var sc = /^([A-Z][0-9]*):(.+)$/.exec(sel);');
fs.writeFileSync(OUT, html);
console.log('build.js: ' + path.basename(OUT) + ' slots ' + slots.map(s => s + ' "' + DEFS[s].name + '"').join(', '));
