// L91 Confetti Row (U-301, VERY EASY, played at position 99 just before the L100 boss): twelve painted town houses in two tight terraces of six, either side of a narrow
// street along x; every terrace is one row of shared party walls, so it goes over as one long front. Spec unity/levels-gd/U91/1-GD-SPEC.md.
'use strict';
const HW = 2.35, Z = +(process.env.Z91 || 5.2), FA = +(process.env.FA91 || 4.8), FB = +(process.env.FB91 || 4.6), N = +(process.env.N91 || 26), PT = +(process.env.PT91 || 1);
const w = 0xFFFBF0, cream = 0xFBE3B4, rust = 0xB5563C, rose = 0xDB7386;
const A = { h: [4, 5, 4, 4, 5, 4], c: [0xE8604C, 0x8CCFA9, 0xF4B63F, 0xF39AAB, 0xFAE8C6, 0xC9573B], t: [w, w, w, w, rust, cream], gab: ['step', 'tri', 'bell', 'mans', 'step', 'tri'], awn: [0x3F9E77, 0xF4B63F, 0xE8604C, 0xC9573B, 0xE8604C, 0xF4B63F] };
const B = { h: [4, 3, 4, 3, 4, 3], c: [0xF7C592, rose, 0xB9C873, 0xF0A04B, 0xFBF1DC, 0xE8604C], t: [rust, w, w, w, rose, w], gab: ['bell', 'tri', 'step', 'mans', 'bell', 'step'], awn: [rose, 0xF4B63F, 0xE8604C, 0x3F9E77, rose, 0xF4B63F] };
const w1 = [['tnt', 'A:z+', 0, 2], ['tnt', 'A:z+', 0, 3], ['tnt', 'A:z+', 0, 4], ['tnt', 'B:z+', 0, 2], ['tnt', 'B:z+', 0, 3]];   // the back row over the street, the front row's feet with it
module.exports = {
  name: 'Confetti Row', bp: 'U91', slot: 91, tier: 'R', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U91', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K91-confetti.js'],
  base: { '*': { preset: 'stiff-tip', reach: 1.6, shove: +(process.env.S91 || 2.5), pierTnt: PT } },
  sf: [],
  pattern: 'ground, brick, rest: twelve painted town houses in two tight terraces of six either side of a narrow street; two street piers side by side gone and the whole terrace front goes over, across the street and into the other one',
  parts: [Object.assign({ id: 'A', kind: 'g7uConfetti91', x: 0, z: -Z, hw: HW, hz: 2.5, fh: FA, seed: 0, bg: 9101 }, A), Object.assign({ id: 'B', kind: 'g7uConfetti91', x: 0, z: Z, hw: HW, hz: 2.5, fh: FB, seed: 1, bg: 9111 }, B)],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Push one row into the other!',
  ftip: 'Drop one row onto the other.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L91 rest' }
};
