// L86 Clock Arcade (U-301, NORMAL): a honey brick clock tower stands at the head of a wide market street, a 25 m arcade house on each side
// of it and a low market arcade across its far end. The tower and the two houses hide each other's street feet. Lessons L3 + L2: take the tower
// down first, then one stack on a street foot throws one house onto the other. Spec unity/levels-gd/U86.
'use strict';
const V = { kT: 3.4, kS: 2.6, kN: 2.6, kE: 3.4, pT: 2.1, pS: 1.5, pN: 1.5, pE: 1.7, zS: 7.4, zN: 7.4, xS: -0.4, xN: -0.4, xE: 7.7, zE: 0, lE: 6.0, sh: 3, lS: 2.7 };
const { kT, kS, kN, kE, zS, zN, xE } = V, zr = 7.4, T = 26, rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('T:x+', 0, 3), rep('T:x+', 1, 3), rep('E:x+', 1, 4)), w2 = rep('S:z-', 1, 3);
const arc = (id, x, z, seed, awn, c, bg, o) => Object.assign({ id, kind: 'g7uArcade86', x, z, l: V.lS, w: 2.8, nb: 2, gh: 7, fh: 5.6, st: 3, pw: V.pS, seed, awn, c, bg }, o);
module.exports = {
  name: 'Clock Arcade', bp: 'U86', slot: 86, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U86', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K86-clock.js'],
  base: { T: { preset: 'stiff-tip', reach: 2.1, shove: 7, shoveAll: 1, pierTnt: kT }, E: { preset: 'weak-tip', shove: 3, pierTnt: kE }, N: { preset: 'weak-tip', shove: V.sh, pierTnt: kN }, '*': { preset: 'weak-tip', shove: V.sh, pierTnt: kS } }, sf: [],
  pattern: 'ground, brick and concrete, normal: a clock tower at the head of a wide market street, an arcade house on each side and a low arcade across the far end; the tower and the houses hide the street feet, so the tower goes first and then one house is thrown onto the other',
  parts: [{ id: 'P', kind: 'g7uArcadeCourt86', x: 0, z: 0, pave: [[2.0, 0, 15.2, 2*(zr - 2.9), 0xE3D6BC], [2.0, 0, 15.2, 0.5, 0xC9A36A], [-10.2, 7.4, 6.4, 4.4]], stalls: [[-10.6, 8.2], [-8.6, 6.4], [-2.4, 1.9], [2.6, -2.0]], trees: [[-12.4, 6.6], [-3.9, -2.6], [3.2, 2.6]] },
    { id: 'T', kind: 'g7uClock86', x: -10.2, z: 0, hx: 4.4, gh: 9, h: 50, ns: 5, ck: 7, nz: 2, pw: V.pT, bg0: 860 },
    arc('S', V.xS, zS, 0, 0x5E9C86, 0xC07A4A, 861), arc('N', V.xN, -zN, 2, 0xB4483A, 0xC07A4A, 862, { pw: V.pN }), arc('E', xE, V.zE, 1, 0xB4483A, 0xD3A057, 863, { ax: 'z', l: V.lE, nb: 3, fh: 6.5, st: 1, pw: V.pE })],
  charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'The tower hides the street feet!', ftip: 'One house can topple the other.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 20, w1max: 84, extra: rep('S:z+', 1, 3) }, occInfo: 'L86: the tower side along the street shows across the lane or after turning the view' }
};
