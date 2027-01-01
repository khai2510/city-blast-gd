// L95 Festival Blocks (U-301, NORMAL, played at position 91; no lesson): eight festival blocks in two rows (five and three) that meet at a right angle round a square, a diamond on
// the screen; each row falls into the square when two neighbour piers go. The ground piers are stone, 1.3 m thick, three bombs each. The rows stand
// 3 m apart at the inner corner (blast radius 3.8 m): at 0.5 m eight bombs on the corner house broke both rows at once.
// Spec unity/levels-gd/U95/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N95 || 26), HW = +(process.env.W95 || 2.3), HD = 2.6, K = +(process.env.K95 || 2.7), FH = +(process.env.FH95 || 5.1), GP = +(process.env.GP95 || 1.3), GAP = +(process.env.GAP95 || 3.0);
const A0 = -11.2, NA = 5, NB = 3, XA = A0 + NA*HW, ZA = A0 + HD, XB = A0 + HD, ZB = A0 + 2*HD + GAP + NB*HW;
const P2 = (b, i) => Array.from({ length: Math.ceil(K - 0.4001) }, () => ['tnt', b, 0, i]);
const w1 = P2('A:z+', 0).concat(P2('A:z+', 1), P2('B:x+', NB - 1), P2('B:x+', NB));
module.exports = {
  name: 'Festival Blocks', bp: 'U95', slot: 95, tier: 'N', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U95', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K95-festival.js'],
  base: { '*': { preset: 'stiff-tip', reach: +(process.env.R95 || 2.6), shove: +(process.env.S95 || 2), pierTnt: K, hold: +(process.env.H95 || 0) } },
  sf: [],
  pattern: 'ground, stone, brick and glass: eight festival blocks on stone piers in two rows round a square, five along one side and three along the other; two neighbour piers and a row falls into the square; an alley keeps the two rows apart at the inner corner',
  parts: [
    { gp: GP, gm: 'concrete', id: 'A', kind: 'g7uFest95', ax: 'x', x: XA, z: ZA, in: 1, hw: HW, hd: HD, fh: FH, h: [5, 4, 5, 4, 5], c: [0xC8553D, 0xF2C14E, 0x8FBF8A, 0xE58F65, 0xF4E1B5], seed: 0, bg: 9501 },
    { gp: GP, gm: 'concrete', id: 'B', kind: 'g7uFest95', ax: 'z', x: XB, z: ZB, in: 1, hw: HW, hd: HD, fh: FH, h: [4, 5, 4], c: [0xE9A04B, 0xD9667B, 0xF6E7C6], seed: 2, bg: 9502 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two piers side by side!',
  ftip: 'Drop both rows into the square.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { phe: true, other: true, occInfo: 'L95: no lesson' }
};
