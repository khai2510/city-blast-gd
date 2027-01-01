// L86 Clock Arcade (U-301, NORMAL): a honey brick clock tower stands astride the head of a narrow shopping street: a 25 m arcade house on
// each side of the lane and a low market arcade across its far end. Lesson L2 (bundle): the tower is wider than the lane, laid along it
// (both corner piers on the street side) it takes all three. Spec unity/levels-gd/U86.
'use strict';
const kT = 3, kS = 1.8, kE = 2.4, T = 26, zr = 4.3, xr = 0.1;
const rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('T:x+', 0, 3), rep('T:x+', 1, 3), rep('E:x+', 1, 3));
const arc = (id, x, z, seed, awn, c, bg, o) => Object.assign({ id, kind: 'g7uArcade86', x, z, l: 3.2, w: 2.8, nb: 2, gh: 7, fh: 5.6, st: 3, pw: 1.3, seed, awn, c, bg }, o);
module.exports = {
  name: 'Clock Arcade', bp: 'U86', slot: 86, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U86', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K86-clock.js'],
  base: { T: { preset: 'stiff-tip', reach: 2.1, shove: 7, shoveAll: 1, pierTnt: kT }, E: { preset: 'weak-tip', shove: 1.5, pierTnt: kE }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: kS } }, sf: [],
  pattern: 'ground, brick and concrete, normal: a clock tower astride the head of a narrow shopping street, an arcade house on each side and a low arcade across the end; laid along the street the tower takes all three',
  parts: [{ id: 'P', kind: 'g7uArcadeCourt86', x: 0, z: 0, pave: [[3.5, 0, 22, 2*(zr - 2.8), 0xE3D6BC], [-1.6, 10.3, 20, 4.4], [-10.2, 6.6, 5, 4]], stalls: [[-10.2, 9.0], [-4.4, 10.9], [2.2, 10.9], [6.6, 9.4]], trees: [[-7.4, 11.2], [-1.1, 11.5], [5.0, 11.5]] },
    { id: 'T', kind: 'g7uClock86', x: -10.2, z: 0, hx: 4.4, gh: 9, h: 50, ns: 5, ck: 7, nz: 2, pw: 2.0, bg0: 860 },
    arc('S', xr, zr, 0, 0x5E9C86, 0xC07A4A, 861), arc('N', xr, -zr, 2, 0xB4483A, 0xC07A4A, 862), arc('E', 7.7, 0, 1, 0xB4483A, 0xD3A057, 863, { ax: 'z', l: 6.0, nb: 3, fh: 6.5, st: 1, pw: 1.5 })],
  charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'Lay the tower along the street!', ftip: 'Lay the tower along the street.',
  sol: w1, solW: [w1], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, occInfo: 'L86: the tower side along the street shows at its far corner or after turning the view' }
};
