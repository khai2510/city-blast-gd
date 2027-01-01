// L96 Hanging Gardens (U-301, NORMAL, lesson L4 "break above, crush below"): two office blocks set on the diagonal across the view, heavy planted
// balconies standing on an open garden storey over a solid stone plinth. The plinth takes stacks; two slim garden columns drop the heavy top
// straight down through it. Spec unity/levels-gd/U96/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N96 || 28), KT = +(process.env.KT96 || 1.3), KP = +(process.env.KP96 || 1.8), KQ = +(process.env.KQ96 || 1.3), HS = +(process.env.HS96 || 5.2), NQ = +(process.env.NQ96 || 1), NP = +(process.env.NP96 || 3);
const Tn = (b, f, i, n) => Array.from({ length: n }, () => ['tnt', b, f, i]);
const c = KT > 1.4 ? 2 : 1, p = KP > 2 ? 4 : 2, q = KQ > 2 ? 3 : 2;
const w1 = Tn('T:z+', NP, 0, c).concat(Tn('T:z+', NP, 1, c), Tn('S:z+', NQ, 0, c), Tn('S:z+', NQ, 1, c)), w2 = Tn('P:z+', 0, 0, p).concat(Tn('P:z+', 0, 1, p), Tn('Q:z+', 0, 0, q), Tn('Q:z+', 0, 1, q));
module.exports = {
  name: 'Hanging Gardens', bp: 'U96', slot: 96, tier: 'N', f: 9, kind: 'scene', hero: 'T', heroId: 'U-U96', teaches: 'L4',
  target: 0.85, yaw: 0, d: 1, kits: ['K96-gardens.js'],
  base: { T: { preset: 'crush', pierTnt: KT }, S: { preset: 'crush', pierTnt: KT }, Q: { preset: 'stiff-tip', reach: 2.2, shove: 1.5, pierTnt: KQ }, '*': { preset: process.env.PP96 || 'stiff-tip', reach: +(process.env.R96 || 2.2), shove: 1.5, pierTnt: KP } },
  sf: [],
  u70: { bond: +(process.env.BD96 || 1) },
  pattern: 'ground, concrete: two office blocks on the diagonal, each a heavy stack of planted balconies on an open garden storey over a solid plinth; the plinth piers take stacks of bombs, two garden columns bring the heavy top down through everything under it',
  parts: [
    { id: 'P', kind: 'g7uPlinth96', x: -4.4, z: 3.4, hx: 5.2, hz: 4.2, ns: NP, h: HS, dkp: +(process.env.DP96 || 2.8), bg: 9601 },
    { id: 'T', kind: 'g7uGardens96', x: -4.4, z: 3.4, hx: 4.6, hz: 3.6, ov: 1.5, y0: NP*HS, fl0: NP, ns: 11 - NP, seed: 0, bg: 9601 },
    { id: 'Q', kind: 'g7uPlinth96', x: 7.6, z: -6.2, hx: 4.0, hz: 3.6, ns: NQ, h: HS, pw: 1.2, dkp: +(process.env.DP96 || 2.8), bg: 9602 },
    { id: 'S', kind: 'g7uGardens96', x: 7.6, z: -6.2, hx: 3.4, hz: 3.0, ov: 1.3, y0: NQ*HS, fl0: NQ, ns: 6 - NQ, seed: 1, bg: 9602 }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'The garden columns are thinner!',
  ftip: 'Drop the heavy top first.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['P', 'Q'], other: true, wrong: ['P', 'Q'], multi: { w1min: 60, w1max: 84.9 }, occInfo: 'L96: the plinth piers, the lesson is the garden storey above' }
};
