// U-301 L52 Corner Bakery (NORMAL, lesson L1 "aim the fall"). A 62 m corner tower at the street corner (the near corner of the opening view)
// with a low shop wing beside it along -x and a taller wing across the side street. Blown on the side that faces the low wing it lies down along that
// wing and takes it with it; the taller wing needs its own bombs. NOT ACCEPTED (02/01, three variants measured): in Unity 11 of 35 bombs, 7 on the
// tower and 4 on one foot of the taller wing, still won 2 of 5 blasts (83.0 to 86.5 %). Needs a new layout.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const W1 = [].concat(sel('T:x-', 0, 0, 5), sel('T:x-', 0, 1, 5)), W2 = [].concat(sel('N:x+', 0, 1, 6), sel('N:x+', 0, 2, 6)), W3 = [].concat(sel('W:z+', 0, 1, 2), sel('W:z+', 0, 2, 2));
module.exports = {
  name: 'Corner Bakery', bp: 'U52', slot: 52, tier: 'N', f: 9, kind: 'scene', hero: 'T,W,N', heroId: 'U-U52', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.8, shove: 5, shoveAll: 1, pierTnt: 4.6 }, W: { preset: 'stiff-tip', reach: 1.5, shove: 1.5, pierTnt: 1.8 }, N: { preset: 'stiff-tip', reach: 1.7, shove: 2.5, shoveAll: 1, pierTnt: 5.6 } }, sf: [],
  pattern: 'ground, brick and glass, normal: a tall corner tower at a street corner with a low shop wing beside it and a taller one across the side street; aim its fall along the low wing',
  parts: [
    { id: 'T', kind: 'g7uCorner52', x: 4.2, z: 7.2, hx: 3.6, hz: 3.6, gh: 9.0, sh: 8.2, ns: 3, pw: 2.4, att: [2.5, 4.4], bg0: 521 },
    { id: 'W', kind: 'g7uWing52', ax: 'x', x: -9.2, z: 7.6, hl: 6.6, hd: 2.9, gh: 5.0, fh: 4.3, up: 3, np: 4, pw: 1.6, st: ['z+'], tw: 0xCB8563, awn: 0x2F8A78, bg: 525 },
    { id: 'N', kind: 'g7uWing52', ax: 'z', x: 12.4, z: -8.4, hl: 6.6, hd: 2.9, gh: 5.0, fh: 4.3, up: 6, np: 4, pw: 2.3, st: ['x+'], tw: 0xCB8563, awn: 0x2F8A78, bg: 526 }
  ],
  kits: ['K52-corner.js'],
  charges: { tnt: 35 }, tntStart: 35,
  tip: '', dud: 'It fell the wrong way!', ftip: 'Aim the tall one at others.',
  sol: W1.concat(W2, W3), solW: [W1, W2.concat(W3)],
  pad: { dx: 0, dz: 0, r: 21 },
  u42: { legs: ['T', 'W', 'N'], other: true, occInfo: 'L52: the tower\'s inner sides and the wings\' court sides show after turning the view (that is the lesson)', multi: { w1min: 30, w1max: 84 } }
};
