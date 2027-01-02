// U-301 L52 Corner Bakery (NORMAL, lesson L1 "aim the fall"). Five houses in an L round a street corner: the bakery with its oriel on the corner, two
// shops down each street. Every house stands on thick brick feet along its street and falls into the empty street, each for its own bombs. Only the
// bakery can be aimed wrong: blown on a side that faces a shop it leans on that shop and stays up.
// New layout since 02/01: with a tower and two wings Unity still won 2 of 5 blasts with 11 bombs (three variants). Here no house is worth more than a fifth or so.
// hold 0: the rear feet go right after the tip. Left standing they kept the height score up and the full solution stopped at 78 to 82 % in Unity.
const P = 7.5, Q = -2.3, R = -11.5;
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const two = f => [].concat(sel(f, 0, 0, 3), sel(f, 0, 1, 3)), W1 = [].concat(two('T:x+'), two('A:z+'), two('B:z+')), W2 = two('C:x+').concat(two('D:x+'));
const shop = (id, ax, x, z, up, o) => Object.assign({ id: id, kind: 'g7uWing52', ax: ax, x: x, z: z, hl: 2.6, hd: 2.6, gh: 5.0, fh: 4.3, up: up, np: 3, pw: 1.2, st: [ax === 'x' ? 'z+' : 'x+'] }, o);
module.exports = {
  name: 'Corner Bakery', bp: 'U52', slot: 52, tier: 'N', f: 9, kind: 'scene', hero: 'T,A,B,C,D', heroId: 'U-U52', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 1.3, shove: 3.5, shoveAll: 1, hold: 0, pierTnt: 3.3 }, T: { preset: 'stiff-tip', reach: 1.8, shove: 4, shoveAll: 1, hold: 0, pierTnt: 3.3 } }, sf: [],
  pattern: 'ground, brick and glass, normal: five houses in an L round a street corner, a bakery tower on the corner and two shops down each street; each falls into its own street; aimed at a shop the bakery only leans on it',
  parts: [
    { id: 'T', kind: 'g7uCorner52', x: P, z: P, hx: 3.2, hz: 3.2, gh: 8.0, sh: 8.2, ns: 1, pw: 2.1, att: [2.3, 4.4], bg0: 521 },
    shop('A', 'x', Q, P + 0.5, 3, { tw: 0xCB8563, awn: 0x2F8A78, bg: 525 }),
    shop('B', 'x', R, P + 0.5, 3, { tw: 0xB9694C, awn: 0xC8473A, bg: 526 }),
    shop('C', 'z', P + 0.5, Q, 3, { tw: 0xD09A6E, awn: 0x3F6F9A, bg: 527 }),
    shop('D', 'z', P + 0.5, R, 3, { tw: 0xCB8563, awn: 0x2F8A78, bg: 528 })
  ],
  kits: ['K52-corner.js'],
  charges: { tnt: 35 }, tntStart: 35,
  tip: '', dud: 'It fell the wrong way!', ftip: 'Make them fall into the street.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: -0.8, dz: -0.8, r: 18 },
  u42: { legs: ['T', 'A', 'B', 'C', 'D'], other: true, occInfo: 'L52: every house shows its street feet; the tower side that faces a shop shows after turning the view (that is the wrong aim)', multi: { w1min: 20, w1max: 84 } }
};
