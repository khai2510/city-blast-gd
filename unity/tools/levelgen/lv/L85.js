// L85 Weaver Blocks (U-301, NORMAL, after the L84 hard): twelve weavers' houses in six pairs, a tall brick loom house built against a low timber
// weaving shed; the pairs turn a quarter each time, like a basket weave. One charge at the foot takes a pair. Spec unity/levels-gd/U85.
'use strict';
const cx = 10.9, cz = 5.9, T = 32, col = [0xA94B38, 0xC07A45, 0x8C4238];
const U = [[-cx, -cz, 'x', 0], [0, -cz, 'z', 0], [cx, -cz, 'x', 1], [-cx, cz, 'z', 1], [0, cz, 'x', 0], [cx, cz, 'z', 0]], ids = ['A1', 'A2', 'A3', 'B1', 'B2', 'B3'];
const parts = [{ id: 'P', kind: 'g7uDyeYard85', x: 0, z: 0, pave: [[0, 0, 30, 3.2], [-5.5, 0, 3.0, 20], [5.5, 0, 3.0, 20]], racks: [[-5.6, 1.2, 'z'], [5.6, -1.0, 'z'], [0.4, 1.4, 'x']], tubs: [[-7.8, 0.2], [7.8, 0.4], [3.4, 0.4]] }];
U.forEach((u, k) => parts.push({ id: ids[k], kind: 'g7uWeavers85', x: u[0], z: u[1], ax: u[2], flip: u[3], nt: 3, ft: [5.6, 5.9, 5.3, 5.3, 4.9, 4.9][k], nl: 2, fl: 4.3, c: col[k % 3], seed: k, core: 'g7uDoHead', bg: 850 + k }));
const w1 = [['tnt', 'A1:z+', 0, 1], ['tnt', 'A2:x+', 0, 1], ['tnt', 'A3:z+', 0, 1], ['tnt', 'B1:x+', 0, 1], ['tnt', 'B2:z+', 0, 1], ['tnt', 'B3:x+', 0, 1]];
module.exports = {
  name: 'Weaver Blocks', bp: 'U85', slot: 85, tier: 'N', f: 9, kind: 'scene', hero: ids.join(','), heroId: 'U-U85', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K85-weavers.js'],
  base: { '*': { preset: 'weak-tip', shove: 2, pierTnt: 1 } }, sf: [],
  pattern: 'ground, brick and wood, normal: twelve weavers\' houses in six tall-and-low pairs laid like a basket weave; one charge at the foot takes a pair',
  parts, charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'Every pair stands on thin brick!', ftip: 'One foot holds two houses.',
  sol: w1, solW: [w1], pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L85 no lesson' }
};
