// L94 Steel Lattice (U-301, HARD, lesson L6 "stack on the hard spot"): a 66 m steel lattice tower on a wide closed foot between two lower
// lattice blocks, on the diagonal across the view. Steel piers take a stack; two neighbours and the tower goes, and the bombs left must do the two
// side blocks: one thick pier each, four bombs on it. Spec unity/levels-gd/U94/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N94 || 26), KT = +(process.env.KT94 || 3), KP = +(process.env.KP94 || 3.7), D = +(process.env.D94 || 9.4), WS = +(process.env.WS94 || 0.3), PW = +(process.env.PW94 || 1.7), NB = Math.ceil(KP - 0.4001);
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]);
const w1 = Tn('T:z+', 1, 4).concat(Tn('T:z+', 2, 4)), w2 = process.env.PB94 === 'stiff' ? Tn('P:z+', 0, 3).concat(Tn('P:z+', 1, 3), Tn('Q:x+', 0, 3), Tn('Q:x+', 1, 3)) : Tn('P:z+', 1, Math.max(3, NB)).concat(Tn('Q:x+', 0, Math.max(3, NB)));
module.exports = {
  name: 'Steel Lattice', bp: 'U94', slot: 94, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'T', heroId: 'U-U94', teaches: 'L6',
  target: 0.85, yaw: 0, d: 1, kits: ['K94-lattice.js'],
  base: { T: { preset: 'stiff-tip', reach: +(process.env.R94 || 2.6), shove: +(process.env.V94 || 1.5), pierTnt: KT, hold: 2.5, force: true }, '*': { preset: process.env.PB94 || 'weak', pierTnt: KP, shove: +(process.env.SP94 || 2.5), force: true } },
  sf: [],
  u70: { bond: +(process.env.BD94 || 1) },
  pattern: 'ground, steel: one tall lattice tower on a wide closed foot between two lower lattice blocks, all on the diagonal across the view; every steel pier takes a stack of bombs: two neighbours bring the tower down, one thick pier each side block',
  parts: [
    { id: 'T', kind: 'g7uLattice94', x: 0, z: 0, hx: 4.4, foot: 5.8, fs: 2, ns: 11, seed: 0, bg: 9401, ws: WS },
    { id: 'P', kind: 'g7uLattice94', x: -D, z: D, hx: 2.4, foot: 2.7, fs: 1, ns: +(process.env.NP94 || 3), nn: 2, gh: 5.2, pw: PW, ch: 1.8, seed: 1, bg: 9402, ws: WS },
    { id: 'Q', kind: 'g7uLattice94', x: D, z: -D, hx: 2.4, foot: 2.7, fs: 1, ns: +(process.env.NP94 || 3), nn: 2, gh: 5.2, pw: PW, ch: 1.8, seed: 1, bg: 9403, ws: WS }],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Stack them on one pier!',
  ftip: 'Stack bombs on two neighbour piers.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T', 'P', 'Q'], other: true, wrong: ['T', 'P', 'Q'], multi: { w1min: 50, w1max: 84, extra: [] } }
};
