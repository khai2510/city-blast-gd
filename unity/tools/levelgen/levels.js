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
const U2 = {
  name: 'Spire Belfry', bp: 'U2', slot: 2, tier: 'T', f: 12, kind: 'scene', hero: 'A,B,C,D', heroId: 'U-U2', teaches: 'wood',
  target: 0.85, yaw: 0, d: 1,
  // two legs side by side (reach 1.6 gaps: the 6 m / 8 m sides are neighbours, the 10 m diagonal is not): the tower tips that way
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5 }, B: 'crush', '*': { preset: 'stiff-tip', reach: 1.6, shove: 2 } },
  sf: [],
  pattern: 'tutorial (BLAST card): a needle-spire belfry on a 4-leg gate in front of a log church; two back legs and the spire falls along the church roof; each farmhouse takes its two front corner posts',
  parts: [
    { id: 'A', kind: 'g7uBelfry', x: 0, z: 10, bg0: 71 },
    { id: 'B', kind: 'g7uLogChurch', x: 0, z: -6, bg: 73 },
    { id: 'C', kind: 'g7uFarmhouse', x: -11.5, z: 3.5, bg: 74 },
    { id: 'D', kind: 'g7uFarmhouse', x: 11.5, z: 3.5, bg: 75 }
  ],
  charges: { tnt: 10 }, tntStart: 10,
  hint: 'A:z+', tip: '', dud: 'Not yet. Two legs side by side!',
  ftip: 'Break two tower legs on the same side.',
  lesson: { check: [[]] },
  // A:z- floor 0 = the two back legs (x ascending); C / D / B:z+ = the two front corner posts. Unity's L2 hand: sol[0], sol[1]
  sol: [['tnt', 'A:z-', 0, 0], ['tnt', 'A:z-', 0, 1], ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 1], ['tnt', 'D:z+', 0, 0], ['tnt', 'D:z+', 0, 1], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1]],
  bot: { hints: [['A', 'A:z-', 1], ['A', 'A:z-', 1], ['A', 'C:z+', 1], ['A', 'D:z+', 1]] },
  batch: 2,
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A'] }
};
const U3 = {
  name: 'Clock House', bp: 'U3', slot: 3, tier: 'T', f: 7, kind: 'scene', hero: 'T,A,B,C', heroId: 'U-U3', teaches: 'legs',
  target: 0.85, yaw: 0, d: 1,
  // pierTnt 1: a ground post holds 0.6 of one TNT on contact (BASE v15), so a TNT ON a post breaks it but one on the wall panel next to it
  // (>= 1.8 m away: 260 x (1 - d/3.8)^1.1) does not: "legs, not walls" holds by the numbers, not by luck
  base: { T: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: 1 }, A: { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 1 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 1 } },
  sf: [],
  pattern: 'legs not walls: a white clapboard hall with a clock tower on a 4-leg gate in front of it; the two back legs and the tower breaks the hall roof in two; the wings take their two front corner posts',
  parts: [
    { id: 'A', kind: 'g7uHall', x: 0, z: -7.5, bg: 82 },
    { id: 'T', kind: 'g7uClockTower', x: 0, z: 3.0, bg0: 83 },   // spec z 1.5 (legs 1 m before the hall wall): a TNT on that wall then broke a leg; 2.5 m keeps "wall" and "leg" apart
    { id: 'B', kind: 'g7uWing', x: -13, z: 2, bg: 85 },
    { id: 'C', kind: 'g7uWing', x: 13, z: 2, bg: 86 }
  ],
  charges: { tnt: 10 }, tntStart: 10,
  tip: '', dud: 'Not yet. Two legs side by side!',
  ftip: "Blast the clock tower's legs, not its walls.",
  sol: [['tnt', 'T:z-', 0, 0], ['tnt', 'T:z-', 0, 1], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1], ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 1], ['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T'], wrong: ['A', 'T', 'B', 'C'] }
};
const U4 = {
  name: 'Pile Light', bp: 'U4', slot: 4, tier: 'N', f: 11, kind: 'scene', hero: 'A,B,C', heroId: 'U-U4', teaches: 'brick',
  target: 0.85, yaw: 0, d: 1,
  // two legs side by side (5.5 m apart; reach 1.6: a leg between them is not "nearby", 9.5 m), the brick houses 2 corner piers on one face
  // brick piers keep the ladder (pierTnt 2 tried: house C dropped one storey only, plan 62 %). Web gates 3 / 4 for N miss with this
  // (3 best = 58 %, 5 TNT = 88.7 %: the lighthouse lands on house B whole); BotBench re-measures them on Unity physics (U-53: brick sturdier)
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: 1 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1 } },
  sf: [],
  pattern: 'two nearby legs: a white timber pile lighthouse on six legs between two brick houses; the two legs on the -x side and it falls across the keeper house; brick is shown (harder than wood) before it is taught',
  parts: [
    { id: 'A', kind: 'g7uPileLight', x: 0, z: 1.5, bg0: 91 },
    { id: 'B', kind: 'g7uBrickHouse', x: -13, z: -2, bg: 93 },
    { id: 'C', kind: 'g7uBrickHouse', x: 13, z: -2, bg: 94, chimney: 2.0 }
  ],
  charges: { tnt: 10 }, tntStart: 10,
  tip: '', dud: 'Not yet. Two legs side by side!',
  ftip: 'Two nearby legs topple the lighthouse.',
  // A:x- floor 0 = the two legs at 150 / 210 deg (x -4.76), z descending; C / B:z+ = the front corner piers (x ascending)
  sol: [['tnt', 'A:x-', 0, 0], ['tnt', 'A:x-', 0, 1], ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 1], ['tnt', 'C:z+', 0, 1], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1]],
  launch: { el: ['brick'], slot: 4 },
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A'] }
};
module.exports = { 1: U1, 2: U2, 3: U3, 4: U4 };
