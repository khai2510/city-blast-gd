// L61 Morning Market (U-301, REST after the L60 boss): ten timber market houses packed in a 2 x 5 grid either side of a narrow market lane,
// a two-tier steep roof on each. The houses stand so close that one charge at a crossing takes the posts of the four houses round it.
'use strict';
const V = { gx: 0.6, gz: 1.8, pre: 'weak-tip', sh: 7, hx: 2, h0: 4.8, h1: 5, hh: 4.6, rh: 5.8, tall: [1,8], brick: [1,8], pad: 0.3, padB: 0.4, hold: null, snap: 3, fA: 'z-', fB: 'z+', tnt: 34, pt: 1 };
const N = 5, PX = 2*V.hx + V.gx, ZR = 2.3 + V.gz/2;
const tint = [
  { tw: 0xFBEFD2, tp: 0x9A6236, rf: 0xB5563C, rfD: 0x8F4230, awn: 0x4FA37A },
  { tw: 0xF6DFA6, tp: 0x9A6236, rf: 0xC4553B, rfD: 0x9E4430, awn: 0xF29A3C },
  { tw: 0xF2C9A4, tp: 0x8A5A34, rf: 0x6F8C62, rfD: 0x56704B, awn: 0xE0533D },
  { tw: 0xFBEFD2, tp: 0x9A6236, rf: 0xD0743F, rfD: 0xA9572C, awn: 0xF5B83D }];
const house = (n) => { const r = n < 5 ? 0 : 1, i = n % 5, t = V.tall.indexOf(n) >= 0, b = V.brick.indexOf(n) >= 0;
  return Object.assign({ id: 'AB'[r] + (i + 1), kind: 'g7uMarket61', x: +((i - (N - 1)/2)*PX).toFixed(2), z: +((r ? 1 : -1)*ZR).toFixed(2), hx: V.hx, hz: 2.3, front: r ? V.fB : V.fA, seed: n, bg: 6101 + n,
    h0: V.h0, h1: t ? V.hh : V.h1 - 0.3*((n*2 + r) % 3), ns: t ? 2 : 1, rh: V.rh - 0.3*((n + r) % 3), bell: t ? 1 : 0, chim: n % 2, snap: V.snap, pad: b ? V.padB : V.pad }, tint[(n + r) % 4], b ? { mat: 'brick', tw: 0xD9805C, tp: 0xF1E4CC, rf: 0x5F7F6A, rfD: 0x4A6654 } : {}); };
const w1 = [['tnt', 'A2:z+', 0, 0], ['tnt', 'A4:z+', 0, 0], ['tnt', 'B2:z-', 0, 1], ['tnt', 'B4:z-', 0, 1]];
module.exports = {
  name: 'Morning Market', bp: 'U61', slot: 61, tier: 'R', f: 9, kind: 'scene', hero: 'A1,A2,A3,A4,A5,B1,B2,B3,B4,B5', heroId: 'U-U61', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K61-market.js'],
  base: { '*': Object.assign({ preset: V.pre, shove: V.sh, pierTnt: V.pt }, V.hold != null ? { hold: V.hold } : {}) },
  sf: [],
  pattern: 'ground, wood and brick, rest: ten market houses with two-tier steep roofs packed in a 2 x 5 grid either side of a narrow market lane; one charge at a crossing takes the posts of the houses round it',
  parts: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9].map(house),
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Try the spot where houses meet!',
  ftip: 'Blast where the houses meet.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L61 rest' }
};
