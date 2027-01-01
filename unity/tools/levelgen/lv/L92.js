// L92 Split Tower (U-301, NORMAL, lesson L1 "aim the fall"): one 62 m tower split into two halves with a 5 m slot, the low wing of their
// shared base beyond, all on one line along x. Each half falls the way its two lost piers face: only the slot side sends it down the line.
// Spec unity/levels-gd/U92/1-GD-SPEC.md.
'use strict';
const S = +(process.env.S92 || 5), HX = 4.2, HZ = 4.8, K = +(process.env.K92 || 2.4), N = +(process.env.N92 || 22), GC = +(process.env.GC92 || 4), HC = 3.0;
const FL = process.env.FL92 === '1', L0 = 4*HX + S + GC + 2*HC, XA = -L0/2 + HX + (FL ? 2*HC + GC : 0), XB = XA + 2*HX + S, XC = FL ? HC - L0/2 : L0/2 - HC;
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]);
const w1 = Tn('A:x+', 0, 3).concat(Tn('A:x+', 1, 3)), w2 = Tn('C:z+', 0, 2);
module.exports = {
  name: 'Split Tower', bp: 'U92', slot: 92, tier: 'N', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U92', teaches: 'L1',
  target: 0.85, yaw: 0, d: 1, kits: ['K92-split.js'],
  base: { C: { preset: process.env.PC92 || 'weak-tip', pierTnt: +(process.env.KC92 || 1) }, '*': { preset: 'stiff-tip', reach: +(process.env.R92 || 2.6), shove: +(process.env.V92 || 1), pierTnt: K, hold: +(process.env.H92 || 2.5) } },
  sf: [],
  u70: { bond: +(process.env.BD92 || 1.5) },
  pattern: 'ground, concrete and steel: one 62 m tower split down the middle and the low wing of its base, all on one line; two piers side by side and that half falls the way they face, so the piers in the slot send the whole line over',
  parts: [
    { id: 'A', kind: 'g7uSplit92', x: XA, z: 0, hx: HX, hz: HZ, slot: 1, ns: 8, seed: 0, bg: 9201, plinth: -XA, plinthW: L0 + 1 },
    { id: 'B', kind: 'g7uSplit92', x: XB, z: 0, hx: HX, hz: HZ, slot: -1, ns: 8, seed: 2, bg: 9202 },
    { id: 'C', kind: 'g7uWing92', x: XC, z: 0, hx: HC, hz: HZ, ns: 3, seed: 1, bg: 9203 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two piers on one side!',
  ftip: 'Drop one half onto the other.',
  sol: w1, solW: FL ? [w1, w2] : [w1],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A'], other: true, wrong: ['A', 'B', 'C'], occInfo: 'L92: the back slot piers hide behind the other half at 45°' }
};
