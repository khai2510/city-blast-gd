// L2 Spire Belfry, remade (Khai 02/01/2027): the bell tower goes straight to the ground and is five storeys taller; the church and the two farmhouses are the ones
// of the first L2. A thick corner post takes two TNT, two posts on one side and the tower falls that way; the church takes two TNT on each front corner post, a farmhouse one.
'use strict';
const E = (k, d) => +(process.env[k + '2'] || d), KA = E('KA', 2), KB = E('KB', 2), T = E('T', 14);
const t = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]), p2 = (s, n) => t(s, 0, n).concat(t(s, 1, n));
const w1 = [].concat(p2('A:z-', Math.ceil(KA - 0.4))), w2 = [].concat(p2('C:z+', 1), p2('D:z+', 1), p2('B:z+', Math.ceil(KB - 0.4)));
module.exports = {
  name: 'Spire Belfry', bp: 'U2', slot: 2, tier: 'T', f: 12, kind: 'scene', hero: 'A,B,C,D', heroId: 'U-U2', teaches: 'wood',
  target: 0.85, yaw: 0, d: 1, kits: ['K02-belfry.js'],
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: KA }, B: { preset: 'crush', reach: 1.6, pierTnt: KB }, '*': { preset: 'stiff', reach: 1.6, shove: 1, pierTnt: 1 } }, sf: [],
  pattern: 'a tall needle-spire bell tower on the ground in front of a log church, a farmhouse either side; two posts on one side and the tower falls that way; every house takes its two front corner posts',
  parts: [
    { id: 'A', kind: 'g7uBellTower', x: 0, z: E('AZ', 10), bg: 71 },
    { id: 'B', kind: 'g7uLogChurch', x: 0, z: -7.5, hz: 7.5, bg: 73, open1: 1, roofD: 0.3 },
    { id: 'C', kind: 'g7uFarmhouse', x: -12, z: 3.3, hz: 3.5, bg: 74 }, { id: 'D', kind: 'g7uFarmhouse', x: 12, z: 3.3, hz: 3.5, bg: 75 }],
  charges: { tnt: T }, tntStart: T, hint: 'A:z+', tip: '', dud: 'Not yet. Two posts side by side!', ftip: 'Break two tower posts on the same side.',
  lesson: { check: [[]] }, sol: w1.concat(w2), batch: 2, pad: { dx: 0, dz: 0, r: 18 }, u42: { phe: true, other: true, legs: ['A'] }
};
