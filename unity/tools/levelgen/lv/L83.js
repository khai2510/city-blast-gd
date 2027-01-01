// L83 Long Gallery (U-301, NORMAL): four brick and concrete gallery blocks round a small court, in two wings, tall on the left of each wing,
// low on the right; a stair tower stands in the court and no side shows it until a block is down. Lesson L5 (order): in each wing the tall
// block lies down on its low neighbour, then the stair tower goes in the next blast. Spec unity/levels-gd/U83.
'use strict';
const V = { kA: 4.2, kC: 4.1, kB: 1.6, kQ: 2.7, hQ: 24, pA: 2.2, pB: 1.5, pQ: 1.2, nA: 3, sl: 'x+', sw: 1.7, sk: 0.73, re: 1.4, gz: 6.2, nQ: 2 }, { kA, kC, kB, kQ, hQ } = V;
const hl = 3.4, hd = 3.8, hts = [60, 42, 50, 32], col = [0xB5583C, 0xC98A4B, 0x8E4B43, 0xC47A52], T = 30;
const pos = [[-5.8, -V.gz], [5.8, -V.gz], [-5.8, V.gz], [5.8, V.gz]];
const P = hts.map((h, k) => Object.assign({ id: 'ABCD'[k], kind: 'g7uGallery83', x: pos[k][0], z: pos[k][1], hx: hl, hz: hd, h, gh: [8, 6.5, 8, 6.5][k], ns: [4, 3, 3, 2][k], pw: [V.pA, V.pB, V.pA, V.pB][k], c: col[k], ban: [[0xD9A336, 0x2F7F86], [0x2F7F86, 0xA63A3A], [0xA63A3A, 0xD9A336], [0xD9A336, 0x2F7F86]][k], seed: k*3, bg0: 831 + k }, V.sl && k % 2 === 0 ? { slim: V.sl, sw: V.sw, sk: V.sk } : {}))
  .concat([{ id: 'Q', kind: 'g7uGallery83', x: 0, z: 0, hx: 1.9, hz: 1.9, h: hQ, gh: 5.5, ns: V.nQ, nx: 2, nz: 2, cx: 1, cz: 1, nb: 1, ng: 1, pw: V.pQ, c: 0xD9CBB0, noBan: 1, seed: 5, bg0: 835 }]);
const rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('A:x+', 1, V.nA), rep('A:x+', 2, V.nA), rep('C:x+', 0, V.nA), rep('C:x+', 1, V.nA)), w2 = [].concat(rep('Q:x+', 0, 3), rep('D:z+', 0, 2), rep('D:z+', 1, 2));
module.exports = {
  name: 'Long Gallery', bp: 'U83', slot: 83, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C,D', heroId: 'U-U83', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K83-gallery.js'],
  base: { A: { preset: 'stiff-tip', reach: V.re, shove: 6, shoveAll: 1, pierTnt: kA }, C: { preset: 'stiff-tip', reach: V.re, shove: 6, shoveAll: 1, pierTnt: kC }, Q: { preset: 'weak-tip', shove: 2, pierTnt: kQ }, '*': { preset: 'weak-tip', shove: 2, pierTnt: kB } }, sf: [],
  pattern: 'ground, concrete and brick, normal: a picture gallery of four blocks in two wings round a small court with a stair tower; in each wing the tall block lies down on its low neighbour, the stair tower shows only after that',
  parts: P, charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'In each wing, the tall one goes first!', ftip: 'Save TNT for the court.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'C'], other: true, multi: { w1min: 20, w1max: 84, extra: rep('D:x+', 1, 3) }, occInfo: 'L83: the sides of the tall blocks show across the court lanes; the stair tower hides on purpose' }
};
