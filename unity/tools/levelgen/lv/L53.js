// U-301 L53 Mill Lofts (NORMAL, lesson L2 "one falls, the rest follow"). Three parallel brick mills, each set one step back from the next: the far one
// carries a 62 m loft tower, the other two are low. The stagger leaves one end of the far mill's inner side open to the camera: blown there,
// it lies down across both other mills.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const W1 = [].concat(sel('A:x+', 0, 0, 2), sel('A:x+', 0, 1, 2));
const W2 = [].concat(sel('B:x+', 0, 1, 2), sel('B:x+', 0, 2, 2), sel('C:x+', 0, 1, 2), sel('C:x+', 0, 2, 2));
module.exports = {
  name: 'Mill Lofts', bp: 'U53', slot: 53, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U53', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 1.25, shove: 5, shoveAll: 1, pierTnt: 1.42 }, '*': { preset: 'stiff-tip', reach: 1.25, shove: 1.5, pierTnt: 1.6 } }, sf: [],
  pattern: 'ground, brick and concrete, normal: three parallel mills in a stepped row, the far one with a tall loft tower; drop it across the other two',
  parts: [
    { id: 'A', kind: 'g7uMill53', x: -10.9, z: 3.6, hx: 2.9, hz: 6.5, gh: 7.0, np: 4, pw: 1.7, mat: 'concrete', shaft: { sh: 7.8, n: 3, tower: { n: 4, hz: 3.1, z: -3.4 } }, dock: ['z+'], bg0: 531 },
    { id: 'B', kind: 'g7uMill53', x: 0.6, z: 0, hx: 2.9, hz: 6.5, gh: 5.4, np: 4, pw: 1.25, storeys: { n: 4, fh: 4.7 }, saw: 4, dock: ['z+'], bg0: 535 },
    { id: 'C', kind: 'g7uMill53', x: 10.9, z: -3.6, hx: 2.9, hz: 6.5, gh: 5.2, np: 4, pw: 1.25, storeys: { n: 3, fh: 4.6 }, saw: 4, dock: ['x+'], bg0: 538 }
  ],
  kits: ['K53-mill.js'],
  charges: { tnt: 28 }, tntStart: 28,
  tip: '', dud: 'One of them can take the rest!', ftip: 'Drop the tallest across the rest.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B', 'C'], other: true, occInfo: 'L53: the inner sides hide behind the next mill by design; one end of each shows past it', multi: { w1min: 40, w1max: 99 } }
};
