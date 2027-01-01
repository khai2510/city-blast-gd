// U-301 (PREP 02/01/2027): the probe plans of unity/tools/levelgen/solw.js for the workshop's Normal levels, one wave each:
//   w<k>   = the first k entries of the flattened L.solW (k = floor(TNT / 3), also cut to the size of wave 1, and wave 1 + 2 when
//            that is still <= floor(TNT / 3)): the wave-1 rule (a Normal level must not be won in wave 1 with <= 1/3 of its TNT);
//   one    = wave 1 + u42.multi.extra (the whole solution in one wave, when the level has it: record only, > 1/3 of the TNT);
//   cheap* = the cheap paths found by hand on the web (L72: spec §5 "toà phụ A ngã vào trong", L92: spec §5 "4 + 4 quả vào trụ 1 và 2
//            mặt trong của B").
// usage (from anywhere): node unity/tools/bench/solw/probes.js 71 72 73 ...  -> unity/tools/bench/solw/probes/L<n>.json
// then, per level: NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/solw.js
//   /tmp/u301/L<n>/game.html <n> unity/.loop/run/plan-3010/levels/json/L<n>.json unity/tools/bench/solw/probes/L<n>.json /tmp/cbm/solw
// (one browser: hold a /tmp/u301/sem slot as lv.sh does). The outputs of PREP 02/01 are kept here as L<n>.txt: the build copies them
// to /tmp/cbm/solw/ for play.cs mode Y.
'use strict';
const fs = require('fs'), path = require('path');
const LV = path.join(__dirname, '..', '..', 'levelgen', 'lv'), OUT = path.join(__dirname, 'probes');
for (const n of process.argv.slice(2).map(Number)) {
  const L = require(path.join(LV, 'L' + n + '.js')), flat = [].concat(...L.solW), tnt = L.charges.tnt, k3 = Math.floor(tnt / 3), w0 = L.solW[0].length;
  const P = {}, toP = e => [e[1], e[2], e[3], 1];
  const ks = new Set([Math.min(k3, w0), k3]); if (L.solW.length > 1 && w0 + L.solW[1].length <= k3) ks.add(w0 + L.solW[1].length);
  for (const k of ks) if (k > 0 && k <= flat.length) P['w' + k] = [flat.slice(0, k).map(toP)];
  if (L.u42 && L.u42.multi && L.u42.multi.extra) P.one = [L.solW[0].concat(L.u42.multi.extra).map(toP)];
  if (n === 72) { P.cheap8 = [[['A:x-', 0, 1, 4], ['B:z-', 0, 0, 4]]]; P.cheap7a = [[['A:z+', 0, 0, 4], ['B:z-', 0, 1, 3]]]; P.cheap7b = [[['A:x-', 0, 0, 4], ['B:x-', 0, 1, 3]]]; }
  if (n === 92) { P.cheapB01 = [[['B:x-', 0, 0, 4], ['B:x-', 0, 1, 4]]]; P.cheapB12 = [[['B:x-', 0, 1, 4], ['B:x-', 0, 2, 4]]]; P.cheapB02 = [[['B:x-', 0, 0, 4], ['B:x-', 0, 2, 4]]]; P.cheapA44 = [[['A:x+', 0, 0, 4], ['A:x+', 0, 1, 4]]]; }
  fs.writeFileSync(path.join(OUT, 'L' + n + '.json'), JSON.stringify(P));
  console.log('L' + n + ' tnt ' + tnt + ' (1/3 = ' + k3 + ') solW ' + L.solW.map(w => w.length).join('+') + ' probes ' + Object.keys(P).map(k => k + ':' + P[k][0].reduce((a, e) => a + e[3], 0)).join(' '));
}
