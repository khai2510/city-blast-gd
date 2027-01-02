// U-301 L53 Mill Lofts (NORMAL, lesson L2 "one falls, the rest follow"). Three brick mills side by side in steps; the one in the middle carries a 60 m loft
// tower. Whichever way the tower goes it takes one mill with it; the other one has to be paid for in a second wave, so the player counts bombs before firing.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const W1 = [].concat(sel('A:x-', 0, 0, 5), sel('A:x-', 0, 1, 5));
const W2 = [].concat(sel('C:x+', 0, 0, 3), sel('C:x+', 0, 1, 3), sel('B:x-', 0, 0, 2), sel('B:x-', 0, 1, 2));
module.exports = {
  name: 'Mill Lofts', bp: 'U53', slot: 53, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U53', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 2.1, shove: 5, shoveAll: 1, pierTnt: 4.6 }, B: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 1.8 }, C: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 1.8 } }, sf: [],
  pattern: 'ground, brick and concrete, normal: three mills side by side in steps, the middle one with a tall loft tower; it drops across one mill, the other needs its own wave',
  parts: [
    { id: 'A', kind: 'g7uMill53', x: 0, z: 0, hx: 2.9, hz: 6.5, gh: 5.8, np: 3, pw: 2.4, mat: 'concrete', shaft: { sh: 7.8, n: 3, tower: { n: 4, hz: 3.1, z: 3.4 } }, dock: ['z+'], bg0: 531 },
    { id: 'B', kind: 'g7uMill53', x: -10.9, z: 3.6, hx: 2.9, hz: 6.5, gh: 4.8, np: 3, pw: 1.5, storeys: { n: 3, fh: 4.7 }, saw: 4, dock: ['z+'], bg0: 535 },
    { id: 'C', kind: 'g7uMill53', x: 10.9, z: -3.6, hx: 2.9, hz: 6.5, gh: 4.8, np: 3, pw: 1.7, storeys: { n: 4, fh: 4.7 }, saw: 4, dock: ['z+'], bg0: 538 }
  ],
  kits: ['K53-mill.js'],
  charges: { tnt: 35 }, tntStart: 35,
  tip: '', dud: 'One of them can take another!', ftip: 'Save TNT for the last mill.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B', 'C'], other: true, occInfo: 'L53: each mill stands a step further back, so one end of every inner side shows', multi: { w1min: 40, w1max: 84 } }
};
