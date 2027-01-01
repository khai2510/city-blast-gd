// L96 Hanging Gardens (U-301, NORMAL, lesson L4 "break above, clear below"): two office blocks set on the diagonal across the view, heavy planted
// balconies standing on an open garden storey over a one-storey stone plinth. The big plinth's piers take five hits each, the small one's three; two neighbouring garden
// columns (two hits each) bring the whole heavy top down. A stack of four on one column does not: the garden deck is one piece and the plinth
// has a 1 m roof slab. Spec unity/levels-gd/U96/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N96 || 28), KT = +(process.env.KT96 || 1.95), KP = +(process.env.KP96 || 5.3), KQ = +(process.env.KQ96 || 3.3), HS = +(process.env.HS96 || 5.2), NQ = +(process.env.NQ96 || 1), NP = +(process.env.NP96 || 1), NS = +(process.env.NS96 || 6), GP = +(process.env.GP96 || 1), GK = +(process.env.GK96 || 4), DT = +(process.env.DT96 || 1), DH = +(process.env.DH96 || 7), TX = +(process.env.TX96 || -6), TZ = +(process.env.TZ96 || 4.8), SX = +(process.env.SX96 || 8.4), SZ = +(process.env.SZ96 || -7);
const Tn = (b, f, i, n) => Array.from({ length: n }, () => ['tnt', b, f, i]);
const c = Math.ceil(KT - 0.4001), p = Math.ceil(KP - 0.4001), q = Math.ceil(KQ - 0.4001);
const w1 = Tn('T:z+', NP, 0, c).concat(Tn('T:z+', NP, 1, c), Tn('S:z+', NQ, 0, c), Tn('S:z+', NQ, 1, c)), w2 = Tn('P:z+', 0, 0, p).concat(Tn('P:z+', 0, 1, p), Tn('Q:z+', 0, 0, q), Tn('Q:z+', 0, 1, q));
module.exports = {
  name: 'Hanging Gardens', bp: 'U96', slot: 96, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U96', teaches: 'L4',
  target: 0.85, yaw: 0, d: 1, kits: ['K96-gardens.js'],
  base: { T: { preset: 'crush', pierTnt: KT }, S: { preset: 'crush', pierTnt: KT }, Q: { preset: process.env.PQ96 || 'stiff', reach: 2.2, shove: 1.5, pierTnt: KQ }, '*': { preset: process.env.PP96 || 'stiff', reach: +(process.env.R96 || 2.2), shove: 1.5, pierTnt: KP } },
  sf: [],
  u70: { bond: +(process.env.BD96 || 1) },
  pattern: 'ground, concrete: two office blocks on the diagonal, each a heavy stack of planted balconies on an open garden storey over a one-storey stone plinth; the plinth piers take stacks of bombs, two neighbouring garden columns bring the heavy top down',
  parts: [
    { id: 'P', kind: 'g7uPlinth96', x: TX, z: TZ, hx: 5.2, hz: 4.2, ns: NP, h: HS, dkp: +(process.env.DP96 || 2.8), dkt: DT, dkh: DH, bg: 9601 },
    { id: 'T', kind: 'g7uGardens96', x: TX, z: TZ, hx: 4.6, hz: 3.6, ov: 1.5, gp: GP, gk: GK, y0: NP*HS, fl0: NP, ns: 11 - NP, seed: 0, bg: 9601 },
    { id: 'Q', kind: 'g7uPlinth96', x: SX, z: SZ, hx: 4.0, hz: 3.6, ns: NQ, h: HS, pw: 1.2, dkp: +(process.env.DP96 || 2.8), dkt: DT, dkh: DH, bg: 9602 },
    { id: 'S', kind: 'g7uGardens96', x: SX, z: SZ, hx: 3.4, hz: 3.0, ov: 1.3, gp: GP, gk: GK, y0: NQ*HS, fl0: NQ, ns: NS - NQ, seed: 1, bg: 9602 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'The garden columns are thinner!',
  ftip: 'Drop the heavy top first.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['P', 'Q'], other: true, wrong: ['P', 'Q'], multi: { w1min: 60, w1max: 84.9 }, occInfo: 'L96: the plinth piers, the lesson is the garden storey above' }
};
