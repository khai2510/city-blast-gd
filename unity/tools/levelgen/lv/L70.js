// L70 Crown Court (U-301, BOSS, lessons L4 + L5): a court tower with a solid crown on a slim belvedere stands at the back of an open court, a pair of court
// houses on each side of it, every house on one thick core at its back. Drop the crown on one pair, then lay the tower on the other. Whoever
// fells the whole tower first has one pair left and has to walk round and pile on two cores.
'use strict';
const V = { tnt: 26, pt: 2.6, co: 3, ct: 6, ck: 2.2, bc: 4, ci: 0.1, ht: 1, reach: 2.05, shove: 2.5, pre: 'stiff-tip', gh: 7.2, yb: 55, bh: 6, ch: 14, hc: 5.2, pw: 1.7, cw: 1.4, mono: 16, t: -5.5, hh: 3.1, hg: 6.4, cs: 2.7, kc: 4, hw: 1.2, kp: 2.6, nc: 2, hE: [20,22], hS: [22,17], a1: 5.2, b1: -7, a2: 12.2, b2: -4.2, dr: 1, hg1: 1, hns: 4, i2: 1, sk: 30 };
const st = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]), up = k => Math.ceil(k - 0.4);
// a house of the court: its core at the back (away from the court), lean columns towards the court, two fuel drums by the core
const house = (id, x, z, ew, n, hs, pal) => ({ id, kind: 'g7uCore64', x, z, hx: V.hh, hz: V.hh, gh: V.hg, hs, ns: V.hns, gx: V.hg1, gz: V.hg1, cs: V.cs, cw: V.hw, ck: V.kc, pk: V.kp, nc: V.nc, inset: 0.4, dir: ew ? 'z-' : 'x-', roof: 1,
  drums: V.dr ? [-1, 1].map(s => ew ? [s*(V.cs/2 + 0.75), -V.hh + 0.7] : [-V.hh + 0.7, s*(V.cs/2 + 0.75)]) : [], bg: 7002 + n, pal: Object.assign({ fin: 0xFFF3DC, glass: 0x55706C, lit: 0xFFD98A, core: 0x6B5F5A, coreD: 0x51463F, roof: 0x8C4A44, acc: 0xA63D3A }, pal) });
const w1 = st('T:z+', 30, 0, up(V.ck)).concat(st('T:z+', 30, 1, up(V.ck))), w2 = st('T:x+', 0, V.i2, up(V.pt)).concat(st('T:x+', 0, V.i2 + 1, up(V.pt)));
module.exports = {
  name: 'Crown Court', bp: 'U70', slot: 70, tier: 'B', hard: true, boss: true, f: 9, kind: 'scene', hero: 'T,E1,E2,S1,S2', heroId: 'U-U70', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K64-core.js', 'K70-crown.js'],
  base: { T: { preset: V.pre, reach: V.reach, pierTnt: V.pt, shove: V.shove }, '*': 'none' },
  sf: [],
  pattern: 'ground, concrete, red drums, boss: a court tower with a solid crown on a slim belvedere at the back of an open court, a pair of court houses on each side, each on one thick core at its back with two fuel drums by it; the crown drops on one pair, the tower is laid on the other',
  parts: [ { id: 'T', kind: 'g7uCrown70', x: V.t, z: V.t, hx: 4.5, gh: V.gh, yb: V.yb, bh: V.bh, hs: V.yb + V.bh + V.ch, mono: V.mono, sk: V.sk, pw: V.pw, pt: V.pt, core: [V.co, V.ct], cw: V.cw, hc: V.hc, ck: V.ck, bc: V.bc, ci: V.ci, ht: V.ht, bg: 7001 },
    house('E1', V.a1, V.b1, 1, 0, V.hE[0], { body: 0xE4B48C, bodyD: 0xC28B62 }), house('E2', V.a2, V.b2, 1, 1, V.hE[1], { body: 0xD98C7A, bodyD: 0xB56A58 }),
    house('S1', V.b1, V.a1, 0, 2, V.hS[0], { body: 0xE8C88E, bodyD: 0xC6A264 }), house('S2', V.b2, V.a2, 0, 3, V.hS[1], { body: 0xC9B7A0, bodyD: 0xA6937B }) ],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Look up: the crown is heavy!',
  ftip: 'Drop the crown before the tower.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 1, dz: 1, r: 19 },
  u42: { legs: ['T'], wrong: ['E1'], other: true, occInfo: 'L70 court', multi: { w1min: 3, w1max: 70, extra: [] } }
};
if(process.env.V70 === 's') module.exports = require('./L70s.js');   // the spare Boss level for the play positions 60 / 70 / 80
