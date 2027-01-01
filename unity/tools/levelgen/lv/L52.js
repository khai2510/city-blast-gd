// U-301 L52 Corner Bakery (NORMAL, lesson L1 "aim the fall"). A 62 m corner tower at the street corner (the near corner of the opening view)
// hugged by two shop wings running back from it, one along -x, one along -z. Blown on its street side it falls into the empty street;
// blown on the side that faces a wing it lies down along that wing and takes it with it.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const W1 = [].concat(sel('T:x-', 0, 0, 2), sel('T:x-', 0, 1, 2)), W2 = [].concat(sel('N:x+', 0, 1, 2), sel('N:x+', 0, 2, 2)), W3 = [].concat(sel('W:z+', 0, 1, 2), sel('W:z+', 0, 2, 2));
module.exports = {
  name: 'Corner Bakery', bp: 'U52', slot: 52, tier: 'N', f: 9, kind: 'scene', hero: 'T,W,N', heroId: 'U-U52', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.5, shove: 5, shoveAll: 1, pierTnt: 1.4 }, '*': { preset: 'stiff-tip', reach: 1.25, shove: 1.5, pierTnt: 1.3 } }, sf: [],
  pattern: 'ground, brick and glass, normal: a tall corner tower at a street corner hugged by two long shop wings; aim its fall along a wing',
  parts: [
    { id: 'T', kind: 'g7uCorner52', x: 7.2, z: 7.2, hx: 3.6, hz: 3.6, gh: 9.0, sh: 8.2, ns: 6, pw: 1.9, att: [2.5, 4.4], bg0: 521 },
    { id: 'W', kind: 'g7uWing52', ax: 'x', x: -6.2, z: 7.6, hl: 6.6, hd: 2.9, gh: 5.0, fh: 4.3, up: 3, np: 4, pw: 1.2, st: ['z+'], tw: 0xCB8563, awn: 0x2F8A78, bg: 525 },
    { id: 'N', kind: 'g7uWing52', ax: 'z', x: 7.6, z: -6.2, hl: 6.6, hd: 2.9, gh: 5.0, fh: 4.3, up: 3, np: 4, pw: 1.2, st: ['x+'], tw: 0xCB8563, awn: 0x2F8A78, bg: 526 }
  ],
  kits: ['K52-corner.js'],
  charges: { tnt: 28 }, tntStart: 28,
  tip: '', dud: 'It fell the wrong way!', ftip: 'Aim the tall one at others.',
  sol: W1.concat(W2, W3), solW: [W1, W2.concat(W3)],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T', 'W', 'N'], other: true, occInfo: 'L52: the tower\'s inner sides and the wings\' court sides show after turning the view (that is the lesson)', multi: { w1min: 30, w1max: 84 } }
};
