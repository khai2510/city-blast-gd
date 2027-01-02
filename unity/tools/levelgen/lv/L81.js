// L81 Lamp Square (U-301, NORMAL, after the L80 super hard): ten brick town houses stand round a square, open toward the camera; each has lit shop
// fronts and a glowing glass lantern on its roof. Two rows leave the back corner: A1, A2, A3 (+z) and the mirror B1, B2, B3 (+x), and each ends
// in a pair of houses built wall to wall (A4, B4). The 1.4 m brick legs take one charge and lose to two on the same leg; the two corner
// houses A1, B1 stand on 1.6 m rough stone legs that take three, because a corner house that falls along its row takes most of the next two. Spec unity/levels-gd/U81.
'use strict';
const col = [0xB4553D, 0xC98452, 0x9E4A3C, 0xD29B5E, 0xB4553D], awn = [0x3F7A5B, 0x9C3B3B, 0xC9872F, 0x3F7A5B, 0x9C3B3B];
const fh = [7.0, 6.4, 5.7, 5.5, 4.8];   // upper storey height: the tallest house at the back, the lowest beside the opening
const A = [[-12.5, -7.6], [-12.5, 0], [-12.5, 7.6], [-4.4, 12.5]];
const E = (k, d) => +(process.env[k + '81'] || d), KB = E('KB', 2.3), KS = E('KS', 3.3), PS = E('PS', 1.6), NS = Math.ceil(KS - 0.4001);
const parts = [{ id: 'P', kind: 'g7uLampPlaza81', x: 0, z: 0, r: 8.4, n: 6 }];
['A', 'B'].forEach((s, m) => A.forEach((p, k) => { const house = j => ({ fh: fh[j], c: col[(j + m) % 5], awn: awn[(j + 2*m) % 5], seed: j + 2*m }), q = { id: s + (k + 1), x: m ? p[1] : p[0], z: m ? p[0] : p[1], hx: 2.2, hz: 2.2, ns: 3, pw: 1.4, bg: 8100 + 10*m + k };
  if(!k && KS) Object.assign(q, { stone: 1, pw: PS });   // the corner houses stand on stone
  parts.push(k < 3 ? Object.assign(q, { kind: 'g7uLampHouse81' }, house(k)) : Object.assign(q, { kind: 'g7uLampPair81', ax: m ? 'z' : 'x', one: house(3), two: house(4) })); }));
const two = (s, i) => Array.from({ length: KS && /^.1:/.test(s) ? NS : 2 }, () => ['tnt', s, 0, i]);
const w1 = [].concat(...['A1', 'A2', 'A3', 'A4'].map(h => two(h + ':z+', 1))), w2 = [].concat(...['B1', 'B2', 'B3'].map(h => two(h + ':x+', 0)), two('B4:x+', 1));   // one side of the square, then the other
module.exports = {
  name: 'Lamp Square', bp: 'U81', slot: 81, tier: 'N', f: 9, kind: 'scene', hero: parts.slice(1).map(p => p.id).join(','), heroId: 'U-U81', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K81-lamps.js'],
  base: Object.assign(KS ? { A1: { preset: 'weak-tip', shove: 2, pierTnt: KS }, B1: { preset: 'weak-tip', shove: 2, pierTnt: KS } } : {}, { '*': { preset: 'weak-tip', shove: 2, pierTnt: KB } }), sf: [],
  pattern: 'ground, brick and glass, normal: ten town houses with glowing roof lanterns stand round a square, open toward the camera; every house stands on four thick legs and goes over when one leg gives: two charges on brick, three on the stone legs of the two corner houses, so the ring comes down one side at a time',
  parts, charges: { tnt: 32 }, tntStart: 32,
  tip: '', dud: 'One bomb only cracks a leg!', ftip: 'Stack two bombs on one leg.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, multi: { w1min: 15, w1max: 84 }, occInfo: 'L81 no lesson' }
};
