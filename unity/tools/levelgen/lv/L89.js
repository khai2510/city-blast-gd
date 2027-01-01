// L89 Safe Harbour (U-301, NORMAL, blue house): a 60 m harbour office tower, its 34 m annex beside it, a quay hall in two bays and the blue
// hospital at the far left corner, in the line of fall of the annex. Lesson L7: do not push the annex forward; lay the tower over it.
// Spec unity/levels-gd/U89.
'use strict';
const kT = 2.8, kM = 2.4, kH = 2.8, T = 26, rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('T:x-', 0, 3), rep('T:x-', 1, 3)), w2 = [].concat(rep('H1:z+', 0, 3), rep('H2:z+', 0, 3));
const keeps = [{ kind: 'keep6', x: -12.4, z: 8.6, floors: 3, cx: 2, cz: 3, name: 'the hospital', role: 'hospital', type: 'hospital', fixType: 'hospital' }];
module.exports = {
  name: 'Safe Harbour', bp: 'U89', slot: 89, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U89', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K89-harbour.js'],
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: kT }, M: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: kM }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: kH } }, sf: [],
  pattern: 'ground, steel and brick, normal, blue building: a harbour tower, its lower annex between it and the line of the blue hospital, and a quay hall; lay the tower over the annex, never push the annex forward',
  parts: [{ id: 'P', kind: 'g7uBasin89', x: 0, z: 0, water: [3.6, 9.2, 12.5, 8.4], boats: [[1.4, 7.8], [5.6, 10.8]], posts: [[-2.4, 4.0], [1.4, 4.0], [5.4, 4.0], [-3.6, 9.0]] },
    { id: 'T', kind: 'g7uHarbour89', x: 2.2, z: -7.6, hx: 4.0, gh: 8, h: 60, ns: 5, pw: 1.9, crown: 1, seed: 1, bg0: 891 },
    { id: 'M', kind: 'g7uHarbour89', x: -8.2, z: -7.8, hx: 3.4, gh: 7, h: 34, ns: 3, pw: 1.7, ac: 0x4F8F7C, seed: 4, skin: { def: 'wall', 'x+': 'glass' }, bg0: 892 },
    { id: 'H1', kind: 'g7uQuay89', x: 11.0, z: -7.4, pw: 1.6, seed: 0, bg: 893 }, { id: 'H2', kind: 'g7uQuay89', x: 11.0, z: 0.4, pw: 1.6, seed: 1, ac: 0x4F8F7C, bg: 894 }],
  charges: { tnt: T }, tntStart: T, keepMax: 0.05,
  tip: '', dud: 'Lay the tower on its annex!', ftip: 'Never push it toward the blue.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 40, w1max: 84 }, wrong: ['M'], occInfo: 'L89: the annex side of the tower shows after turning the view' },
  keeps, keep: { name: 'the hospital', sides: [], type: 'hospital', role: 'hospital', full: 1 }
};
