// L69 Harbour Lodgings (U-301, VERY EASY, the breather before the L70 boss): twelve slim gabled lodging houses in a horseshoe round a small harbour basin,
// open towards the camera so all twelve fronts are seen at once; houses stand 0.5 m apart and start each other along the quay.
'use strict';
const V = { R: 14.2, p: 3.8, hx: 1.65, x0: -8, h0: 4.8, h1: 6, rh: 3.6, sh: 6, pad: 0.3, snap: 3, tnt: 34, pt: 1, pw: 0.7 };
const C = [0xB5483A, 0xE8A93C, 0xF3E3C2, 0x7E9B6A, 0xD9774B, 0x8C4A54, 0xE9C46A, 0xC65D43, 0xA9B89A, 0xF0B48A, 0x9C5B3F, 0xF6EBD0], W = '#', T = { 2: 0xB5483A, 11: 0x8C4A54, 8: 0xFBF6E8 }, dh = [0, 0.5, -0.3, 0.3, -0.5, 0.2];
const parts = [];
for (let k = 0; k < 12; k++) { const r = k < 6 ? 0 : 1, i = k % 6, a = V.x0 + i*V.p, b = -Math.sqrt(V.R*V.R - a*a), brick = (k*5) % 12 < 5;      // N1-N6 along the back quay (fronts z+), W1-W6 along the left quay (fronts x+), mirrored
  parts.push({ id: 'NW'[r] + (i + 1), kind: 'g7uLodge68', x: +(r ? b : a).toFixed(2), z: +(r ? a : b).toFixed(2), hx: V.hx, hz: V.hx, h0: V.h0, h1: +(V.h1 + dh[i]*(r ? -1 : 1)).toFixed(2), ns: 2, rh: V.rh, front: r ? 'x+' : 'z+', mat: brick ? 'brick' : 'wood',
    c: C[k], t: T[k] || 0xFBF6E8, step: k % 3 === 1 ? 1 : 0, rf: k % 2 ? 0x4F5A60 : 0x7A4436, awn: [0xE0533D, 0xF29A3C, 0x4FA37A][k % 3], seed: k, pad: V.pad, pw: V.pw, snap: V.snap, bg: 6901 + k }); }
const w1 = ['N1:x+', 'N4:x+', 'N6:x+', 'W1:z+', 'W4:z+', 'W6:z+'].map(q => ['tnt', q, 0, 0]);
parts[2].basin = [+(1.2 - parts[2].x).toFixed(2), +(1.2 - parts[2].z).toFixed(2), 7.6];      // the harbour basin in the middle, drawn on the footing of N3
module.exports = {
  name: 'Harbour Lodgings', bp: 'U69', slot: 69, tier: 'R', f: 9, kind: 'scene', hero: parts.map(q => q.id).join(','), heroId: 'U-U69', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K68-lodge.js'],
  base: { '*': { preset: 'weak-tip', shove: V.sh, pierTnt: V.pt } },
  sf: [],
  pattern: 'ground, timber and brick, rest: twelve slim gabled lodging houses in a horseshoe round a harbour basin; a house pushed along the quay starts the next ones',
  parts: parts,
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Push one along the quay!',
  ftip: 'Push them along the quay.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L69 rest' }
};
