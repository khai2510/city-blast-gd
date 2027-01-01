// L92 Split Tower (U-301, NORMAL, lesson L1 "aim the fall"): one 62 m tower split into two halves with a 5 m slot, the low wing of their
// shared base 9 m in front of them, out of the line of the fall (at 6.7 m the debris brought it down too often). Each half falls the way its
// two lost piers face: only the slot side sends one half onto the other. The wing costs its own three bombs. Spec unity/levels-gd/U92/1-GD-SPEC.md.
'use strict';
const S = +(process.env.S92 || 5), HX = 4.2, HZ = 4.8, HC = 3.0, K = +(process.env.K92 || 2.8), KC = +(process.env.KC92 || 2.7), N = +(process.env.N92 || 26), ZT = +(process.env.ZT92 || -7), CX = +(process.env.CX92 || -5), CZ = +(process.env.CZ92 || 9.9), X = HX + S/2;
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]), hits = k => Math.ceil(k - 0.4001);
const w1 = Tn('A:x+', 0, hits(K)).concat(Tn('A:x+', 1, hits(K))), w2 = Tn('C:z+', 1, hits(KC));
module.exports = {
  name: 'Split Tower', bp: 'U92', slot: 92, tier: 'N', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U92', teaches: 'L1',
  target: 0.85, yaw: 0, d: 1, kits: ['K92-split.js'],
  base: { C: { preset: process.env.PC92 || 'weak', pierTnt: KC }, '*': { preset: 'stiff-tip', reach: +(process.env.R92 || 2.6), shove: +(process.env.V92 || 1), pierTnt: K, hold: +(process.env.H92 || 2.5) } },
  sf: [],
  u70: { bond: +(process.env.BD92 || 1.5) },
  pattern: 'ground, concrete and steel: one 62 m tower split down the middle, the low wing of its base standing in front; two piers side by side and that half falls the way they face, so the piers in the slot send one half onto the other, the wing takes its own bombs',
  parts: [      // sg: the ground slab in two strips along x, so the middle pier of the z faces (nothing stands on it) cannot twist the slab
    { id: 'A', kind: 'g7uSplit92', x: -X, z: ZT, hx: HX, hz: HZ, slot: 1, ns: 8, seed: 0, sg: [1, 2], bg: 9201, plinth: X, plinthW: 2*X + 2*HX + 1 },
    { id: 'B', kind: 'g7uSplit92', x: X, z: ZT, hx: HX, hz: HZ, slot: -1, ns: 8, seed: 2, sg: [1, 2], bg: 9202 },
    { id: 'C', kind: 'g7uWing92', x: CX, z: CZ, hx: HZ, hz: HC, ns: 3, seed: 1, bg: 9203 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two piers on one side!',
  ftip: 'Drop one half onto the other.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A'], other: true, wrong: ['A', 'B', 'C'], multi: { w1min: 60, w1max: 84.9 }, occInfo: 'L92: the back slot piers hide behind the other half at 45°' }
};
