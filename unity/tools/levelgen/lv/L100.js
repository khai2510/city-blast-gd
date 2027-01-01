// L100 City Crown (U-301, BOSS, lessons L6 + L2): an 85 m tower in three structural tiers under a gold crown, ringed by six small heralds. Only
// the front corner of its podium stands free: stack bombs on two neighbour granite piers there and the whole tower lies down across the
// ring; the bombs left must do the heralds it missed. Spec unity/levels-gd/U100/1-GD-SPEC.md.
'use strict';
const N = +(process.env.N100 || 38), KT = +(process.env.KT100 || 3.8), KH = +(process.env.KH100 || 3.6), E = +(process.env.E100 || 12.4), S = +(process.env.S100 || 1.4), S2 = +(process.env.SS100 || 6.4), S3 = +(process.env.S3100 || 2.6), HH = +(process.env.HH100 || 2.7), UP = +(process.env.UP100 || 1);
const Tn = (b, i, n) => Array.from({ length: n }, () => ['tnt', b, 0, i]);
const ht = Math.ceil(KT - 0.4001), w1 = Tn('T:z+', 1, ht).concat(Tn('T:z+', 2, ht)), w2 = Tn('C:x+', 0, 4).concat(Tn('D:x+', 0, 4), Tn('E:z+', 0, 4), Tn('F:x+', 0, 4));
const R = (id, x, z, ns, v, seed) => ({ id, kind: 'g7uHerald100', x, z, hw: HH, gm: 'concrete', ns: ns + UP, v, seed, bg: 10000 + id.charCodeAt(0) });
module.exports = {
  name: 'City Crown', bp: 'U100', slot: 100, tier: 'B', hard: true, boss: true, f: 9, kind: 'scene', hero: 'T', heroId: 'U-U100', teaches: 'L2',
  target: 0.85, yaw: 0, d: 1, kits: ['K100-crown.js'],
  base: { T: { preset: 'stiff-tip', reach: +(process.env.R100 || 1.3), shove: +(process.env.V100 || 1.5), pierTnt: KT, hold: 2.5, force: true }, '*': { preset: process.env.PH100 || 'weak', shove: 1.5, pierTnt: KH, force: true } },
  sf: [],
  u70: { bond: +(process.env.BD100 || 1) },
  pattern: 'ground, concrete, steel and glass, red drums: a tower in three tiers under a gold crown in the middle of six small towers; only the front corner of its podium stands free, stacks on two neighbour granite piers lay the whole tower across the ring',
  parts: [
    { id: 'T', kind: 'g7uCrown100', x: 0, z: 0, bg: 10001, drums: process.env.DR100 === 'front' ? [[7.6, 7.6], [9.5, 5.8], [5.8, 9.5]] : process.env.DR100 === 'none' ? [] : [[7.6, 7.6], [-7.6, 7.6], [7.6, -7.6]] },
    R('A', -S2, E, 2, 'brick', 0), R('B', S, E, 2, 'stone', 1), R('C', E, S, 2, 'glass', 2), R('D', E, -S2, 2, 'brick', 3), R('E', -E, -S3, 3, 'stone', 4), R('F', -S3, -E, 3, 'glass', 5)],
  charges: { tnt: N }, tntStart: N,
  tip: '', dud: 'Granite: stack them on one pier!',
  ftip: 'Lay the crown across the ring.',
  sol: w1, solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['T'], other: true, wrong: ['T'], multi: { w1min: 30, w1max: 75 }, occInfo: 'L100: the heralds cover the feet of the tower on purpose (lesson L3)' }
};
