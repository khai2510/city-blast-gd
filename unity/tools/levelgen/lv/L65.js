// L65 Painter's Row (U-301, REST after the L64 hard level): nine painted studio houses in two staggered rows across a narrow alley, so every
// corner in the alley touches one house of one row and two of the other.
'use strict';
const V = { px: 5.2, hx: 2.2, hz: 2.6, al: 2, sh: 7, tnt: 34, snap: 3.5, pad: 0.42, h0: 5.2, h1: 5, pt: 1 };
const col = [0xE8735A, 0xF2B84B, 0x8CBF9A, 0xEFA3A0, 0xF6E3BE, 0xC7634F, 0xB79AC8, 0xE9975B, 0x6FAE97], ZR = V.hz + V.al/2;
const parts = Array.from({ length: 9 }, (_, n) => { const r = n < 5 ? 0 : 1, i = r ? n - 5 : n;      // A1-A5 front (near the camera), B1-B4 behind, half a pitch over
  return { id: 'AB'[r] + (i + 1), kind: 'g7uStudio65', x: +((i - (r ? 1.5 : 2))*V.px).toFixed(2), z: r ? -ZR : ZR, hx: V.hx, hz: V.hz, h0: V.h0, h1: +(V.h1 + 0.25*((n*3) % 4)).toFixed(2), ns: 2, rh: 4.2, front: r ? 'z-' : 'z+', up: n % 2 ? 'x-' : 'x+',
    c: col[n], c2: n === 4 ? 0xC7634F : 0xFFFAEE, seed: n, snap: V.snap, pad: V.pad, bg: 6501 + n }; });
const w1 = [['tnt', 'A2:z-', 0, 0], ['tnt', 'A4:z-', 0, 0], ['tnt', 'B1:z+', 0, 1], ['tnt', 'B3:z+', 0, 1], ['tnt', 'A5:z-', 0, 1], ['tnt', 'A1:z-', 0, 0]];
module.exports = {
  name: "Painter's Row", bp: 'U65', slot: 65, tier: 'R', f: 9, kind: 'scene', hero: 'A1,A2,A3,A4,A5,B1,B2,B3,B4', heroId: 'U-U65', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K65-studio.js'],
  base: { '*': { preset: 'weak-tip', shove: V.sh, pierTnt: V.pt } },
  sf: [],
  pattern: 'ground, painted brick and glass, rest: nine studio houses in two staggered rows across a narrow alley; every alley corner touches three houses, one charge there starts all three',
  parts: parts,
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'One corner touches three houses!',
  ftip: 'One corner touches three houses.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { phe: true, other: true, occInfo: 'L65 rest' }
};
