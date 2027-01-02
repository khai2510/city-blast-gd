// L62 Ribbon House (U-301, NORMAL, lesson L2): one long, gently curved apartment block built of five straight segments, highest at the far end. Every
// segment leans along the row (its columns are on that side). The two tall ones at the end stand on two thick banded columns each (both must go); the
// other three stand on slimmer ones (one is enough) and fall without them. Unity 02/01: 4 bombs on a slim column of B won the level, so B is thick too.
'use strict';
const V = { w: 4.4, g: 2.6, hz: 4, bow: 3.2, hs: [62,57,52,47,42], ns: [6,6,6,5,5], k: [4.6,2.6,1.8,1.8,1.8], cw: [1.9,1.4,1.1,1.1,1.1], wt: 8, wl: 3.8, wn: 2, tnt: 28, ft: 0.8, fc: null, ra: { preset: 'stiff-tip', reach: 4, shove: 2}, rule: { preset: 'weak-tip', shove: 3.5}, gh: 7 };
const P = V.w + V.g, X = i => (i - 2)*P, Z = i => { const t = (i - 2)/2; return +(V.bow*(0.5 - t*t)).toFixed(2); };
const walls = [0xDF7650, 0xE8925A, 0xEDA95F, 0xF0BE70, 0xF2CF86], ID = 'ABCDE';
const parts = [0, 1, 2, 3, 4].map(i => ({ id: ID[i], kind: 'g7uRibbon62', x: +X(i).toFixed(2), z: Z(i), hx: V.w/2, hz: V.hz, gh: V.gh, hs: V.hs[i], ns: V.ns[i], ry: +(Math.atan2(2*V.bow*((i - 2)/2)/2, P)).toFixed(3), ext: V.g/2 - 0.12,
  cw: V.cw[i], ct: V.k[i], fat: V.cw[i] > 1.2 ? 1 : 0, wt: V.wt, wl: V.wl, wn: V.wn, ft: V.ft, fc: V.fc, wall: walls[i], hut: i % 2 ? 0 : 1, seed: i, bg: 6201 + i }));
const st = (s, i, n) => Array.from({ length: Math.ceil(n) }, () => ['tnt', s, 0, i]), w1 = st('B:x+', 0, V.k[1]).concat(st('B:x+', 1, V.k[1])), w2 = st('A:x+', 0, V.k[0]).concat(st('A:x+', 1, V.k[0]));
module.exports = {
  name: 'Ribbon House', bp: 'U62', slot: 62, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C,D,E', heroId: 'U-U62', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K62-ribbon.js'],
  base: [0, 1, 2, 3, 4].reduce((o, i) => { o[ID[i]] = Object.assign({ pierTnt: V.k[i] }, i > 1 ? V.rule : V.ra); return o; }, {}),
  sf: [],
  pattern: 'ground, concrete and glass: one long gently curved apartment block of five straight segments, each on a thick stair wall at its left end and two columns at its right end, so it falls along the row; the two highest segments stand on two thick banded columns each and fall over the rest of the row when both are gone, the three lower ones stand on slimmer columns and fall without them',
  parts: parts,
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Which end falls into the others?',
  ftip: 'Push the row from its end.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['A'], wrong: ['E'], other: true, occInfo: 'L62 the back column of A needs a turn of the view' }
};
