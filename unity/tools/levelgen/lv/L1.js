// L1 Pillar Stage, remade (Khai 02/01/2027): one big temple that stands on the ground and two small temples on open posts. The lesson uses only the small ones
// and leaves the big one whole for the player: TNT on a thick post of B, tap the same spot again (x2), swipe round, TNT on C (hidden behind the big temple in the
// opening view), BLAST. B and C fall outward, away from A. Then A is the player's: two posts side by side, two TNT on each.
'use strict';
const E = (k, d) => +(process.env[k + '1'] || d), KT = E('KT', 2), KB = E('KB', 2), T = E('T', 15);
const A = { x: E('AX', 6.4), z: E('AZ', 1.2) }, B = { x: E('BX', -9.8), z: E('BZ', 7.4) }, C = { x: E('CX', -1.5), z: E('CZ', -13.1) };
const t = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]), lesson = [].concat(t('B:z+', 1, 2), t('C:z-', 0, 1)), play = [].concat(t('A:x+', 0, 2), t('A:x+', 1, 2));
module.exports = {
  name: 'Pillar Stage', bp: 'U1', slot: 1, tier: 'T', f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U1', teaches: 'wood',
  target: 0.85, yaw: 0, d: 1, kits: ['K01-temples.js'],
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 1.8, pierTnt: KT }, B: { preset: 'weak', shove: E('SH', 1), pierTnt: KB }, C: { preset: 'weak', shove: E('SH', 1), pierTnt: 1 } }, sf: [],
  pattern: 'tutorial: a big timber temple on the ground, a small temple on thick open posts beside it and another small one behind it; the lesson drops the two small ones outward, the big one is left for the player',
  parts: [{ id: 'A', kind: 'g7uGreatTemple', x: A.x, z: A.z, pw: 1.1, bg: 61 }, { id: 'B', kind: 'g7uShrine', x: B.x, z: B.z, pw: 1.0, bg: 63 }, { id: 'C', kind: 'g7uShrine', x: C.x, z: C.z, X: 2.6, Z: 2.0, pw: 0.75, bg: 64 }],
  charges: { tnt: T }, tntStart: T,
  hint: 'B:z+', tip: '', noWords: 1, aid: { tip: false }, dbl: 1, ftip: 'Posts hold it up. Stack TNT on one.',
  lesson: { check: [[]] }, sol: lesson.concat(play), solW: [lesson, play], pad: { dx: 0, dz: 0, r: 18 },
  u42: { phe: true, other: true, multi: { w1min: 10, w1max: 40 }, occInfo: 'L1: C is hidden on purpose, the lesson turns the view' }
};

if(process.env.SAUDAY){ const m = module.exports; m.parts = m.parts.slice(0, 1); m.hero = 'A'; m.charges = { tnt: T - 3 }; m.tntStart = T - 3; m.sol = play; m.solW = [play]; m.u42 = { phe: true, other: true }; }   // bench only: what the player meets after the lesson
