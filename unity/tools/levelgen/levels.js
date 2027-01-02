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
  base: { A: { preset: 'weak-tip', shove: 3.5 }, B: { preset: 'weak-tip', shove: 2.5 }, '*': 'weak' },
  sf: [],
  pattern: 'tutorial: a timber temple hall on a forest of tall posts; the back-right corner post gone and the stage tips, the hall slides off onto the gate',
  parts: [
    { id: 'A', kind: 'g7uStage', x: 0, z: 2, bg0: 61, deckF0: 1, podT: 0.4, podD: 0.4, roofD: 0.25 },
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
  // two legs side by side (reach 1.6 gaps: the 6 m / 8 m sides are neighbours, the 10 m diagonal is not): the tower tips that way.
  // B: two front corner posts (8.45 m, gap 8.3) are a pair -> ring; reach written out = what the exporter gives Unity by default
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5 }, B: { preset: 'crush', reach: 1.6 }, '*': { preset: 'stiff', reach: 1.6, shove: 3 } },
  sf: [],
  pattern: 'tutorial (BLAST card): a needle-spire belfry on a 4-leg gate in front of a log church; two back legs and the spire falls along the church roof; each farmhouse takes its two front corner posts',
  parts: [
    { id: 'A', kind: 'g7uBelfry', x: 0, z: 10, bg0: 71 },
    { id: 'B', kind: 'g7uLogChurch', x: 0, z: -6, bg: 73, open1: 1, roofD: 0.3 },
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
// U-70 đợt 2 (Khai 18/12 14:4x): from L3 the buildings sit on the ground (no leg gate), sturdier, 15+ TNT. Same idea and kit as the
// U-42 Clock House (white clapboard hall, clock tower, wings), re-laid for the opening 45° view (camera +x +z sees the x+ / z+ faces):
// the tower stands left of the hall and tips +x across the hall's front; the hall, an annex and a front wing each take two neighbour
// corner posts. Every ground post is pierTnt 2 (Tram Depot r4 precedent): ONE TNT does not cut a post, TWO do -> 4 buildings x 2 posts
// x 2 TNT = 16 in one wave, stock 18. The leg version stays in git (cg-good-20261218-143032) if Khai wants it back.
const U3 = {
  name: 'Clock House', bp: 'U3', slot: 3, tier: 'T', f: 7, kind: 'scene', hero: 'T,A,E,D', heroId: 'U-U3', teaches: 'legs',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 2 }, A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, many bombs: a white clapboard hall with an annex, a clock tower on the ground left of it, a wing in front; two TNT on each of two neighbour corner posts per building, the tower falls across the hall',
  parts: [
    { id: 'A', kind: 'g7uHall', x: -2, z: -5, hx: 4.0, hz: 4.0, bg: 82 },
    { id: 'T', kind: 'g7uClockTower', x: -10.5, z: 1, ground: 1, ns: 2, bg0: 83 },
    { id: 'E', kind: 'g7uWing', x: 5.5, z: -4, bg: 85 },
    { id: 'D', kind: 'g7uWing', x: 12, z: -3.5, hx: 3.0, hz: 3.5, bg: 86 }
  ],
  charges: { tnt: 18 }, tntStart: 18,
  tip: '', dud: 'Not yet. More TNT on the ground floor!',
  ftip: 'Big buildings: fill the ground floor with TNT.',
  // T:x+ floor 0 = the tower's two right posts (z descending); A / D / B:z+ = the two front corner posts from the left. Each post twice.
  sol: [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1],
    ['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 1], ['tnt', 'A:z+', 0, 1],
    ['tnt', 'D:z+', 0, 0], ['tnt', 'D:z+', 0, 0], ['tnt', 'D:z+', 0, 1], ['tnt', 'D:z+', 0, 1],
    ['tnt', 'E:z+', 0, 0], ['tnt', 'E:z+', 0, 0], ['tnt', 'E:z+', 0, 1], ['tnt', 'E:z+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T', 'A', 'E', 'D'], wrong: ['A', 'T', 'E', 'D'], other: true, phe: true }
};
const U3legs = {
  name: 'Clock House', bp: 'U3', slot: 3, tier: 'T', f: 7, kind: 'scene', hero: 'T,A,B,C', heroId: 'U-U3', teaches: 'legs',
  target: 0.85, yaw: 0, d: 1,
  // pierTnt 1: a ground post holds 0.6 of one TNT on contact (BASE v15), so a TNT ON a post breaks it but one on the wall panel next to it
  // (>= 1.8 m away: 260 x (1 - d/3.8)^1.1) does not: "legs, not walls" holds by the numbers, not by luck
  base: { T: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: 1 }, A: { preset: 'stiff-tip', reach: 1.6, shove: 3, pierTnt: 1 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 1 } },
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
// U-70 đợt 3 (Khai 18/12 14:4x): L4 on the ground. Same idea (a white timber pile lighthouse between two brick houses, brick shown
// first), but the lighthouse stands on a walled keeper's storey on the ground (4 wood corner posts, pierTnt 2) and the brick houses are
// tougher (pierTnt 3: brick takes more than wood, the level's word). Two left posts x 2 TNT and the lighthouse falls -x onto house B;
// each house takes its two front corner piers x 3 TNT -> 4 + 6 + 6 = 16 in one wave, stock 18. The leg version: U4legs (cg-good-20261218-151731).
const U4 = {
  name: 'Pile Light', bp: 'U4', slot: 4, tier: 'N', f: 11, kind: 'scene', hero: 'A,B,C', heroId: 'U-U4', teaches: 'brick',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 2.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, many bombs, brick shown: a white timber lighthouse on its keeper\'s storey between two brick houses; two TNT on each left post and it falls across house B; three on each front brick pier',
  parts: [
    { id: 'A', kind: 'g7uPileLight', x: 0, z: 1.5, ground: 1, bg0: 91 },
    { id: 'B', kind: 'g7uBrickHouse', x: -13, z: -2, bg: 93 },
    { id: 'C', kind: 'g7uBrickHouse', x: 13, z: -2, bg: 94, chimney: 2.0 }
  ],
  charges: { tnt: 18 }, tntStart: 18,
  tip: '', dud: 'Not yet. Brick needs more TNT!',
  ftip: 'Brick is tough: pile more TNT on it.',
  // A:x- floor 0 = the keeper's storey's two left posts (z descending); C / B:z+ = the front corner piers (x ascending)
  sol: [['tnt', 'A:x-', 0, 0], ['tnt', 'A:x-', 0, 0], ['tnt', 'A:x-', 0, 1], ['tnt', 'A:x-', 0, 1],
    ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 0], ['tnt', 'C:z+', 0, 1], ['tnt', 'C:z+', 0, 1], ['tnt', 'C:z+', 0, 1],
    ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1]],
  launch: { el: ['brick'], slot: 4 },
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A', 'B', 'C'], wrong: ['A', 'B', 'C'], other: true, phe: true }
};
const U4legs = {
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
// U5 silos: centre = (R sin phi, -9 + R cos phi) round the barn (spec §4); inner legs = the two on the barn side
const u5 = (phi, R) => [Math.round(R*Math.sin(phi*Math.PI/180)*100)/100, Math.round((-9 + R*Math.cos(phi*Math.PI/180))*100)/100];
const [wx, wz] = u5(-60, 13), [fx, fz] = u5(-23, 16.5), [gx, gz] = u5(23, 16.5), [ex, ez] = u5(60, 13);
// (spec: W/E R 14 legs 5.5, F/G phi 20 R 15 legs 5.5 x 6.5: the leg decks (bounding boxes of the turned legs) of W and F overlapped and
// blew apart at rest, and the decks hid inner legs at 45 deg; searched on the real boxes: these give 8/8 at both camera signs, deck gap 0.97 m)
// (18/12, after Unity: the leg frame is longer in-out than across (W/E 5.5 x 4.0, F/G 5.0 x 4.5) so that, in the BASE tip rule's axis
// frame (Sim.Go / v15-base: dir = the dominant axis, |u| <= 0.35 = "mid" line, killed at 0.4 s), both OUTER legs of a turned silo
// stay in the far (hinge) line: at 5 x 5 one outer leg of W/E was "mid" (u -0.27), the silo hung on one leg and slid past the barn;
// F/G at 4.5 x 5 sat at u 0.36 (edge). Now W/E 0.41, F/G 0.45. F/G R 16.5 keeps 8/8 at 45 deg; web: plan 89.5, outward 49.4,
// inner 91.5. The outward test is chaotic here (the hinge legs kick into the barn on some layouts: 49 vs 93 %), check after edits.)
// U-70 đợt 3 (Khai 18/12 14:4x): L5 on the ground for the level Unity plays now, Red Barn (web E02, Khai still picks Red Barn or Octagon
// Farm: U5octo below). Same layout as E02 (a red barn and four stave silos stepping down to the camera); the open post storey under each
// is walled (g7uBarnG / g7uSiloG), so they sit on the ground. Every ground post pierTnt 2: two TNT on each of the two front corner posts
// and it tips forward -> 5 buildings x 2 posts x 2 TNT = 20 in one wave, stock 22. hit7 as E02 (armor 0.001: no effect, kept for parity).
const U5 = {
  name: 'Red Barn', bp: 'E02', slot: 5, tier: 'N', f: 7, kind: 'scene', hero: 'A', heroId: 'G7-E02', teaches: 'tip',
  target: 0.85, yaw: 0, d: 1, fillMax: 0.73, palette: 15632046, wslv: 1,
  hit7: { keys: ['wpost', 'wwall', 'mdW', 'g7roofL'], armor: 0.001, f: 3, reach: 1 },
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 0.6, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, many bombs: a red barn and four stave silos on walled ground storeys; two TNT on each of the two front corner posts and each tips forward',
  parts: [
    { id: 'A', kind: 'g7uBarnG', x: -18, z: -12, ns: 3 },
    { id: 'B', kind: 'g7uSiloG', x: 17, z: -15, ns: 6, sh: 4.5, lh: 4, r: 4.5 },
    { id: 'C', kind: 'g7uSiloG', x: 7.8, z: -5.8, ns: 5, sh: 4.5, lh: 4, r: 4.5 },
    { id: 'E', kind: 'g7uSiloG', x: -1.4, z: 3.4, ns: 4, sh: 4.5, lh: 4, r: 4.5 },
    { id: 'F', kind: 'g7uSiloG', x: -8, z: 12.6, ns: 3, sh: 4.5, lh: 4, r: 4.5 }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Two corners on the same side!',
  ftip: 'Blast two corners on one side: it tips that way.',
  // <id>:z+ floor 0 = the front corner posts, x ascending; each twice
  sol: ['A', 'B', 'C', 'E', 'F'].reduce((s, id) => s.concat([0, 0, 1, 1].map(i => ['tnt', id + ':z+', 0, i])), []),
  pad: { dx: 1, dz: -1.5, r: 30 },
  u42: { legs: ['A', 'B', 'C', 'E', 'F'], wrong: ['A', 'B', 'C', 'E', 'F'], other: true, phe: true }
};
const U5octo = {
  name: 'Octagon Farm', bp: 'U5', slot: 5, tier: 'N', f: 7, kind: 'scene', hero: 'A,W,F,G,E', heroId: 'U-U5', teaches: 'tip',
  target: 0.85, yaw: 0, d: 1,
  // reach 1.3 gaps: the 5.5 / 6.5 m sides are neighbours, the 7.8 / 8.5 m diagonals are not (one per side = it leans and stands)
  base: { A: { preset: 'stiff-tip', reach: 1.6, shove: 1 }, '*': { preset: 'stiff-tip', reach: 1.3, shove: 2, pierTnt: 1 } },
  sf: [],
  pattern: 'two legs on one side: four stave silos on an arc in front of an octagonal barn, each turned to face it; the two inner legs of each and the four fold in like petals onto the barn',
  parts: [
    { id: 'A', kind: 'g7uOctoBarn', x: 0, z: -9, bg: 100 },
    { id: 'W', kind: 'g7uStaveSilo', x: wx, z: wz, phi: -60, lg: [5.5, 4.0], D: 5.0, h: 30, bg0: 101, col: 0xB57F4D },
    { id: 'F', kind: 'g7uStaveSilo', x: fx, z: fz, phi: -23, lg: [5.0, 4.5], D: 4.5, h: 24, bg0: 103, col: 0xD9B079 },
    { id: 'G', kind: 'g7uStaveSilo', x: gx, z: gz, phi: 23, lg: [5.0, 4.5], D: 4.5, h: 24, bg0: 105, col: 0xD9B079 },
    { id: 'E', kind: 'g7uStaveSilo', x: ex, z: ez, phi: 60, lg: [5.5, 4.0], D: 5.0, h: 30, bg0: 107, col: 0xB57F4D }
  ],
  charges: { tnt: 11 }, tntStart: 11,
  tip: '', dud: 'Not yet. Two legs side by side!',
  ftip: 'Each silo needs two legs on one side.',
  // inner legs (turned frames): W x+ / z-, F x+ / z-, G x- / z-, E x- / z- (the extreme leg of that face is an inner one)
  sol: [['tnt', 'W:x+', 0, 0], ['tnt', 'W:z-', 0, 0], ['tnt', 'F:x+', 0, 0], ['tnt', 'F:z-', 0, 0], ['tnt', 'G:x-', 0, 0], ['tnt', 'G:z-', 0, 0], ['tnt', 'E:x-', 0, 0], ['tnt', 'E:z-', 0, 0]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['W', 'F', 'G', 'E'], inner: true, altOnly: true,
    // spec §8: 1 TNT per silo < 30 % (silos stand); 2 on diagonal legs: lean and stand; 8 outward (silos in the field, barn whole) < 85 %
    alt: { one: { pick: 'inner1', max: 30 }, diag: { pick: 'diag', max: 50 }, outward: { pick: 'outer', max: 85 }, inner: { pick: 'inner', max: 101 } } }
};
// U-62 / U-76 (Khai 18/12: L6+ on the ground, brick, many bombs). L6 Leaning Bell (spec unity/levels-gd/U6, PA1): a 45 m round
// bell tower at the head of a row of three brick shop houses. The spec's row ran diagonal (1, 0, -1); the base tip rule falls along an
// axis only, so the row runs along +x (fronts z+ all show at 45°: each next house is right of the last, not in front) and the tower,
// in line with the row (3 m in front it slid off B's front edge and missed C / D), falls +x down it with a 5 m gap to B so that its x+
// front and mid piers show (the back one is behind B). Three houses, not four: every target corner within 17.7 m of the centre (frame).
// Tower base n 1 (one lost pier tips it): with n 2 the front pier died alone 0.5 s before its pair (charges go 0.2 s apart) and the tower
// leaned toward that corner and fell +x+z past the row (web 65 %). With n 1 the side is the charge's side (Sim.SideOf): TNT on the
// x+ face of the mid pier -> +x down the row; on a z+ face -> toward the camera, the row stands (the wrong lesson). pierTnt 4: 2 TNT
// chip it, 4 drop it. The drum is 3 x 3 hidden core columns per ring (g7uBellTower P.cols: lying columns must be < 1.5 m high).
const U6 = {
  name: 'Leaning Bell', bp: 'U6', slot: 6, tier: 'N', f: 9, kind: 'scene', hero: 'T,B,C,D', heroId: 'U-U6', teaches: 'sweep',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs: a round ivory bell tower at the head of a row of brick shop houses; four TNT on its mid pier on the row side and it falls down the row like a domino',
  parts: [
    { id: 'T', kind: 'g7uBellTower', x: -12.5, z: 0, bg0: 111, cols: 3 },
    { id: 'B', kind: 'g7uBrickHouse', x: -0.5, z: 0, hx: 3.0, hz: 4.0, fh: 6.5, ns: 2, bg: 113, awn: 0x2E7D5B },
    { id: 'C', kind: 'g7uBrickHouse', x: 6.7, z: 0, hx: 3.0, hz: 4.0, fh: 6.0, ns: 2, bg: 114, awn: 0xC63E30, chimney: 1.2 },
    { id: 'D', kind: 'g7uBrickHouse', x: 13.9, z: 0, hx: 3.0, hz: 4.0, fh: 5.5, ns: 2, bg: 115, awn: 0x2F5E8E }
  ],
  charges: { tnt: 20 }, tntStart: 20,
  tip: '', dud: 'Not yet. Drop the tower onto the row!',
  ftip: 'Drop the tall tower onto the row.',
  // T:x+ floor 0 = the tower's right piers, z descending: [0] front, [1] mid (both in view), [2] back (behind house B); the mid one x 4
  sol: [['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T'], wrong: ['B', 'C', 'D'], other: true, occInfo: 'L6: only the back x+ pier + panel sit behind house B; the lesson piers (front, mid) show' }
};
// U-62 L7 Mill Chimneys (spec unity/levels-gd/U7, PA1; rest level R, 24 TNT). The spec's chimneys stand in front of the mill and fall
// back (-z) onto it: that needs the back piers, hidden at the 45° camera. Re-laid so each chimney falls toward a seen face (n 1 base
// as L6 T: one lost pier tips it, the side = the charge's side on a corner pier, the pier's position on a mid one):
//   A (K1) 42 m left of the mill, falls +x along it (its x+ mid pier's column passes just in front of the mill's front-left corner);
//   B (K2) 38 m front-left, falls +x across the yard onto shed D (S1); C (K3) 34 m right of the mill, falls +z (toward the camera) onto D;
//   (shed E (S2) behind C on A's line was dropped 18/12 21:0x: on Unity A crumbles on the mill and never reaches it; E stood alone
//   in 7 of 9 runs, 85.2-85.8 %, mean 87.6 < 90, and looked unfinished). The mill (n 1, pierTnt 3): three TNT on its front-left corner pier (the only
//   front pier no shed hides) and it tips toward the camera; a chimney that kills one of its ground piers drops it too. Sample 15 TNT.
// Each lesson pier's screen column (x - z) is clear of every building nearer the camera; every target corner within 17.7 m.
// U-328 (Lead 01/01/2027 17:10: L7 short of TNT, blind 19/30, moi 3/10, before the first booster at L9): more TNT only, buildings
// unchanged. Unity build 01/01 22:4x, BotBench blind 10 x 3, no rescue: 24 TNT 21/30 (moi 3/10 at 48 %, thuong 8, gioi 10), 26 27/30
// (moi 8, thuong 9, gioi 10: on the line), 28 29/30 and, file at 28 in a fresh Play, 27/30 (moi 8: its losses stall at 45 % with the
// stock spent), 30 29/30 (moi 9, thuong 10, gioi 10; 80-91 % of the stock used), 32 30/30 -> 30. Sample 15 TNT > 30 / 3: wave-1 rule holds.
const U7 = {
  name: 'Mill Chimneys', bp: 'U7', slot: 7, tier: 'R', f: 9, kind: 'scene', hero: 'A,B,C,M,D', heroId: 'U-U7', teaches: 'tall',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, B: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, C: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 },
    D: { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 2 },
    M: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, rest: a sawtooth weaving mill, three round brick chimneys and a timber shed; four TNT on a chimney\'s foot and it falls long across the mill or the sheds',
  parts: [
    { id: 'M', kind: 'g7uSawMill', x: 2.5, z: -7.5, hx: 7.0, hz: 4.0, bg: 121 },
    { id: 'A', kind: 'g7uChimney', x: -11, z: -7, h: 42, D: 4.0, Dt: 2.8, bg0: 122 },
    { id: 'B', kind: 'g7uChimney', x: -6, z: 5, h: 38, D: 3.8, Dt: 2.7, bg0: 123 },
    { id: 'C', kind: 'g7uChimney', x: 12.5, z: -1, h: 34, D: 3.6, Dt: 2.6, bg0: 124 },
    { id: 'D', kind: 'g7uWing', x: 12.25, z: 5, hx: 2.75, hz: 2.5, bg: 126, tw: 0xD9B98C }
  ],
  charges: { tnt: 30 }, tntStart: 30,
  tip: '', dud: 'Not yet. Drop a chimney on them!',
  ftip: 'Tall chimneys fall far: aim them at the sheds.',
  // A:x+ / B:x+ floor 0 = right piers, z descending: [1] mid; C:z+ / M:z+ = front piers, x ascending: C [2] right corner (the mid one is behind shed D), M [0] left corner
  sol: [['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1],
    ['tnt', 'B:x+', 0, 1], ['tnt', 'B:x+', 0, 1], ['tnt', 'B:x+', 0, 1], ['tnt', 'B:x+', 0, 1],
    ['tnt', 'C:z+', 0, 2], ['tnt', 'C:z+', 0, 2], ['tnt', 'C:z+', 0, 2], ['tnt', 'C:z+', 0, 2],
    ['tnt', 'M:z+', 0, 0], ['tnt', 'M:z+', 0, 0], ['tnt', 'M:z+', 0, 0]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A', 'B', 'C', 'M'], wrong: ['M', 'D'], other: true, occInfo: 'L7: only the back / hidden-side piers of each chimney are blocked; the lesson piers (A, B x+ mid, C z+ right corner, M z+ left corner) show' }
};
// U-62 L8 Star Fort (spec unity/levels-gd/U8, PA a; first Hard level, 22 TNT, sample ~19). The spec's corner towers fall INWARD (the
// front ones -x / -z: hidden faces at the 45° camera) and the square is turned 20°: the base tip rule falls along an axis toward the
// charged pier, so the fort is axis aligned and re-laid (g7u.js U8 header): back line C1 - keep T - C2 (z -8), C1 falls +x onto T, T on
// to C2; C3 front-left falls +x along the front wall onto C4 (front-right, pulled out to (11, 5) so its screen column (x - z) clears C1's
// lesson pier); C2 falls +z along the right wall onto C4. No back wall (it would sit against C1's x+ face). Lesson: 4 TNT on one tower.
// sol (web 18/12 PREP): 4 TNT each on A z+, C x+, B z+, T x+, D z+ = 20 of 22 -> 90.4 % wave 1, every building ~100 % down; the rest
// of the score is rubble lying above 1.5 m (thick cores, counted half) + the keep pile (5.5 m). Narrower cores (cols 3/4) did not help.
// U-98 (Khai 22/12: blind players won 9/10 by stacking 6-10 TNT on the keep's yard face; "harder spots on the front and back"): the keep's
// front (z+) and back (z-) pier rows, corners included, are stone-clad and take 2x hp (8 TNT on one). Its x+ / x- mid piers stay brick
// (4 TNT): the sol pier T:x+ mid still tips it onto B. Web 22/12: sol 90.4 % (same); 6 TNT on the yard corner / mid + 2 on D 46 -> 0.6 %;
// 10 spread on the front 46 -> 0.6 %; 3 front-mid + 3 x+ front corner 52 -> 0.6 %; 4 on T:x+ mid 49.5 % (same); 8 on one front pier 45 %.
// U-318 (Khai 01/01/2027, the two competitors' curve: no Hard before 20): Normal, blind bots >= 9/10 without removing or
// replacing a building; more TNT first (22 -> 28: blind 23/12 at 22 = moi 2/10, thuong 8/10, gioi 10/10, the losses all out of
// TNT), the keep's stone-clad rows (hard k 2) only if TNT alone stays short. The Unity build measures and sets the final count.
// Unity build 01/01 16:2x, BotBench blind 10 x 3, no rescue: 28 TNT 18/30 (moi 0/10 at 6 %: it spreads ~60 % of the stock over the
// keep's ground storey and breaks nothing), 36 27/30 (moi 9, thuong 8, gioi 10), 38 29/30 (moi 10, thuong 9, gioi 10) -> 38, hard rows kept.
const U8 = {
  name: 'Star Fort', bp: 'U8', slot: 8, tier: 'N', f: 9, kind: 'scene', hero: 'A,T,B,C,D', heroId: 'U-U8', teaches: 'stack',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 },
    A: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, B: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 },
    C: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, D: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, hard: a brick fort, four round corner towers and a tall keep in the back line, curtain walls; four TNT on one corner tower and it falls along the wall onto the keep or the next tower',
  parts: [
    { id: 'T', kind: 'g7uFortTower', x: 2, z: -8, hx: 3.5, gh: 6.0, h: 45, ns: 6, cols: 3, core: 'g7uBkCore', bg0: 131, hard: { rows: 'z', k: 2 } },
    { id: 'A', kind: 'g7uFortTower', x: -10, z: -8, hx: 2.5, h: 22, D: 5.4, ns: 3, round: 1, bg0: 132 },
    { id: 'B', kind: 'g7uFortTower', x: 10.5, z: -8, hx: 2.5, h: 22, D: 5.4, ns: 3, round: 1, bg0: 133 },
    { id: 'C', kind: 'g7uFortTower', x: -10, z: 7, hx: 2.5, h: 22, D: 5.4, ns: 3, round: 1, bg0: 134 },
    { id: 'D', kind: 'g7uFortTower', x: 11, z: 5, hx: 2.5, h: 22, D: 5.4, ns: 3, round: 1, bg0: 135 },
    { id: 'L', kind: 'g7uFortWall', x: -10, z: 0.25, ax: 'z', len: 8.3, ns: 2, fh: 4.0, bg: 136 },
    { id: 'F', kind: 'g7uFortWall', x: 0.5, z: 6, ax: 'x', len: 15.8, ns: 2, fh: 3.0, bg: 138 }
  ],
  charges: { tnt: 38 }, tntStart: 38,
  tip: '', dud: 'Not yet. Stack them on one tower!',
  ftip: 'Brick is tough: stack TNT on one corner tower.',
  // x+ faces, floor 0, z descending: [1] = mid pier; z+ faces, x ascending: [2] = right corner
  sol: [['tnt', 'A:z+', 0, 1], ['tnt', 'A:z+', 0, 1], ['tnt', 'A:z+', 0, 1], ['tnt', 'A:z+', 0, 1],
    ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1],
    ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1],
    ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1],
    ['tnt', 'D:z+', 0, 1], ['tnt', 'D:z+', 0, 1], ['tnt', 'D:z+', 0, 1], ['tnt', 'D:z+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A', 'B', 'C', 'D', 'T'], wrong: ['L', 'F'], other: true, occInfo: 'L8: back / hidden-side piers of each tower are blocked by the walls and towers; the sol piers (A, B, D z+ / C, T x+ mid, floor 0) show on the web sign' }
};
// U-62 L9 Wedge Tower (spec unity/levels-gd/U9, PA a; rest level after the first Hard, the Wrecking Ball unlocks here, 20 TNT). The spec's
// side houses stand BEHIND the wedge (the head knocked back onto them): a hidden face at the 45° camera, and a wedge only tips along an
// axis. Re-laid (g7u.js U9 header): the wedge is a right triangle with the nose (right angle) toward the camera, so both faces seen are
// axis faces; house A (spec P1) stands right of it (W on its x+ mid pier falls +x onto A), house B (P2) front-left (W on its z+ mid pier falls +z onto B): one
// fall, one house; the other house takes its own TNT. A sits behind the x+ mid pier's screen column (x - z) and B left of the z+ one,
// so neither hides a lesson pier. The crown (2 sections, double weight) rests loose on the shaft: the Ball knocks it off backward.
const U9 = {
  name: 'Wedge Tower', bp: 'U9', slot: 9, tier: 'R', f: 9, kind: 'scene', hero: 'W,A,B', heroId: 'U-U9', teaches: 'ball',
  target: 0.85, yaw: 0, d: 1,
  // U-188 after FAIL test-20261223-0542 (m6phys 9:S:W SLIDE / WRONGSIDE 3/3, 'W flat share 0.11 v 2.5'): W shoveAll (Unity only, as
  // L17/L19/L20/L26/L30): the tip kick is handed to the whole tower as a spin about the far pier line (Sim.Shove, shoveMode 2) instead of
  // pushing the podium decks (11 % of the body) out from under it. The web never reads shoveAll.
  base: { W: { preset: 'stiff-tip', n: 1, shove: 2.5, shoveAll: 1, pierTnt: 4 }, A: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, B: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, rest: a tall brick wedge on a corner plot, the nose to the camera, a heavy crown with a dome; U-188: twin halves with a see-through slot, centred on the podium; four TNT on a mid pier of one face and it falls on the house on that side',
  parts: [
    // U-188 (Khai 22/12): twin = the other half (the same wedge turned 180 deg), a 2.2 m see-through slot between the two backs (g7u.js U9);
    // the scene moved (+2, +2) so the back half stays inside the 17.7 m target circle; podium piers 1.0 -> 1.2 m (web wrong lesson 92.6 -> 11.6 %)
    { id: 'W', kind: 'g7uWedge', x: 0, z: 4, L: 11.6, n: 4, gh: 6.0, ns: 6, sh: 5.0, hs: 2, hh: 4.5, bg0: 141, twin: 2.2, bgB: 145, pw: 1.2, wg: 0.35, chpH: 4 },
    // wg 0.35 (U-188 build, 25330f09): the shafts lighter (pier load 1.43e6 -> 1.0e6 N, a third of PhysX crushN): 1 TNT / houses-only no
    // longer crushed a pier. chpH 4 (after FAIL 0542): crown cells 560 -> 280 hp so one Ball swing breaks a pocket of the crown (it was 1.4 %)
    { id: 'A', kind: 'g7uBrickHouse', x: 8.5, z: -1.5, hx: 3.5, hz: 3.5, fh: 5.5, ns: 2, bg: 143, awn: 0x2F5E8E },
    { id: 'B', kind: 'g7uBrickHouse', x: -5.5, z: 12.2, hx: 3.5, hz: 3.0, fh: 5.5, ns: 2, bg: 144, awn: 0xC63E30, chimney: 1.2 }   // z 11 -> 12.2 (U-188 build: B's rubble crushed the z+ mid pier, houses-only won 5/8)
  ],
  charges: { tnt: 20 }, tntStart: 20,
  tip: '', dud: 'Not yet. Drop the tower on a house!',
  ftip: 'Swing the Ball at the heavy top.',
  // W:x+ floor 0 = the x+ face piers, z descending: [0] nose, [1] mid, [2] back; B:z+ = its front piers, x ascending: [1] right corner
  sol: [['tnt', 'W:x+', 0, 1], ['tnt', 'W:x+', 0, 1], ['tnt', 'W:x+', 0, 1], ['tnt', 'W:x+', 0, 1],
    ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1],
    // U-188 twin: the wider tower lands short of A's far half (web A 71 % down, plan 87 %): 2 TNT on A's front mid pier -> 93.4 %
    ['tnt', 'A:z+', 0, 1], ['tnt', 'A:z+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['W', 'B'], wrong: ['W', 'A', 'B'], other: true, occInfo: 'L9: only the wedge back corner pier / the houses\' back piers can be blocked; the sol piers (W x+ mid, B z+ right corner) show' }
};
// U-62 L10 Twin Bridge (spec unity/levels-gd/U10, PA1; teaches "blast again", 26 TNT). A long arcaded market hall (two halves M, N,
// 14 m) stands in front of two 45 m brick towers joined by a sky bridge at 28-32 m: at the opening 45° camera the market hides the
// towers' ground storeys, so wave 1 drops the market (4 TNT on a front corner pier of each half: it tips toward the camera) and wave 2
// reaches the towers. The spec's towers fall into each other (T2 on its -x face: hidden at the camera). Web: T1 (id T; T2 = id U: the
// web selector reads one-letter ids) +x into T2 piles a 9 m heap (wave 2 ~88 %); both towers +z over the market rubble (the bridge tears
// between them) is cleaner (~96 %) -> sol = both +z; T +x still wins (a player's alternative).
// Score = 0.6 mass + 0.4 height: while a tower stands the score stays under 60 %, so one wave cannot win.
// sol = both waves in one list (Unity's P places it at once: a reference, not the player's way); solW = the two waves (check.js).
const U10w1 = [['tnt', 'M:z+', 0, 0], ['tnt', 'M:z+', 0, 0], ['tnt', 'M:z+', 0, 0], ['tnt', 'M:z+', 0, 0],
  ['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 0], ['tnt', 'N:z+', 0, 0]];
const U10w2 = [['tnt', 'T:z+', 0, 1], ['tnt', 'T:z+', 0, 1], ['tnt', 'T:z+', 0, 1], ['tnt', 'T:z+', 0, 1],
  ['tnt', 'U:z+', 0, 1], ['tnt', 'U:z+', 0, 1], ['tnt', 'U:z+', 0, 1], ['tnt', 'U:z+', 0, 1]];
const U10 = {
  name: 'Twin Bridge', bp: 'U10', slot: 10, tier: 'T', f: 9, kind: 'scene', hero: 'M,N,T,U', heroId: 'U-U10', teaches: 'steps',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', n: 1, shove: 6, pierTnt: 3 }, U: { preset: 'stiff-tip', n: 1, shove: 6, pierTnt: 3 },
    M: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 }, N: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, two waves: an arcaded market hall in front of twin brick towers joined by a sky bridge; the market hides the tower feet, drop it first, then blast again for the towers',
  parts: [
    { id: 'M', kind: 'g7uMarket', x: -5.6, z: 4.5, hx: 6.5, hz: 3.5, nx: 5, bg: 155 },
    { id: 'N', kind: 'g7uMarket', x: 7.6, z: 4.5, hx: 6.5, hz: 3.5, nx: 5, bg: 156 },
    { id: 'T', kind: 'g7uTwinTower', x: -7, z: -7, hx: 4.0, cols: 4, bg0: 151 },
    { id: 'U', kind: 'g7uTwinTower', x: 7, z: -9, hx: 4.0, cols: 4, bg0: 151 },
    { id: 'B', kind: 'g7uSkyBridge', x: 0, z: -8, len: 6.4, w: 4.0, y0: 28, bg: 151 }
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Not yet. Blast again!',
  ftip: 'Clear the front, then blast again.',
  // M / N:z+ floor 0 = the front piers, x ascending: [0] left corner; T / U:z+ = front piers, x ascending: [1] mid (T:x+ [1] = right mid)
  sol: U10w1.concat(U10w2), solW: [U10w1, U10w2],
  pad: { dx: 0, dz: -2, r: 18 },
  u42: { legs: ['T', 'U', 'M', 'N'], wrong: ['M', 'N', 'T', 'U'], other: true,
    multi: { w1min: 20, w1max: 60,
      // a player who spends the whole stock in wave 1 on what shows: the market corners again, T2's x+ piers (seen past the market end)
      extra: [['tnt', 'U:x+', 0, 1], ['tnt', 'U:x+', 0, 1], ['tnt', 'U:x+', 0, 1], ['tnt', 'U:x+', 0, 1], ['tnt', 'U:x+', 0, 0], ['tnt', 'U:x+', 0, 0],
        ['tnt', 'M:z+', 0, 2], ['tnt', 'M:z+', 0, 2], ['tnt', 'N:z+', 0, 2], ['tnt', 'N:z+', 0, 2], ['tnt', 'M:z+', 0, 4], ['tnt', 'N:z+', 0, 4]] },
    occInfo: 'L10: the tower piers are meant to hide behind the market at the opening view (spec §4); U (T2) x+ shows past the market end (one wave still cannot win: T stands)' }
};
// U-83 L11 Clock Spire (spec unity/levels-gd/U11, PA1; rest level after L10, 22 TNT, sample ~4-8). L6's recipe with a square Gothic
// clock tower: the tower C (46 m: 34 m shaft, a heavy clock room as its own body group, a slate spire) at the head of a row of three
// brick town houses running +x; four TNT on its x+ mid pier and it falls +x down the row. Layout moved from the spec table so that the
// x+ mid pier's screen column (x - z = -8) is clear of house P's front-left corner (-4.5, 2.5: -7.0): the tower at z 0, the row at
// z -1.5, P 3.5 m from the tower (spec 2.5-4.5), the houses a little narrower (P 7 x 8, Q / R 6.4 x 8: R's far corner 16.9 m <= 17.7).
// Web ids are one letter: C = tower, P / Q / R = R1 / R2 / R3 of the spec.
const U11 = {
  name: 'Clock Spire', bp: 'U11', slot: 11, tier: 'R', f: 9, kind: 'scene', hero: 'C,P,Q,R', heroId: 'U-U11', teaches: 'sweep',
  target: 0.85, yaw: 0, d: 1,
  base: { C: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, rest: a square Gothic brick clock tower with a heavy clock room and a slate spire at the head of a row of brick town houses; four TNT on its mid pier on the row side and it falls down the row',
  parts: [
    { id: 'C', kind: 'g7uClockSpire', x: -12, z: 0, hx: 4.0, hz: 4.5, cols: 4, bg0: 161 },
    { id: 'P', kind: 'g7uBrickHouse', x: -1, z: -1.5, hx: 3.5, hz: 4.0, fh: 5.5, ns: 2, bg: 163, awn: 0xD0392E },
    { id: 'Q', kind: 'g7uBrickHouse', x: 6.0, z: -1.5, hx: 3.2, hz: 4.0, fh: 5.0, ns: 2, bg: 164, awn: 0x2F5E8E, chimney: 1.0 },
    { id: 'R', kind: 'g7uBrickHouse', x: 12.8, z: -1.5, hx: 3.2, hz: 4.0, fh: 5.0, ns: 2, bg: 165, awn: 0x2E7D5B }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Drop the tower onto the row!',
  ftip: 'Tip the clock tower onto the row.',
  // C:x+ floor 0 = the tower's right piers, z descending: [0] front, [1] mid, [2] back; the mid one x 4
  sol: [['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1]],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['C'], wrong: ['P', 'Q', 'R'], other: true, occInfo: 'L11: only the back x+ pier of the tower can sit behind house P; the lesson piers (front, mid) show' }
};
// U-83 L12 Tiered Pagoda (spec unity/levels-gd/U12, PA1; normal level, 24 TNT). U-206 (Khai 22/12): H and B dressed as pagoda-style halls (pg: decor only, members unchanged). A five-tier pagoda P with a heavy roof on every tier,
// a shrine hall H on its +x side and a bell pavilion B on its +z side: four TNT on the x+ mid pier drop it +x onto H, on the z+ mid pier
// +z onto B; the other building takes its own TNT (wave 2 for a player). Layout moved from the spec table so that the x+ mid pier's
// line of sight to the 45° camera clears H: P at z -5 (spec -7), H set back to z -6.5 (its z+ face -2 is 2.5 m behind the ray from the
// pier), B at (-6, 9); every target corner <= 17.7 m from the origin.
const U12w1 = [['tnt', 'P:x+', 0, 1], ['tnt', 'P:x+', 0, 1], ['tnt', 'P:x+', 0, 1], ['tnt', 'P:x+', 0, 1]];
const U12w2 = [['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1]];
const U12 = {
  name: 'Tiered Pagoda', bp: 'U12', slot: 12, tier: 'N', f: 9, kind: 'scene', hero: 'P,H,B', heroId: 'U-U12', teaches: 'sweep',
  target: 0.85, yaw: 0, d: 1,
  base: { P: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, B: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick + timber, many bombs, normal: a five-tier pagoda with heavy curved roofs between a shrine hall and a bell pavilion; four TNT on the mid pier of one face and it falls that way onto the building on that side',
  parts: [
    { id: 'P', kind: 'g7uPagoda', x: -6, z: -5, hx: 4.5, hz: 5.0, bg0: 171 },
    { id: 'H', kind: 'g7uBrickHouse', x: 8, z: -6.5, hx: 5.0, hz: 4.5, fh: 5.0, ns: 2, bg: 175, pg: 1, tw: 0xEAE2D0, rc: 0xA6342C, rcD: 0x7E2620 },
    { id: 'B', kind: 'g7uBrickHouse', x: -6, z: 9, hx: 3.5, hz: 4.0, fh: 5.0, ns: 2, bg: 176, pg: 1, open: 1, bell: 1, tw: 0xEAE2D0, rc: 0xA6342C, rcD: 0x7E2620 }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Pick a side and drop the tower!',
  ftip: 'Heavy roofs fall far: pick the side.',
  // P:x+ floor 0 = the pagoda's right piers, z descending: [1] mid; B:z+ = the pavilion's front piers, x ascending: [0] left, [1] right
  // (pierTnt 2: two TNT each). sol = both waves in one list (Unity's P bench); solW = the player's two waves (spread.js)
  sol: U12w1.concat(U12w2), solW: [U12w1, U12w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['P'], wrong: ['P'], other: true, occInfo: 'L12: only the pagoda back piers can sit behind H / B; the lesson piers (x+ mid, z+ mid) show' }
};
// U-83 L13 Deco Steps (spec unity/levels-gd/U13, PA1; normal level before the Hard L14, 24 TNT, sample ~8-11). Three stepped brick Art Deco
// towers along +x, tallest left: D1 46 m (+ a sunburst crown and needle to ~53 m), D2 35 m, D3 28 m. Four TNT on D1's x+ mid pier tip it
// +x onto D2, D2 onto D3 (domino); what stands takes its own TNT on its x+ mid pier. Layout moved from the spec table (all at z -3): each
// next tower stands further back (z 1.5 / -2 / -4) so that the x+ mid pier's screen column (x - z) of the tower before it is clear of it
// at the 45° camera (D1 pier -7.25 vs D2 front-left -5.25; D2 6.75 vs D3 7.75); footprints 1 m smaller than the spec (9 x 10 / 8 x 9 /
// 7 x 8) and the members 46 / 35 / 28 m (the spec §7 frame fallback) so every target corner is <= 17.7 m. The kiosk S is left out.
// Web ids are one letter: A / B / C = D1 / D2 / D3 of the spec.
const U13w1 = [['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1]];
const U13w2 = [['tnt', 'B:x+', 0, 1], ['tnt', 'B:x+', 0, 1], ['tnt', 'B:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1], ['tnt', 'C:x+', 0, 1]];
const U13 = {
  name: 'Deco Steps', bp: 'U13', slot: 13, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,C', heroId: 'U-U13', teaches: 'sweep',
  target: 0.85, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 4 }, B: { preset: 'stiff-tip', n: 1, shove: 2.0, pierTnt: 3 }, C: { preset: 'stiff-tip', n: 1, shove: 2.0, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, normal: three stepped brick Art Deco towers in a row, tallest first; four TNT on the mid pier of the tallest on the row side and it knocks the next one over, which knocks the last',
  parts: [
    { id: 'A', kind: 'g7uDecoTower', x: -10.25, z: 1.5, hx: 4.5, hz: 5.0, bg0: 181, crown: 1, tiers: [[28, 9, 10], [39, 6.8, 7.8], [46, 4.8, 5.8]] },
    { id: 'B', kind: 'g7uDecoTower', x: 0.75, z: -2, hx: 4.0, hz: 4.5, bg0: 184, light: 1, col: 0xD89858, colD: 0xA8703E, tiers: [[22, 8, 9], [30, 6, 7], [35, 4.2, 5.2]] },
    { id: 'C', kind: 'g7uDecoTower', x: 11.25, z: -4, hx: 3.5, hz: 4.0, bg0: 187, light: 1, col: 0xB85B3C, colD: 0x8A4029, tiers: [[18, 7, 8], [24, 5.2, 6.2], [28, 3.8, 4.8]] }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Knock the tall one into the next!',
  ftip: 'Knock the tallest into the next one.',
  // A / B / C:x+ floor 0 = the tower's right piers, z descending: [1] mid. sol = wave 1 (D1 only); solW = the player's two waves (spread.js)
  sol: U13w1, solW: [U13w1, U13w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['A', 'B', 'C'], wrong: ['A', 'B', 'C'], other: true, occInfo: 'L13: only the back piers can sit behind the next tower; the x+ mid / front piers show' }
};
// U-127a (Khai 21/12): slot 14 now plays v2 (levels-v2.js U14v2). This v1 is only the way back: VARIANT=L14v1 (see build.js).
// U-83 L14 Dome Opera (spec unity/levels-gd/U14, PA1; the second Hard level, 26 TNT, sample ~17). A dome block V (8 thick brick piers,
// a body to 18 m, a drum, a heavy copper dome + lantern to ~46 m), a columned portico F in front of it, two slate-roofed wings A (W1) / B (W2).
// Hard by structure (spec §5): V's base is n 2 (two NEIGHBOUR piers on one face, reach 1.2: a mid pier of z+ and one of x+ are not a pair),
// 4 TNT each; one lost pier only cracks the skin next to it. Layout moved from the spec table, which hid every V pier at the 45° camera
// (F sat 0.5 m before V's z+ face, W2 against its x+ face): V at (-1, -6); F 4 m in front of it and shifted left so that its right end
// stays left of the line of sight of V's z+ mid pier (F 9 x 6, spec 18 x 7): the dome falls +z over all of F; wing A front-left of F
// (only its z+ left corner shows: 3 TNT, pierTnt 3, n 1, it tips +z); wing B on V's +x side set back (L6 rule: its front 4 m behind the
// line of sight of V's x+ mid pier): V tipped +x (x+ front corner + mid) lands on it (the spec's second way). Every target corner <= 17.7 m.
const U14w1 = [['tnt', 'V:z+', 0, 1], ['tnt', 'V:z+', 0, 1], ['tnt', 'V:z+', 0, 1], ['tnt', 'V:z+', 0, 1],
  ['tnt', 'V:z+', 0, 2], ['tnt', 'V:z+', 0, 2], ['tnt', 'V:z+', 0, 2], ['tnt', 'V:z+', 0, 2],
  ['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 0]];
const U14w2 = [['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0]];
const U14 = {
  name: 'Dome Opera', bp: 'U14', slot: 14, tier: 'H', f: 9, kind: 'scene', hero: 'V,F,A,B', heroId: 'U-U14', teaches: 'stack',
  target: 0.85, yaw: 0, d: 1,
  base: { V: { preset: 'stiff-tip', reach: 1.2, shove: 2.5, pierTnt: 4 }, F: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 },
    A: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 }, B: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, hard: an opera house, a heavy copper dome on a drum over eight thick piers, a columned portico in front, two slate-roofed wings; four TNT on each of two neighbour piers on one face and the dome falls that way over the portico',
  parts: [
    { id: 'V', kind: 'g7uDomeOpera', x: -1, z: -6, hx: 6.5, hz: 7.0, bg0: 191 },
    { id: 'F', kind: 'g7uPortico', x: -3, z: 8, hx: 4.5, hz: 3.0, bg: 193 },
    { id: 'A', kind: 'g7uBrickHouse', x: -12, z: 5, hx: 2.5, hz: 3.5, fh: 5.75, ns: 2, bg: 194, tw: 0xDEC89E, rc: 0x4A586A, rcD: 0x3A4656 },
    { id: 'B', kind: 'g7uBrickHouse', x: 12.25, z: -6, hx: 2.5, hz: 3.5, fh: 5.75, ns: 2, bg: 195, tw: 0xDEC89E, rc: 0x4A586A, rcD: 0x3A4656 }
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Not yet. Stack them under one side!',
  ftip: 'Stack TNT under one side of the dome.',
  // V:z+ floor 0 = the dome block's front piers, x ascending: [0] left corner (behind F), [1] mid, [2] right corner; A:z+ [0] = wing A's
  // front-left corner (the right one is behind F); B:z+ [0] = wing B's front-left corner. sol = both waves (Unity's P bench); solW = the player's waves
  sol: U14w1.concat(U14w2), solW: [U14w1, U14w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['V', 'A', 'B'], wrong: ['F', 'A', 'B'], other: true, occInfo: 'L14: V z+ left corner and A z+ right corner sit behind F, V x+ back pier behind B (by design); the sol piers (V z+ mid / right, A z+ left, B z+ left) show' }
};
// U-83 L15 Fire Hall (spec unity/levels-gd/U15, PA1; teaches the blue building: the `keep` intro card is at 15; 24 TNT, sample ~12-17).
// A red brick fire station T (two storeys, three engine doors on its x+ face) carrying a 45 m hose tower, two brick engine sheds G1 / G2
// (web ids P / Q) along +x, and a blue school (keep6, `keeps`) in front of the station (+z). The n 1 base tips the tower toward the face
// that loses its pier: x+ = down the shed row (right), z+ (the face toward the camera, the first one players tap) = onto the school
// -> OOPS. Layout moved from the spec table (its corners were 19.8 m from the pad centre, not 17.3): station at (-9, -5), the row at
// z -6.5 (the x+ piers' line of sight passes in front of P), the school 4 x 3 bays (8.7 x 6 m, spec 12 x 7) at (-8, 8): 5.5 m from
// the station's z+ face, 10 m from the x+ pier TNT; every corner <= 17.7 m from the pad centre (0, 0).
const U15w1 = [['tnt', 'T:x+', 0, 2], ['tnt', 'T:x+', 0, 2], ['tnt', 'T:x+', 0, 2], ['tnt', 'T:x+', 0, 2]];
const U15w2 = [['tnt', 'Q:z+', 0, 0], ['tnt', 'Q:z+', 0, 0], ['tnt', 'Q:z+', 0, 1], ['tnt', 'Q:z+', 0, 1]];
const U15 = {
  name: 'Fire Hall', bp: 'U15', slot: 15, tier: 'T', f: 9, kind: 'scene', hero: 'T,P,Q', heroId: 'U-U15', teaches: 'keep',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, blue building: a brick fire station with a tall hose tower, two engine sheds beside it and a blue school in front; four TNT on its mid pier on the shed side and it falls down the sheds; on the front it falls on the school',
  parts: [
    // U-350 (a) (QUEUE 02/01; Unity U-259 0-Net: blind 4/10, moi 0/4, 6 OOPS, the school 39-81 % hurt: 9-10 TNT tapped at random on the
    // opening view tipped the tower +z onto it): the station's z+ pier row (both corners too) clad in pale stone, hp x 3 (9 TNT on one
    // pier, > 1/3 of the stock): random TNT on the front no longer tips it that way; the x+ door piers stay brick (pierTnt 3), so the
    // tower still falls down the sheds, and x- / z- (after a turn) drop it on open ground. Was: no hard (web blind moi 0/10 8.3 %, thuong
    // 9/10, gioi 0/10 70.4 %: the web does not show the Unity OOPS, so the gate is Unity's BotBench).
    { id: 'T', kind: 'g7uFireHall', x: -9, z: -5, hx: 4.0, hz: 4.5, bg0: 201, hard: { face: 'z+', k: 3 } },
    { id: 'P', kind: 'g7uBrickHouse', x: 3.5, z: -6.5, hx: 3.5, hz: 4.0, fh: 4.6, ns: 2, bg: 203, tw: 0xC85A3E, rc: 0xB85634, rcD: 0x8E4026 },
    { id: 'Q', kind: 'g7uBrickHouse', x: 10.7, z: -6.5, hx: 3.2, hz: 4.0, fh: 4.6, ns: 2, bg: 204, tw: 0xA64430, rc: 0xB85634, rcD: 0x8E4026, chimney: 1.0 }
  ],
  keeps: [{ kind: 'keep6', x: -5, z: 8, floors: 3, cx: 4, cz: 2, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Drop the tower onto the sheds!',
  ftip: 'Tip it away from the blue building.',
  // T:x+ floor 0 = the station's right piers (4: three door bays), z descending: [0] front, [1] front-mid, [2] back-mid, [3] back
  sol: U15w1, solW: [U15w1, U15w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L15: the z+ left piers of the station sit behind the school (by design: the wrong way); the x+ piers show' }
};
// U-83 L16 Terminus Hotel (spec unity/levels-gd/U16, PA a; teaches turning the camera: the `rotate` moment is at 16; 22 TNT, sample ~7).
// L11's tower recipe (n 1 base: the face that loses its mid pier is the way it falls) as a red brick hotel T with a cream clock storey
// and a slate mansard (g7uClockSpire P.mansard). The targets sit BEHIND it: the station hall S on its -z side (only partly seen past T
// at the opening view), the waiting hall B on its -x side. Four TNT on T's z- mid pier (turn a quarter to see it) lay T back over S; B
// takes three TNT on a corner (wave 2). The faces the opening camera shows (z+ / x+) drop T on the empty square in front.
// S is shorter than the spec (14 x 8 m, not 20 x 8) so T's 9 m wide fall covers most of it.
const U16w1 = [['tnt', 'T:z-', 0, 1], ['tnt', 'T:z-', 0, 1], ['tnt', 'T:z-', 0, 1], ['tnt', 'T:z-', 0, 1]];
const U16w2 = [['tnt', 'B:x+', 0, 0], ['tnt', 'B:x+', 0, 0], ['tnt', 'B:x+', 0, 0]];
const U16 = {
  name: 'Terminus Hotel', bp: 'U16', slot: 16, tier: 'T', f: 9, kind: 'scene', hero: 'T,S,B', heroId: 'U-U16', teaches: 'rotate',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 2 }, B: { preset: 'weak-tip', shove: 1.5, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick, many bombs, teaches turning: a tall red brick station hotel with a slate mansard; the station hall and a waiting hall stand behind it; turn the view and tip it back onto the station',
  parts: [
    { id: 'T', kind: 'g7uClockSpire', x: 5, z: 6, hx: 4.0, hz: 4.5, cols: 4, hs: 33, hh: 5, rh: 7, mansard: 1, bg0: 211 },
    { id: 'S', kind: 'g7uBrickHouse', x: 5, z: -8, hx: 5.0, hz: 4.0, fh: 6.0, ns: 2, bg: 213, tw: 0xB85B3C, rc: 0x4A586A, rcD: 0x3A4656 },
    { id: 'B', kind: 'g7uBrickHouse', x: -9, z: 5, hx: 4.0, hz: 5.0, fh: 5.0, ns: 2, bg: 214, tw: 0xC25C3E, rc: 0x4A586A, rcD: 0x3A4656, chimney: 1.0 }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Turn the view and look behind!',
  ftip: 'Turn the view. Tip the hotel back onto the station.',
  // T:z- floor 0 = the hotel's back piers, x ascending: [1] mid (seen after a quarter turn); B:x+ [0] = the waiting hall's right-front corner
  sol: U16w1.concat(U16w2), solW: [U16w1, U16w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L16: the lesson pier is on the hidden z- face (turn the view, by design)' }
};
// U-83 L17 Brewery Yard (spec unity/levels-gd/U17, PA1; normal tier, revises turning (L16) + the blue building (L15); 24 TNT, sample ~7).
// Lead 19/12 20:4x concept (2): the brewhouse T is the malt-house recipe made tall (g7uBrickHouse, 5 x 5 m storeys + gable = 30 m, a green
// copper roof + kiln vent), not the 45 m g7uClockSpire: on Unity the 45 m shaft broke round its feet and its debris reached the blue
// building (best 42/50, report research-20261219-u83-L16-L17.md §5-§9). Two brick malt houses with kiln vents: M1 on its +x side (seen at the opening view), M2 on its -z side (behind it), and a blue building K (keep6, web types: school | hospital only) in front (+z).
// Two right ways: four TNT on T's x+ mid pier lay it on M1 (then eight round M2), or on the z- mid pier lay it on M2 (then M1).
// The malt houses take 2 TNT a pier (pierTnt 2). The blue building has three storeys (two: T fell over it, OOPS 0/2).
// TNT on the z+ face (the arched front, the nicest) drops it on the blue building: OOPS.
const U17w1 = [['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U17w2 = [['tnt', 'M2:z+', 0, 0], ['tnt', 'M2:z+', 0, 0], ['tnt', 'M2:z+', 0, 1], ['tnt', 'M2:z+', 0, 1],
  ['tnt', 'M2:x+', 0, 0], ['tnt', 'M2:x+', 0, 0], ['tnt', 'M2:x-', 0, 0], ['tnt', 'M2:x-', 0, 0]];
const U17 = {
  name: 'Brewery Yard', bp: 'U17', slot: 17, tier: 'N', f: 9, kind: 'scene', hero: 'T,M1,M2', heroId: 'U-U17', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  // 20/12 BUILD 06:1x (U-83, PREP 43 'b'): T shove 2.5 -> 6 + shoveAll (Unity-only, as L19/L20) so the tower's top goes with its shaft:
  // Unity T:x+ 10/10 (avg 96.9, K 0 % after wave 1 in 10/10), z- way 12/12 (avg 95.8, K 0 % in 12/12; was 5/12 touched, 1 OOPS),
  // wrong z+ still OOPS 6/6 (K 62-95 %). Web unchanged in layout; shoveAll is a deliberate web<->Unity gap (NEEDS_REVIEW).
  base: { T: { preset: 'stiff-tip', n: 1, shove: 6, shoveAll: 1, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, brick, many bombs, blue building, two right ways: a 30 m red brick brewhouse with a green copper roof, two malt houses on its right and behind it, a blue hospital in front; tip it right or back, never forward',
  parts: [
    { id: 'T', kind: 'g7uBrickHouse', x: -4, z: -2, hx: 4.0, hz: 4.5, fh: 5.0, ns: 5, bg: 221, tw: 0xB0553A, rc: 0x4E8A76, rcD: 0x3E7262, vents: [0] },
    { id: 'M1', kind: 'g7uBrickHouse', x: 9.5, z: -2, hx: 4.0, hz: 5.0, fh: 5.0, ns: 2, bg: 223, tw: 0xB0553A, rc: 0x5C4A3A, rcD: 0x463828, vents: [0] },
    { id: 'M2', kind: 'g7uBrickHouse', x: -4, z: -11.5, hx: 5.0, hz: 2.5, fh: 5.0, ns: 2, bg: 224, tw: 0xA64C34, rc: 0x5C4A3A, rcD: 0x463828, vents: [-2, 2] }
  ],
  keeps: [{ kind: 'keep6', x: -9, z: 10, floors: 4, cx: 5, cz: 2, name: 'the hospital', role: 'hospital', type: 'hospital', fixType: 'hospital' }],
  keep: { name: 'the hospital', sides: [], type: 'hospital', role: 'hospital', full: 1 },
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Drop the tower onto the malt houses!',
  ftip: 'Two ways down. Pick the one away from the blue.',
  // T:x+ floor 0 = the tower's right piers, z descending: [1] mid (Unity 19/12 17:2x: 8/10 wins; 2/10 the shaft broke on M1 and fell
  // diagonally onto the blue building; the back pier [2] was worse, 2/4 OOPS). 19/12 18:3x: M1 out to x 9.5 (gap 5.5 m) and the blue
  // building to (-8, 9), left of the diagonal path (a z+ wrong-way fall still lands on it: web OOPS 3/3) -> Unity 18/20 (was 8/10);
  // tried and dropped: T shove 1.5 (6/10), K (-5.5, 12) (8/10), T chp 12 (8/10) — WIP, see reports/research-20261219-u83-L16-L17.md §5;
  // 19/12 PREP (36): T = 30 m brick brewhouse (concept (2)). Web: wave 1 61-66 %, K 0 %; wrong z+ 4 TNT OOPS 4/5 (K 5-95 %); back way
  // (T:z- then M1:x-) 94-95 %; front corner pier T:x+ [0] falls diagonally +x+z: 62-98 %, K <= 0.2 %. The score's height term is now
  // over 30 m (not 45), so a malt-house stub left standing costs more: wave 2 = M2:z+ [0] [1] + M2:x+/x- (8 TNT; 4 on z+ only: 1/20
  // under 85). Spread 20: avg 92.4, min 85.2, 20/20 wins in two waves.
  // Unity build 19/12 23:4x (20 P+B each): K (-8, 9) 16/20 wins, 2 OOPS in wave 1 (K 7.5 / 67.5 %), 2 runs past the plan; T ns 4 (25 m):
  // wave 1 only ~46 %, 4/10 still ~60 % after wave 2, 0 OOPS -> dropped; K (-9, 10) + pad r 19: 16/20 wins (avg 94.1), 0 OOPS,
  // K 0.0 % in 20/20, 4 runs past the plan at 64-71 % with 12-20 TNT left. Web spread 20: avg 93.0 min 86.
  // M2:z+ [0] [1] = the back malt house's two front piers (seen once T is down)
  sol: U17w1.concat(U17w2), solW: [U17w1, U17w2],
  pad: { dx: 0, dz: 1, r: 19 },
  u42: { multi: { w1min: 60, w1max: 84, extra: [] }, legs: ['T'], wrong: ['T'], other: true, occInfo: 'L17: the z- right way is on the hidden back face (turn the view); x+ shows' }
};
// U-83 L18 Gate Keep (spec unity/levels-gd/U18; hard tier, rule `layer7` n 2 on the gate tower's ground piers; 28 TNT, sample ~9-12).
// The L11 / L16 tower recipe as a 46 m gate tower T (slate spire + four pinnacles) between two brick gatehouses G1 (-x) and G2 (+x).
// T's nine ground piers carry their own key `g7uGkPier` (P.pierKey: a copy of brick) listed in L.layer7 { n 2 }: a pier loses at most half
// its hp per BLAST and keeps the damage. Three TNT on the x+ mid pier crack it (wave 1, T stands); three more there (wave 2) and T falls +x
// onto G2; wave 3 takes G1. Spread the TNT round the piers in one wave: everything cracks, nothing falls.
const U18w1 = [['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U18w3 = [['tnt', 'G1:z+', 0, 0], ['tnt', 'G1:z+', 0, 0], ['tnt', 'G1:z+', 0, 0]];
// U-318 (Khai 01/01/2027, no Hard before 20): Normal, label only (blind 01/01 Unity: 10/10 x 3 = 30/30); layer7 stays.
const U18 = {
  name: 'Gate Keep', bp: 'U18', slot: 18, tier: 'N', f: 9, kind: 'scene', hero: 'T,G1,G2', heroId: 'U-U18', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  layer7: { keys: ['g7uGkPier'], n: 2 }, rcKeep: ['g7uGkPier'],
  base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 3 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, brick and stone, many bombs, hard (layer7): a 46 m gate tower with a slate spire between two brick gatehouses; its piers crack in one blast and break in the next; hit the same pier again and it falls on a gatehouse',
  parts: [
    { id: 'T', kind: 'g7uClockSpire', x: 0, z: -2, hx: 5.0, hz: 4.0, cols: 3, hs: 34, hh: 5, rh: 7, bg0: 231, pierKey: 'g7uGkPier' },
    { id: 'G1', kind: 'g7uBrickHouse', x: -11.5, z: -2, hx: 3.5, hz: 5.0, fh: 5.0, ns: 3, bg: 233, tw: 0xB85B3C, rc: 0x5C4A3A, rcD: 0x463828, chimney: 1.0 },
    { id: 'G2', kind: 'g7uBrickHouse', x: 11.5, z: -2, hx: 3.5, hz: 5.0, fh: 5.0, ns: 3, bg: 234, tw: 0xC25C3E, rc: 0x5C4A3A, rcD: 0x463828 }
  ],
  charges: { tnt: 28 }, tntStart: 28,
  tip: '', dud: 'Not yet. Cracked stone needs another BLAST!',
  ftip: 'Stone piers need two BLASTs. Hit the same side again.',
  // T:x+ floor 0 = the tower's right piers, z descending: [1] mid (cracked by wave 1, broken by wave 2); G1:z+ [0] = the left gatehouse's front-left corner
  sol: U18w1.concat(U18w1, U18w3), solW: [U18w1, U18w1, U18w3],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { multi: { w1min: 0, w1max: 20, extra: [] }, legs: ['T'], wrong: ['T'], other: true, occInfo: 'L18: T x+ piers show at the opening view' }
};
// U-83 L19 Granary Wharf (spec unity/levels-gd/U19, PA1; teaches the Safety Net (intro net at 19, U-23b); a short rest level before the
// boss, 22 TNT, sample ~4-7 + Net). The L11 / L15 tower recipe as a red brick grain hoist T (g7uClockSpire P.hoist: timber loading doors
// up the z+ face, a slate gable with a hoist hood, pulley and sack) at the head of two brittle brick warehouses W1 / W2 (P.brittle:
// shatter 3.5, many flying pieces) running +x; the blue hospital K runs along their z+ side across a 2.7 m lane (web 19/12: 3.7 m and no Net, K 0 % in 10/10 runs). Four TNT on T's x+ mid
// pier lay it down the row; the crushed warehouses throw brick across the lane at K: the Safety Net (Unity NetUp, one fence on K's
// face toward the pad) catches it. T is not in front of K (K x -4.4..8.4, T x -15..-7): a z+ fall lands on the lane, no OOPS.
const U19w1 = [['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U19w2 = [['tnt', 'W2:z+', 0, 0], ['tnt', 'W2:z+', 0, 0], ['tnt', 'W2:z+', 0, 1]];
const U19 = {
  name: 'Granary Wharf', bp: 'U19', slot: 19, tier: 'T', f: 9, kind: 'scene', hero: 'T,W1,W2', heroId: 'U-U19', teaches: 'net',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  // the warehouse piers are their own key (g7uGwPier, brittle): force so the base rule still takes them
  // 20/12 PREP (37): T shove 2.5 -> 4 and T z -3 -> -4.5 (in line with the warehouses, 1.5 m further from K). Unity 19/12 23:xx: 10/10
  // OOPS without the Net (the hoist fell off its line, a warehouse went over onto K); the four TNT on the x+ face push the tower -x,
  // against the shove, so the fall direction is left to noise. Web (deterministic) did not tell the versions apart: 98 %, K 0.
  // 20/12 PREP (38): Unity 20/12 01:xx still OOPS with the Net (3/9): K was shoved / crushed by the warehouses toppling across the ~3 m
  // lane, not hit by flying brick. Warehouses W1 / W2 ns 3 -> 2 (15 m) and K z 6 -> 8.5 (lane ~5.5 m). Web: plan 99.6, spread 20 avg 98.0 min 96.2, K <= 0.3 %.
  // 20/12 BUILD (03:xx): Unity with the Net, base above 2/10 (W1's upper z+ wall toppled across the lane); T shove 6 + shoveAll 10/16;
  // with K z 8.5 -> 10 (lane ~7 m): 17/20 TB ~99.5, 3 OOPS from T deck pieces / brick landing on K floors 1-2 (above the 2.4 m Net).
  // Web plan 98 %. Unity-only shoveAll (as L20) and not yet 10/10: Lead review of the L19 concept (NEEDS_REVIEW).
  base: { T: { preset: 'stiff-tip', n: 1, shove: 6, shoveAll: 1, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3, force: 1 } },
  sf: [],
  pattern: 'ground, brick and timber, many bombs, teaches the Safety Net: a 45 m brick grain hoist with loading doors and a hoist hood at the head of two brick warehouses on a wharf, a blue hospital across the lane; tip it down the warehouses and the flying brick hits the net, not the hospital',
  parts: [
    { id: 'T', kind: 'g7uClockSpire', hoist: 1, x: -11, z: -4.5, hx: 4.0, hz: 4.5, cols: 3, hs: 33, hh: 5, rh: 7, bg0: 241 },
    { id: 'W1', kind: 'g7uBrickHouse', brittle: 1, x: 0, z: -4, hx: 4.0, hz: 5.0, fh: 5.0, ns: 2, bg: 243, tw: 0xB0553A, rc: 0x5C4A3A, rcD: 0x463828 },
    { id: 'W2', kind: 'g7uBrickHouse', brittle: 1, x: 9, z: -4.5, hx: 3.5, hz: 4.5, fh: 5.0, ns: 2, bg: 244, tw: 0xA64C34, rc: 0x5C4A3A, rcD: 0x463828, chimney: 1.0 }
  ],
  keeps: [{ kind: 'keep6', x: 2, z: 10, floors: 3, cx: 5, cz: 2, name: 'the hospital', role: 'hospital', type: 'hospital', fixType: 'hospital' }],
  keep: { name: 'the hospital', sides: [], type: 'hospital', role: 'hospital', full: 1 },
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Drop the hoist onto the warehouses!',
  ftip: 'Tip the tall tower along the red houses.',
  // T:x+ floor 0 = the hoist's right piers, z descending: [0] front, [1] mid, [2] back; W2:z+ [0] [1] = the far warehouse's front piers
  // sol = wave 1 only (Unity's plan): with "W2:z+" resolved right (build.js, 19/12) the 7 TNT in one BLAST OOPSed the hospital on the web
  sol: U19w1, solW: [U19w1, U19w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L19: at 45° W1 / K can hide the x+ piers (Gemini U-44 19/12); the opening view (yaw 0) shows them, as L15' }
};
// U-83 L20 Twin Spire Minster (spec unity/levels-gd/U20, PA1; the first BOSS: boss true, tier B, 30 TNT, sample ~12-16; no intro card).
// Two L11-recipe towers in cream stone (g7uClockSpire P.minster: belfry lancets, a slender slate spire with ribs and crockets; W1 carries
// the west front between them as decor, P.rose: a screen, the middle portal, a rose window) stand side by side, the long brick nave N
// (g7uBrickHouse P.nave: ridge along z, flying buttresses) right behind them (gap 1 m), the blue school K in front (gap ~2 m).
// The right way is the hidden back (-z, turn the view): four TNT on each tower's z- mid pier lay both spires back across the nave. The
// grand front (z+, seen first) drops a tower on the school: OOPS. One tower only leaves half the nave standing (a near miss).
const U20w1 = [['tnt', 'W1:z-', 0, 1], ['tnt', 'W1:z-', 0, 1], ['tnt', 'W1:z-', 0, 1], ['tnt', 'W1:z-', 0, 1],
  ['tnt', 'W2:z-', 0, 1], ['tnt', 'W2:z-', 0, 1], ['tnt', 'W2:z-', 0, 1], ['tnt', 'W2:z-', 0, 1]];
const U20w2 = [['tnt', 'N:x+', 0, 0], ['tnt', 'N:x+', 0, 0], ['tnt', 'N:x-', 0, 0], ['tnt', 'N:x-', 0, 0]];
const U20 = {
  name: 'Twin Spire Minster', bp: 'U20', slot: 20, tier: 'B', boss: true, f: 9, kind: 'scene', hero: 'W1,W2,N', heroId: 'U-U20', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  // 20/12 PREP (37): W1 / W2 shove 2.5 -> 4. Unity 19/12 23:xx: 1/5 (4 OOPS, a tower fell forward onto the school); the four TNT on
  // the z- face push the tower +z (toward K), against the shove. Web: plan 98.8 %, spread 10 avg 97.1 min 95.8, K 0; wrong z+ OOPS 3/3.
  // 20/12 BUILD: Unity 2/10 with shove 4 (the tower crumbles in place, its top falls back onto the school). shove 6 + shoveAll (the
  // exporter adds every tower member above the deck to the group's decks, Unity only): 8/10; + school z 14.5 -> 16 (see the keep below).
  base: { W1: { preset: 'stiff-tip', n: 1, shove: 6, shoveAll: 1, pierTnt: 4 }, W2: { preset: 'stiff-tip', n: 1, shove: 6, shoveAll: 1, pierTnt: 4 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 } },
  sf: [],
  pattern: 'ground, stone and brick, many bombs, boss: a cream stone minster with two 46 m spired towers and a rose window between them, the long nave with flying buttresses behind, a blue school in front; turn the view and lay both towers back across the nave',
  parts: [
    { id: 'W1', kind: 'g7uClockSpire', minster: 1, rose: 1, roseW: 3.1, x: -5, z: 2, hx: 3.5, hz: 4.0, gh: 6, cols: 3, hs: 32, hh: 6, rh: 8, bg0: 251 },
    { id: 'W2', kind: 'g7uClockSpire', minster: 1, x: 5, z: 2, hx: 3.5, hz: 4.0, gh: 6, cols: 3, hs: 32, hh: 6, rh: 8, bg0: 253 },
    { id: 'N', kind: 'g7uBrickHouse', nave: 1, x: 0, z: -10, hx: 6.0, hz: 6.5, fh: 5.5, ns: 4, rh: 6, bg: 255, tw: 0xB8644E, rc: 0x4A586A, rcD: 0x3A4656 }
  ],
  keeps: [{ kind: 'keep6', x: 0, z: 16, floors: 4, cx: 4, cz: 2, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 30 }, tntStart: 30,
  tip: '', dud: 'Not yet. Both spires must fall!',
  ftip: 'Turn the view. Drop both towers back onto the red hall.',
  // W1:z- / W2:z- floor 0 = a tower's back piers, x ascending: [1] mid (seen after a turn); N:x+ / N:x- [0] = the nave's side piers
  // sol = wave 1 only (Unity's plan / the level bot blasts L.sol once): the 12 TNT in one BLAST OOPSed the school 1 run in 5 on the web
  sol: U20w1, solW: [U20w1, U20w2],
  pad: { dx: 0, dz: 0.3, r: 19 },
  u42: { legs: ['W1', 'W2'], wrong: ['W1', 'W2'], other: true, occInfo: 'L20: the right piers are on the hidden z- faces (turn the view, by design)' }
};
// U-83 L21 Pilotis Tower (spec unity/levels-gd/U21, PA1; teaches concrete, rest level after the L20 boss; 22 TNT, sample 4).
// A 60 m concrete office slab P on 2 x 3 bare concrete columns (pierTnt 2: one TNT only chips a column), a brick market hall M on its
// +x side. Two TNT on each of the two front columns of P's x+ row: it tips +x and lands on M. One TNT a column (the brick habit): it stands.
// P:x+ floor 0 = the x+ column row, z descending: [0] front (z+), [1] middle (both seen at the opening 45° view; [2] hides behind M).
const U21w1 = [['tnt', 'P:x+', 0, 0], ['tnt', 'P:x+', 0, 0], ['tnt', 'P:x+', 0, 1], ['tnt', 'P:x+', 0, 1]];
const U21w2 = [['tnt', 'M:z+', 0, 0], ['tnt', 'M:x+', 0, 0]];
const U21 = {
  name: 'Pilotis Tower', bp: 'U21', slot: 21, tier: 'T', f: 9, kind: 'scene', hero: 'P,M', heroId: 'U-U21', teaches: 'concrete',
  target: 0.85, yaw: 0, d: 1,
  base: { P: { preset: 'stiff-tip', reach: 1.1, shove: 3, pierTnt: 2 }, M: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and brick, teaches concrete: a 60 m mid-century concrete office slab on bare columns beside a brick market hall; two TNT on each of two front columns and the slab tips onto the market',
  parts: [
    { id: 'P', kind: 'g7uPilotis', x: -7, z: 0, hx: 4.5, hz: 7.0, gh: 7.0, hs: 58.2, ns: 6, bg0: 261 },
    { id: 'M', kind: 'g7uBrickHouse', x: 7, z: -4, hx: 5.0, hz: 6.0, fh: 5.0, ns: 2, rh: 5, bg: 263, tw: 0xBD553B, rc: 0x8F4F2D, rcD: 0x6E4428 }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Concrete is tough!',
  ftip: 'Concrete is tough. Stack TNT on each column.',
  sol: U21w1, solW: [U21w1, U21w2],
  pad: { dx: 0, dz: -1, r: 18 },
  u42: { legs: ['P'], occInfo: 'L21: the x- column row hides behind the x+ row and the x+ back column behind the market, by design (lesson columns P:5 / P:6 show)' }
};
// U-83 L22 Shell Hall (spec unity/levels-gd/U22, PA1; N, catalog U-99 #06 "two jobs, share the bombs"; 22 TNT, sample 10-12).
// A 60 m concrete hotel slab T on 2 x 3 bare columns (pierTnt 2, as L21) tips +x onto a harbour hall S of three white sail shells; a
// ferry terminal F stands apart on +z (concrete columns, brick body, sawtooth roof) and needs its own TNT: 3 on each of two neighbour
// z+ columns (pierTnt 3; the spec's "BaseRule n 3" does not exist on the web: n is 1 or 2, so the 6-TNT cost is pierTnt 3 x 2 columns).
// T:x+ floor 0 = the x+ column row, z descending: [0] front (z+), [1] middle. F:z+ floor 0 = the z+ column row, x ascending.
const U22w1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U22w2 = [['tnt', 'F:z+', 0, 1], ['tnt', 'F:z+', 0, 1], ['tnt', 'F:z+', 0, 1], ['tnt', 'F:z+', 0, 2], ['tnt', 'F:z+', 0, 2], ['tnt', 'F:z+', 0, 2]];
const U22 = {
  name: 'Shell Hall', bp: 'U22', slot: 22, tier: 'N', f: 9, kind: 'scene', hero: 'T,S,F', heroId: 'U-U22', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  wslv: 1,   // the web has an old level named "Shell Hall": its main/wslv.js tune (sol A:z+, two keep6 buildings) matches by name; 1 = skip it
  base: { T: { preset: 'stiff-tip', reach: 1.1, shove: 6, shoveAll: 1, pierTnt: 2 }, S: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    F: { preset: 'stiff-tip', reach: 1.6, shove: 2, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and brick, normal, two jobs: a 60 m concrete hotel slab on bare columns tips onto a harbour hall of white sail shells; a ferry terminal apart needs its own TNT',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: -7, z: -4, hx: 4.5, hz: 6.5, gh: 6.0, hs: 58.7, ns: 6, bg0: 271, bal: 1 },
    { id: 'S', kind: 'g7uShellHall', x: 8, z: -5, hx: 5.5, hz: 6.0, th: 4.0, bg: 273 },
    { id: 'F', kind: 'g7uFerry', x: -4, z: 11.5, hx: 6.0, hz: 3.0, gh: 5.5, bh: 7.0, nx: 4, nt: 5, bg: 274 }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Save TNT for the ferry hall!',
  ftip: 'Two jobs. Save TNT for the red building on legs.',
  // 20/12 BUILD 17:2x (Unity): with shove 3 the tower sank in place and fell toward the camera onto F in 6/6 P+B runs (4 TNT won in
  // wave 1, the "save TNT for F" lesson lost) and casual 5/10. T shove 3 -> 6 + shoveAll (Unity-only, as L19/L20): P+B 10/10 win, 7/10
  // leave F standing after wave 1 (84.3-84.9 %, F 96-100 %) and win in wave 2; casual 8/10. Web: check 0 fail, spread 10 avg 94.0 min 91.
  sol: U22w1.concat(U22w2), solW: [U22w1, U22w2],
  pad: { dx: 0, dz: 2, r: 19 },
  u42: { legs: ['T', 'F'], other: true, occInfo: 'L22: T x- row hides behind its x+ row, F z- row behind its z+ row (by design)' }
};
// U-83 L23 Teal Curtain (spec unity/levels-gd/U23, PA1; N, catalog U-99 #07 "wide base, break one side together"; 24 TNT, sample 16-18).
// A 64 m teal glass office tower G on 4 x 2 bare concrete columns (16 x 10 m) tips +z onto two 3-storey shop blocks A, B in front.
// Two NEIGHBOUR columns of one long face must go in the same blast (stiff-tip n 2, reach 1.1: neighbours only); each takes 3 TNT
// (pierTnt 3). The spec's "BaseRule n 3" does not exist on the web (n is 1 or 2), so its 6-TNT cost is pierTnt 3 x 2 columns, as L22 F.
// Columns apart, on two faces, or across a corner: they break and the tower stands on the rest.
// G:z+ floor 0 = the z+ column row, x ascending.
const U23w1 = [['tnt', 'G:z+', 0, 2], ['tnt', 'G:z+', 0, 2], ['tnt', 'G:z+', 0, 2], ['tnt', 'G:z+', 0, 3], ['tnt', 'G:z+', 0, 3], ['tnt', 'G:z+', 0, 3]];
const U23w2 = [['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 1], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1]];
const U23 = {
  name: 'Teal Curtain', bp: 'U23', slot: 23, tier: 'N', f: 9, kind: 'scene', hero: 'G,A,B', heroId: 'U-U23', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { G: { preset: 'stiff-tip', reach: 1.1, shove: 3, pierTnt: 3 }, A: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    B: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and glass, normal, wide base: a 64 m teal glass office tower on a row of bare concrete columns per face; two neighbour columns of one face in one blast and it folds forward onto two shop blocks',
  parts: [
    { id: 'G', kind: 'g7uPilotis', x: 0, z: -6, hx: 8.0, hz: 5.0, gh: 7.0, hs: 60.5, ns: 6, gx: 4, gz: 2, split: [2, 1], curt: 1, crown: 3.2, bg0: 281 },
    { id: 'A', kind: 'g7uBrickHouse', x: -5.6, z: 9, hx: 3.5, hz: 5.0, fh: 5.0, ns: 3, flat: 1, brittle: 1, bg: 283, tw: 0xC8684A, pc: 0xE6DEC8, awn: 0x2C8B8A },
    { id: 'B', kind: 'g7uBrickHouse', x: 2.8, z: 9, hx: 3.6, hz: 5.0, fh: 5.0, ns: 3, flat: 1, brittle: 1, bg: 284, tw: 0xC8684A, pc: 0xE6DEC8, awn: 0xC8684A }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Hit the legs on one side!',
  ftip: 'Break the legs on one side, all together.',
  sol: U23w1.concat(U23w2), solW: [U23w1, U23w2],
  pad: { dx: 0, dz: 2, r: 19 },
  u42: { legs: ['G'], other: true, occInfo: 'L23: G z+ [0] / [1] hide behind the shop block B and the z- row behind the z+ row (by design: the lesson pair z+ [2] / [3] shows)' }
};
// U-83 L24 Civic Steps (spec unity/levels-gd/U24, PA1; HARD, catalog U-99 #04 "weak side hidden, turn the camera" + #03 "a shield in
// front"; 24 TNT). A 60 m concrete town-hall tower C on 3 x 4 concrete columns (10 x 14 m): its x+ front is a wide stone stair plinth S
// (part of C, own bond group) over the x+ columns, its z+ / z- / x+ ground faces are walled (decor riding the columns), only the x- back
// shows its four bare columns. Two NEIGHBOUR columns of one row in one blast tip it that way (stiff-tip reach 1.1, pierTnt 3 = 6 TNT:
// the spec's "BaseRule n 3" does not exist on the web, as L22 F / L23). x- pair: it falls back across the two office blocks O1, O2 (an
// alley between them lines up with the middle x- columns [1] / [2]); z+ pair (the side the opening view shows): it falls +z into the
// empty street and O1 + O2 still stand (a near loss: they need their own TNT). C:x- floor 0 = the x- column row, z descending ([0] z+).
// (U24o below: the level before U-350 (b); slot 24 is U24 = the U-350 (b) version after it.)
const U24ow1 = [['tnt', 'C:x-', 0, 1], ['tnt', 'C:x-', 0, 1], ['tnt', 'C:x-', 0, 1], ['tnt', 'C:x-', 0, 2], ['tnt', 'C:x-', 0, 2], ['tnt', 'C:x-', 0, 2]];
const U24o3 = (f, i) => [['tnt', f, 0, i], ['tnt', f, 0, i], ['tnt', f, 0, i]];
const U24ow2 = U24o3('O1:x-', 0).concat(U24o3('O1:x-', 1), U24o3('O2:x-', 0), U24o3('O2:x-', 1));
const U24o = {
  name: 'Civic Steps', bp: 'U24', slot: 24, tier: 'H', f: 9, kind: 'scene', hero: 'C,O1,O2', heroId: 'U-U24', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { C: { preset: 'stiff-tip', reach: 1.1, shove: 3, pierTnt: 3 }, O1: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 },
    O2: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and stone, hard, weak side hidden: a 60 m concrete town-hall tower behind a stone stair plinth, walled on the faces you see; its bare columns are on the back, turn round, two neighbours there and it falls back across two office blocks',
  parts: [
    { id: 'C', kind: 'g7uPilotis', x: 3, z: 0, hx: 5.0, hz: 7.0, gh: 7.0, hs: 57.0, ns: 6, gx: 3, gz: 4, split: [1, 2], civic: 1, cor: 2.8, steps: [6.0, 9.0, 10.0, 3], bg0: 291 },
    { id: 'O1', kind: 'g7uPilotis', x: -12.5, z: 0, hx: 3.5, hz: 3.5, gh: 4.5, hs: 18.0, ns: 2, gx: 2, gz: 2, pw: 1.0, office: 1, bg0: 301 },
    { id: 'O2', kind: 'g7uPilotis', x: -9.0, z: 7.5, hx: 3.5, hz: 3.5, gh: 4.5, hs: 16.0, ns: 2, gx: 2, gz: 2, pw: 1.0, office: 1, bg0: 306 }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Look round the back!',
  ftip: 'The strong side faces you. Go round the back.',
  sol: U24ow1.concat(U24ow2), solW: [U24ow1, U24ow2],
  pad: { dx: -0.5, dz: 0, r: 19 },
  u42: { legs: ['C'], other: true, occInfo: 'L24: the lesson columns are on the hidden x- back (turn the view, by design); the x+ row is under the stone steps' }
};
// U-350 (b) (Lead QUEUE 02/01, F111 + U-259: blind 9/10 on a HARD level, two runs won wave 1 with 7 / 24 TNT, q0 and q2; "make the
// load-bearing part visibly solid, no hidden hp, no fewer TNT"). Why it was cheap on Unity: every C column took 3 TNT (hp 640) and the
// walled faces were decor riding the same columns, so a wall stack hit a column as hard as the bare back (the ftip's "strong side" was
// not stronger), and a stack of 6 on one spot (U-203: x6 damage, radius 7 m) broke two neighbour columns 4.2 m apart at once; C's
// collapse then flattens O1 / O2 from any side (U-259 wins 93.8-99.8 %, from q0 / q1 / q2 / q3). What changes, all of it visible:
//  - C's ground columns are fat (pw 1.4 -> 2.2 m, 2.5 x the section) and take 8 TNT each (pierTnt 3 -> 8, hp 640 -> 1872): the two
//    bare middle columns of the x- back are the lesson pair. Unity numbers (Sim.Boom nearest point, U-203 stacks): 8 TNT on them in any
//    split do not break both (best: a stack of 6 in the 1.7 m gap between them + 2 more, ~1766 each; 4 + 4 on their faces ~1530;
//    5 + 3 ~1700 / 1630), 9 do (6 in the gap + 3, ~1995) -> no wave-1 win with <= 1/3 of the stock; a blind player needs ~10-16.
//  - every column that carries a wall (z+ / z- / x+ faces, the two x- corners too) takes 3 x that (wallK 3, hp ~5600): the walled
//    faces you see first are really the strong side now (a front pair needs 4 stacks of 6: more than the stock).
//  - C's foot bonds (base-pier, pier-deck, deck-deck, deck-core) x 4 (jointK, the L48j recipe): a stack pushes a fat column by its
//    face area (Sim.Push); the foot must not snap while the column still stands (the collapse comes from dead columns only).
// O1 / O2, the stairs, 24 TNT: as before. Plan: 7 on each middle back column (the web has no stacks: 7 singles + the neighbour's splash
// ~2130 > 1872; on Unity 7 on one spot is a stack of 6 + 1 wasted) = 14 / 24, C falls -x onto O1 + O2.
const U24w1 = [].concat(Array.from({ length: 7 }, () => ['tnt', 'C:x-', 0, 1]), Array.from({ length: 7 }, () => ['tnt', 'C:x-', 0, 2]));
const U24 = Object.assign({}, U24o, {
  base: Object.assign({}, U24o.base, { C: Object.assign({}, U24o.base.C, { pierTnt: 8 }) }),
  pattern: 'ground, concrete and stone, hard, weak side hidden: a 60 m concrete town-hall tower behind a stone stair plinth, on fat concrete columns; the walled faces you see are the strong side; round the back two bare columns in the middle, pile on both at once and it falls back across two office blocks',
  parts: U24o.parts.map(p => p.id === 'C' ? Object.assign({}, p, { pw: 2.2, wallK: 3 }) : p),
  jointK: [{ bid: 'C', floorMax: 0, k: 4, skip: ['g7uStep'] }],
  sol: U24w1, solW: [U24w1],
  u42: Object.assign({}, U24o.u42, { occInfo: 'L24 U-350b: the lesson columns are the two bare middle columns of the hidden x- back (turn the view, by design); the x+ row is under the stone steps' })
});
// U-83 L25 Tram Depot (spec unity/levels-gd/U25, PA1; teaches the red drums (Economy intro "barrels" at 25, noForce); rest level after
// the L24 hard; 22 TNT, sample with drums 8-10). A 62 m concrete clock tower D on 2 x 2 bare columns (10 m, pierTnt 2) with two pairs of
// red drums (the web's tank prop, 1.6 x 2.0 m to read at 393 px: U25 art r >= 1.1 overlapped its own cluster spacing) 0.6 m off its x+
// columns; one TNT on each x+ column sets its pair off and the drums finish the column: it tips +x onto the brick tram shed Y.
// Without the drums it is the L21 lesson (2 TNT a column), still a win (noForce). R, the rail house on +z, has a third pair by its
// x+ z+ pier (weak-tip: one pier and it goes +z into the street).
// Off the spec plan (Lead to know): Y 10 x 8.5 m at (10.5, -2.75) and R 9 x 6 m at (-5.5, 11) instead of 12 x 16 at (7, -2) /
// 12 x 6 at (-6, 12): at the opening 45° view the spec's Y hid D's x+ z- column and its drums, R hid the x+ z+ column (occ45 'web'),
// and R's far corner was 19.2 m from the origin (> 17.7). Y is brittle (g7uGwPier, as L19 / L23): crushed to rubble, no base rule
// (its L.base entry is unused). The drums are D's / R's props (bid D / R; the base rule and the score skip props).
// D:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-. R:z+ floor 0 = the z+ pier row, x ascending: [1] = by the drums.
const U25w1 = [['tnt', 'D:x+', 0, 0], ['tnt', 'D:x+', 0, 1], ['tnt', 'R:z+', 0, 1]];
const U25w2 = [['tnt', 'Y:z+', 0, 0], ['tnt', 'Y:z+', 0, 1]];
const U25 = {
  name: 'Tram Depot', bp: 'U25', slot: 25, tier: 'T', f: 9, kind: 'scene', hero: 'D,Y,R', heroId: 'U-U25', teaches: 'barrels',
  target: 0.85, yaw: 0, d: 1,
  wslv: 1,   // the web has an old level named "Tram Depot" (main/wslv.js tunes it by name): skip that tune, as L22
  base: { D: { preset: 'stiff-tip', reach: 1.1, shove: 3, pierTnt: 2 }, Y: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    R: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and brick, teaches red drums: a 62 m concrete clock tower with a water tank on bare columns, red fuel drums by its columns, a brick tram shed with a sawtooth roof where it falls and a rail house with its own drums',
  parts: [
    { id: 'D', kind: 'g7uPilotis', x: -8, z: 0, hx: 4.5, hz: 4.5, gh: 10.0, hs: 52.0, ns: 5, gx: 2, gz: 2, pw: 1.4, tram: 1, tank: [6.2, 8.0], bg0: 311,
      drums: [[5.9, 4.65], [5.9, 2.95], [5.9, -2.95], [5.9, -4.65]], dd: 1.6, dh: 2.0 },
    { id: 'Y', kind: 'g7uBrickHouse', brittle: 1, x: 10.5, z: -2.75, hx: 5.0, hz: 4.25, fh: 6.0, ns: 2, saw: 3, sawH: 3.6, bg: 316, tw: 0xBA4F37 },
    { id: 'R', kind: 'g7uBrickHouse', x: -5.5, z: 11, hx: 4.5, hz: 3.0, fh: 5.0, ns: 2, rh: 5, bg: 317, tw: 0xC97254, rc: 0x8C3424, rcD: 0x6E2A1C,
      drums: [[3.2, 4.4], [4.9, 4.4]], dd: 1.6, dh: 2.0 }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Red drums blow big!',
  ftip: 'Red drums blow big. Put one TNT by them.',
  sol: U25w1.concat(U25w2), solW: [U25w1, U25w2],
  pad: { dx: 0, dz: 2, r: 19 },
  u42: { legs: ['D', 'R'], other: true, occInfo: 'L25: the x- columns of D hide behind its x+ row (by design: the lesson pair and the drums show)' }
};
// U-83 L26 Harbour Control (spec unity/levels-gd/U26, PA a; N, catalog U-99 #05 "a blue building blocks the easy way" + #01 "stack TNT
// on a concrete column"; 24 TNT, sample 17-19). A 62 m concrete harbour control tower H (g7uPilotis P.harb: 9 x 8 m on 2 x 2 bare
// concrete columns 8 m high, pierTnt 2 as L21 / L25 without drums, a glass cab wider than the shaft on top) tips +x onto the container
// warehouse K1; K2 (+x +z) takes its own TNT; a blue clinic B (keep6, hospital) stands behind H on +z: two x+ columns = the right way,
// two z+ columns = it falls on the clinic (OOPS). H:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-.
// Off the spec (Lead to know): the containers on K1 / K2 are decor riding the roof decks (not light physical blocks); K1 (9.5, -1.25)
// 9 x 4.5 brittle and K2 (9.5, -8.5) 8 x 5 sit under the 45° sight lines of H's x+ columns (the spec plan hid both lesson columns:
// occ45 'web' 1/4), so K2 is behind K1 (-z) and H lands on K1 and the near half of K2; pad (-0.5, 3.5) r 20, B (-8.5, 17) (21/12, below).
// Web: wave 1 82.6 % (K2 standing), wave 2 93.1; spread 20 avg 94.5 min 85.1; z+ 2+2 OOPS; 1 TNT z+ 0 %, no OOPS.
// 20/12 BUILD 22:xx (Unity): shove 3 -> the shaft broke round its feet and core pieces flew back ~17 m/s onto B (P+B 4/10, 6 OOPS;
// core hp x3 did not help). shove 6 + shoveAll (Unity-only, as L17 / L22): P+B 10/10 win in wave 1 (avg 97.6, B 0 %), z+ 2+2 OOPS
// 5/5, 1 TNT z+ 0 % / no OOPS 5/5. Unity is easier than web in wave 1 (H takes K2 too): the "keep TNT for K2" beat is web-only.
// 21/12 BUILD (FAIL test-20261220-2250: 5/30 OOPS on the right plan): the tower falls +x with a drift toward B, and a quarter of
// the core (section at 22 m) bounces back onto B's +x corner. B (-6, 14.5) -> (-6, 17.5): 5/46 OOPS; -> (-8.5, 17) (out of the fall
// path, pad (-0.5, 3.5) r 20): 1/30; + shove 6 -> 8 (the tower lands farther +x): the right plan 0 OOPS (see research-20261221-u83-L26).
const U26w1 = [['tnt', 'H:x+', 0, 0], ['tnt', 'H:x+', 0, 0], ['tnt', 'H:x+', 0, 1], ['tnt', 'H:x+', 0, 1]];
const U26w2 = [['tnt', 'K2:x+', 0, 0], ['tnt', 'K2:x+', 0, 0], ['tnt', 'K2:x+', 0, 1], ['tnt', 'K2:x+', 0, 1]];
const U26 = {
  name: 'Harbour Control', bp: 'U26', slot: 26, tier: 'N', f: 9, kind: 'scene', hero: 'H,K1,K2', heroId: 'U-U26', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  wslv: 1,
  base: { H: { preset: 'stiff-tip', reach: 1.1, shove: 8, shoveAll: 1, pierTnt: 2 }, K1: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    K2: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete, normal, blue building: a 62 m concrete harbour control tower with a glass cab on bare columns, two container warehouses on its right and a blue clinic behind it; two TNT on each right column and it lies down on the warehouses, never back onto the clinic',
  parts: [
    { id: 'H', kind: 'g7uPilotis', x: -7, z: -2, hx: 4.5, hz: 4.0, gh: 8.0, hs: 54.0, ns: 5, gx: 2, gz: 2, pw: 1.8, harb: 1, cab: [1.5, 5.5], bg0: 321 },
    { id: 'K1', kind: 'g7uBrickHouse', brittle: 1, x: 9.5, z: -1.25, hx: 4.5, hz: 2.25, fh: 4.5, ns: 3, flat: 1, bg: 326, tw: 0xB8B2A6, pc: 0xD6D1C6,
      cont: [[-1.4, -0.6, 0, 0, 1], [1.4, -0.6, 1, 0, 1], [-1.4, -0.6, 2, 1, 1], [3.1, 0, 3, 0, 1]] },
    { id: 'K2', kind: 'g7uBrickHouse', x: 9.5, z: -8.5, hx: 4.0, hz: 2.5, fh: 4.0, ns: 3, flat: 1, bg: 327, tw: 0xA9B4BC, pc: 0xD6D1C6,
      cont: [[-1.3, 0, 1, 0, 1], [1.3, 0, 2, 0, 1], [0, 0, 4, 1, 1]] }
  ],
  keeps: [{ kind: 'keep6', x: -8.5, z: 17, floors: 3, cx: 4, cz: 2, name: 'the clinic', role: 'hospital', type: 'hospital', fixType: 'hospital' }],
  keep: { name: 'the clinic', sides: [], type: 'hospital', role: 'hospital', full: 1 },
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Drop the tower on the sheds!',
  ftip: 'Drop the tower onto the containers.',
  sol: U26w1.concat(U26w2), solW: [U26w1, U26w2],
  pad: { dx: -0.5, dz: 3.5, r: 20 },
  u42: { legs: ['H'], wrong: ['H'], other: true, occInfo: 'L26: the x- columns of H hide behind its x+ row (by design: the lesson pair x+ shows)' }
};
// U-83 L27 Crown Exchange (spec unity/levels-gd/U27, PA1; N, catalog U-99 #08 "a big light block in front vs a small core" + #11 "a heavy
// top off centre"; 24 TNT, sample 17-19; no blue building: L26 just had one). A 64 m concrete exchange tower X on 2 x 2 bare concrete
// columns (8 m, pierTnt 2) with a solid concrete crown (one member, real mass) overhanging 5 m on +x: the centre of mass leans +x, so the
// x+ pair (2 TNT x 2 columns) folds it +x along the wide low glass hall G (brittle walls dressed as glass, decor). The annex A (concrete,
// g7uPilotis P.office) stands past G on +z: X only clips it, it needs its own TNT. X:x+ floor 0 = the x+ column row, z descending.
const U27w1 = [['tnt', 'X:x+', 0, 0], ['tnt', 'X:x+', 0, 0], ['tnt', 'X:x+', 0, 1], ['tnt', 'X:x+', 0, 1]];
const U27w2 = [['tnt', 'A:x+', 0, 0], ['tnt', 'A:x+', 0, 0], ['tnt', 'A:x+', 0, 1], ['tnt', 'A:x+', 0, 1]];
const U27 = {
  name: 'Crown Exchange', bp: 'U27', slot: 27, tier: 'N', f: 9, kind: 'scene', hero: 'X,G,A', heroId: 'U-U27', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { X: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: 2 }, A: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and glass, normal: a 64 m concrete exchange tower on bare columns with a heavy crown overhanging one side, a wide low glass hall under the overhang, a concrete annex behind; blast the legs under the heavy side and it folds along the hall',
  parts: [
    { id: 'X', kind: 'g7uPilotis', x: -9, z: -1, hx: 4.5, hz: 5.0, gh: 8.0, hs: 54.0, ns: 5, gx: 2, gz: 3, pw: 2.0, xch: 1, ov: 5.0, ch: 10.0, brk: 4, bg0: 331 },
    { id: 'G', kind: 'g7uBrickHouse', x: 5, z: -3.5, hx: 7.0, hz: 4.5, fh: 6.0, ns: 2, nx: 4, nz: 2, flat: 1, brittle: 1, glz: 1, bg: 336, tw: 0x7DD3FC, tp: 0xCBD5E1, pc: 0xCBD5E1 },
    { id: 'A', kind: 'g7uPilotis', x: 10, z: 7, hx: 3.0, hz: 3.0, gh: 4.5, hs: 22.0, ns: 3, gx: 2, gz: 2, pw: 1.2, office: 1, bg0: 337 }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Blast under the heavy top!',
  ftip: 'The heavy top pulls. Blast under it.',
  sol: U27w1.concat(U27w2), solW: [U27w1, U27w2],
  pad: { dx: 0, dz: 3, r: 19 },
  u42: { legs: ['X'], other: true, occInfo: 'L27: the x+ z- column [2] hides behind the glass hall G (by design: the lesson pair x+ [0] / [1] and the x- row show)' }
};
// U-83 L28 Tank Farm (spec unity/levels-gd/U28, PA1; HARD, catalog U-99 #09 "red drums inside the core" + #03 "a shield in front" + #05
// "a blue building"; 28 TNT, sample 11 (3 waves); no layer7 / hit7). A 62 m concrete process tower P on 2 x 2 thick columns (8 m,
// pierTnt 2.7: still 3 TNT per column straight on, 2.7 not 3 so the drum chain breaks them with margin: at 3 a column kept ~0 hp in
// 3/20 jittered runs) with three red drums round the inner corner of each x+ column, behind a low brick pump house W (its x+ face is
// > 3.8 m from the drums: TNT on W does not set them off). Wave 1 opens W, wave 2 one TNT by each column: the six drums break the x+
// columns and P tips +x onto the fuel tank T1 (z -2, on P's fall line); wave 3 clears T2 (past T1's end) and the rest of T1.
// The trap: a brick water tower WT with two red drums at its foot on the B side (x-), ~1.5 m from the blue control room B (z 12.5):
// light them and WT tips -x onto B (web: OOPS in 2/6 ways of lighting them at 9 m; 12 m tall gave 5/6 but capped the sample % ~88,
// the standing WT costs height points). P:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-. W:x+ floor 0 = W's x+ pier row.
// 21/12 PREP (Unity 9/20 OOPS on the right plan, test-20261221-0329: P's core breaks up in place, pieces fly +-z onto B): B (-8, 15) ->
// (-11.5, 15.5), WT (-1, 14.5) -> (-4.5, 15) (same trap), pad (-1.7, 3.2): out of P's z lane and behind its fall +x, as L26. Web spread 20
// avg 90.7 min 86.5. Tried: a tougher P core (shatter 7): the pile stays high, avg 88-89, dropped.
const U28w1 = [['tnt', 'W:x+', 0, 0], ['tnt', 'W:x+', 0, 1], ['tnt', 'W:x+', 0, 2]];
const U28w2 = [['tnt', 'P:x+', 0, 0], ['tnt', 'P:x+', 0, 1]];
const U28w3 = [['tnt', 'T2:z+', 1, 0], ['tnt', 'T2:z+', 1, 0], ['tnt', 'T2:x+', 1, 0], ['tnt', 'T2:x+', 1, 0], ['tnt', 'T1:x+', 1, 0], ['tnt', 'T1:x+', 1, 0]];
const U28 = {
  name: 'Tank Farm', bp: 'U28', slot: 28, tier: 'H', f: 9, kind: 'scene', hero: 'P,T1,T2', heroId: 'U-U28', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  base: { P: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: 2.7 }, W: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    WT: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete, brick, red drums and a blue building, hard: a 62 m concrete process tower with red drums in its column bay behind a low brick pump house, two round fuel tanks on its right, a blue control room by a small water tower with two drums at its foot; open the pump house, then light the drums inside',
  parts: [
    { id: 'P', kind: 'g7uPilotis', x: -8, z: -2, hx: 5.0, hz: 5.0, gh: 8.0, hs: 62.0, ns: 6, gx: 2, gz: 2, pw: 2.0, ind: 1, bg0: 341,
      drums: [[4.0, 2.1], [2.1, 4.0], [2.25, 2.25], [4.0, -2.1], [2.1, -4.0], [2.25, -2.25]], dd: 1.6, dh: 2.4 },
    { id: 'W', kind: 'g7uBrickHouse', x: 0.6, z: -2, hx: 1.0, hz: 4.5, fh: 5.0, ns: 1, nx: 2, nz: 3, flat: 1, bg: 346, tw: 0xBA4F37, pc: 0x7C2D12 },
    { id: 'T1', kind: 'g7uFuelTank', x: 8, z: -2, D: 9.0, h: 16.0, ns: 3, lite: 1, chp: 1, bg: 347, a0: 200 },
    { id: 'T2', kind: 'g7uFuelTank', x: 8.5, z: 8, D: 8.0, h: 14.0, ns: 3, bg: 348, a0: 120 },
    { id: 'WT', kind: 'g7uBrickHouse', x: -4.5, z: 15, hx: 1.5, hz: 1.5, fh: 4.5, ns: 2, flat: 1, wtk: 3.0, bg: 349, tw: 0xBA4F37, pc: 0x7C2D12,
      drums: [[-2.4, 0.9], [-2.4, -0.9]], dd: 1.6, dh: 2.0 }
  ],
  keeps: [{ kind: 'keep6', x: -11.5, z: 15.5, floors: 2, cx: 3, cz: 2, name: 'the control room', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the control room', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 28 }, tntStart: 28,
  tip: '', dud: 'Not yet. What is behind the pump house?',
  ftip: 'Turn the view. Blast the red drums under the tall tower.',
  sol: U28w1.concat(U28w2, U28w3), solW: [U28w1, U28w2, U28w3],
  pad: { dx: -1.7, dz: 3.2, r: 20 },
  u42: { legs: ['P'], other: true, occInfo: 'L28: the x+ columns hide behind the pump house W (by design: open W first)' }
};
// U-83 L29 Car Park Tower (spec unity/levels-gd/U29, PA1; REST, catalog U-99 #08 light "the core falls and sweeps the low block"; 22 TNT,
// sample 15-17; no blue building, no drums, nothing new). A 60 m 1970s concrete office tower O (g7uPilotis P.band: ribbon windows,
// 9 x 9 m on 2 x 2 bare columns 8 m high, pierTnt 2) next to an open six-deck car park C (g7uCarPark: thin concrete decks on slim
// columns, weak-tip, toy cars as decor, a round ramp at the far x+ end); a ticket kiosk V off the fall line (+z). Two TNT on each x+
// column of O and it lies down along C, the decks pancake. O:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-.
// Off the spec (Lead to know): C 16 m long (spec 18, §8 allows 16) centred x 5.5 so the round ramp (decor, R 2) sits outside its x+ end
// inside the pad; the cars are decor (no physics, R10), not light bodies.
// V 3.5 m (spec 6): the kiosk stays up in every right run and a 6 m kiosk cost ~5 points of height score (wave 1 88.7 -> 94.3).
// O core in 9 sections (~5.4 m, near cubes): the fallen core heaps up past C and sets the height score (ceiling ~95 on the web);
// core hp (chp) and O shove 1.5 / 6 made no difference. Mass O 75 · C 23 · V 2 % (spec 50 / 45 / 5).
// Web: stand 0 bonds (drift 0.004); plan wave 1 92.9 (O 100, C 100, 18/18 decks down); spread 20 avg 92.4 min 84.5; AMP 0.3 x 10 avg
// 92.3 min 88; 3 TNT on O x+ -> 1.6 %; O z+ 2+2 -> 70.5 % (O down, C standing); 8 TNT on C first -> 14.4 % then the plan -> 93.8.
const U29w1 = [['tnt', 'O:x+', 0, 0], ['tnt', 'O:x+', 0, 0], ['tnt', 'O:x+', 0, 1], ['tnt', 'O:x+', 0, 1]];
const U29 = {
  name: 'Car Park Tower', bp: 'U29', slot: 29, tier: 'R', f: 9, kind: 'scene', hero: 'O,C', heroId: 'U-U29', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { O: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: 2 }, C: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete, rest: a 60 m concrete office tower with ribbon windows on bare columns next to a long open six-deck car park full of toy cars, a small ticket kiosk aside; two TNT on each column facing the car park and the tower lies down on it, the decks pancake',
  parts: [
    { id: 'O', kind: 'g7uPilotis', x: -10, z: 0, hx: 4.5, hz: 4.5, gh: 8.0, hs: 57.0, ns: 9, gx: 2, gz: 2, pw: 2.0, band: 1, bg0: 351 },
    { id: 'C', kind: 'g7uCarPark', x: 5.5, z: 0, hx: 8.0, hz: 5.5, fh: 3.0, ns: 6, nx: 4, nz: 3, cw: 0.8, split: [3, 1], ramp: 2.0, bg: 356 },
    { id: 'V', kind: 'g7uBrickHouse', x: 4, z: 11, hx: 2.5, hz: 2.0, fh: 3.5, ns: 1, flat: 1, bg: 357, tw: 0xD6D3D1, pc: 0x64748B }
  ],
  charges: { tnt: 22 }, tntStart: 22,
  tip: '', dud: 'Not yet. Tip the tower onto the car park!',
  ftip: 'Tip the tower onto the car park. Watch it pancake.',
  sol: U29w1, solW: [U29w1],
  pad: { dx: -1, dz: 2, r: 19 },
  u42: { legs: ['O'], other: true, occInfo: 'L29: the x- columns of O hide behind its x+ row (by design: the lesson pair x+ shows)' }
};
// U-83 L30 Lift Bridge (spec unity/levels-gd/U30, PA1; BOSS, catalog U-99 #06 "two jobs, share the bombs" + #05 "a blue building
// blocks the easy way" + #09 red drums + #04 "weak side hidden, turn the camera"; 30 TNT; no layer7 / hit7). Two 62 m concrete lift
// towers (g7uPilotis P.lift, 8 x 8 m on bare concrete columns 9 m high, core to 56 m + machine room / wheels decor) joined by a road
// span S at 14 m (g7uLiftSpan: bonded to T1 only, resting on a stone corbel of T2) and a top girder (decor on T1).
// T1 (2 x 2 columns, pierTnt 3) has a pair of red drums by each x+ column: one TNT on each x+ column lights them and T1 tips +x onto
// the brick workshop Y (S is dragged off its corbel and drops). T2 (2 x 3 columns, pierTnt 3) wears real stone cladding (members, own
// bond group, crushed by the base rule once T2 goes) on x+ / z+: its bare columns are on x-, hidden from the opening view; two
// neighbours of that row (3 TNT each) lay it -x onto the concrete warehouse Q. Its z+ columns (behind the stone) drop it by the blue
// control house B. T1:x+ floor 0 = the x+ column row, z descending ([0] z+, [1] z-); T2:x- = its x- row, z descending ([0] z+ by B).
// Off the spec plan (Lead to know): the spec's plan put Y / Q corners 18.6 / 19.0 m from the centre (> 17.7) and Y right in front of
// T1's x+ columns (it hid the lesson columns and the drums from the opening view), so: T1 (-5, -8) and T2 (-3, 5.5) (gap 5.5 m, §8
// allows 5), Y 6 x 6 at (9.5, -9.5) (-z of the 45° sight lines, on the z- half of T1's fall band), Q 5 x 8 at (-12, 5.5), B (0, 15.5);
// S 6 x 5.5 m. The top girder is decor (a member there would tie T2 to T1).
// 21/12 PREP (FAIL test-20261221-0912: Unity 9/10 OOPS on the right plan, wave 1 took T2 along 2/10): B stood 1.4 m from T2's z+ stone,
// next to its fall line; both towers had shove 3 without shoveAll (the L26 / L28 fault: the core crumbles in place and flings pieces).
// Now: T1 (-4, -8), T2 (-5, 5.5) (offset, so the span and the girder show between them at q0), B (9.3, 13.3) (behind T2's fall -x, ~21 m
// off T1's fall axis), T1 shove 6 / T2 shove 8 + shoveAll (Unity only), pierTnt 2.7 (still 3 TNT; at 3 the web left T2 up in 1/20-7/20),
// Y (9.4, -9), Q 4.5 x 6 x 19 m at (-13.75, 4.6) (T2-Q gap 2.5 m: at 1.95 T2 stayed up 7/20), stone 3.0 m (at 2.6 with Q 15 m, 4 + 26 TNT
// from the front won 86 % with no turn). Front-only plans on the web (z+ / x+ stone, the corner stone, up to 26 TNT): T2 stays up, <= 34 %.
// 21/12 build turn (Unity, 100 headless wave-1 runs per value): S sat flush between the towers and rammed T2 off its columns in the step
// it shattered (T2 down in wave 1 9-14/100): S gap 1.0 m at the T2 end, corbel 2.0 m -> 0/100. T1 shove 6 let its core burst sideways
// (debris in B's box 45/100), 12 -> 12, 16 -> 5, 20 -> 1. Stone on T2's z- face did not help (14/100), dropped.
// Web with these: plan 24.8 -> 92.2, spread 20 avg 93.5 min 88.4.
// 21/12 13:4x build turn: wave 2 still hit B in Play (1/20 OOPS, k 18.5): T2 had the same fault, shove 8 let its core and stone burst
// towards B. Headless, both waves, debris within 0.5 m of B: shove 8 -> 7/60 runs, 14 -> 3/60, 20 -> 1/210 (210/210 wins, B 0 %).
// U-212 (Khai 22/12 22h, exception to the L1-36 lock): only Y stood beside the towers (screen right, in front of T1's columns) and
// the scene read lopsided. P = a small brick shop (blue awning on z+, 4.5 x 3.5 m, 2 storeys, walls on the ground storey: U-211) on the
// other side, in front of T2's z+ stone (0.75 m gap): at the opening view (Unity) it stands front-left, mirroring Y and hiding the foot of
// T2 as Y hides T1's. Out of every fall band (T1 +x, T2 -x, T2 +z wrong way misses B 6 m off); far corner 17.3 m (< 17.7). Its own job:
// weak-tip, 4 TNT on its z+ face drop it (2 TNT: 16 %), in wave 1 with T1. Plan 14 / 30 TNT (was 10). Web: stand 0 / 0 / drift 0.012,
// plan 25.3 -> 92.0, jitter 10 avg 93.6 min 88.9 (old 93.5 / 88.4); P alone 2.6 % of the mass.
const U30w1 = [['tnt', 'T1:x+', 0, 0], ['tnt', 'T1:x+', 0, 0], ['tnt', 'T1:x+', 0, 1], ['tnt', 'T1:x+', 0, 1], ['tnt', 'P:z+', 0, 0], ['tnt', 'P:z+', 0, 0], ['tnt', 'P:z+', 0, 1], ['tnt', 'P:z+', 0, 1]];
const U30w2 = [['tnt', 'T2:x-', 0, 1], ['tnt', 'T2:x-', 0, 1], ['tnt', 'T2:x-', 0, 1], ['tnt', 'T2:x-', 0, 2], ['tnt', 'T2:x-', 0, 2], ['tnt', 'T2:x-', 0, 2]];
const U30 = {
  name: 'Lift Bridge', bp: 'U30', slot: 30, tier: 'B', boss: true, f: 9, kind: 'scene', hero: 'T1,T2,Y,Q', heroId: 'U-U30', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  wslv: 1,   // the web has an old level named "Lift Bridge" (main/wslv.js tunes it by name): skip that tune, as L22 / L25 / L26
  base: { T1: { preset: 'stiff-tip', reach: 1.1, shove: 20, shoveAll: 1, pierTnt: 2.7 }, T2: { preset: 'stiff-tip', reach: 1.1, shove: 20, shoveAll: 1, pierTnt: 2.7 },
    Y: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, Q: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 },
    P: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 },   // U-212 build: was weak-tip (m6phys S fell -x / crumbled)
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and stone, red drums, a blue building, boss: two 62 m concrete lift towers with red-roofed machine rooms and counterweight wheels, a road span and a top girder between them; red drums by the near tower\'s columns, the far tower clad in stone on the faces you see, a blue control house behind it, a small brick shop in front of its stone; light the drums, drop the shop, then turn the view and drop the far tower the other way',
  parts: [
    { id: 'T1', kind: 'g7uPilotis', x: -4, z: -8, hx: 4.0, hz: 4.0, gh: 9.0, hs: 56.0, ns: 5, gx: 2, gz: 2, pw: 2.0, lift: 1, bg0: 361,
      girder: [-3.0, 2.0, 4.0, 9.5, 50.0, 52.5],
      drums: [[5.0, 3.85], [5.0, 2.15], [5.0, -2.15], [5.0, -3.85]], dd: 1.6, dh: 2.4 },
    { id: 'T2', kind: 'g7uPilotis', x: -5, z: 5.5, hx: 4.0, hz: 4.0, gh: 9.0, hs: 56.0, ns: 5, gx: 2, gz: 3, pw: 2.0, lift: 1, bg0: 366,
      clad: ['x+', 'z+'], ct: 3.0 },
    { id: 'S', kind: 'g7uLiftSpan', x: -4.5, z: -1.25, L: 5.5, w: 6.0, y: 14.0, t: 1.2, gap: 1.0, cl: 2.0, bgA: 361, bgB: 366 },
    { id: 'Y', kind: 'g7uBrickHouse', brittle: 1, x: 9.4, z: -9.0, hx: 3.0, hz: 3.0, fh: 4.5, ns: 3, saw: 2, sawH: 2.5, bg: 376, tw: 0xBA4F37 },
    { id: 'Q', kind: 'g7uPilotis', x: -13.75, z: 4.6, hx: 2.25, hz: 3.0, gh: 4.5, hs: 19.0, ns: 2, gx: 2, gz: 2, pw: 1.0, office: 1, bg0: 377 },
    { id: 'P', kind: 'g7uBrickHouse', x: -2.5, z: 15.0, hx: 2.25, hz: 1.75, fh: 4.5, ns: 2, bg: 390, awn: 0x2F5E8E }
  ],
  keeps: [{ kind: 'keep6', x: 9.3, z: 13.3, floors: 2, cx: 3, cz: 2, name: 'the control house', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the control house', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 32 }, tntStart: 32,   // U-212 build 23/12: P stiff-tip (m6phys 30:S:P WRONGSIDE 2/3 as weak-tip), blind 30 TNT 16/30 -> 32 TNT 21/30
  tip: '', dud: 'Not yet. Each tower needs its own way down!',
  ftip: 'Blast the red drums. Then hit the stone tower from behind.',
  sol: U30w1.concat(U30w2), solW: [U30w1, U30w2],
  pad: { dx: -0.15, dz: 0.1, r: 20 },
  u42: { legs: ['T1'], other: true, multi: { w1min: 15, w1max: 50 }, occInfo: 'L30: the x- columns of T1 hide behind its x+ row; T2 is not a legs part (its bare x- row is hidden by design: turn the view)' }
};
// U-200 L37 Office Row (spec unity/levels-gd/U37; NORMAL, opens the L37-45 run after the L36 rest; catalog U-99 #08 light "the tall
// tower falls and sweeps the row", lesson L2 sweep; 24 TNT; no blue building, no drums, nothing new). A 64 m concrete office tower T
// (g7uPilotis, the L21 brise-soleil faces, 9 x 9 m on 2 x 2 bare columns 8 m high, pierTnt 2) at the x- end of a row of three
// concrete office slabs O1-O3 (g7uPilotis P.office, 5 m thick along x, 10 m deep, 30 / 26 / 22 m on 2 x 2 columns) standing 2.5 m
// apart: three TNT on each x+ column of T (pierTnt 3: two only chip the concrete) and it falls +x onto O1, O1 onto O2, O2 onto O3
// (the domino). T:x+ floor 0 = its x+ column row, z descending: [0] z+, [1] z-. The row sits 6.5 m -z of T's axis (3 m overlap):
// on T's axis O1 hid T's x+ z- column at the opening 45° view (occ45 web 2/4; -5.5 still 3/4 with the perspective eye).
// Web: stand 0 bonds; plan 88.2 (T 100, O 83/89/87); spread 20 avg 92.9 min 88.2; 2-5 TNT on T:x+ <= 1.1 %; 12 on the row first 19.7
// then the plan 95.6. pierTnt 2 won with 4 TNT (93 %): too easy right after the L36 rest.
// PREP 151 (23/12, U-211 / m6gate: T + O1-O3 were on bare columns): P.gwall decor walls on every ground storey (T shop glass z+ / x+,
// O shop z+), physics unchanged; ftip cut to <= 6 words. Open: Unity m6phys 37:T, one TNT at 5/6 height wins 92.7 % (U-210 parked).
const U37w1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U37 = {
  name: 'Office Row', bp: 'U37', slot: 37, tier: 'N', f: 9, kind: 'scene', hero: 'T,O1,O2,O3', heroId: 'U-U37', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: 3 },
    O1: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 }, O2: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 },
    O3: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 }, '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete, normal: a 64 m concrete office tower with a deep fin grid at the end of a row of three slim office slabs, each lower than the last; two TNT on each column facing the row and the tower knocks the slabs down one after another',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: -10.5, z: 3.5, hx: 4.5, hz: 4.5, gh: 8.0, hs: 64.0, ns: 8, gx: 2, gz: 2, pw: 2.0, gwall: { shop: ['z+', 'x+'] }, bg0: 381 },
    { id: 'O1', kind: 'g7uPilotis', x: -1.0, z: -3.0, hx: 2.5, hz: 5.0, gh: 5.0, hs: 30.0, ns: 4, gx: 2, gz: 2, pw: 1.2, office: 1, gwall: { shop: ['z+'] }, bg0: 386 },
    { id: 'O2', kind: 'g7uPilotis', x: 6.0, z: -3.0, hx: 2.5, hz: 5.0, gh: 5.0, hs: 26.0, ns: 3, gx: 2, gz: 2, pw: 1.2, office: 1, gwall: { shop: ['z+'] }, bg0: 391 },
    { id: 'O3', kind: 'g7uPilotis', x: 13.0, z: -3.0, hx: 2.5, hz: 5.0, gh: 5.0, hs: 22.0, ns: 3, gx: 2, gz: 2, pw: 1.2, office: 1, gwall: { shop: ['z+'] }, bg0: 396 }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Not yet. Knock the tower into the row!',
  ftip: 'Tip the tower into the row.',
  sol: U37w1, solW: [U37w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, occInfo: 'L37: the x- columns of T hide behind its x+ row (by design: the lesson pair x+ shows)' }
};
// U-200 L38 Braced Tower (spec unity/levels-gd/U38; HARD after the L37 normal; lesson L6 "pile the bombs on the hard spot", catalog U-99
// #10 steel braced frame + #01 a hard pier; 26 TNT; no blue building, no drums, nothing new). A 66 m glass office tower T (g7uBraced) whose
// x- side stands on a steel braced frame (steel never breaks: TNT clangs) and whose x+ side stands on ONE thick concrete pier: a pile of
// TNT on that pier (U-203: one stack) drops it +x onto the low exchange block H (g7uPilotis P.band) on its axis. The hotel K (g7uPilotis
// P.bal) stands apart on -z: it needs its own TNT (it keeps T's fall from being the whole win). Physics only on T (no base rule).
// v2 (PREP 150, 23/12, after Unity build 00:30 "too easy": blind 11/12, T fell +x over H AND K): K moved 11.5 m off T's fall band
// (gap was 6 m), the scene shifted (+2, +4.5) so every target is <= 17.7 m from the origin; steel frame ftnt 8 -> 11 (Unity: 8 TNT
// tipped T +x); H / K ground storeys walled (P.gwall decor: shop glass on z+, H also x+; U-211 no four bare legs). Web: stand 0;
// plan 98.2; spread 20 avg 98.0 min 86.8; pier x4 72.1 (T+H, K stands); steel 10 = 0, 11 = 61.7 (-x); K:z+ x4 15.2; blind moi 0/4,
// thuong 4/4 (26 TNT), gioi 4/4 (22, none in wave 1).
// v3 (build 23/12 01:1x, Unity): K pierTnt 2 -> 3 (plan 4 pier + 3 + 3 K:x+, 10/26 TNT), ftnt 11 -> 14. Unity: stand 0; plan 10/10 wave 1
// avg 96.9; pier x4 2/3 lose (K stands); steel 8/11/14 still tips T +x (stack shove, not the steel breaking) and wins 1-in-2; blind 12/12
// (none in wave 1). Web plan 98.9.
// U-260 trials (31/12, Khai QĐ 4 "khó thật"): VARIANT=L38p2 / L38k4 / L38hk at the end of this file; slot 38 stays this v3.
const U38w1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'K:x+', 0, 0], ['tnt', 'K:x+', 0, 0], ['tnt', 'K:x+', 0, 0], ['tnt', 'K:x+', 0, 1], ['tnt', 'K:x+', 0, 1], ['tnt', 'K:x+', 0, 1]];
const U38 = {
  name: 'Braced Tower', bp: 'U38', slot: 38, tier: 'H', f: 9, kind: 'scene', hero: 'T,H,K', heroId: 'U-U38', teaches: '', hard: true,
  target: 0.85, yaw: 0, d: 1,
  base: { T: 'none', H: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 }, K: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete + steel, hard: a 66 m glass office tower braced with steel on three sides stands on a steel frame at the back and one thick concrete pier at the front; a pile of TNT on the pier drops it onto the low exchange block in front; the hotel apart needs its own TNT',
  parts: [
    { id: 'T', kind: 'g7uBraced', x: -7.0, z: 7.5, hx: 5.0, hz: 5.0, gh: 8.0, hs: 66.0, ns: 8, pw: 2.6, ptnt: 4, ftnt: 14, bg0: 401 },
    { id: 'H', kind: 'g7uPilotis', x: 7.5, z: 7.5, hx: 4.0, hz: 4.0, gh: 5.0, hs: 26.0, ns: 3, gx: 2, gz: 2, pw: 1.2, band: 1, gwall: { shop: ['z+', 'x+'] }, bg0: 406 },
    { id: 'K', kind: 'g7uPilotis', x: 5.0, z: -12.0, hx: 3.5, hz: 3.0, gh: 5.0, hs: 32.0, ns: 4, gx: 2, gz: 2, pw: 1.2, bal: 1, gwall: { shop: ['z+'] }, bg0: 411 }
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Steel holds. Find what breaks!',
  ftip: 'Steel holds. Pile TNT on concrete.',
  sol: U38w1, solW: [U38w1],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T'], other: true, occInfo: 'L38: T has one concrete pier (x+); its x- frame is steel' }
};
// U-200 L39 Block Party (spec unity/levels-gd/U39; REST after the L38 hard; no lesson, "phá đã tay": many buildings, chains; 26 TNT;
// no blue building, no drums, nothing new). Nine brick apartment blocks 15-25 m on a 3 x 3 city block (two streets each way), every one
// ON THE GROUND (walled brick ground storey with shop fronts: Khai 22/12 "no four-leg stilts"), flat roofs, brittle brick (many pieces).
// Each row of three steps down along +x: one TNT on the x+ piers of a row's tall end block and it falls +x onto the next, that one onto
// the last (domino). Rows A (z -9), B (0), C (+9); in a row [1] x -9, [2] x 0, [3] x +9. X:x+ floor 0 = the x+ pier row, z descending.
// Web (PREP 151): stand 0; plan 3 TNT 92.8 (wave 1); spread 20 avg 90.1 min 85.2; wrong 8 on walls 11.7; blind moi 4/4, thuong 1/4,
// gioi 0/4 (they pile 3-4 per pier on the front row, which falls +z into the empty street); brittle 1 was worse.
const U39r = (id) => [['tnt', id + ':x+', 0, 1]];
const U39w1 = U39r('A1').concat(U39r('B1'), U39r('C1'));
const U39w2 = ['A3', 'B3', 'C3', 'A2', 'B2', 'C2'].map(id => ['tnt', id + ':x+', 0, 0]);   // wave 2 mops up a standing stump (x+ pier [0]; skipped when gone)
const U39h = (id, x, z, ns, fh, tw, awn, bg, extra) => Object.assign({ id: id, kind: 'g7uBrickHouse', x: x, z: z, hx: 2.6, hz: 2.9, fh: fh, ns: ns, gn: 3, flat: 1, brittle: 0,
  bg: bg, tw: tw, pc: 0xE6DEC8, awn: awn }, extra || {});
const U39 = {
  name: 'Block Party', bp: 'U39', slot: 39, tier: 'R', f: 9, kind: 'scene', hero: 'A1,A2,A3,B1,B2,B3,C1,C2,C3', heroId: 'U-U39', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, brick, rest: nine brick apartment blocks of a city block, two streets each way, every row stepping down; two TNT on the tall end of a row and the row falls block onto block',
  parts: [
    U39h('A1', -9.5, -9, 5, 5.0, 0xB85A40, 0x2C8B8A, 421), U39h('A2', 0, -9, 4, 5.0, 0xD8C9A8, 0xC8684A, 422), U39h('A3', 9.5, -9, 4, 4.0, 0x9E4A35, 0xE5B234, 423),
    U39h('B1', -9.5, 0, 5, 4.6, 0xCDBB98, 0xBA342C, 424), U39h('B2', 0, 0, 4, 4.6, 0xB85A40, 0x2C8B8A, 425), U39h('B3', 9.5, 0, 3, 5.0, 0xA7A39A, 0xC8684A, 426),
    U39h('C1', -9.5, 9, 5, 4.6, 0x9E4A35, 0xE5B234, 427), U39h('C2', 0, 9, 4, 4.6, 0xD8C9A8, 0x2C8B8A, 428), U39h('C3', 9.5, 9, 3, 5.0, 0xB85A40, 0xBA342C, 429)
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Knock them into each other!',
  ftip: 'Topple the tallest block first.',
  sol: U39w1, solW: [U39w1, U39w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A1', 'B1', 'C1'], other: true, occInfo: 'L39 rest: the rows hide each other at some angles (turn the view)' }
};
// U-236 L40 Twin Stage (spec unity/levels-gd/U40/1-GD-SPEC.md; BOSS after the L39 rest; lesson L4 "break above, it crushes below",
// catalog U-99 #13 transfer storey (U-99c trial) + #05 blue building on the easy side; 32 TNT; nothing new). v1 (PREP 204, OFF since PREP 206): a 64 m concrete
// office tower T in two stages (g7uPilotis P.xfer): a 12 x 12 m lower stage 0-24 m (walled ground storey on 4 corner piers, 3 core sections), a plant
// storey 24-28 m of four bare 1.4 m concrete columns set 1 m in, a 3 m transfer deck 28-31 m, a 9 x 9 m upper stage to 64 m. The lower
// stage is a frame of slim columns (xfer.frame): the falling upper stage pancakes it (solid core sections: it landed and slid +x onto K). A low
// conference hall S on +z (the right way to fall), a blue library K on +x (the easy way: TNT on T's x+ ground piers tips it onto K: OOPS).
// T:x+ floor 4 = the plant-storey columns of the x+ side, z descending (x- the other pair).
// PREP 206 FALLBACK (spec §7.1, card README "dự phòng #01 + #05 + #06"; NEEDS_REVIEW): build 29/12 22:2x Unity measured #13 unstable
// on PhysX (plan 3/10 win, 7/10 OOPS: the upper stage crushed the frame base, tipped and flung base pieces onto K; K moved to x 13.5 / 16,
// shove 0, x- first: <= 4/10; 40:S WRONGSIDE 49/49 dead; 40:T one high TNT 70 %). So: no transfer storey. T is one 64 m tower on four
// stiff corner piers (#01 pierTnt 4: stack four on each pier of one side), the blue library K right on its x+ side (#05: the face that shows
// best drops T on K = OOPS), and the hall S is now a SEPARATE job (#06) on T's x- side, 2.5 m off T's +z fall band: T down alone is < 85 %
// (S keeps standing at 24 m: mass ~87 % + height term), so the stock must cover both. T shove 6 + shoveAll (Unity only, as L21 / L28 /
// L30 / L41: the 40:S crumble). Turn the camera and T can go -x onto S (both in one wave, the hidden-face shortcut).
// T:z+ floor 0 = T's z+ ground piers, x descending ([0] x+, [1] x-). S:z+ floor 0 likewise.
// PREP 209 (FAIL test-20261229-2314: 40:S WRONGSIDE 2/3, dead 28-29/29, maxTilt 17, lean10 -0.18; blind 2/10, gioi 2 OOPS and gioi 3 WIN on
// the SAME 7 TNT): T ground storey gh 6 -> 8, piers pw 2.4 -> 2.0 (piers 7 m tall, width / height 0.29). Every tower that passed S with
// shoveAll has slim piers (L17 0.20, L22 0.28, L26 0.26, L28 0.29, L30 T1 0.25); both that fail have short fat ones (L40 0.48, L41 0.40):
// the near side lands on its own pier rubble after a short drop and the shaft bursts / kicks back -x. Web: stand 0; plan 76.7 -> 96.6.
const U40g = (b, f, n) => [0, 1].reduce((a, i) => a.concat(Array(n).fill(['tnt', b + ':' + f, 0, i])), []);
const U40w1 = U40g('T', 'z+', 4);
const U40w2 = U40g('S', 'z+', 4);
const U40 = {
  name: 'Twin Stage', bp: 'U40', slot: 40, tier: 'B', boss: true, f: 9, kind: 'scene', hero: 'T,S', heroId: 'U-U40', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  // build 30/12 02:xx (Unity 40:S shove 6 SLIDE 1/6 footSlideAt10 1.99; shove 7 6/6 OK, spin w 0.22 -> 0.26 as L41 12/12): T shove 6 -> 7.
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: 4 }, S: { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 3 },
    '*': { preset: 'stiff-tip', reach: 1.6, shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete, boss, blue building: a 64 m concrete office tower on four tough corner piers with a blue library right on its easy side and a conference hall standing apart; pile the bombs on one side to drop the tower clear of the library, and keep enough for the hall',
  parts: [
    // PREP 213: gh 8 -> 10 (Unity 40:S gh 8 3/8, gh 9 5/6, gh 10 8/8; build 30/12 01:1x) and boss: true (the card says Boss, the HUD said Hard).
    { id: 'T', kind: 'g7uPilotis', x: -1.0, z: -4.0, hx: 6.0, hz: 6.0, gh: 10.0, hs: 64.0, ns: 7, gx: 2, gz: 2, pw: 2.0, gwall: { shop: ['z+', 'x+'] }, bg0: 441 },
    { id: 'S', kind: 'g7uPilotis', x: -12.5, z: 2.0, hx: 3.0, hz: 5.0, gh: 5.0, hs: 24.0, ns: 3, gx: 2, gz: 2, pw: 1.4, band: 1, gwall: { shop: ['z+'] }, bg0: 446 }
  ],
  keeps: [{ kind: 'keep6', x: 12.5, z: -4.0, floors: 3, cx: 3, cz: 3, name: 'the library', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the library', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 32 }, tntStart: 32,
  tip: '', dud: 'The base is too tough!',
  ftip: 'Pile bombs on one side.',
  sol: U40w1.concat(U40w2), solW: [U40w1, U40w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 40, w1max: 84 }, occInfo: 'L40 boss: T x+ z- pier hides behind the library K (the trap side)' }
};
// U-236 L41 Harbour Hall (spec unity/levels-gd/U41; REST after the L40 boss; no lesson: "one big fall onto a long low hall"; 24 TNT;
// no blue building, no drums, nothing new; replaces the U-200 45 m brick draft). A 60 m harbour tower T (g7uPilotis P.band in a brick /
// cream / teal palette P.pal, 9 x 9 m on 2 x 2 concrete corner columns 6 m high with a WALLED ground storey P.gwall: U-211, no bare
// stilts) at the x- end of a long low harbour hall H (g7uMarket: ONE tall open arcade storey 9 m on 5 x 2 brick piers, P.open: no wall
// members, P.vault: four barrel-vault roof bays, one heavy roof slab per bay). Two TNT on each x+ column of T and it lies down along H,
// the bays drop one after another. T:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-.
// Off the spec (PREP 205, web): H one storey 9 m (2 x 5 m: the upper storey stood, H 54 % down, plan 84.7 %); H open + 4 bays + 19 m at
// x 6.8 (walled, or 5 bays, a hall wall / pier stood in the 45 deg sight line of the T x+ z- column: occ45 web 3/4); roof slab 1.6 m (mass:
// wrong way +z 82.5 -> 77.3 %). Web: stand 0 bonds; plan 94.9 % (T 96, H 100); 3 TNT on T x+ 1.2 %; T z+ 2 + 2 77.3 % (H 0).
const U41w1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U41w2 = [['tnt', 'H:x+', 0, 0], ['tnt', 'H:x+', 0, 1], ['tnt', 'H:z+', 0, 4], ['tnt', 'H:z-', 0, 4]];   // H: skipped when gone
const U41 = {
  name: 'Harbour Hall', bp: 'U41', slot: 41, tier: 'R', f: 9, kind: 'scene', hero: 'T,H', heroId: 'U-U41', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  // PREP 206 (build 29/12 22:2x: Unity plan 10/10 wave 1 avg 98.7, but m6phys 41:S unstable WRONGSIDE / SLIDE / SLIDE / OK, 37/37 upper
  // members dead, the tower crumbled in place before it leaned: the L26 / L28 / L30 fault of shove 3 without shoveAll): T shove 3 -> 6 +
  // shoveAll (Unity only, as L21 / L28 / L30) so the whole shaft goes over with its foot.
  // PREP 209 (FAIL test-20261229-2314: 41:S SLIDE 2/3 footSlideAt10 1.68-1.71 + WRONGSIDE 1/3, dead 36-37/37, Gemini: the lower third
  // bursts sideways before 10 deg): gh 6 -> 8 (piers 7 m, width / height 0.40 -> 0.29 as L28 P) and ns 9 -> 7 (core sections 5.7 -> 7.0 m,
  // fewer joints in the shaft; L22 / L28 / L30 run 8.8-9.4 m). Web: stand 0, plan 95.3 % one wave, occ45 4/4.
  // PREP 213 (FAIL test-20261230-0122: 41:S WRONGSIDE 1/6, lean10 -0.18, maxTilt 31, dead 29/29): gh 8 -> 10 as L40 (40:S gh 8 3/8 -> gh 10 8/8).
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: 2 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete, rest: a 60 m brick harbour tower on a walled ground storey at the end of a long low harbour hall with five barrel-vault roof bays; two TNT on each tower column facing the hall and it lies down along the hall, the bays drop one after another',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: -11.0, z: 0, hx: 4.5, hz: 4.5, gh: 10.0, hs: 57.0, ns: 7, gx: 2, gz: 2, pw: 2.0, band: 1, gwall: { shop: ['x+', 'z+'] },
      pal: { col: 0xA35A44, colD: 0x7E4434, colT: 0xEFE7D8, body: 0xC9785B, lite: 0xEFE7D8, band: 0x2F4A52, glass: 0x2F4A52, roof: 0x4A8C7D }, bg0: 451 },
    { id: 'H', kind: 'g7uMarket', x: 6.8, z: 0, hx: 9.5, hz: 5.0, fh: 9.0, ns: 1, nx: 5, open: 1, tw: 0xF2ECE0, tp: 0xD8CDB8,
      vault: { th: 1.6, rise: 1.8, col: 0x528E82, colD: 0x3E6F65, rib: 0xD8CDB8 }, bg: 456 }
  ],
  charges: { tnt: 24 }, tntStart: 24,
  tip: '', dud: 'Drop the tower on the hall!',
  ftip: 'Tip the tower onto the hall.',
  sol: U41w1, solW: [U41w1, U41w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, occInfo: 'L41 rest: T x- columns hide behind its x+ row (by design: the x+ pair shows)' }
};
// U-236 L42 Back Court (spec unity/levels-gd/U42; NORMAL, catalog U-99 #04 "weak side hidden, turn the camera" + #03 "a shield in
// front"; 26 TNT). A 62 m granite archive tower T (g7uPilotis, 8 x 8 m on 2 x 2 concrete corner columns 9 m high): its two faces the
// opening view shows (x+, z+) are walled to the ground (P.gwall.faces), its back (x-, z-) stands on the BARE columns (the one bare back
// court of L40-49, U-211). A low stone gate lodge F stands 3 m in front of its z+ face (the shield). Behind it, round a back court, two
// sandstone wings W1 / W2 with a 2 m alley between them lined up with T's middle. Two TNT on each z- column and T lies back over both
// wings; the faces you see at the start drop it on the empty street (x+) or on the lodge (z+): a big part stands.
// T:z- floor 0 = the z- column row, x ascending: [0] x-, [1] x+. F:z+ floor 0 = the lodge's front row.
// Web (PREP 208): stand 0 bonds; plan 93.2 % one wave (spread 20: avg 92.5, min 88.5); wrong 2 + 2 x+ 64.8 / z+ 64.1 / x- 66.2 %.
// Tried: wings at z -11 (T only clipped W1, avg ~77), a 1 m alley (79.0), 8 m wings (77.9), 14 / 13 m wings (82.4), an 8 m wide T (85.9, min 69.8).
const U42w1 = [['tnt', 'T:z-', 0, 0], ['tnt', 'T:z-', 0, 0], ['tnt', 'T:z-', 0, 1], ['tnt', 'T:z-', 0, 1]];
const U42w2 = [['tnt', 'F:z+', 0, 0], ['tnt', 'F:z+', 0, 1]];   // F: skipped when gone
const U42 = {
  name: 'Back Court', bp: 'U42', slot: 42, tier: 'N', f: 9, kind: 'scene', hero: 'T,W1,W2', heroId: 'U-U42', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  // PREP 213 (FAIL test-20261230-0122: 42:S SLIDE 1/6, footSlideAt10 1.54 m, footSlideMax 1.39-1.54 m with the shaft whole, lean10 +0.17):
  // T shove 6 -> 5 (Unity only; gh 9 -> 10 / 11 dropped the web plan 93.2 -> 66.7 %, so the columns stay 9 m).
  // build 30/12 02:xx (Unity 42:S shove 5 WRONGSIDE 3/12, lean10 -0.19, maxTilt 31: the slow spin w 0.20 let the shaft rock back -x;
  // shove 7 6/6, shove 8 6/6 with footSlideMax <= 0.57, shove 6 + reach 1.1 6/6 but slide 1.37-1.49): T shove 5 -> 8 (w 0.32).
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 8, shoveAll: 1, pierTnt: 2 }, W1: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    W2: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete and stone, normal, weak side hidden: a 62 m granite archive tower walled on the faces you see, a stone gate lodge in front; its back stands on bare columns over a back court between two sandstone wings; turn round, two TNT on each back column and it lies back over both wings',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: 0, z: 1.5, hx: 5.0, hz: 4.0, gh: 9.0, hs: 59.0, ns: 8, gx: 2, gz: 2, pw: 2.0, gwall: { shop: [], faces: ['x+', 'z+'] },
      pal: { col: 0xC2B7A3, colD: 0x6F7378, colT: 0x8D8B86, body: 0x8D8B86, lite: 0xE5D5B8, glass: 0xD99B43 }, bg0: 461 },
    { id: 'F', kind: 'g7uPilotis', x: 0, z: 11.0, hx: 4.5, hz: 2.0, gh: 4.0, hs: 10.0, ns: 2, gx: 2, gz: 2, pw: 1.0, office: 1, gwall: { shop: [] },
      pal: { col: 0x8D8B86, colD: 0x6F7378, colT: 0x8D8B86, body: 0x8D8B86, lite: 0xC2B7A3 }, bg0: 466 },
    { id: 'W1', kind: 'g7uPilotis', x: -4.5, z: -10.0, hx: 3.5, hz: 4.5, gh: 5.0, hs: 20.0, ns: 3, gx: 2, gz: 2, pw: 1.2, band: 1, gwall: { shop: ['z+'] },
      pal: { col: 0xC2B7A3, colD: 0x9C8E76, colT: 0xE5D5B8, body: 0xE5D5B8, lite: 0xF2ECE0, band: 0x6A5A44, glass: 0x6A5A44 }, bg0: 471 },
    { id: 'W2', kind: 'g7uPilotis', x: 4.5, z: -10.0, hx: 3.5, hz: 4.5, gh: 5.0, hs: 18.0, ns: 3, gx: 2, gz: 2, pw: 1.2, band: 1, gwall: { shop: ['z+'] },
      pal: { col: 0xC2B7A3, colD: 0x9C8E76, colT: 0xE5D5B8, body: 0xE5D5B8, lite: 0xF2ECE0, band: 0x6A5A44, glass: 0x6A5A44 }, bg0: 476 }
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Not yet. Turn the view!',
  ftip: 'The weak side is behind.',
  sol: U42w1.concat(U42w2), solW: [U42w1, U42w2],
  pad: { dx: 0, dz: -1, r: 19 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L42: the lesson columns are on the hidden z- back (turn the view, by design); the z+ row hides behind the lodge F' }
};
// U-236 L43 Fuel Yard (spec unity/levels-gd/U43; NORMAL, lesson L5 "the order of the falls" + catalog U-99 #09 "red drums inside the
// core"; 26 TNT; nothing new: the L25 / L28 drums). In one row along +x: a 62 m concrete power tower T1 (g7uPilotis P.ind, 10 x 10 m on
// 2 x 2 corner columns 8 m, glass ground storey x+ / z+ P.gwall) -> a 2 m gap -> a 36 m tank tower T2 (9 x 8 m, columns 6 m) -> an
// empty yard. Behind the glass a row of red drums joins the two x+ columns of each tower (T1 7, T2 4): one TNT by a drum sets the row
// off and both x+ columns go. Right order: T2 first (it folds onto the yard), then T1 lies down over it. T1 first: it leans on T2.
// T1:x+ / T2:x+ floor 0 = the x+ column row, z descending: [0] z+, [1] z-. PREP 211: web only, no L43.json yet (lot L40-L42 first).
// Off the spec (PREP 211, web): a drum does 130-200 hp to a column 1.9 m off (a TNT ~210): the drums alone never break a 2.7 column
// (1 TNT on one row: 1 of 4 x+ columns, 1.2 %), so the sample is L28's one TNT by each x+ column (4) and the drums finish it; T2 pierTnt
// 2.7 -> 2 (2 drums a column, not 3). Stand 0 bonds; plan 100 % one wave; T2 then T1 in two waves 17.6 -> 97.3.
// THE ORDER TRAP IS NOT THERE (NEEDS_REVIEW 30/12): T1 first crushes T2 (78-88 % of T2 down) and wins in wave 1: 90.8 %. Two rounds, no
// variant under 88: T2 shove 1.5 / 0.5, gap 1.5, T2 38 / 44 m, 10 x 8, 9 x 10, core chp 16, combos (88.6-94.5 %).
// LEAD 30/12 11h: (a) keep it a NORMAL "drum chain" level, no order trap; ftip / dud say drums (<= 6 words); any order wins.
// U-236 30/12 21h (Khai unblocked): T2 shoveAll 1 like T1 (Unity-only: the tip push reaches all 17 T2 decks, was 1); web check 43 unchanged.
// Build 30/12 20:3x: shoveAll alone cured the SLIDE but m6phys 43:S:T2 went WRONGSIDE 5/6 (spin w 0.22 too weak: the body sank then
// leaned -x, t10 1.3-1.6 s); T2 shove 3 -> 6 (as T1 old / L28).
const U43w1 = [['tnt', 'T2:x+', 0, 0], ['tnt', 'T2:x+', 0, 1], ['tnt', 'T1:x+', 0, 0], ['tnt', 'T1:x+', 0, 1]];
const U43 = {
  name: 'Fuel Yard', bp: 'U43', slot: 43, tier: 'N', f: 9, kind: 'scene', hero: 'T1,T2', heroId: 'U-U43', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T1: { preset: 'stiff-tip', reach: 1.25, shove: 8, shoveAll: 1, pierTnt: 2.7 }, T2: { preset: 'stiff-tip', reach: 1.25, shove: 6, shoveAll: 1, pierTnt: 2 },
    '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete and red drums, normal, a red drum chain: a 62 m concrete power tower and a 36 m tank tower stand close in a row facing an empty fuel yard, a line of red drums behind the glass ground storey of each; one TNT by the drums sets a row off and the tower folds onto the yard',
  parts: [
    { id: 'T1', kind: 'g7uPilotis', x: -9.0, z: -1.0, hx: 5.0, hz: 5.0, gh: 8.0, hs: 59.0, ns: 7, gx: 2, gz: 2, pw: 2.0, ind: 1, gwall: { shop: ['x+', 'z+'] },
      pal: { col: 0xD4DAE0, colT: 0xD4DAE0, colD: 0x556270, lite: 0xE5B23A }, bg0: 481,
      drums: [[4.0, 2.1], [4.0, 0], [4.0, -2.1], [2.1, 4.0], [2.25, 2.25], [2.1, -4.0], [2.25, -2.25]], dd: 1.6, dh: 2.4 },
    { id: 'T2', kind: 'g7uPilotis', x: 2.5, z: -2.0, hx: 4.5, hz: 4.0, gh: 6.0, hs: 33.0, ns: 4, gx: 2, gz: 2, pw: 1.8, ind: 1, gwall: { shop: ['x+', 'z+'] },
      pal: { col: 0xD4DAE0, colT: 0xD4DAE0, colD: 0x556270, lite: 0xE5B23A }, bg0: 486,
      drums: [[3.6, 1.3], [3.6, -1.3], [1.8, 3.0], [1.8, -3.0]], dd: 1.6, dh: 2.4 }
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Not yet. Light the drum row!',
  ftip: 'Blast right beside the red drums.',
  sol: U43w1, solW: [U43w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T1', 'T2'], wrong: ['T1'], other: true, occInfo: 'L43: the T1 x+ z- column hides behind T2 (by design: the drum row joins it to the x+ z+ column that shows)' }
};
// U-236 L44 Arcade Front (spec unity/levels-gd/U44; NORMAL, lesson L3 "clear the front, then blast again" + catalog U-99 #03 "a shield in
// front"; 28 TNT; nothing new). One axis along +z: a 62 m cream Art Deco store tower T (g7uPilotis, 8 x 8 m on 2 x 2 concrete corner
// columns 10 m, walled ground storey x+ / z+) -> a 2.5 m gap -> a long two-storey walled shop row A (g7uMarket 25 x 7 m, 2 x 7.5 m + a
// 3 m slate gable, green awnings P.awn) -> an empty street. At the opening view A hides all four T columns; wave 1 tips A onto the street
// (one TNT on its front piers: both ends + the middle), wave 2 lays T over the rubble (two TNT on each z+ column).
// A:z+ floor 0 = A's front piers, x ascending: [0] x- end. T:z+ floor 0 = T's z+ columns, x descending: [0] x+, [1] x-.
// PREP 216: web only. Build 30/12 21:1x (L43 PASS): exported unchanged to L44.json; Unity m6phys 44:S:T 6/6 OK(tipped).
const U44w1 = [['tnt', 'A:z+', 0, 0], ['tnt', 'A:z+', 0, 3], ['tnt', 'A:z+', 0, 5]];
const U44w2 = [['tnt', 'T:z+', 0, 0], ['tnt', 'T:z+', 0, 0], ['tnt', 'T:z+', 0, 1], ['tnt', 'T:z+', 0, 1]];
const U44 = {
  name: 'Arcade Front', bp: 'U44', slot: 44, tier: 'N', f: 9, kind: 'scene', hero: 'T,A', heroId: 'U-U44', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: 2 }, A: { preset: 'weak-tip', shove: 1.5, pierTnt: 1 },
    '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete and stone, normal, clear the front first: a long two-storey shop row with green awnings stands right in front of a 62 m cream Art Deco store tower and hides its feet; drop the shops onto the street, then blast again and the tower lies down over them',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: -7.0, z: -6.5, hx: 4.0, hz: 4.0, gh: 10.0, hs: 59.0, ns: 7, gx: 2, gz: 2, pw: 2.0, band: 1, gwall: { shop: ['x+', 'z+'] },
      pal: { col: 0xE6DCC8, colD: 0x8C6A3E, colT: 0xF0E8D8, body: 0xF0E8D8, lite: 0xF6F0E4, band: 0xB3874C, glass: 0x2B4D60 }, bg0: 491 },
    { id: 'A', kind: 'g7uMarket', x: 0.5, z: 3.5, hx: 12.5, hz: 3.5, fh: 7.5, ns: 2, nx: 6, rh: 3.0, tw: 0xDFC697, tp: 0xC2A672,
      awn: [0x2F6E56, 0x3C8068], roof: [0x5A636E, 0x474E57], bg: 496 }
  ],
  charges: { tnt: 28 }, tntStart: 28,
  tip: '', dud: 'Not yet. The shops hide it!',
  ftip: 'Clear the shops first.',
  sol: U44w1.concat(U44w2), solW: [U44w1, U44w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 20, w1max: 70 }, occInfo: 'L44: T piers hidden behind the shop row A by design (L3)' }
};
// U-236 L45 Glass Keep (spec unity/levels-gd/U45; HARD, lesson L7 "steer it clear" + catalog U-99 #05 "a blue building blocks the easy
// way" + #07 "wide base, break two neighbour columns of one face together"; 30 TNT; nothing new, no layer7). A 64 m silver glass office
// tower G (g7uPilotis P.curt as L23: 15 x 9 m on 3 x 2 slim concrete columns 10 m, walled ground storey x+ / z+) with a small blue clinic
// K 3 m off its x+ face (in the +x fall band), a low office row A in front of its x- half (+z band) and a corner block B outside both.
// Two neighbour z+ columns ([middle] + [x+]) and G lies down +z over A, 3 m clear of K; the x+ pair tips it onto K (OOPS).
// G:z+ floor 0 = the z+ column row; G:x+ floor 0 = the x+ column row. PREP 218: web only, no L45.json (L43 NEEDS_REVIEW, slots in order).
const U45w1 = [['tnt', 'G:z+', 0, 1], ['tnt', 'G:z+', 0, 1], ['tnt', 'G:z+', 0, 1], ['tnt', 'G:z+', 0, 2], ['tnt', 'G:z+', 0, 2], ['tnt', 'G:z+', 0, 2]];
const U45w2 = [['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 0], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1]];   // B: skipped when gone
const U45 = {
  name: 'Glass Keep', bp: 'U45', slot: 45, tier: 'H', f: 9, kind: 'scene', hero: 'G,A,B', heroId: 'U-U45', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  base: { G: { preset: 'stiff-tip', reach: 1.1, shove: 7, shoveAll: 1, pierTnt: 3 }, A: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 },
    B: { preset: 'weak-tip', shove: 1.5, pierTnt: 2 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete and glass, hard, blue building: a 64 m silver glass office tower on a wide row of slim concrete columns, a small blue clinic right beside it, a low office row in front and a corner block; two neighbour front columns and it lies down over the offices, clear of the clinic',
  parts: [
    { id: 'G', kind: 'g7uPilotis', x: -4.0, z: -6.0, hx: 7.5, hz: 4.5, gh: 10.0, hs: 61.0, ns: 7, gx: 3, gz: 2, pw: 2.0, curt: 1, crown: 3.0,
      gwall: { shop: ['x+', 'z+'] }, bg0: 501 },
    // PREP 270 (build 30/12 22:4x: Unity sample 3/10 OOPS, G's foot rolled +x onto K): A was under G's x- half only (x -11.5 .. -2.5
    // vs G -11.5 .. 3.5), so G landed on A's edge and rolled +x. A now sits centred under G (x -8.5 .. -0.5, G overhangs 3 / 4 m);
    // occ45 unchanged (z+ [middle] / [x+] still clear of A at the open angle, z+ [x-] behind A as before).
    { id: 'A', kind: 'g7uBrickHouse', x: -4.5, z: 5.5, hx: 4.0, hz: 3.0, fh: 5.0, ns: 3, flat: 1, brittle: 1, bg: 506, tw: 0xD9D2C4, pc: 0xEDE8DE, awn: 0x9C8E76 },
    { id: 'B', kind: 'g7uBrickHouse', x: -14.0, z: 4.0, hx: 2.0, hz: 2.0, fh: 5.5, ns: 4, flat: 1, brittle: 1, bg: 507, tw: 0xC8A27A, pc: 0xEDE8DE, awn: 0x6A5A44 }
  ],
  keeps: [{ kind: 'keep6', x: 9.5, z: -7.0, floors: 3, cx: 3, cz: 3, name: 'the clinic', role: 'hospital', type: 'hospital', fixType: 'hospital' }],
  keep: { name: 'the clinic', sides: [], type: 'hospital', role: 'hospital', full: 1 },
  charges: { tnt: 30 }, tntStart: 30,
  tip: '', dud: 'Not yet. Two legs together!',
  ftip: 'Tip away from the blue house.',
  sol: U45w1.concat(U45w2), solW: [U45w1, U45w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['G'], wrong: ['G'], other: true, occInfo: 'L45: G z+ [x-] hides behind A and the x+ z- column partly behind the clinic K (by design: the lesson pair z+ middle / x+ and the trap x+ pair show)' }
};
// U-236 L46 Night Market (spec unity/levels-gd/U46; REST after the L45 hard, "phá đã tay" as L39 but one arc instead of a 3 x 3 grid;
// 26 TNT; no lesson, no blue building, no drums, nothing new). Seven slim market houses 20-26 m (g7uBrickHouse, gable roofs, walled shop
// ground storey: U-211) on a rounded L that wraps an open square, opening toward the camera (web +X+Z): the wide corner house C0 at the
// far corner, the back arm B1-B3 running +x and the left arm L1-L3 running +z (mirror across x = z), stepping down toward the tips, each
// arm bowing in 0.2 / 0.6 / 1.4 m (reads as an arc at 45°; physics stays a straight domino: a house only falls along an axis). One TNT on
// C0's x+ corner pier [0] drops it onto B1, one on L1's z+ corner pier [0] starts the left arm, one more on B2 x+ / L2 z+ [0] restarts
// each arm halfway (4 / 26 TNT). X:x+ / X:z+ floor 0 = that face's piers.
// PREP 220 (spec §5 fallback b, NEEDS_REVIEW 9 -> 7 houses): PREP 219's nine houses with 1.0-1.8 m gaps broke the chain after one house
// (a pushed house crumbled in place: plan 27.7 %; shove 2.5 no help) -> 7 houses, 3.0 m gaps, tips 4 storeys (3 storeys: spread min 81).
// The middle pier [1] tips C0 the wrong way (-z): the corner pier [0] is the one. 2 TNT (C0 + L1) can clear both arms (wave 1 96 % in
// the plain run) but the chain often stops one house short (wave-1 spread 20: avg 66, min 49) -> the sample plan restarts each arm at
// house 2 (wave-1 spread 20: avg 95.9, min 88.7). Web only, no L46.json (L43 NEEDS_REVIEW, slots in order).
const U46h = (id, x, z, hx, hz, ns, fh, rh, tw, awn, bg, extra) => Object.assign({ id: id, kind: 'g7uBrickHouse', x: x, z: z, hx: hx, hz: hz,
  fh: fh, ns: ns, rh: rh, gn: 3, brittle: 0, bg: bg, tw: tw, rc: 0x4E5563, rcD: 0x3A3F4A, awn: awn }, extra || {});
const U46w1 = [['tnt', 'C0:x+', 0, 0], ['tnt', 'L1:z+', 0, 0], ['tnt', 'B2:x+', 0, 0], ['tnt', 'L2:z+', 0, 0]];
const U46w2 = ['B1', 'B2', 'B3'].map(id => ['tnt', id + ':x+', 0, 0]).concat(['L1', 'L2', 'L3'].map(id => ['tnt', id + ':z+', 0, 0]));   // mop-up (skipped when gone)
const U46 = {
  name: 'Night Market', bp: 'U46', slot: 46, tier: 'R', f: 9, kind: 'scene', hero: 'C0,B1,B2,B3,L1,L2,L3', heroId: 'U-U46', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, brick, rest: seven slim market houses with tiled gable roofs on one arc around an open square, a wide corner house at the far corner, both arms stepping down toward you; a TNT at the head and the middle of each arm and both arms fall house onto house',
  parts: [
    U46h('C0', -9.2, -9.2, 2.2, 2.2, 4, 5.0, 4.5, 0xB5614A, 0xF5B83D, 461, { awnX: 1 }),
    U46h('B1', -2.0, -9.0, 2.0, 2.2, 4, 5.50, 4.0, 0xEFE3CE, 0x6E4932, 462),
    U46h('B2', 5.0, -8.6, 2.0, 2.2, 4, 4.75, 4.0, 0xB5614A, 0xF5B83D, 463),
    U46h('B3', 12.0, -7.8, 2.0, 2.2, 4, 4.00, 4.0, 0xEFE3CE, 0x6E4932, 464),
    U46h('L1', -9.0, -2.0, 2.2, 2.0, 4, 5.50, 4.0, 0xEFE3CE, 0x6E4932, 466, { awnX: 1 }),
    U46h('L2', -8.6, 5.0, 2.2, 2.0, 4, 4.75, 4.0, 0xB5614A, 0xF5B83D, 467, { awnX: 1 }),
    U46h('L3', -7.8, 12.0, 2.2, 2.0, 4, 4.00, 4.0, 0xEFE3CE, 0x6E4932, 468, { awnX: 1 })
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Make them fall into each other!',
  ftip: 'Start at the tall corner.',
  sol: U46w1, solW: [U46w1, U46w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['C0', 'L1', 'B2', 'L2'], other: true, occInfo: 'L46 rest: some piers facing along an arm sit behind the next house at 45° (the solution corner piers show)' }
};
// U-236 L47 Crown Tower (spec unity/levels-gd/U47; NORMAL, lesson L2 "the sweep: a heavy tower lies down over a whole row" + catalog
// U-99 #11 "a heavy top off centre"; 26 TNT; nothing new, no blue building, no drums). A slim 64 m ivory tower T (g7uPilotis P.xch as
// L27: 7 x 9 m on 2 x 2 concrete columns 9 m, walled ground storey x+ / z+, a solid bronze-brown crown 10 m overhanging 4.5 m on +x on
// brackets) and three sandstone show houses D1-D3 (25 / 22 / 18 m) 11 m off its x+ face, each 2.5 m further +z and lower, all in the +x
// fall band: the x+ pair (3 + 3 TNT) lays T over D1 and D2 and the crown rolls on to D3; wave 2 clears D3 when it was only clipped.
// Spec layout shifted by (-3, +3) so the targets fit the 17.7 m circle round the origin (spec pad (3, -3) = here (0, 0)).
// T:x+ floor 0 = T's x+ column row, z descending: [0] z+, [1] z-. PREP 222: web only, no L47.json (L43 NEEDS_REVIEW, slots in order).
const U47w1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U47w2 = [['tnt', 'D3:z+', 0, 0], ['tnt', 'D3:z+', 0, 0], ['tnt', 'D3:z+', 0, 1], ['tnt', 'D3:z+', 0, 1]];   // D3 when only clipped: skipped when gone
const U47d = (id, x, z, fh, ns, bg, extra) => Object.assign({ id: id, kind: 'g7uBrickHouse', x: x, z: z, hx: 2.0, hz: 2.5, fh: fh, ns: ns,
  flat: 1, brittle: 1, bg: bg, tw: 0xD7C8B2, pc: 0xEDE6D8 }, extra || {});
const U47 = {
  name: 'Crown Tower', bp: 'U47', slot: 47, tier: 'N', f: 9, kind: 'scene', hero: 'T,D1,D2,D3', heroId: 'U-U47', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 3, pierTnt: 3 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 2 } },
  sf: [],
  pattern: 'ground, concrete and stone, normal: a slim 64 m ivory tower with a heavy bronze top jutting out one side, three sandstone show houses in a slanting row on that side, each lower than the last; blast the legs under the heavy side and it sweeps the whole row',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: -13.0, z: 0.0, hx: 3.5, hz: 4.5, gh: 9.0, hs: 54.0, ns: 6, gx: 2, gz: 2, pw: 2.0, xch: 1, ov: 4.5, ch: 10.0, brk: 3,
      gwall: { shop: ['x+', 'z+'] }, bg0: 511,
      pal: { col: 0xDCD6CA, colD: 0x8A8172, colT: 0xE4DED2, body: 0xEAE6DE, lite: 0xF2EFE8, hole: 0x5C4638, glass: 0x4A6470,
        crown: 0x5C4638, crownD: 0x3E2E24, crownL: 0xD4A34A, slit: 0x2C4759 } },
    U47d('D1', 3.5, -2.0, 5.0, 5, 516),
    U47d('D2', 9.3, 0.5, 5.5, 4, 517),
    U47d('D3', 14.8, 2.5, 4.5, 4, 518, { awn: 0x8A6A4A })
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Not yet. Watch the heavy top!',
  ftip: 'Blast under the heavy top.',
  sol: U47w1.concat(U47w2), solW: [U47w1, U47w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L47: the two x- columns of T hide behind its own shaft (by design: the light side, the lesson pair x+ shows)' }
};
// U-236 L48 Steel Exchange (spec unity/levels-gd/U48; HARD after the L47 normal; lesson L6 "pile the bombs on the hard spot" + catalog
// U-99 #10 steel braced frame + #01 thick piers + #06 two clusters share one stock; 32 TNT; no blue building, no drums, nothing new). Two
// towers across an open square: A a 62 m smoked-glass steel-braced tower (g7uBraced as L38, same physics: steel frame ftnt 14 on x-, ONE
// concrete pier ptnt 4 on x+; P.chev K braces + P.pal decor) that can only fall +x (right of the screen); B a 58 m sand concrete exchange
// (g7uPilotis P.band + P.pal) on 3 x 2 thick piers pw 2.6 (pierTnt 4, reach 1.1: two NEIGHBOUR piers of one face) that falls +z (left).
// Neither fall band holds the other tower: one blast cannot drop both, the stock must be shared. A:x+ floor 0 [0] = the pier; B:z+ floor
// 0 = the z+ pier row ([1] middle, [2] x+). PREP 224: web only, no L48.json (L43 NEEDS_REVIEW, slots in order).
const U48w1 = [['tnt', 'A:x+', 0, 0], ['tnt', 'A:x+', 0, 0], ['tnt', 'A:x+', 0, 0], ['tnt', 'A:x+', 0, 0],
  ['tnt', 'B:z+', 0, 2], ['tnt', 'B:z+', 0, 2], ['tnt', 'B:z+', 0, 2], ['tnt', 'B:z+', 0, 2],
  ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1], ['tnt', 'B:z+', 0, 1]];
const U48 = {
  name: 'Steel Exchange', bp: 'U48', slot: 48, tier: 'H', f: 9, kind: 'scene', hero: 'A,B', heroId: 'U-U48', teaches: '', hard: true,
  target: 0.85, yaw: 0, d: 1,
  base: { A: 'none', B: { preset: 'stiff-tip', reach: 1.1, shove: 7, shoveAll: 1, pierTnt: 4 },
    '*': { preset: 'stiff-tip', reach: 1.1, shove: 7, shoveAll: 1, pierTnt: 4 } },
  sf: [],
  pattern: 'ground, concrete + steel, hard, two clusters: a 62 m smoked-glass tower braced with steel stands on a steel frame and one thick concrete pier; across the square a 58 m sand concrete exchange stands on six thick piers; pile TNT on the one pier and on two neighbour piers, and save enough for both towers',
  parts: [
    { id: 'A', kind: 'g7uBraced', x: 4.0, z: -10.0, hx: 5.0, hz: 5.0, gh: 8.0, hs: 62.0, ns: 8, pw: 2.6, ptnt: 4, ftnt: 14, chev: 1,
      pal: { steel: 0x475569, steelL: 0x64748B, steelD: 0x334155, glass: 0x324A5C, glassL: 0x3E5A6E, lobby: 0x1E2933, beam: 0xE2A832 }, bg0: 521 },
    { id: 'B', kind: 'g7uPilotis', x: -8.5, z: 1.0, hx: 7.5, hz: 4.5, gh: 10.0, hs: 58.0, ns: 6, gx: 3, gz: 2, pw: 2.6, band: 1,
      gwall: { shop: ['z+', 'x+'] },
      pal: { col: 0x9E8F7A, colD: 0x7E715F, colT: 0xC9BBA2, body: 0xD8C9B0, lite: 0xE8DCC8, band: 0x3A4048, glass: 0x3A4048, roof: 0x8C7E68 }, bg0: 531 }
  ],
  charges: { tnt: 32 }, tntStart: 32,
  tip: '', dud: 'Not yet. Pile them up!',
  ftip: 'Save TNT for both towers.',
  sol: U48w1, solW: [U48w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], wrong: ['A', 'B'], other: true, occInfo: 'L48: A x+ pier and B z+ / x+ piers show; A x- is the steel frame (by design)' }
};
// U-236 L49 Spiral Row (spec unity/levels-gd/U49, §0 default (a) "pinwheel": 5 buildings; REST after the L48 hard, closes the L40-L49
// batch; no lesson, no blue building, no drums, nothing new). A 60 m limestone lantern tower T (g7uPilotis P.band + P.pal + P.lant: 7 x 7
// m on 2 x 2 columns pw 2.0, walled ground storey x+ / z+, a 9 m verdigris lantern crown, decor) at the centre and two arms of terraced
// houses (g7uBrickHouse P.flat, weak-tip) climbing toward its back: W1 16 m -> W2 28 m on z = 0 (fall +x into T's x- face), S1 22 m ->
// S2 36 m on x = 0 (fall +z into T's z- face). One TNT at each arm's outer house, 3 + 3 on T's x+ column pair (one corner column, 3 or 4 TNT, does
// not drop T: web 7 %); T falls +x onto the open square. W:x+ [0] = the z+ corner; S:z+ [0] = the x+ corner. PREP 225: web only.
const U49h = (id, x, z, hx, hz, ns, fh, tw, awn, bg, extra) => Object.assign({ id: id, kind: 'g7uBrickHouse', x: x, z: z, hx: hx, hz: hz,
  fh: fh, ns: ns, flat: 1, gn: 3, brittle: 0, bg: bg, tw: tw, pc: 0xF2EDE2, awn: awn }, extra || {});
const U49w1 = [['tnt', 'W1:x+', 0, 0], ['tnt', 'S1:z+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0],
  ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1], ['tnt', 'T:x+', 0, 1]];
const U49w2 = [['tnt', 'W2:x+', 0, 0], ['tnt', 'S2:z+', 0, 0], ['tnt', 'W1:x+', 0, 0], ['tnt', 'S1:z+', 0, 0]];   // mop-up (skipped when gone)
const U49 = {
  name: 'Spiral Row', bp: 'U49', slot: 49, tier: 'R', f: 9, kind: 'scene', hero: 'T,W1,W2,S1,S2', heroId: 'U-U49', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 3, shoveAll: 1, pierTnt: 3 }, W2: { preset: 'weak-tip', shove: 2.5, pierTnt: 1 },
    S2: { preset: 'weak-tip', shove: 2.5, pierTnt: 1 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1 } },
  sf: [],
  pattern: 'ground, concrete and stone, rest: four terraced houses climbing round a 60 m limestone tower with a green lantern top, two arms each lower outside and taller inside, all facing the tower; tip the smallest house of each arm and blast the tower corner, the arms fall house onto house into its back',
  parts: [
    { id: 'T', kind: 'g7uPilotis', x: 0.0, z: 0.0, hx: 3.5, hz: 3.5, gh: 9.0, hs: 51.0, ns: 6, gx: 2, gz: 2, pw: 2.0, band: 1, lant: 0x499488,
      gwall: { shop: ['x+', 'z+'] },
      pal: { col: 0xD9D2C3, colD: 0xA79F8F, colT: 0xE6E0D3, body: 0xF2EDE2, lite: 0xFAF7F0, band: 0x4A5A60, glass: 0x4A5A60, roof: 0xBDB5A5 }, bg0: 551 },
    U49h('W2', -8.0, 0.0, 2.0, 2.2, 6, 4.67, 0xE3B463, 0xC0504D, 557, { awnX: 1 }),
    U49h('W1', -14.5, 0.0, 2.0, 2.2, 4, 4.0, 0xCE7E5E, 0xF5B83D, 556, { awnX: 1 }),
    U49h('S2', 0.0, -8.0, 2.2, 2.0, 8, 4.5, 0xEAD8B7, 0x499488, 559),
    U49h('S1', 0.0, -14.5, 2.2, 2.0, 5, 4.4, 0xE8C890, 0xC0504D, 558)
  ],
  charges: { tnt: 26 }, tntStart: 26,
  tip: '', dud: 'Let them knock each other!',
  ftip: 'Start from the smallest house.',
  sol: U49w1, solW: [U49w1, U49w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['W1', 'S1', 'T'], other: true, occInfo: 'L49 rest: inner-house piers along an arm sit behind the next house at 45 deg (the solution corner piers show)' }
};
module.exports = { 1: U1, 2: U2, 3: U3, 4: U4, 5: U5, 6: U6, 7: U7, 8: U8, 9: U9, 10: U10, 11: U11, 12: U12, 13: U13, 14: require('./levels-v2.js').U14v3, 15: U15, 16: U16, 17: U17, 18: U18, 19: U19, 20: U20, 21: U21, 22: U22, 23: U23, 24: U24, 25: U25, 26: U26, 27: U27, 28: U28, 29: U29, 30: U30, 37: U37, 38: U38, 39: U39, 40: U40, 41: U41, 42: U42, 43: U43, 44: U44, 45: U45, 46: U46, 47: U47, 48: U48, 49: U49 };
require('./levels-v2.js').VARIANTS.L14v1 = { 14: U14 };
// U-350 (a) L15 trials (PREP 02/01 06:xx; QUEUE: at most 3 variants, each measured on Unity's BotBench, the old one kept past 3).
// Slot 15 = A above (the station's z+ pier row clad in stone, hp x 3). Export the others with VARIANT=<name> + EXPORT_OUT to a side
// dir, never over L15.json unless it is the one chosen:
//   L15o: the way back, U15 before U-350 (no stone row: the L15.json of cg-good-20270102-043758).
//   L15b: A + the school 2 m further forward (z 8 -> 10: 8.2 m from the station's z+ face, was 6.2): for OOPS left by debris rolling
//         off a right-way fall (U-259 gioi #6: keep 6 %, 22/12 runs 5.6 %).
//   L15c: A + T shove 2.5 -> 6 + shoveAll (the L17 recipe, Unity-only push: the tower's top goes with its shaft): for OOPS left by
//         the tower twisting onto the school as it falls +x (22/12 gioi #1 "tháp vặn đổ đè trường xanh").
const U15o = Object.assign({}, U15, { parts: U15.parts.map(p => p.id === 'T' ? Object.assign({}, p, { hard: undefined }) : p) });
require('./levels-v2.js').VARIANTS.L15o = { 15: U15o };
require('./levels-v2.js').VARIANTS.L15b = { 15: Object.assign({}, U15, { keeps: U15.keeps.map(k => Object.assign({}, k, { z: 10 })) }) };
require('./levels-v2.js').VARIANTS.L15c = { 15: Object.assign({}, U15, { base: Object.assign({}, U15.base, { T: Object.assign({}, U15.base.T, { shove: 6, shoveAll: 1 }) }) }) };
// U-260 L38 trials (PREP 283-284, 31/12). Export with VARIANT=<name> + EXPORT_OUT to a side dir, NEVER over L38.json (slot 38 = v3 above).
//   L38p2: T's x+ side on TWO fat concrete piers (g7uBraced P.pz 3.4: z -3.4 / +3.4, 6.8 m apart, a pile x4 each) instead of one in the
//          middle; one pier gone, T stands on the steel frame + the other pier; both gone, it falls +x onto H. Plan 4+4 T + 3+3 K = 14/26.
//   L38k4: L38p2 + K on visibly fatter piers (pw 1.2 -> 1.5), 4 TNT each (pierTnt 3 -> 4). Plan 4+4 + 4+4 = 16/26.
//   L38hk: L38k4 + H moved off T's fall band (z 7.5 -> -2.5: T lands on open ground), so H needs its own TNT (H piers pw 1.2 -> 1.4, 3 TNT each: fatter = visibly harder). Plan 4+4 + 3+3 H + 4+4 K = 22/26.
const U38v = (o, w1) => Object.assign({}, U38, o, { sol: w1, solW: [w1] });
const U38tn = (bid, n, i) => Array.from({ length: n }, () => ['tnt', bid + ':x+', 0, i]);
const U38p2w1 = [].concat(U38tn('T', 4, 0), U38tn('T', 4, 1), U38tn('K', 3, 0), U38tn('K', 3, 1));
const U38p2parts = U38.parts.map(p => p.id === 'T' ? Object.assign({}, p, { pz: 3.4 }) : p);
const U38k4base = Object.assign({}, U38.base, { K: Object.assign({}, U38.base.K, { pierTnt: 4 }) });
const U38k4parts = U38p2parts.map(p => p.id === 'K' ? Object.assign({}, p, { pw: 1.5 }) : p);
const U38k4w1 = [].concat(U38tn('T', 4, 0), U38tn('T', 4, 1), U38tn('K', 4, 0), U38tn('K', 4, 1));
const U38hkbase = Object.assign({}, U38k4base, { H: Object.assign({}, U38.base.H, { pierTnt: 3 }) });
const U38hkw1 = [].concat(U38tn('T', 4, 0), U38tn('T', 4, 1), U38tn('H', 3, 0), U38tn('H', 3, 1), U38tn('K', 4, 0), U38tn('K', 4, 1));
require('./levels-v2.js').VARIANTS.L38p2 = { 38: U38v({ parts: U38p2parts }, U38p2w1) };
require('./levels-v2.js').VARIANTS.L38k4 = { 38: U38v({ base: U38k4base, parts: U38k4parts }, U38k4w1) };
require('./levels-v2.js').VARIANTS.L38hk = { 38: U38v({ base: U38hkbase, parts: U38k4parts.map(p => p.id === 'H' ? Object.assign({}, p, { z: -2.5, pw: 1.4 }) : p) }, U38hkw1) };
//   L38h1: like L38hk but T keeps its ONE middle pier (v3, easy to find: no far loss with T standing); the work is in H + K.
//          Plan 4 T + 3+3 H + 4+4 K = 18/26.
const U38h1w1 = [].concat(U38tn('T', 4, 0), U38tn('H', 3, 0), U38tn('H', 3, 1), U38tn('K', 4, 0), U38tn('K', 4, 1));
require('./levels-v2.js').VARIANTS.L38h1 = { 38: U38v({ base: U38hkbase, parts: U38.parts.map(p => p.id === 'H' ? Object.assign({}, p, { z: -2.5, pw: 1.4 }) : p.id === 'K' ? Object.assign({}, p, { pw: 1.5 }) : p) }, U38h1w1) };
//   L38s (PREP 286, after the Unity build 14:2x: h1 / h2 lost FAR with T standing and won ~100 % as soon as T fell, gioi 11 TNT on T alone
//        -> 91 %: on Unity T's fall drags H (h1 H z -2.5 sat 1 m off T's fall band z 2.5..12.5) and part of K). One lever: geometry.
//        T as v3 (one x+ pier x4, falls +x along z 2.5..12.5). H and K both on -z, 7.5 m off T's band, and each falls onto open
//        ground on its own: H (-6, -9) tips -z (its z- columns, x3 each), K (7, -8) tips +x (its x+ columns, x4 each). H x -10..-2 and
//        K x 3.5..10.5 leave 5.5 m between them. TNT as h1: plan 4 + 3+3 + 4+4 = 18/26.
const U38ts = (bid, side, n, i) => Array.from({ length: n }, () => ['tnt', bid + ':' + side, 0, i]);
const U38sw1 = [].concat(U38ts('T', 'x+', 4, 0), U38ts('H', 'z-', 3, 0), U38ts('H', 'z-', 3, 1), U38ts('K', 'x+', 4, 0), U38ts('K', 'x+', 4, 1));
const U38sparts = U38.parts.map(p => p.id === 'H' ? Object.assign({}, p, { x: -6.0, z: -9.0, pw: 1.4 }) : p.id === 'K' ? Object.assign({}, p, { x: 7.0, z: -8.0, pw: 1.5 }) : p);
require('./levels-v2.js').VARIANTS.L38s = { 38: U38v({ base: U38hkbase, parts: U38sparts }, U38sw1) };
//        Web (PREP 287): stand 0 (drift 0.007), far 18.3 / farT 17.3, plan 99.4; T x4 alone 63.4 (H 17/17, K 21/21 untouched), x3 0;
//        T+H 72.6, T+K 74.8, H alone 9.3, K alone 8.0, H 2+2 0, K 3+3 0. Blind web moi 0/4 (0 %), thuong 4/4 (26), gioi 0/4 (72.9).
//        NB the Unity 14:2x rows also say thuong's wave 1 (11 TNT) already brings H AND K down (17 % = their mass share, T standing):
//        on Unity H/K are softer than their pierTnt, so if L38s still wins 22/26 there, measure L38s3 next.
//   (L38s3 tried in PREP 287 and dropped: H gx 3 / K gz 3, pierTnt 3: on the web H and K still tip with 2 of 3 face columns gone
//        (H 3+3 9.6, K 3+3 8.2 = the full face's numbers), gioi got easier (4/4 on 22). A third column is not a lever.)
//   L38h2 (build 31/12 14:3x): L38h1 + H piers 4 TNT (3 -> 4), K piers 5 TNT (4 -> 5): T stays easy, H/K need a pile each. Plan 4 + 4+4 + 5+5 = 22/26.
const U38h2base = Object.assign({}, U38hkbase, { H: Object.assign({}, U38hkbase.H, { pierTnt: 4 }), K: Object.assign({}, U38hkbase.K, { pierTnt: 5 }) });
const U38h2w1 = [].concat(U38tn('T', 4, 0), U38tn('H', 4, 0), U38tn('H', 4, 1), U38tn('K', 5, 0), U38tn('K', 5, 1));
require('./levels-v2.js').VARIANTS.L38h2 = { 38: U38v({ base: U38h2base, parts: U38.parts.map(p => p.id === 'H' ? Object.assign({}, p, { z: -2.5, pw: 1.4 }) : p.id === 'K' ? Object.assign({}, p, { pw: 1.5 }) : p) }, U38h2w1) };
//   L38s2 (build 31/12 15:1x): L38s geometry + h2 pile sizes (H piers 4, K piers 5). Plan 4 + 4+4 + 5+5 = 22/26. Unity numbers in notes-claude.md.
const U38s2w1 = [].concat(U38ts('T', 'x+', 4, 0), U38ts('H', 'z-', 4, 0), U38ts('H', 'z-', 4, 1), U38ts('K', 'x+', 5, 0), U38ts('K', 'x+', 5, 1));
require('./levels-v2.js').VARIANTS.L38s2 = { 38: U38v({ base: U38h2base, parts: U38sparts }, U38s2w1) };
// ---- U-264 L45g (PREP 288, web only; L45 is out of the game since build 30/12 23h, no L45.json): spec unity/levels-gd/U264 §4.
//   G 2 x 2 columns (gx 3 -> 2, pw 2.0 -> 2.4, pierTnt 3): the lesson pair is the whole z+ row, so the deck falls straight (+z, over A)
//   and does not spin (the L45b OOPS root: an uneven z+ pair turned the deck 14-36 deg and pushed the far x+ column into K). K moves out
//   past G's x+ end (web x 11, z -2: still in the +x fall band of the trap, no longer level with the far column row). A glass lobby
//   P.gcov round all four faces (g 3.0, 10 m = gh, glass roof): wave 1 opens the glass (1 TNT on the z+ pane in front of each z+
//   column), wave 2 piles 3 + 3 on the two z+ columns, wave 3 mops up B. B moves 0.5 m +x / +z (its base clear of G's wider base), then
//   the whole scene moves (+1, +3) so the glass corner and B stay inside 17.7 m of the origin (check.js farT): G (-3, -3), A (-3.5, 8.5),
//   B (-12.5, 7.5), K (12, 1).
//   G:z+ floor 99 = the z+ glass panes, x ascending (12 panes of 1.75 m from x -10.5): [2] / [9] stand in front of the columns at -6.3 / +6.3.
const U45gw0 = [['tnt', 'G:z+', 99, 2], ['tnt', 'G:z+', 99, 9]];
const U45gw1 = [0, 0, 0, 1, 1, 1].map(i => ['tnt', 'G:z+', 0, i]);
const U45gmv = p => Object.assign({}, p, { x: p.x + 1, z: p.z + 3 });
const U45gparts = U45.parts.map(p => p.id === 'G' ? Object.assign({}, p, { gx: 2, pw: 2.4, gcov: { g: 3.0 } }) : p.id === 'B' ? Object.assign({}, p, { x: -13.5, z: 4.5 }) : p).map(U45gmv);
const U45g = Object.assign({}, U45, {
  pattern: 'ground, concrete and glass, hard, glass lobby + blue building: a 64 m silver glass office tower on four thick concrete columns inside a clear glass lobby, a small blue clinic past its right end, a low office row in front and a corner block; break the glass, then both front columns together and it lies down over the offices, clear of the clinic',
  parts: U45gparts, keeps: [Object.assign({}, U45.keeps[0], { x: 12.0, z: 1.0 })],
  sol: U45gw0.concat(U45gw1, U45w2), solW: [U45gw0, U45gw1, U45w2],
  u42: { legs: ['G'], wrong: ['G'], other: true, multi: { w1min: 0, w1max: 20 }, occInfo: 'L45g: the z+ columns behind the glass lobby (by design: break the glass first)' }
});
require('./levels-v2.js').VARIANTS.L45g = { 45: U45g };
// ---- U-264 L43g (PREP 288, web only; L43.json and slot 43 unchanged): the glass TEACH, spec unity/levels-gd/U264 §3 (Lead picks L43 or
//   L44, §6). T1 gets a glass lobby on its z+ face only (g 4.0: glass -> drum edge 4.2 m > the 3.7 m a TNT lights a drum, so a TNT on the
//   glass neither lights the z+ drums nor hurts a column; h = gh 8 m, not the spec's 6: a 6 m roof leaves the top 1-2 m of the z+ columns
//   open to a tap from the front). The x+ faces (the drum rows) stay as they are: the old sample (4 TNT by the x+ drums) still wins.
//   T1:z+ floor 99 = its glass panes, x ascending (6 panes of 1.67 m over the 10 m face).
const U43g = Object.assign({}, U43, {
  parts: U43.parts.map(p => p.id === 'T1' ? Object.assign({}, p, { gcov: { g: 4.0, faces: ['z+'] } }) : p),
  u42: Object.assign({}, U43.u42, { occInfo: U43.u42.occInfo + '; L43g: T1 z+ behind its glass lobby (by design)' })
});
require('./levels-v2.js').VARIANTS.L43g = { 43: U43g };
// PREP 290 (31/12, web only; slot 45 stays U45g): the three Lead options of the Unity build 17:3x (G 61 m collapses in place on Unity,
//   its debris lands on K: sample 1/10 WIN, 9/10 OOPS; K +3 / +6 m only 2-3/10). Measured on the web here, Unity numbers in the build turn.
//   L45ga = option (a): G shaft 61 -> 30 m (ns 7 -> 4; ~43 m with the 10 m lobby + crown), K out to (14, 1) (far corner 18.3 < pad 19.5).
//   L45gc = option (c): no blue building (K, keeps, keepMax gone): the glass is the lesson, no OOPS possible.
//   Option (b) (K behind G, -z) does not fit: G's base reaches z -11.2, K 6 m behind it would stand at z ~-21 (corner ~24.6 m > pad 19.5).
const U45ga = Object.assign({}, U45g, {
  parts: U45gparts.map(p => p.id === 'G' ? Object.assign({}, p, { hs: 30.0, ns: 4 }) : p),
  keeps: [Object.assign({}, U45g.keeps[0], { x: 14.0, z: 1.0 })]
});
require('./levels-v2.js').VARIANTS.L45ga = { 45: U45ga };
const U45gc = Object.assign({}, U45g, {
  ftip: 'Glass first.',
  pattern: 'ground, concrete and glass, hard, glass lobby: a 64 m silver glass office tower on four thick concrete columns inside a clear glass lobby, a low office row in front and a corner block; break the glass, then both front columns together and it lies down over the offices'
});
delete U45gc.keeps; delete U45gc.keep; delete U45gc.keepMax;
require('./levels-v2.js').VARIANTS.L45gc = { 45: U45gc };
// ---- U-264 L45r (PREP 298, 31/12, Lead 20:5x after FAIL test-20261231-2025: blind 4 WIN / 3 LOSE in 7). Self-contained on purpose:
//   the build turn 21:2x reverted c4c6a0ac / 5f59dedc on ws-unity (U45n below is gone there), so this block only needs U45gc.
//   From L45gc as Khai approved 19:2x: NORMAL, no blue building, 20 TNT (no more bombs). Two changes, nothing else:
//   1. B (corner brick block, outside G's fall band) one storey lower and a little shorter: ns 4 -> 3, fh 5.5 -> 5.2 (22 -> 15.6 m, -29 %
//      height and mass). The losses at 82.0 / 83.7 % were G + A down, B (6.0 % of the mass) standing: the height term (0.4 x standing /
//      tallest = 22 / 61) cost 14.4 points. Now G + A down with B standing = 0.6 x 0.957 + 0.4 x (1 - 15.6 / 61) ~= 87 % (>= 86).
//   2. Fewer, wider glass panes (pane 1.8 -> 3.6 m, all four faces, 74 -> ~40 pieces): a TNT breaks every pane whose nearest point is
//      within ~3.7 m (260 x 2.2 x (1 - d / 3.8)^1.1 >= hp 14), i.e. its own pane and both neighbours = ~10.8 m of wall (was ~8.8 m). The
//      x+ face (the right of the opening view, 14.6 m) is 4 panes: one TNT on an inner pane shows both x+ columns, two anywhere open it
//      all; the z+ face (21 m) is 6 panes, two TNT open it. Glass still in front of every column (the lesson 'Glass first.' stays), but
//      3-4 TNT always leave the columns in plain sight (blind gioi-1 spent 3 on the right glass and its next 7 TNT found no column).
//   Plan unchanged: 1 + 1 on the z+ glass in front of the columns, 3 + 3 on the two z+ columns, B mop-up (now skipped most of the time).
const U45rparts = U45gc.parts.map(p => p.id === 'B' ? Object.assign({}, p, { ns: 3, fh: 5.2 })
  : p.id === 'G' ? Object.assign({}, p, { gcov: Object.assign({}, p.gcov, { pane: 3.6 }) }) : p);
const U45rw0 = [['tnt', 'G:z+', 99, 1], ['tnt', 'G:z+', 99, 4]];   // 6 z+ panes of 3.5 m from x -10.5: [1] / [4] in front of the columns
const U45r = Object.assign({}, U45gc, {
  tier: 'N', charges: { tnt: 20 }, tntStart: 20, parts: U45rparts,
  sol: U45rw0.concat(U45gw1, U45w2), solW: [U45rw0, U45gw1, U45w2],
  pattern: 'ground, concrete and glass, normal, glass lobby: a 64 m silver glass office tower on four thick concrete columns inside a clear glass lobby, a low office row in front and a small corner block; break the glass, then both front columns together and it lies down over the offices'
});
require('./levels-v2.js').VARIANTS.L45r = { 45: U45r };
// PREP 289 (31/12): slot 45 = L45g (web gates of spec U264 §4 met: check.js 45 fails [], rest 0 links lost, sol 2 + 6 = 90.2 % 0 OOPS,
//   3 + 3 and 6 + 6 on the glass in one wave = G stands 5 %, x+ trap = OOPS). Still no L45.json: the build turn exports and measures on Unity.
// U-264 build turn (31/12, after PREP 298): slot 45 = L45r (B ns 3 / fh 5.2, glass pane 3.6 m; Lead 20:5x direction). Exported to L45.json.
module.exports[45] = U45r;
// ---- U-236 L47k (PREP 303, 01/01, trial; slot 47 stays U47 until the Lead picks): Lead 31/12 22:4x "at least one of L46-L48 has a blue
//   building", and L46 (rest) / L47 / L48 (exports at /tmp/u236-4x) have none. L47 = the L26 pattern (a tower that must fall +x on a row,
//   a blue building in its empty z+ yard): the z+ trap (a) turns from a near miss (~84 %) into an OOPS; plan / D row / stock unchanged.
// FAIL test-20270101-0232 (L47k build 0a2b1668, blind 0/3, 3 OOPS): (b) x2 the x+ ground face is one glass shop front over a 5.0 m
//   empty bay between the two x+ columns (z +-3.5, pw 2); a real tap on the glass near z 0 goes to the nearest column's half panel but
//   sits 2.1 m off that column's box, so even x3 there (dmg 780 x (1 - 2.1/5.51)^1.1 = 459 < hp 640) leaves it standing: one x+
//   column lost, no pair, T sinks in place and its mass pushes onto the school. (a) x1 at q3 the z+ ground face (school side) wore the
//   same glass as the x+ face and was taken for "under the heavy top".
//   PREP 307 fix (structure, same stock 26, same pierTnt 3, nothing hidden): T on 2 x 3 columns (gz 3, as L27's X: a middle column per
//   x face at z 0, bays 1.5 m) -> any tap on the x+ glass is <= 0.75 m off a column box (x3 there: 780 x 0.851 = 664 >= 640); reach
//   1.5 -> 2.1 (gap is now 3.5 m, the z spacing: 2.1 x 3.5 = 7.35 >= 7.0, so the two x+ corners still pair, as the two-corner plan did);
//   glass shop front on x+ only (the z+ face is a plain concrete wall: the heavy side is the one glass face). The sample plan takes the
//   two x+ corners ([0] z+, [2] z-; [1] is now the middle column). Build 01/01 numbers kept: shove 8 + shoveAll, school z 16, pad r 22.
const U47kw1 = [['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 0], ['tnt', 'T:x+', 0, 2], ['tnt', 'T:x+', 0, 2], ['tnt', 'T:x+', 0, 2]];
const U47k = Object.assign({}, U47, {
  keepMax: 0.05,
  base: { T: { preset: 'stiff-tip', reach: 2.1, shove: 8, shoveAll: 1, pierTnt: 3 }, '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 2 } },
  parts: U47.parts.map(p => p.id === 'T' ? Object.assign({}, p, { gz: 3, gwall: { shop: ['x+'] } }) : p),
  keeps: [{ kind: 'keep6', x: -12.0, z: 16.0, floors: 3, cx: 3, cz: 2, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  pad: { dx: -0.5, dz: 2.0, r: 22 },   // (build 01/01: school z 11 -> 16, pad dz 1.5 -> 2, r 20 -> 22); targets (farT) unchanged
  sol: U47kw1.concat(U47w2), solW: [U47kw1, U47w2],
  u42: Object.assign({}, U47.u42, { occInfo: 'L47k: the x- columns of T hide behind its own shaft, a z+ column behind the school (by design: the wrong face; the lesson x+ row shows)' }),
  pattern: 'ground, concrete and stone, normal, blue building: a slim 64 m ivory tower with a heavy bronze top jutting out one side, three sandstone show houses in a slanting row on that side, a small blue school in the empty yard on its front; blast the legs under the heavy side and it sweeps the row, never onto the school'
});
require('./levels-v2.js').VARIANTS.L47k = { 47: U47k };
// PREP 303 web (game.html 30/12): check.js 47 exit 0, fails [], 188 / 381, drift 0.012, plan 96.1 (wave 1), far 19.2 / farT 17.5 (pad r 20),
//   occ45 web 3/4 (T:2 = the x- z+ column behind the school: the wrong face) / unity-old 4/4; spread 20 avg 92.2 min 85.4, 20/20 win,
//   0 school hits (U47 same tool: 93.5 / 85.9); z+ 3 + 3 = OOPS 68.5 % (school 78 %); x- 3 + 3 = 69.8 % no OOPS (as U47).
//   Slot 47 = L47k; the way back (no blue building) is VARIANT=L47n.
require('./levels-v2.js').VARIANTS.L47n = { 47: U47 };
// ---- U-236 L47p (build 01/01 03:1x, Lead 01/01 02:5x "if it still fails: no blue building in L47, the original L47, the blue
//   building goes to L48"). Unity, L47k after PREP 307 (Game.Tap, q0): the x+ tap grid is fixed (24/24 points on a real column,
//   <= 0.23 m off its box) but the school still takes hits: bench plan 3/3 OOPS (school 61-86 %), corner + middle x3 OOPS (14 %),
//   z+ 3 + 3 OOPS (by design) -> 5 OOPS / 13, over the Lead's 1 / 6. L47p = U47 (no school, U47 pad) + the PREP 307 tower fix
//   (2 x 3 columns gz 3, reach 2.1, glass on x+ only) + the build 01/01 tip (shove 8 + shoveAll). Same 26 TNT, pierTnt 3, plan.
const U47p = Object.assign({}, U47, { base: U47k.base, parts: U47k.parts, sol: U47k.sol, solW: U47k.solW });
require('./levels-v2.js').VARIANTS.L47p = { 47: U47p };
module.exports[47] = U47p;
// ---- U-236 L48k (PREP 309/310, Lead 01/01 03:43 "blue building in L48 only if it stands outside the throw range, otherwise drop it").
//   A blue hospital (keep6, 6 x 3.4 m, 3 floors) in the BACK corner (+x +z, top of the screen), in the empty wedge between the two
//   right falls. Web probe (/tmp/p48k/probe48k.js + probe48k2.js, 14 plans): right plan A +x debris z <= -3.3, B +z debris x <= -2.3
//   -> >= 15 m clear of the hospital (x 13 .. 19, z 12.3 .. 15.7); NO tested plan reaches it (B z+ x- pair: x <= 13.9 / B x+ pair
//   and corner z+ [2] + x+ [1]: z <= 4.2 / B z- and x-, A steel: other side), keep 0 % in all 14. It is a safe keep, not a trap.
//   Same 32 TNT, same towers, same plan; keepMax 0.05 as L47k; pad (3, 3) r 22 so the hospital stays in frame.
const U48k = Object.assign({}, U48, {
  keepMax: 0.05,
  keeps: [{ kind: 'keep6', x: 16.0, z: 14.0, floors: 3, cx: 3, cz: 2, name: 'the hospital', role: 'hospital', type: 'hospital', fixType: 'hospital' }],
  keep: { name: 'the hospital', sides: [], type: 'hospital', role: 'hospital', full: 1 },
  pad: { dx: 3.0, dz: 3.0, r: 22 },
  u42: Object.assign({}, U48.u42, { occInfo: 'L48k: A x+ pier and B z+ / x+ piers show; A x- is the steel frame (by design); the hospital sits in the back +x +z corner, between both right falls, out of every tested fall' }),
  pattern: 'ground, concrete + steel, hard, two clusters, blue building: a 62 m smoked-glass tower braced with steel stands on a steel frame and one thick concrete pier; across the square a 58 m sand concrete exchange stands on six thick piers; a small blue hospital in the back corner; pile TNT on the one pier and on two neighbour piers so both towers fall away from the hospital, and save enough for both towers'
});
require('./levels-v2.js').VARIANTS.L48k = { 48: U48k };
require('./levels-v2.js').VARIANTS.L48n = { 48: U48 };
// ---- U-236 L48 build 01/01 05:0x: L48k FAILS the Lead's rule on Unity -> L48n (no blue building) went in (8c789284).
//   Unity (Game.Tap, q0, 1080x1920): the hospital opens at the FRONT (bottom of the screen, viewport y 0.19-0.29), not the back.
//   Right plan 10/10 + 5/5 WIN, 0 OOPS (one tap run 1/31 hospital piece, k 3.2 %). But the B x+ pair (spec §4: also a right face)
//   OOPS 2/8 (B core fragment 10.5 t, the rest pass 0.2-4 m away) and A steel x14 OOPS 4/9 (an A core fragment at 19-27 m/s crosses
//   17 m sideways). Not outside the throw range -> drop it ("otherwise drop it"). L48k stays as a variant.
// ---- U-236 L48h (PREP 313, after FAIL test-20270101-0530: L48n blind 6/6 WIN, Hard wants 3-5/10). Harder by STRUCTURE, same 32 TNT,
//   same towers / places / falls: the piers are visibly fatter and each takes a full pile.
//   Why L48n was easy on Unity (Sim.Blast U-203 stack: dmg x N, radius x N^0.34, TNT 0.18 m off the face): a pier of T TNT has
//   hp = per x (T - 0.4); a stack of N at the face deals ~0.97 N per. L48n T 4: x4 breaks it, x3 leaves 20 % hp and the x3 shove
//   (push x 2.54 on a 114 t pier) finishes it (A fell on x3 2/2 in the tester run); x5 at the dark lobby (decor of the transfer deck,
//   ~2 m from the pier) dealt ~94 % of the pier and A fell without a TNT on the pier (moi-2).
//   L48h: A pier pw 2.6 -> 3.2 (+51 % mass, the shove per TNT drops), ptnt 4 -> 5.8 (hp 5.4 per: x6 breaks it even 0.6 m off on the
//   head / foot decor, x5 leaves 10 %, x4 / lobby x5 leave >= 30 %); B piers pw 2.6 -> 3.0, pierTnt 4 -> 5.8 (same: x6 a pier, two
//   neighbours); B shove 7 -> 9 (web: the fatter piers held B's back half, B alone 27.6 %, plan 88.4; shove 9 -> 33.0 / 99.5).
//   Plan 6 + 6 + 6 = 18 / 32 (tester asked ~16-18). Steel ftnt 14 and the deck unchanged. L48h5 = B pierTnt 4.8 (x5 a pier, plan
//   16 / 32): the softer step if Unity blind falls under 3/10. L48h28 = B pw 2.8, shove 7 (web plan 100, B alone 33.0): the step if
//   m6phys 48:S:B SLIDEs / WRONGSIDEs with shove 9.
const U48hParts = U48.parts.map(p => Object.assign({}, p, p.id === 'A' ? { pw: 3.2, ptnt: 5.8 } : { pw: 3.0 }));
const U48hB = (pt, sh) => ({ A: 'none', B: Object.assign({}, U48.base.B, { pierTnt: pt, shove: sh }), '*': Object.assign({}, U48.base['*'], { pierTnt: pt, shove: sh }) });
const U48hw = (nb) => { const w = [], add = (s, i, n) => { for(let k = 0; k < n; k++) w.push(['tnt', s, 0, i]); };
  add('A:x+', 0, 6); add('B:z+', 2, nb); add('B:z+', 1, nb); return w; };
const U48h = Object.assign({}, U48, {
  base: U48hB(5.8, 9), parts: U48hParts, sol: U48hw(6), solW: [U48hw(6)],
  pattern: 'ground, concrete + steel, hard, two clusters: a 62 m smoked-glass tower braced with steel stands on a steel frame and one very fat concrete pier; across the square a 58 m sand concrete exchange stands on six fat piers; pile a full stack on the one pier and on two neighbour piers, and save enough for both towers',
  u42: Object.assign({}, U48.u42, { occInfo: 'L48h: A x+ pier (pw 3.2) and B z+ / x+ piers (pw 3.0) show; A x- is the steel frame (by design)' })
});
const U48h5 = Object.assign({}, U48h, { base: U48hB(4.8, 9), sol: U48hw(5), solW: [U48hw(5)] });
const U48h28 = Object.assign({}, U48h, { base: U48hB(5.8, 7), parts: U48.parts.map(p => Object.assign({}, p, p.id === 'A' ? { pw: 3.2, ptnt: 5.8 } : { pw: 2.8 })) });
//   L48h2 (build 01/01 06:2x, after the Unity numbers of L48h): taps of test-20270101-0530 now hold (A x3 / x4 / x5 stand 8/8, steel +
//   lobby x12 0 %, gioi-1 / gioi-2 0 %), but BotBench blind 11/12 WIN: gioi stacks x13 on A's x- steel frame (ftnt 14) from the back view
//   and A falls -x onto B (89-91 % in ONE wave); thuong A x5 + B x4 + x4 drops A (damage carries over waves, so chip piles add up) and
//   the plan needs only 16-18 of 32. L48h2: A on TWO fat concrete piers (P.pz 3.4, as L38 v4: one left, A stands on it + the steel
//   frame), each a full x6; steel ftnt 14 -> 30 (a steel frame that no pile can cut: hitting the steel / lobby leaves A standing).
//   Plan A 6 + 6, B 6 + 6 = 24 / 32: one wasted wave of ~12 leaves 20 < 24 (B alone ~71 % = a close loss).
//   Unity (BotBench blind 4 x 3, build 01/01 06:3x): pz 3.4 10/12 WIN; pz 1.9 (a twin pier, 0.6 m apart) 8/12 (moi 3/4, thuong 4/4,
//   gioi 1/4 at 79-82 % = close losses); one pier + ftnt 30 only 11/12. On Unity A still falls with ONE of the two piers gone (x6 either
//   pier, 4/4): the second pier adds no TNT; and damage carries over waves, so chip piles of 2-3 a wave over 12 waves (moi) still win.
//   Kept pz 1.9 (best measured) as L48 under Lead 01/01 06:0x "at most 2 more fixes, still off -> write the numbers and go to L49".
const U48h2w = (() => { const w = [], add = (s, i, n) => { for(let k = 0; k < n; k++) w.push(['tnt', s, 0, i]); };
  add('A:x+', 0, 6); add('A:x+', 1, 6); add('B:z+', 2, 6); add('B:z+', 1, 6); return w; })();
const U48h2 = Object.assign({}, U48h, {
  parts: U48hParts.map(p => p.id === 'A' ? Object.assign({}, p, { pz: 1.9, ftnt: 30 }) : p), sol: U48h2w, solW: [U48h2w],
  pattern: 'ground, concrete + steel, hard, two clusters: a 62 m smoked-glass tower braced with steel stands on a steel frame and two very fat concrete piers; across the square a 58 m sand concrete exchange stands on six fat piers; pile a full stack on both piers of the tower and on two neighbour piers of the exchange, and save enough for both towers',
  u42: Object.assign({}, U48.u42, { occInfo: 'L48h2: A x+ twin piers (pw 3.2, z -1.9 / +1.9) and B z+ / x+ piers (pw 3.0) show; A x- is the steel frame (by design)' })
});
//   L48j (PREP 315, Lead 01/01 07:0x "lượt sửa cuối", after FAIL test-20270101-0640: blind 10/10, A x4 / x5 / gioi-1 / gioi-2 / steel
//   x10 drop A with BOTH piers alive, bondBreaks1s moment 3 shear 1; moi-3 wins in wave 1 with 12 TNT on glass only). Root, from the
//   L48h2 JSON + Sim.Push: a stacked blast pushes a body by I0 x StackI(n) x f x its face area; the fat piers (3.2 x 7 m face = 22 m2)
//   take ~3x the push of the old ones, and A's foot bonds are the weakest in A by far (base-pier m 5.3e6, pier-deck m 1.06e7, deck-core
//   m 2.56e7 against steel-deck m 1.26e8 and core-core m 1.29e7 / 1.75e7), so the foot snaps while the piers stand (x3 holds, x4 snaps:
//   the margin was ~1.3x). L48j = L48h2 + jointK (build.js): A's foot bonds (floor 0, not the steel frame) t / s / m x 8, so x6 (1.4x
//   the x4 push) and a neighbour pile still hold and A falls only when its piers are dead (a dead member drops its bonds whatever the
//   capacity). The steel frame bonds are NOT scaled: they are the hinge A tips on when both piers are gone (tower weight x lever ~1e8
//   N m is already near steel-deck m 1.26e8); scaling them could leave A hanging on the frame. Same 32 TNT, plan 24 / 32, no C#.
//   The glass of B (Lead item 2): B's shop panes are decor riding on the piers (groundWall: "a blast on a wall still hits the column
//   behind it": Game.SeenAt takes a drawn pane as its pier), and with a 3.0 m gap any point of a pane is <= 1.5 m from BOTH neighbour
//   piers, so x3 (radius 5.5 m, ~550-700 of 1330 hp each) always hits both; a pier flanked by two glass cells gets ~1100-1400 = about a
//   full x6. No pane position keeps both piers out (inset / deck host / lobby: the same point; a pane on the base anchor would stay up
//   after B falls). Stronger foot bonds on B do NOT work: web plan 24 TNT with B x 8 = 34.3 % (B stands), B x 3 = 82.2 %, only B's
//   base-pier x 8 = 82.2 %: B's tip rule needs its far piers' bonds to give. So B is left as L48h2 (web plan with A x 8 = 99.2 / 99.5).
//   On Unity, moi-3 dropping B with 9 TNT over 3 cells is a real pair of dead piers only if memberFails1s shows them (9 on B vs 12 in the
//   plan): the wave-1 win came from A also falling on 3 TNT of upper glass, which the A foot fix is for.
//   Web (PREP 315): check.js 48 exit 0, stand drift 0.004, plan 99.5, far 18.5 / padR 19; JSON vs 830153b5: only the 8 A foot bonds
//   (base-pier x2, pier-deck x2, deck-core x4) t / s / m x 8, nothing else.
//   Variants: L48j = slot 48; L48jc (A every bond but the steel frame x 8: the step if x3 on A's upper glass now snaps a core-core bond);
//   L48j4 / L48j16 (A foot x 4 / x 16); L48jb* / L48jbf (B bonds too: web says B stands, kept only to show it).
const U48jK = (kA, kB) => [{ bid: 'A', floorMax: 0, k: kA, skip: ['steel'] }].concat(kB ? [{ bid: 'B', floorMax: 0, k: kB }] : []);
const U48jMk = (jk, tag) => Object.assign({}, U48h2, { jointK: jk,
  u42: Object.assign({}, U48h2.u42, { occInfo: tag + ': ' + U48h2.u42.occInfo.replace(/^L48h2: /, '') }) });
const U48j = U48jMk(U48jK(8, 0), 'L48j'), U48j4 = U48jMk(U48jK(4, 0), 'L48j4'), U48j16 = U48jMk(U48jK(16, 0), 'L48j16'),
  U48jc = U48jMk([{ bid: 'A', floorMax: 99, k: 8, skip: ['steel'] }], 'L48jc'),
  U48jb = U48jMk(U48jK(8, 8), 'L48jb'), U48jb83 = U48jMk(U48jK(8, 3), 'L48jb83'),
  U48jbf = U48jMk(U48jK(8, 0).concat([{ bid: 'B', floorMax: 0, k: 8, skip: ['a1mdC'] }]), 'L48jbf');
// U-236 L49 (build 01/01 09:3x): on Unity m6phys 48:S:T (L49 plays at position 48 while L48 is parked) went WRONGSIDE (lean10 -0.19)
//   1 of 2 and crumbled in place (OK(stood), maxTilt 5) 1 of 2: T's tip spin is w 0.14 rad/s (shove 3 x deck mass / mass x height),
//   too weak to beat the far piers' hold; L47 T (shove 8) and L45 G (shove 7) tip fine. L49s7 = T shove 7, nothing else.
const U49s7 = Object.assign({}, U49, { base: Object.assign({}, U49.base, { T: Object.assign({}, U49.base.T, { shove: 7 }) }) });
require('./levels-v2.js').VARIANTS.L49s7 = { 49: U49s7 };
require('./levels-v2.js').VARIANTS.L48h2 = { 48: U48h2 };
require('./levels-v2.js').VARIANTS.L48j = { 48: U48j };
require('./levels-v2.js').VARIANTS.L48j4 = { 48: U48j4 };
require('./levels-v2.js').VARIANTS.L48j16 = { 48: U48j16 };
require('./levels-v2.js').VARIANTS.L48jc = { 48: U48jc };
require('./levels-v2.js').VARIANTS.L48jb = { 48: U48jb };
require('./levels-v2.js').VARIANTS.L48jb83 = { 48: U48jb83 };
require('./levels-v2.js').VARIANTS.L48jbf = { 48: U48jbf };
require('./levels-v2.js').VARIANTS.L48h = { 48: U48h };
require('./levels-v2.js').VARIANTS.L48h5 = { 48: U48h5 };
require('./levels-v2.js').VARIANTS.L48h28 = { 48: U48h28 };
// Build 01/01 08:5x-09:2x (phiếu U48 §15): on Unity L48j still let x3 on A's first-floor core (the "upper glass") snap A's shaft
// (2/2); L48jc holds it and every A trap of test-20270101-0640 (2/2 each), A falls only with both piers dead. moi-3 still drops B
// (pier 43 gets x6 from two panes + the x3 on A's x- face reaches B 4 m away), blind bots 9/30 with far losses -> NOT in the game
// (no L48.json): slot 48 = the draft L48jc, waiting for the Lead.
module.exports[48] = U48jc;
module.exports[49] = U49s7;   // build 01/01 09:4x: m6phys 48:S:T OK(tipped) 3/3 on Unity (U49 shove 3: WRONGSIDE 1/2)
// U-350 (b) L24 trials (PREP 02/01 07:xx; same rules as L15: at most 3, Unity BotBench decides, the old one kept past 3). Slot 24 = A
// (U24: fat columns pierTnt 8, walled ones x3, foot bonds x4). Export the others with VARIANT=<name> + EXPORT_OUT to a side dir:
//   L24o: the way back, U24 before U-350 (the L24.json of cg-good-20270102-043758).
//   L24b: A, back pair harder (pierTnt 8 -> 9.5, hp ~2240): for blind > 5/10 on A, or a wave-1 win with <= 8 TNT. Plan 8 + 8 = 16.
//   L24c: A, walled columns x3 -> x2 (hp ~3740): a front pair then breaks with ~3 stacks of 6 (18 TNT), so a player who never goes
//         round can still just win or lose close: for blind < 3/10 on A (the back pair unchanged, so still no cheap wave 1).
const U24v = o => Object.assign({}, U24, o);
require('./levels-v2.js').VARIANTS.L24o = { 24: U24o };
const U24bw1 = [].concat(Array.from({ length: 8 }, () => ['tnt', 'C:x-', 0, 1]), Array.from({ length: 8 }, () => ['tnt', 'C:x-', 0, 2]));
require('./levels-v2.js').VARIANTS.L24b = { 24: U24v({ base: Object.assign({}, U24.base, { C: Object.assign({}, U24.base.C, { pierTnt: 9.5 }) }), sol: U24bw1, solW: [U24bw1] }) };
require('./levels-v2.js').VARIANTS.L24c = { 24: U24v({ parts: U24.parts.map(p => p.id === 'C' ? Object.assign({}, p, { wallK: 2 }) : p) }) };
