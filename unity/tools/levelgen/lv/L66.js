// L66 Stair Hotel (U-301, NORMAL, lesson L1): two hotels on a diagonal, back to back, each stepping down in three terraces to a low end near the middle; the weight of
// each sits under its tall outer end, on four thick piers. A thick lift shaft in each hall holds the low end up, so clearing the slim columns is not
// enough. Two separate hotels since 02/01: as one building Unity won with 7 bombs in one blast; now either one is worth half the
// level at most. They stand apart on both streets: end to end, or closer, one rolled into the other (6 to 11 bombs won).
'use strict';
const V = { k: 1.3, kt: 3.8, nt: 2, ct: 2, tnt: 34, nc: 5, cw: 1.05, w: 6, n: [4,3,2], lift: [4,2.4,4], x: 11.5, z: 7.5 };
const c = Math.ceil(V.kt - 0.4), st = (s, i) => Array.from({ length: c }, () => ['tnt', s, 0, i]), w1 = st('H:z-', 0).concat(st('H:z-', 1), st('H:z+', 0)), w2 = st('G:z-', 0).concat(st('G:z-', 1), st('G:z+', 0));
const hotel = (id, x, z, ry, pal, bg) => ({ id: id, kind: 'g7uStair66', x: x, z: z, ry: ry, w: V.w, hz: 4.5, gh: 7.5, sh: 6.75, n: V.n, nc: V.nc, cw: V.cw, k: V.k, lift: V.lift, nt: V.nt, ct: V.ct, fz: 0.1, kt: V.kt, pal: pal, bg: bg });
module.exports = {
  name: 'Stair Hotel', bp: 'U66', slot: 66, tier: 'N', f: 9, kind: 'scene', hero: 'H,G', heroId: 'U-U66', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K66-stair.js'],
  base: { '*': 'none' },
  sf: [],
  pattern: 'ground, concrete: two hotels on a diagonal, back to back, each stepping down in three terraces from a tall outer end to a low end in the middle, on a colonnade all round; slim columns everywhere except under the tall ends, where four thick stone-banded ones carry the weight, and a stone lift shaft in each hall under the low end; each hotel has to be rolled over its own heavy end',
  parts: [hotel('H', -V.x, V.z, 0, null, 6601), hotel('G', V.x, -V.z, Math.PI, { acc: 0x4FA79B, body: 0xF7E2C4 }, 6621)],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Where does the weight sit?',
  ftip: 'Blast under the heavy side.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 26 },
  u42: { legs: ['H', 'G'], wrong: ['H'], occInfo: 'L66 back row' }
};
