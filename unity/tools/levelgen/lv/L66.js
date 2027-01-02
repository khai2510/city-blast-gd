// L66 Stair Hotel (U-301, NORMAL, lesson L1): one hotel stepping down in four terraces; its weight sits under the tall end, on six thick piers (four until Unity let 7 bombs win in one blast). A thick
// lift shaft in the hall holds the low end up, so clearing the slim columns of the front row is not enough.
'use strict';
const V = { k: 1.3, kt: 3, nt: 3, ct: 1.8, tnt: 22, nc: 7, cw: 1.05, w: 6, n: [8,6,4,2], lift: [5.75,2.4,4] };
const fat = (f, i) => Array.from({ length: Math.ceil(V.kt) }, () => ['tnt', 'H:' + f, 0, i]), w1 = fat('z-', 0).concat(fat('z-', 1), fat('z-', 2), fat('z+', 0));
module.exports = {
  name: 'Stair Hotel', bp: 'U66', slot: 66, tier: 'N', f: 9, kind: 'scene', hero: 'H', heroId: 'U-U66', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K66-stair.js'],
  base: { '*': 'none' },
  sf: [],
  pattern: 'ground, concrete: one hotel stepping down in four terraces from a tall end to a low end, tied together, on a colonnade all round; slim columns everywhere except under the tall end, where six thick stone-banded ones carry the weight, and a stone lift shaft in the hall under the low end; taking the slim ones of the front row leaves the hotel up, piling charges on the thick ones rolls the whole hotel over its heavy side',
  parts: [{ id: 'H', kind: 'g7uStair66', x: 0, z: 0, w: V.w, hz: 4.5, gh: 7.5, sh: 6.75, n: V.n, nc: V.nc, cw: V.cw, k: V.k, lift: V.lift, nt: V.nt, ct: V.ct, fz: 0.15, kt: V.kt, bg: 6601 }],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Where does the weight sit?',
  ftip: 'Blast under the heavy side.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['H'], wrong: ['H'], occInfo: 'L66 back row' }
};
