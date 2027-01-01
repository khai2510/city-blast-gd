// U-301 L50 The Curtain (BOSS, lessons L1 "aim the fall" + L6 "stack on the hard spot"). Two tall thin slabs stand in front like the two halves of a stage
// curtain, a slit between them; behind them, in the court, three stone lodges on very thick piers. The street side of each slab stands on five slim columns:
// blown there, both slabs lie down on the street and the lodges are still standing (70-80 %). Seen from behind, each slab stands on two thick legs strapped
// with brass: with a stack on both legs the slab lies down into the court, over the lodges.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 30;
const W1 = [].concat(sel('A:z-', 0, 0, 4), sel('A:z-', 0, 1, 4)), W2 = [].concat(sel('B:x-', 0, 0, 4), sel('B:x-', 0, 1, 4));
module.exports = {
  name: 'The Curtain', bp: 'U50', slot: 50, tier: 'B', hard: true, boss: true, f: 9, kind: 'scene', hero: 'A,B,C,E,F', heroId: 'U-U50', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 1.9, shove: 5, shoveAll: 1, pierTnt: 1.2 }, C: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 4.7 }, E: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 4.7 }, F: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 4.7 } }, sf: [],
  pattern: 'ground, concrete, boss: two tall slabs at a right angle hide a court with three strong lodges; five slim columns on the street side, two thick strapped legs on the court side; drop both slabs into the court',
  parts: [
    { id: 'A', kind: 'g7uCurtain50', x: -4.3, z: 10.2, ax: 'x', L: 15, D: 5.8, gh: 7.2, sh: 8.4, ns: 5, step: [6.4, 6.4], hi: -1, wi: 2.4, wo: 1.0, no: 5, ui: [-3.7, 1.7], kIn: 3.875, bg: 501 },
    { id: 'B', kind: 'g7uCurtain50', x: 10.2, z: -4.3, ax: 'z', L: 15, D: 5.8, gh: 7.2, sh: 8.4, ns: 3, step: [6.4, 6.4], hi: -1, wi: 2.4, wo: 1.0, no: 5, ui: [-3.7, 1.7], kIn: 3.875, bg: 502 },
    { id: 'C', kind: 'g7uLodge50', x: -3.5, z: -3.5, hx: 3.1, hz: 3.1, gh: 5.4, fh: 5.2, up: 2, pw: 2.1, pu: 1.2, door: ['x-', 'z-'], bg: 503 },
    { id: 'E', kind: 'g7uLodge50', x: -12.6, z: -7.9, hx: 2.0, hz: 2.0, gh: 5.4, fh: 4.9, up: 3, pw: 1.7, pu: 1.1, door: ['x-', 'z-'], bg: 504 },
    { id: 'F', kind: 'g7uLodge50', x: -7.9, z: -12.6, hx: 2.0, hz: 2.0, gh: 5.4, fh: 4.9, up: 3, pw: 1.7, pu: 1.1, door: ['x-', 'z-'], bg: 505 }
  ],
  kits: ['K50-curtain.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Brass bands need a stack!', ftip: 'Fold both walls inward.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], other: true, occInfo: 'L50: the court side hides behind the slabs at the opening by design (turn the view)', wrong: ['C', 'E', 'F'], multi: { w1min: 30, w1max: 84 } }
};
