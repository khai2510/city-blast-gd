// L93 Court of Bricks (U-301, NORMAL, lesson L3 "clear first, then open"): a brick courthouse with a 62 m clock tower behind four corner
// blocks that cover its stone piers; drop the near blocks, then shoot two neighbour piers of the courthouse that stand free.
// Spec unity/levels-gd/U93/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N93 || 28), KC = +(process.env.K93 || 2.8), BX = +(process.env.X93 || 8.2), BZ = +(process.env.Z93 || 9.6);
const Tn = (b, i, n, f) => Array.from({ length: n }, () => ['tnt', b, f || 0, i]);
const w1 = Tn('D:x+', 0, 1).concat(Tn('E:z+', 0, 1), Tn('F:x+', 0, 1), Tn('G:x-', 0, 1)), W2 = Math.ceil(KC - 0.4001), w2 = Tn('C:z+', 1, W2).concat(Tn('C:z+', 2, W2));
module.exports = {
  name: 'Court of Bricks', bp: 'U93', slot: 93, tier: 'N', f: 9, kind: 'scene', hero: 'C', heroId: 'U-U93', teaches: 'L3',
  target: 0.85, yaw: 0, d: 1, kits: ['K93-court.js'],
  base: { C: { preset: 'stiff-tip', reach: +(process.env.R93 || 1.9), shove: +(process.env.V93 || 1), pierTnt: KC, hold: 2.5 }, '*': { preset: 'weak-tip', pierTnt: 1 } },
  sf: [],
  u70: { bond: +(process.env.BD93 || 1.3) },
  pattern: 'ground, brick on stone: a courthouse with a tall clock tower in the middle of four corner blocks; the near blocks cover the stone piers, so they go first and the second wave finds two piers side by side in the open',
  parts: [
    { id: 'C', kind: 'g7uCourt93', x: 0, z: 0, bg: 9301 },
    { id: 'D', kind: 'g7uChamber93', x: BX, z: BZ, seed: 0, bg: 9302 },
    { id: 'E', kind: 'g7uChamber93', x: -BX, z: BZ, seed: 1, bg: 9303 },
    { id: 'F', kind: 'g7uChamber93', x: BX, z: -BZ, seed: 2, bg: 9304 },
    { id: 'G', kind: 'g7uChamber93', x: -BX, z: -BZ, seed: 3, bg: 9305 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Two stone piers, side by side!',
  ftip: 'Clear the corners, then the court.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['C'], other: true, wrong: ['C'], multi: { w1min: 15, w1max: 60 }, occInfo: 'L93: the corner blocks cover the courthouse piers on purpose (lesson L3)' }
};
