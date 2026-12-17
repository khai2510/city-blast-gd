// U-42: the remade L1-5 for the Unity port, as web level data (the same fields the current L1-5 carry, see the A1 / g7 levels).
// Spec + drawings: unity/levels-gd/U<n>/1-GD-SPEC.md, 2-ART.md ("Phương án chọn"). Builders: g7u.js. Slot = play position (1-based).
// sol = the sample plan [kind, "<bid>:<face>", floor, index] (selectMembers: the upright members of that building on the extreme
// line of that face; x faces sorted by z descending, z faces by x ascending). Unity's L1 hand points at sol[0], the L2 hand at sol[0], sol[1].
'use strict';
const U1 = {
  name: 'Pillar Stage', bp: 'U1', slot: 1, tier: 'T', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U1', teaches: 'wood',
  target: 0.85, yaw: 0, d: 1,
  // weak-tip (n 1): one lost post and the stage tips that way (L1 teaches the double tap: ONE TNT must drop the hall). U-53 measured
  // that a TNT on a post face does not break the post 4.6 m away in Unity, so the spec's "one TNT between two posts" pair rule is not
  // relied on: one corner post is enough, the tip rule does the rest.
  base: { A: { preset: 'weak-tip', shove: 2.5 }, B: { preset: 'weak-tip', shove: 2.5 }, '*': 'weak' },
  sf: [],
  pattern: 'tutorial: a timber temple hall on a forest of tall posts; the back-right corner post gone and the stage tips, the hall slides off onto the gate',
  parts: [
    { id: 'A', kind: 'g7uStage', x: 0, z: 2, bg0: 61 },
    { id: 'B', kind: 'g7uGate', x: 8, z: -8.5, bg: 63 }
  ],
  charges: { tnt: 4 }, tntStart: 4,
  hint: 'A:x+', tip: '', noWords: 1, aid: { tip: false }, dbl: 1,
  ftip: 'A post holds a building up. Hit the posts.',
  lesson: { check: [[]] },
  // A:x+ floor 0: the right post line sorted by z descending -> [0] front-right, [1] back-right (towards the gate)
  sol: [['tnt', 'A:x+', 0, 1], ['tnt', 'B:z+', 0, 0]],
  bot: { hints: [['A', 'A:x+', 1], ['A', 'B:z+', 1]] },
  solW: [[['tnt', 'A:x+', 0, 1]], [['tnt', 'B:z+', 0, 0]]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A'] }   // check.js: lesson posts that must show from the opening 45° view
};
module.exports = { 1: U1 };
