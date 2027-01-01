// L98 Old Town (U-301, NORMAL, played at position 95; no lesson): twelve old town houses, four to a quarter, on an even grid of 2 x 2 cells whose
// front cell is the market square. Two neighbour piers of a quarter bring all four of its houses down. The ground piers are rusticated stone,
// 1.3 m thick, two bombs each. Spec unity/levels-gd/U98/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N98 || 32), K = +(process.env.K98 || 2.2), GP = +(process.env.GP98 || 1.3), NK = Math.ceil(K - 0.4001), B = 5.0, D = B + +(process.env.G98 || 3.4)/2;
const P1 = (b, i) => Array.from({ length: NK }, () => ['tnt', b, 0, i]);
const w1 = P1('A:z+', 1).concat(P1('A:z+', 2), P1('B:x+', 0), P1('B:x+', 1), P1('C:z+', 1), P1('C:z+', 2));
const RO = { tile: 0xB85C3A, tileD: 0x9A4A33, slate: 0x66707C, brown: 0x80503A };
module.exports = {
  name: 'Old Town', bp: 'U98', slot: 98, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U98', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K98-oldtown.js'],
  base: { '*': { preset: 'stiff-tip', reach: +(process.env.R98 || 1.6), shove: +(process.env.S98 || 2), pierTnt: K, hold: +(process.env.H98 || 0) } },
  sf: [],
  pattern: 'ground, stone, brick and timber: twelve old houses on stone shop fronts in three tight quarters of four on an even grid round a market square; two neighbour piers bring a whole quarter down',
  parts: [
    { id: 'A', kind: 'g7uQuarter98', gp: GP || undefined, x: -D, z: D, h: [5, 4, 4, 5], st: ['tile', 'tim', 'step', 'hip'], ax: [1, 1, 0, 0], c: [0xE0B45C, 0xF2E2BE, 0xB5573F, 0xE8CDA0], t: [0xFFF7E8, 0xFFF7E8, 0xFFF7E8, 0xB5655A], r: [RO.tile, RO.brown, RO.tileD, RO.slate], seed: 0, bg: 9801 },
    { id: 'B', kind: 'g7uQuarter98', gp: GP || undefined, x: D, z: -D, h: [5, 5, 4, 4], st: ['hip', 'step', 'flat', 'tile'], ax: [0, 1, 0, 1], c: [0xD99A86, 0xA94F38, 0x9CB08A, 0xF0D9A8], t: [0xFFF7E8, 0xFFF7E8, 0xFFF7E8, 0x8A5A45], r: [RO.slate, RO.tile, RO.tile, RO.tileD], seed: 1, bg: 9802 },
    { id: 'C', kind: 'g7uQuarter98', gp: GP || undefined, x: -D, z: -D, h: [6, 5, 5, 6], st: ['hip', 'tile', 'flat', 'tim'], ax: [0, 0, 1, 0], c: [0xC8714F, 0xE3A95A, 0xD9938A, 0xF4E6C8], t: [0xFFF7E8, 0xFFF7E8, 0xFFF7E8, 0xFFF7E8], r: [RO.tile, RO.slate, RO.tile, RO.brown], sq: [2*D, 2*D], seed: 2, bg: 9803 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two piers side by side!',
  ftip: 'Each quarter falls as one.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { phe: true, other: true, occInfo: 'L98: no lesson' }
};
