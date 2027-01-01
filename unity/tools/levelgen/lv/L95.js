// L95 Festival Blocks (U-301, REST after L94; no lesson): ten festival blocks in two rows that meet at a right angle round a square, a diamond on
// the screen; each row falls into the square when two neighbour piers go, and the inner corner is next to both rows.
// Spec unity/levels-gd/U95/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N95 || 26), HW = +(process.env.W95 || 2.05), HD = 2.6, K = +(process.env.K95 || 1.3), FH = +(process.env.FH95 || 5.1);
const A0 = -11.2, XA = A0 + 6*HW, ZA = A0 + HD, XB = A0 + HD, ZB = A0 + 2*HD + 0.5 + 4*HW;
const P2 = (b, i) => ['tnt', b, 0, i];
const w1 = [P2('A:z+', 0), P2('A:z+', 1), P2('B:x+', 3), P2('B:x+', 4)];
module.exports = {
  name: 'Festival Blocks', bp: 'U95', slot: 95, tier: 'R', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U95', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K95-festival.js'],
  base: { '*': { preset: 'stiff-tip', reach: 1.6, shove: +(process.env.S95 || 2), pierTnt: K, hold: +(process.env.H95 || 0) } },
  sf: [],
  pattern: 'ground, brick and glass: ten festival blocks in two rows round a square, six along one side and four along the other; two neighbour piers and a row falls into the square, and the inner corner touches both rows',
  parts: [
    { id: 'A', kind: 'g7uFest95', ax: 'x', x: XA, z: ZA, in: 1, hw: HW, hd: HD, fh: FH, h: [5, 4, 5, 4, 5, 4], c: [0xC8553D, 0xF2C14E, 0x8FBF8A, 0xE58F65, 0xB5544A, 0xF4E1B5], seed: 0, bg: 9501 },
    { id: 'B', kind: 'g7uFest95', ax: 'z', x: XB, z: ZB, in: 1, hw: HW, hd: HD, fh: FH, h: [4, 5, 4, 4], c: [0xE9A04B, 0xD9667B, 0xF6E7C6, 0xA9C27A], seed: 2, bg: 9502 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two piers side by side!',
  ftip: 'Drop both rows into the square.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { phe: true, other: true, occInfo: 'L95 rest' }
};
