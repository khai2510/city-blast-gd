// L97 Triple Gate (U-301, HARD, lessons L3 + L5 "the order of the blasts"): three gate slabs one behind the other, 20 / 44 / 62 m, each front one
// covering the feet of the next. From the front every slab costs its own stacks and falls away from the rest; the tall one at the back
// falls forward and takes the others with it. Spec unity/levels-gd/U97/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N97 || 26), K = +(process.env.K97 || 3.7), KA = +(process.env.KA97 || 2.8), PC = +(process.env.PC97 || 1.5), KB = +(process.env.KB97 || 3), NA = +(process.env.NA97 || 2), NB = +(process.env.NB97 || 6), G = +(process.env.G97 || 4.6), HX = 8.6, HZ = 2.7, GM = process.env.GM97 || 'brick';
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]);
const w1 = Tn('C:z+', 2, 4).concat(Tn('C:z+', 3, 4)), w2 = Tn('A:z+', 1, 3).concat(Tn('A:z+', 2, 3), Tn('B:z+', 2, 4)), ZP = 2*HZ + G;
module.exports = {
  name: 'Triple Gate', bp: 'U97', slot: 97, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'C', heroId: 'U-U97', teaches: 'L5',
  target: 0.85, yaw: 0, d: 1, kits: ['K97-gates.js'],
  base: { B: { preset: process.env.PB97 || 'weak-tip', shove: +(process.env.S97 || 1), pierTnt: KB }, A: { preset: 'stiff-tip', reach: +(process.env.R97 || 2.1), shove: +(process.env.S97 || 1), pierTnt: KA, hold: 2.5 }, '*': { preset: 'stiff-tip', reach: +(process.env.R97 || 2.1), shove: +(process.env.S97 || 1), pierTnt: K, hold: 2.5 } },
  sf: [],
  u70: { bond: +(process.env.BD97 || 1.3) },
  pattern: 'ground, concrete and steel: three gate slabs in a file, each front one covering the feet of the next, low to high; the tall one at the back falls forward over the other two',
  parts: [
    { id: 'A', kind: 'g7uGate97', x: 0, z: ZP, hx: HX, hz: HZ, ns: NA, steel: 0, gm: GM, seed: 1, c: 0xE3B98C, cD: 0xBD8F63, bg: 9701 },
    { id: 'B', kind: 'g7uGate97', x: 0, z: 0, hx: HX, hz: HZ, ns: NB, steel: 1, rus: 2, gm: GM, seed: 3, c: 0xD98F6E, cD: 0xB06A4C, bg: 9702 },
    { id: 'C', kind: 'g7uGate97', x: 0, z: -ZP, hx: HX, hz: HZ, ns: 9, steel: 2, rus: 3, pw: PC, seed: 5, c: 0xB96A5C, cD: 0x8F4B42, bg: 9703 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Stack two neighbour piers!',
  ftip: 'Start the fall from the back.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['C'], other: true, wrong: ['A', 'B', 'C'], multi: { w1min: 45, w1max: 84.9 }, occInfo: 'L97: each slab covers the feet of the next on purpose (lessons L3, L5)' }
};
