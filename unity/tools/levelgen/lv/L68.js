// L68 Archive Block (U-301, NORMAL, lesson L3): two windowless record towers on a diagonal, each on three slim front columns and a massive back; a low
// brick reading room stands in front of each, so its slim columns can only be reached after the reading room is down. Two towers since 02/01: with one
// tower worth three quarters of the level Unity won with 10 bombs in one blast. Both fall forward, side by side, and miss each other.
// The back blocks take 8 bombs each: at 5, 11 bombs on the two left feet of N threw it sideways over M and won (Unity 3 of 3). At 8 the same 11 bombs
// still bring N down, but not M: 0 wins in 18 (best 78.3, once, when N clipped M). At 12, and bigger, the side test read a slide in 3 of 8 runs.
'use strict';
const V = { tnt: 35, fk: 4.6, bk: 8, bw: 3.0, bd: 2.4, pad: 0, hs: [52, 48], fw: 2.2, apt: 1.3, rr: 1.6, mr: 2.05, sh: 2, ft: 1.2, h1: 5, bkT: 3, mono: 4.8, dt: 12 };
const st = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]), k = Math.ceil(V.fk - 0.4);
const w1 = st('F:z+', 1, 2).concat(st('F:z+', 2, 2), st('G:z+', 1, 2), st('G:z+', 2, 2)), w2 = st('M:z+', 0, k).concat(st('M:z+', 1, k), st('N:z+', 0, k), st('N:z+', 1, k));
const arc = (id, x, z, hs, bg) => ({ id: id, kind: 'g7uArchive68', x: x, z: z, hx: 5, hz: 4.6, gh: 8, hs: hs, ns: 5, fw: V.fw, fk: V.fk, bk: V.bk, bw: V.bw, bd: V.bd, ruled: 1, pad: V.pad, ft: V.ft, mono: V.mono, dt: V.dt, bg: bg });
const room = (id, x, z, bg) => ({ id: id, kind: 'g7uReading68', x: x, z: z, h0: 5.2, h1: V.h1, ns: 2, bkT: V.bkT, apt: V.apt, w: [[0, 0, 6.2, 2.2, 5, 2]], bg: bg });
module.exports = {
  name: 'Archive Block', bp: 'U68', slot: 68, tier: 'N', f: 9, kind: 'scene', hero: 'M,N,F,G', heroId: 'U-U68', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K68-archive.js'],
  base: { '*': { preset: 'stiff-tip', reach: V.mr, pierTnt: V.fk, shove: 4, shoveAll: 1 }, F: { preset: 'stiff-tip', reach: V.rr, pierTnt: V.apt, shove: V.sh }, G: { preset: 'stiff-tip', reach: V.rr, pierTnt: V.apt, shove: V.sh } },
  sf: [],
  pattern: 'ground, concrete and brick: two windowless archive towers on a diagonal, three slim columns under the front of each and a massive back; a low brick reading room hides the slim columns of each; first the reading rooms, then the front rows, and the archives come down over the cleared yards',
  parts: [arc('M', -8.5, 0.5, V.hs[0], 6801), room('F', -8.5, 9.3, 6802), arc('N', 8.5, -9.5, V.hs[1], 6811), room('G', 8.5, -0.7, 6812)],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Something hides its feet.',
  ftip: 'Clear the front, then the feet.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: -1, r: 22 },
  u42: { legs: ['M', 'N'], wrong: ['F'], occInfo: 'L68 front row is hidden on purpose', multi: { w1min: 8, w1max: 60, extra: [] } }
};
