// L68 Archive Block (U-301, NORMAL, lesson L3): a windowless record tower on three slim front columns and a massive back; low brick reading
// rooms wrap round the front, so the slim columns can only be reached after the reading rooms are down.
'use strict';
const V = { tnt: 30, fk: 5.6, bk: 5, pad: 0, hs: 66, fw: 2.3, zm: -5.8, zf: 3.7, apt: 1.3, pre: 'weak-tip', rr: 1.6, mr: 2.05, sh: 2, ft: 1.2, h1: 5, bkT: 3, mono: 4.8, dt: 12 };
const e = (s, i, f) => ['tnt', s, f || 0, i];
const k = Math.ceil(V.fk - 0.4), st = (s, i, n) => Array.from({ length: n }, () => e(s, i));
const w1 = st('F:z+', 1, 2).concat(st('F:z+', 2, 2), st('E:x+', 2, 2), st('W:x-', 2, 2)), w2 = st('M:z+', 0, k).concat(st('M:z+', 1, k));
module.exports = {
  name: 'Archive Block', bp: 'U68', slot: 68, tier: 'N', f: 9, kind: 'scene', hero: 'M,F,E,W', heroId: 'U-U68', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K68-archive.js'],
  base: { M: { preset: 'stiff-tip', reach: V.mr, pierTnt: V.fk, shove: 2.5 }, F: { preset: 'stiff-tip', reach: V.rr, pierTnt: V.apt, shove: V.sh }, '*': { preset: V.pre, reach: V.rr, pierTnt: V.apt, shove: V.sh } },
  sf: [],
  pattern: 'ground, concrete and brick: a windowless archive tower, three slim columns under its front and a massive back; a U of low brick reading rooms hides the slim columns; first the reading rooms, then the front row, and the archive comes down over the cleared yard',
  parts: [
    { id: 'M', kind: 'g7uArchive68', x: 0, z: V.zm, hx: 5.5, hz: 5.1, gh: 8, hs: V.hs, ns: 6, fw: V.fw, fk: V.fk, bk: V.bk, ruled: 1, pad: V.pad, ft: V.ft, mono: V.mono, dt: V.dt, bg: 6801 },
    { id: 'F', kind: 'g7uReading68', x: 0, z: V.zf, h0: 5.2, h1: V.h1, ns: 2, bkT: V.bkT, apt: V.apt, w: [[0, 0, 6.6, 2.2, 5, 2]], bg: 6802 },
    { id: 'E', kind: 'g7uReading68', x: 8.9, z: -0.45, h0: 5.2, h1: V.h1, ns: 2, w: [[0, 0, 2.1, 6.05, 2, 5]], bg: 6803 },
    { id: 'W', kind: 'g7uReading68', x: -8.9, z: -0.45, h0: 5.2, h1: V.h1, ns: 2, w: [[0, 0, 2.1, 6.05, 2, 5]], bg: 6804 } ],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Something hides its feet.',
  ftip: 'Clear the front, then the feet.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['M'], wrong: ['F'], occInfo: 'L68 front row is hidden on purpose', multi: { w1min: 8, w1max: 60, extra: [] } }
};
