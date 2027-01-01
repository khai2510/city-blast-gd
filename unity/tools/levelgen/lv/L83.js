// L83 Long Gallery (U-301, NORMAL): four brick and concrete gallery blocks in two staggered wings, tall on the left of each wing, low on the
// right. Lesson L5 (order): in each wing the tall block goes first and lies down on its low neighbour; start with the low one and the tall
// one has to be cut alone. The wings miss each other, so it takes two falls. Spec unity/levels-gd/U83.
'use strict';
const hl = 3.4, hd = 3.8, zw = 5.5, hts = [60, 42, 50, 32], col = [0xB5583C, 0xC98A4B, 0x8E4B43, 0xC47A52], T = 26;
const pos = [[-11.5, zw], [-2.3, zw], [2.3, -zw], [11.5, -zw]];
const P = hts.map((h, k) => ({ id: 'ABCD'[k], kind: 'g7uGallery83', x: pos[k][0], z: pos[k][1], hx: hl, hz: hd, h, gh: [8, 6.5, 8, 6.5][k], ns: [4, 3, 3, 2][k], pw: [1.5, 1.2, 1.5, 1.2][k], c: col[k], ban: [[0xD9A336, 0x2F7F86], [0x2F7F86, 0xA63A3A], [0xA63A3A, 0xD9A336], [0xD9A336, 0x2F7F86]][k], seed: k*3, bg0: 831 + k }));
const rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('A:x+', 0, 3), rep('A:x+', 1, 3)), w2 = [].concat(rep('C:x+', 0, 3), rep('C:x+', 1, 3));
module.exports = {
  name: 'Long Gallery', bp: 'U83', slot: 83, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C,D', heroId: 'U-U83', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K83-gallery.js'],
  base: { A: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: 2.1 }, C: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: 2.1 }, '*': { preset: 'weak-tip', shove: 2, pierTnt: 1 } }, sf: [],
  pattern: 'ground, concrete and brick, normal: a picture gallery of four blocks in two staggered wings; in each wing the tall block lies down on its low neighbour',
  parts: P, charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'In each wing, the tall one goes first!', ftip: 'Tall one first, onto its neighbour.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'C'], other: true, multi: { w1min: 20, w1max: 80 }, occInfo: 'L83: the sides between two blocks show through the gap' }
};
