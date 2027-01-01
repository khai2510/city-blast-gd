// L99 The Overture (U-301, NORMAL, lesson L2 "one fall sweeps the row"): four organ-pipe towers stepping up, 61 / 49 / 31 m in one line along x
// and the 19 m one around the corner. Cut the tall one on the side that faces the line and it lies down over the next two; the bombs left
// are for the small one. Cut it on the open side and it falls alone. Spec unity/levels-gd/U99/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N99 || 28), KT = +(process.env.KT99 || 2.7), K = +(process.env.K99 || 1.6), D = +(process.env.D99 || 9.6), HW = 3.0, GM = process.env.GM99 || 'concrete';
const X0 = +(process.env.X099 || -13.4), Z0 = +(process.env.Z099 || 3.2), XA = +(process.env.XA99 || 9.4), ZA = +(process.env.ZA99 || -9.4);
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]);
const WN = +(process.env.WN99 || 3), w1 = Tn('D:x+', 0, WN).concat(Tn('D:x+', 1, WN)), w2 = Tn('A:z+', 0, 3).concat(Tn('A:z+', 1, 3));
module.exports = {
  name: 'The Overture', bp: 'U99', slot: 99, tier: 'N', f: 9, kind: 'scene', hero: 'D', heroId: 'U-U99', teaches: 'L2',
  target: 0.85, yaw: 0, d: 1, kits: ['K99-pipes.js'],
  base: { D: { preset: 'stiff-tip', reach: 1.2, shove: +(process.env.V99 || 2), pierTnt: KT, hold: +(process.env.H99 || 5.5), force: true }, '*': { preset: process.env.PS99 || 'stiff-tip', reach: 1.2, shove: +(process.env.VS99 || 1.5), pierTnt: K, hold: 2.5, force: true } },
  sf: [],
  u70: { bond: +(process.env.BD99 || 1) },
  pattern: 'ground, steel and glass on concrete feet: four organ-pipe towers stepping up to the tallest, three in one line and the smallest around the corner; the tallest lies down over the other two when it is cut on the side that faces them',
  parts: [
    { id: 'A', kind: 'g7uPipe99', x: XA, z: ZA, hw: HW, ns: 2, gm: GM, c: 0xF1D08F, cD: 0xC79B55, seed: 0, bg: 9901 },
    { id: 'B', kind: 'g7uPipe99', x: X0 + 2*D, z: Z0, hw: HW, ns: 4, gm: GM, c: 0xEBA552, cD: 0xB9762F, seed: 1, bg: 9902 },
    { id: 'C', kind: 'g7uPipe99', x: X0 + D, z: Z0, hw: HW, ns: 7, gm: GM, c: 0xDC7450, cD: 0xA54E33, seed: 2, bg: 9903 },
    { id: 'D', kind: 'g7uPipe99', x: X0, z: Z0, hw: HW, pw: 1.2, cl: 0.5, ns: 9, c: 0xB24A45, cD: 0x7F302F, seed: 3, bg: 9904 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two corner piers, side by side!',
  ftip: 'Drop the tallest along the row.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['D'], other: true, wrong: ['A', 'B', 'C', 'D'], multi: { w1min: 50, w1max: 84.9 }, occInfo: 'L99: the side of the tall tower that faces the row is half behind the next tower' }
};
