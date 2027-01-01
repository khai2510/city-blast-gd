// L90 Grand Terminal (U-301, BOSS): a great station hall with a glass barrel roof between two clock towers whose heavy heads stand on an open
// storey; a goods store and a bay of red drums behind it. The plaza side of the hall is thick riveted steel, the track side thin bare piers.
// Lessons L4 + L5: drop a head on the roof, light the drums behind the hall, then lay the trunks. Spec unity/levels-gd/U90.
'use strict';
const kA = 2.5, kH = 3.2, kG = 2, T = 32, rep = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const w1 = [].concat(rep('A:x+', 20, 0, 2), rep('A:x+', 20, 1, 2)), w2 = [].concat(rep('H:z-', 0, 1, 3), rep('H:z-', 0, 2, 3), rep('B:z+', 0, 0, 3), rep('B:z+', 0, 1, 3)), w3 = [].concat(rep('A:z+', 0, 0, 3), rep('A:z+', 0, 1, 3), rep('G:z-', 0, 1, 2));
module.exports = {
  name: 'Grand Terminal', bp: 'U90', slot: 90, tier: 'B', boss: true, f: 9, kind: 'scene', hero: 'A,B,H', heroId: 'U-U90', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K90-terminal.js'],
  base: { A: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: kA }, B: { preset: 'stiff-tip', reach: 1.25, shove: 5, shoveAll: 1, pierTnt: kA }, H: { preset: 'stiff-tip', reach: 1.25, shove: 2, pierTnt: kH }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: kG } }, sf: [],
  pattern: 'ground, steel, glass, brick and red drums, boss: a great station hall between two clock towers with heavy heads on an open storey, a goods store and red drums on the track side; heads on the roof, drums behind, trunks last',
  parts: [{ id: 'P', kind: 'g7uStation90', x: 0, z: 0, drums: [[-4.6, -7.5], [-2.8, -7.5], [-1.0, -7.5], [1.0, -7.5], [2.8, -7.5], [4.6, -7.5]], pave: [[0, 9.6, 23, 9.6], [0, 9.6, 2.4, 9.6, 0xF0E6D0]], tracks: [[-11.4, -8.6, 7.0], [11.4, -8.6, 7.0]], lamps: [[-5.4, 7.2], [5.4, 7.2], [-5.4, 12.0], [5.4, 12.0]], beds: [[-9.0, 9.6, 4.4, 3.0], [9.0, 9.6, 4.4, 3.0]] },
    { id: 'A', kind: 'g7uHeadTower90', x: -11.6, z: -0.8, hx: 3.8, gh: 8, h: 60, nt: 2, log: { y: 27, h: 5.5, tnt: 1.5 }, pw: 1.9, seed: 0, bg0: 901 },
    { id: 'B', kind: 'g7uHeadTower90', x: 11.6, z: -0.8, hx: 3.8, gh: 8, h: 47, nt: 2, nh: 2, log: { y: 22, h: 5.5, tnt: 1.5 }, pw: 1.9, seed: 1, bg0: 902 },
    { id: 'H', kind: 'g7uGrandHall90', x: 0, z: -0.8, hx: 7.0, hz: 5.0, gh: 9, h: 17.5, pw: 1.9, rk: 1, fk: 4, bg0: 903 },
    { id: 'G', kind: 'g7uGoods90', x: 0, z: -12.0, hx: 6.0, hz: 2.6, gh: 6.5, h: 15.5, pw: 1.5, bg0: 904 }],
  charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'The plaza side is solid steel!', ftip: 'Hit the hall from the tracks.',
  sol: w1, solW: [w1, w2, w3], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], other: true, multi: { w1min: 15, w1max: 84 }, occInfo: 'L90: the thin piers of the hall and the drums are on the track side (turn the view)' }
};
