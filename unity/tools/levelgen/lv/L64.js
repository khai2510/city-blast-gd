// L64 Triple Core (U-301, HARD, lesson L6): three slim towers, each on one thick core you can see and two lean columns. The tall one shows its lean
// columns to the opening view and falls over the middle one; the last one shows its core and needs a pile on it (or a walk round the back).
'use strict';
const V = { k1: 4, k2: 4, k3: 3, tnt: 24, h1: 62, h2: 24, h3: 21, pk: 1, pkb: 1.5, cw: 1.25, x1: -12, z1: 2, x2: 0, z2: -11.5, x3: 1.6, z3: 1.6, r1: 4, r2: 3.1, r3: 3.1, c3: 2.4, d1: 'x-', d2: 'z+', d3: 'z+', c2: 2.9, sh: 2.5 };
const st = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = st('A:x+', 0, Math.ceil(V.pk)).concat(st('A:x+', 1, Math.ceil(V.pk)), st('B:' + V.d2, 0, V.k2));
module.exports = {
  name: 'Triple Core', bp: 'U64', slot: 64, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U64', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K64-core.js'],
  base: { A: { rule: 'tip', n: 2, reach: 2.6, hold: 2.5, pierTnt: V.pk, shove: V.sh }, '*': 'none' },
  sf: [],
  pattern: 'ground, reinforced cores: three slim concrete towers, each on one thick dark core and two lean columns; the tall one shows its lean columns and falls over the small one in the middle; the third shows its core, which takes a pile of charges in one blast',
  parts: [
    { id: 'A', kind: 'g7uCore64', x: V.x1, z: V.z1, hx: V.r1, hz: V.r1, gh: 8, hs: V.h1, ns: 6, cs: 3.4, cw: V.cw, ck: V.k1, pk: V.pk, ruled: 1, dir: V.d1, bg: 6401, pal: { body: 0xF3D9A4, bodyD: 0xD3B67E } },
    { id: 'B', kind: 'g7uCore64', x: V.x2, z: V.z2, hx: V.r2, hz: V.r2, gh: 7, hs: V.h2, ns: 4, cs: V.c2, cw: V.cw, ck: V.k2, pk: V.pkb, dir: V.d2, bg: 6402, pal: { body: 0x9CCDB0, bodyD: 0x7CAF92, acc: 0xE7A24A } },
    { id: 'C', kind: 'g7uCore64', x: V.x3, z: V.z3, hx: V.r3, hz: V.r3, gh: 6.5, hs: V.h3, ns: 3, cs: V.c3, cw: V.cw, ck: V.k3, pk: V.pkb, dir: V.d3, bg: 6403, pal: { body: 0xF29B74, bodyD: 0xD07C56, acc: 0x5E8C74 } } ],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'The thick part still holds!',
  ftip: 'Pile them on the thick core.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['A', 'B', 'C'], wrong: ['A'], other: true, occInfo: 'L64 cores' }
};
