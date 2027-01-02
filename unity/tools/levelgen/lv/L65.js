// L65 Painter's Row (U-301, NORMAL, lessons L3 + L5): nine painted studio houses in two staggered rows across a narrow alley. The back row is a storey
// taller and stands on thicker posts. Blown together the two rows lean on each other over the alley and stay up; one row first, then the other.
'use strict';
const V = { px: 6.4, hx: 2.2, hz: 2.6, al: 3.6, sh: 7, tnt: 36, snap: 3.5, pad: 0.42, h0: 5.2, h1: 5, pt: 2.9, fat: [5,6,7,8], pf: 3.2, pwf: 1.3, pw: 1.2, nsf: 3 };
const col = [0xE8735A, 0xF2B84B, 0x8CBF9A, 0xEFA3A0, 0xF6E3BE, 0xC7634F, 0xB79AC8, 0xE9975B, 0x6FAE97], ZR = V.hz + V.al/2;
const parts = Array.from({ length: 9 }, (_, n) => { const r = n < 5 ? 0 : 1, i = r ? n - 5 : n;      // A1-A5 front (near the camera), B1-B4 behind, half a pitch over
  return { id: 'AB'[r] + (i + 1), kind: 'g7uStudio65', x: +((i - (r ? 1.5 : 2))*V.px).toFixed(2), z: r ? -ZR : ZR, hx: V.hx, hz: V.hz, h0: V.h0, h1: +(V.h1 + 0.25*((n*3) % 4)).toFixed(2), ns: V.fat.indexOf(n) >= 0 ? V.nsf : 2, rh: 4.2, front: r ? 'z-' : 'z+', up: n % 2 ? 'x-' : 'x+',
    c: col[n], c2: n === 4 ? 0xC7634F : 0xFFFAEE, seed: n, snap: V.snap, pad: V.pad, pw: V.fat.indexOf(n) >= 0 ? V.pwf : V.pw, bg: 6501 + n }; });
const at = (s, i) => Array.from({ length: Math.ceil((V.fat.indexOf('AB'.indexOf(s[0])*5 + +s[1] - 1) >= 0 ? V.pf : V.pt) - 0.4) }, () => ['tnt', s, 0, i]);
const w1 = [].concat(...['A1', 'A2', 'A3', 'A4', 'A5'].map(h => at(h + ':z+', 0))), w2 = [].concat(...['B1', 'B2', 'B3', 'B4'].map(h => at(h + ':z+', 1)));      // the front row goes over towards the camera, then the back row into the room it left
module.exports = {
  name: "Painter's Row", bp: 'U65', slot: 65, tier: 'N', f: 9, kind: 'scene', hero: 'A1,A2,A3,A4,A5,B1,B2,B3,B4', heroId: 'U-U65', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K65-studio.js'],
  base: V.fat.reduce((o, n) => { o['AB'[n < 5 ? 0 : 1] + ((n < 5 ? n : n - 5) + 1)] = { preset: 'weak-tip', shove: V.sh, pierTnt: V.pf }; return o; }, { '*': { preset: 'weak-tip', shove: V.sh, pierTnt: V.pt } }),
  sf: [],
  pattern: 'ground, painted brick and glass: nine studio houses in two staggered rows across a narrow alley, the back row a storey taller and on thicker posts; shot together the two rows prop each other up over the alley, so clear one row first and the other falls into the room it left',
  parts: parts,
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'They lean on each other!',
  ftip: 'Clear one row, then the other.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: 0, r: 22 },
  u42: { legs: ['B1', 'B2', 'B3', 'B4'], wrong: ['A1', 'A3', 'A5'], other: true, occInfo: 'L65 back row behind the front row', multi: { w1min: 15, w1max: 60, extra: [] } }
};
