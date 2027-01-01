// L64 Triple Core (U-301, HARD, lesson L6): three slim towers, each with one thick core among lean columns. The tall one has its core in the middle and shows
// a row of lean columns to the opening view: lose two of them and it falls over the low tower in the middle. The third stands with all its front columns
// gone: its core is at the back (walk round and pile on it).
'use strict';
const V = { k1: 7, k2: 6.2, k3: 3, mid: 1, tnt: 24, h1: 62, h2: 21, h3: 18, pk: 2.8, pkb: 2.6, cwa: 1.5, c1: 3.4, cw: 1.35, chp: 8, nca: 4, ncb: 3, ncc: 3, ins: 0.4, rch: 1.3, x1: -12, z1: 2, x2: 0, z2: -11.5, x3: 1.6, z3: 1.6, r1: 4, r2: 3.1, r3: 3.1, c3: 2.5, d1: 'x-', d2: 'z-', d3: 'z+', c2: 3.3, sh: 2.5 };
const st = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = st('A:x+', 1, Math.floor(V.pk)).concat(st('A:x+', 2, Math.floor(V.pk)), st('B:' + V.d2, 0, Math.ceil(V.k2 - 0.4)));
module.exports = {
  name: 'Triple Core', bp: 'U64', slot: 64, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U64', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K64-core.js'],
  base: { A: { rule: 'tip', n: 2, reach: V.rch, hold: 2.5, pierTnt: V.pk, shove: V.sh }, '*': 'none' },
  sf: [],
  pattern: 'ground, reinforced cores: three slim concrete towers, each on one thick dark core and rows of lean columns; the tall one shows a row of lean columns and falls over the low one in the middle when two of them go; the third stands without its front columns, its core at the back takes a pile of charges in one blast',
  parts: [
    { id: 'A', kind: 'g7uCore64', x: V.x1, z: V.z1, hx: V.r1, hz: V.r1, gh: 8, hs: V.h1, ns: 6, cs: V.c1, cw: V.cwa, ck: V.k1, pk: V.pk, ruled: 1, chp: V.chp, nc: V.nca, mid: V.mid, dir: V.d1, bg: 6401, pal: { body: 0xF3D9A4, bodyD: 0xD3B67E } },
    { id: 'B', kind: 'g7uCore64', x: V.x2, z: V.z2, hx: V.r2, hz: V.r2, gh: 7, hs: V.h2, ns: 4, cs: V.c2, cw: V.cw, ck: V.k2, pk: V.pkb, nc: V.ncb, inset: V.ins, dir: V.d2, bg: 6402, pal: { body: 0x9CCDB0, bodyD: 0x7CAF92, acc: 0xE7A24A } },
    { id: 'C', kind: 'g7uCore64', x: V.x3, z: V.z3, hx: V.r3, hz: V.r3, gh: 6.5, hs: V.h3, ns: 3, cs: V.c3, cw: V.cw, ck: V.k3, pk: V.pkb, nc: V.ncc, inset: V.ins, dir: V.d3, bg: 6403, pal: { body: 0xF29B74, bodyD: 0xD07C56, acc: 0x5E8C74 } } ],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'The thick part still holds!',
  ftip: 'Pile them on the thick core.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['A', 'B', 'C'], wrong: ['A'], other: true, occInfo: 'L64 cores' }
};
