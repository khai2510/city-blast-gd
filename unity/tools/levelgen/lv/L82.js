// L82 Terrace Ministry (U-301, NORMAL): a stepped limestone ministry. The tall middle tower stands on an open loggia inside a ring of planted
// wings, so its feet cannot be reached until a wing is down. Lesson L4: open the steps first, then cut the tower. Spec unity/levels-gd/U82.
'use strict';
const V = { kC: 2.4, kA: 2.6, kW: 2.4, kG: 1, hW: 19, pC: 1.8, pA: 1.75, pW: 1.6, hA: 26, shW: 4, shA: 1.5, sk: 'glass' }, { kC, kA, kW, kG, hW } = V, TNT = 30;
const T = { kind: 'g7uMinistry82', gh: 6.5, hs: V.hA, ns: 2, gx: 3, gz: 3, pw: V.pA }, W = { kind: 'g7uMinistry82', gh: 6.5, hs: hW, ns: 1, pw: V.pW, skin: V.sk };
const rep = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const w1 = [].concat(rep('C:x+', 20, 0, 2), rep('C:x+', 20, 1, 2), rep('B:z+', 0, 1, 3), rep('W:x-', 0, 2, 3), rep('N:z-', 0, 1, 3)), w2 = [].concat(rep('C:z+', 0, 0, 3), rep('C:z+', 0, 1, 3)), w3 = rep('A:x+', 0, 1, 3);
module.exports = {
  name: 'Terrace Ministry', bp: 'U82', slot: 82, tier: 'N', f: 9, kind: 'scene', hero: 'C', heroId: 'U-U82', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K82-terrace.js'],
  base: { C: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: kC }, A: { preset: 'weak-tip', shove: V.shA, pierTnt: kA }, B: { preset: 'weak-tip', shove: V.shA, pierTnt: kA }, G: { preset: 'weak-tip', shove: 1.5, pierTnt: kG }, '*': { preset: 'weak-tip', shove: V.shW, pierTnt: kW } }, sf: [],
  pattern: 'ground, concrete and glass, normal: a stepped ministry, the tower on an open loggia inside a ring of four planted wings and a glass hall; the wings hide its feet, so the ring opens first and the tower is cut in the next blast',
  parts: [
    { id: 'C', kind: 'g7uMinistry82', x: -3.4, z: -3.4, hx: 4.5, hz: 4.5, gh: 7, hs: 60, ns: 4, gx: 3, gz: 3, pw: V.pC, log: { k: 2, y: 28, h: 6.5, dk: 1.5, pw: 1.3, tnt: 2, uh: 4.1 }, crown: 1, bg0: 821 },
    Object.assign({}, T, { id: 'A', x: 8.8, z: -4.55, hx: 3.8, hz: 5.65, gz: 4, bg0: 822 }), Object.assign({}, T, { id: 'B', x: -4.55, z: 8.8, hx: 5.65, hz: 3.8, gx: 4, bg0: 823 }),
    Object.assign({ id: 'W', x: -10.55, z: -3.25, hx: 2.05, hz: 6.75, gx: 2, gz: 5, bg0: 825 }, W), Object.assign({ id: 'N', x: -2.2, z: -10.55, hx: 5.7, hz: 2.05, gx: 4, gz: 2, bg0: 826 }, W),
    { id: 'G', kind: 'g7uGlassHall82', x: 8.3, z: 8.3, hx: 3.0, hz: 3.0, h: 13, bg0: 824 }],
  charges: { tnt: TNT }, tntStart: TNT,
  tip: '', dud: 'Open the ring of steps first!', ftip: 'Steps first, then the tower.',
  sol: w1, solW: [w1, w2, w3], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A'], other: true, multi: { w1min: 20, w1max: 84, extra: [].concat(rep('A:x+', 0, 1, 3), rep('G:x+', 0, 1, 2)) }, occInfo: 'L82: the feet of the tower hide behind the ring on purpose' }
};
