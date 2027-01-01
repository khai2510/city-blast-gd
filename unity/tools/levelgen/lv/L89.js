// L89 Riverside Flats (U-301, VERY EASY, right before the L90 super hard): ten slim concrete flats, 20-25 m, in two parallel rows along a river that runs
// toward the camera; each row = two wall-to-wall pairs and one single flat near the water's mouth. Spec unity/levels-gd/U89/1-GD-SPEC.md.
'use strict';
const W = 7.7, T = 32, ts = [-11, -0.75, 9.5], q = Math.SQRT1_2;
const c = [0xE9B99A, 0xF2E6C9, 0xB9CDB0, 0xE8C66E, 0xD98E73], c2 = [0xF2E6C9, 0xD98E73, 0xE8C66E, 0xB9CDB0, 0xE9B99A];
const parts = [{ id: 'P', kind: 'g7uRiver88', x: 0, z: 0, w: 5.0, l: 34, bridge: 4.5 }];
['A', 'B'].forEach((s, m) => ts.forEach((t, k) => { const x = (t + W)*q, z = (t - W)*q, C = m ? c2 : c, lists = [[{ h: 25, c: C[0], s: 0 }, { h: 23.5, c: C[1], s: 2 }], [{ h: 23.5, c: C[2], s: 1 }, { h: 22, c: C[3], s: 4 }], [{ h: 20.5, c: C[4], s: 3 }]];
  parts.push({ id: s + (k + 1), kind: 'g7uFlats88', x: m ? z : x, z: m ? x : z, ax: m ? 'z' : 'x', list: lists[k], ns: 3, core: 'g7uPtCore', chp: 3, bg: 880 + 10*m + k }); }));
const w1 = [['tnt', 'A1:z+', 0, 1], ['tnt', 'A2:z+', 0, 1], ['tnt', 'A3:z+', 0, 1], ['tnt', 'B1:x+', 0, 1], ['tnt', 'B2:x+', 0, 1], ['tnt', 'B3:x+', 0, 1]];
module.exports = {
  name: 'Riverside Flats', bp: 'U89', slot: 89, tier: 'R', f: 9, kind: 'scene', hero: parts.slice(1).map(p => p.id).join(','), heroId: 'U-U89', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K88-river.js'],
  base: { '*': { preset: 'weak-tip', shove: 2, pierTnt: 1 } }, sf: [],
  pattern: 'ground, concrete and glass, very easy: ten slim flats in two rows on both banks of a river that runs toward the camera; one charge at the foot takes a pair of flats',
  parts, charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'Every lobby is thin glass!', ftip: 'Give every block one bomb.',
  sol: w1, solW: [w1], pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L89 very easy' }
};
