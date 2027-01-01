// L81 Lamp Square (U-301, NORMAL, after the L80 super hard): ten brick town houses stand round a square, open toward the camera; each has lit shop
// fronts and a glowing glass lantern on its roof. Two domino runs leave the back corner: A1 > A2 > A3 (+z) and its mirror B1 > B2 > B3 (+x),
// and each ends in a pair of houses built wall to wall (A4, B4). Spec unity/levels-gd/U81/1-GD-SPEC.md.
'use strict';
const col = [0xB4553D, 0xC98452, 0x9E4A3C, 0xD29B5E, 0xB4553D], awn = [0x3F7A5B, 0x9C3B3B, 0xC9872F, 0x3F7A5B, 0x9C3B3B];
const fh = [7.0, 6.4, 5.7, 5.5, 4.8];   // upper storey height: the tallest house at the back, the lowest beside the opening
const A = [[-12.5, -7.6], [-12.5, 0], [-12.5, 7.6], [-4.4, 12.5]];
const parts = [{ id: 'P', kind: 'g7uLampPlaza81', x: 0, z: 0, r: 8.4, n: 6 }];
['A', 'B'].forEach((s, m) => A.forEach((p, k) => { const house = j => ({ fh: fh[j], c: col[(j + m) % 5], awn: awn[(j + 2*m) % 5], seed: j + 2*m }), q = { id: s + (k + 1), x: m ? p[1] : p[0], z: m ? p[0] : p[1], hx: 2.2, hz: 2.2, ns: 3, bg: 8100 + 10*m + k };
  parts.push(k < 3 ? Object.assign(q, { kind: 'g7uLampHouse81' }, house(k)) : Object.assign(q, { kind: 'g7uLampPair81', ax: m ? 'z' : 'x', one: house(3), two: house(4) })); }));
const sol = [['tnt', 'A1:z+', 0, 1], ['tnt', 'B1:x+', 0, 0], ['tnt', 'A4:z+', 0, 1], ['tnt', 'B4:x+', 0, 1]];
module.exports = {
  name: 'Lamp Square', bp: 'U81', slot: 81, tier: 'N', f: 9, kind: 'scene', hero: parts.slice(1).map(p => p.id).join(','), heroId: 'U-U81', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K81-lamps.js'],
  base: { '*': { preset: 'weak-tip', shove: 2, pierTnt: 1 } }, sf: [],
  pattern: 'ground, brick and glass, normal: ten town houses with glowing roof lanterns stand round a square, open toward the camera; the tall back houses go over and the ring falls house by house on both sides',
  parts, charges: { tnt: 32 }, tntStart: 32,
  tip: '', dud: 'Push each house onto the next!', ftip: 'Start with the back houses.',
  sol, solW: [sol], pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L81 no lesson' }
};
