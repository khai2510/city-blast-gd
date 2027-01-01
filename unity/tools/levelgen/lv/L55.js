// U-301 L55 Garden Flats (VERY EASY; played at position 59 since 01/01 noon, right before the super hard level 60). Nine low blocks of flats
// round a square garden court: one tall block on the far corner and four terraces of two blocks, one on each side, two of them stopping short
// so that the corner towards the opening view stays open and the player looks into the garden. A terrace has one party wall and falls as one.
// hold 0 on the terraces: with the preset's 2.5 a pair of houses can stay up on its back piers in Unity (seen on Lantern Street).
const STK = 32;
const P0 = 10.1, E = 6.75, R = 0xC9694A, M = 0xE0B983, S = 0xD98B66;
const te = (id, x, z, ax, yard, cols, o) => Object.assign({ id: id, kind: 'g7uGarden55', x: x, z: z, h: 2.25, hl: 5.6, n: 2, ax: ax, gh: 4.0, fh: 3.9, up: 3, yard: yard, cols: cols, door: yard[0] }, o);
const W1 = [['tnt', 'K:x+', 0, 0], ['tnt', 'N:z+', 0, 1], ['tnt', 'L:x+', 0, 1], ['tnt', 'E:x+', 0, 1], ['tnt', 'S:z+', 0, 1]];
module.exports = {
  name: 'Garden Flats', bp: 'U55', slot: 55, tier: 'R', f: 9, kind: 'scene', hero: 'K,N,L,E,S', heroId: 'U-U55', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { K: { preset: 'weak-tip', shove: 2, pierTnt: 1 }, '*': { preset: 'weak-tip', shove: 2, pierTnt: 1, hold: 0 } }, sf: [],
  pattern: 'ground, brick and glass, rest: nine low blocks of flats round a square garden court, a tall one on the far corner and four terraces of two, the near corner open',
  parts: [
    { id: 'K', kind: 'g7uGarden55', x: -P0, z: -P0, h: 2.25, n: 1, ax: 'x', gh: 4.0, fh: 3.9, up: 4, yard: ['x+', 'z+'], cols: [R], roofs: [1], door: 'x+', bg: 551, court: [15.2, 15.2, P0, P0] },
    te('N', 0, -P0, 'x', ['z+'], [M, S], { bg: 552, roofs: [0, 2] }), te('L', -P0, 0, 'z', ['x+'], [S, M], { bg: 553, roofs: [2, 0] }),
    te('E', P0, -E, 'z', ['x-'], [R, M], { bg: 554, roofs: [1, 0] }), te('S', -E, P0, 'x', ['z-'], [R, S], { bg: 555, roofs: [1, 2] })
  ],
  kits: ['K55-garden.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Every block has a weak foot!', ftip: 'Spread out. Each block falls easily.',
  sol: W1, solW: [W1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['K', 'N', 'L', 'E', 'S'], other: true, occInfo: 'L55 rest: terraces of the ring hide each other at some angles (turn the view)' }
};
