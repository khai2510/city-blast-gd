// L88 Safe Harbour (U-301, NORMAL, blue house): a 60 m harbour office tower, its 34 m annex beside it, a quay hall in two bays and the blue
// hospital at the far left corner, in the line of fall of the annex. Lesson L7: do not push the annex forward; lay the tower over it.
// Spec unity/levels-gd/U88.
'use strict';
const V = { kT: 2.8, kM: 2.4, kH: 3.35, pT: 1.9, pM: 1.7, pH: 1.65, hM: 34, xM: -7.2, xT: 2.4, xB: -12.9, zB: 8.4, sH: 4, z1: -7.6, z2: 2.6, xH: 11.0 }, { kT, kM, kH } = V, T = 26, rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('T:x-', 0, 3), rep('T:x-', 1, 3)), w2 = [].concat(rep('H1:x+', 1, 4), rep('H2:x+', 1, 4));
const keeps = [{ kind: 'keep6', x: V.xB, z: V.zB, floors: 3, cx: 2, cz: 3, name: 'the hospital', role: 'hospital', type: 'hospital', fixType: 'hospital' }];
module.exports = {
  name: 'Safe Harbour', bp: 'U88', slot: 88, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U88', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K89-harbour.js'],
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: kT }, M: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: kM }, '*': { preset: 'weak-tip', shove: V.sH, pierTnt: kH } }, sf: [],
  pattern: 'ground, steel and brick, normal, blue building: a harbour tower, its lower annex between it and the line of the blue hospital, and a quay hall; lay the tower over the annex, never push the annex forward',
  parts: [{ id: 'P', kind: 'g7uBasin89', x: 0, z: 0, water: [3.6, 9.2, 12.5, 8.4], boats: [[1.4, 7.8], [5.6, 10.8]], posts: [[-2.4, 4.0], [1.4, 4.0], [5.4, 4.0], [-3.6, 9.0]] },
    { id: 'T', kind: 'g7uHarbour89', x: V.xT, z: -7.6, hx: 4.0, gh: 8, h: 60, ns: 5, pw: V.pT, crown: 1, seed: 1, bg0: 891 },
    { id: 'M', kind: 'g7uHarbour89', x: V.xM, z: -7.8, hx: 3.4, gh: 7, h: V.hM, ns: 3, pw: V.pM, ac: 0x4F8F7C, seed: 4, skin: { def: 'wall', 'x+': 'glass' }, bg0: 892 },
    { id: 'H1', kind: 'g7uQuay89', x: V.xH, z: V.z1, pw: V.pH, seed: 0, bg: 893 }, { id: 'H2', kind: 'g7uQuay89', x: V.xH, z: V.z2, pw: V.pH, seed: 1, ac: 0x4F8F7C, bg: 894 }],
  charges: { tnt: T }, tntStart: T, keepMax: 0.05,
  tip: '', dud: 'Lay the tower on its annex!', ftip: 'Never push it toward the blue.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 40, w1max: 84, extra: [].concat(rep('H1:x+', 1, 4), rep('H2:x+', 1, 3)) }, wrong: ['M'], occInfo: 'L88: the annex side of the tower shows after turning the view' },
  keeps, keep: { name: 'the hospital', sides: [], type: 'hospital', role: 'hospital', full: 1 }
};
