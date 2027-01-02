'use strict';
// U-301 L58 Paper District (NORMAL since 01/01 noon, before that REST; played at position 55). Four slim brick printing houses round the two far sides of
// a court that is open to the viewer, two on each side, every shop front turned to the court. A house stands on two brick feet under its front and two
// stone blocks under its back: both front feet have to go and it falls into the court, along its own lane, past the others.
// New layout since 02/01: in terraces the houses pushed each other over (11 bombs won), and with dearer feet the blind bots won only 5 of 18.
const STK = 35, PT = 2.9, IN = -9.6, N1 = 0.8, N2 = 9.4;
const house = (id, x, z, front, col, sign, roof, o) => ({ id: id, kind: 'g7uPaper58', x: x, z: z, h: 2.6, gh: 5, fh: 5.2, up: 3, pw: 1.6, pt: PT, rk: 10, front: front, list: [Object.assign({ dx: 0, dz: 0, col: col, sign: sign, roof: roof }, o)], bg: 580 + 3*id.charCodeAt(0) - 194 });
const two = f => [].concat(...[0, 1].map(i => Array.from({ length: 3 }, () => ['tnt', f, 0, i])));
const W1 = two('A:z+').concat(two('B:z+')), W2 = two('D:x+').concat(two('E:x+'));
module.exports = {
  name: 'Paper District', bp: 'U58', slot: 58, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,D,E', heroId: 'U-U58', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 1.3, shove: 3, shoveAll: 1, hold: 0, pierTnt: PT } }, sf: [],
  pattern: 'ground, brick, normal: four slim printing houses round a court that opens to the viewer, each on two brick feet in front and two stone blocks behind; each falls into the court along its own lane',
  parts: [
    house('A', N2, IN, 'z+', 0xB65C44, 0, 1), house('B', N1, IN, 'z+', 0xD3A06B, 2, 2),
    house('D', IN, N1, 'x+', 0x9C4B3C, 1, 0), house('E', IN, N2, 'x+', 0xC9835A, 3, 1, { bales: 1 })
  ],
  kits: ['K58-paper.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Take both front feet!', ftip: 'Take both front feet.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 18 },
  u42: { legs: ['A', 'B', 'D', 'E'], other: true, occInfo: 'L58: the front feet of every house face the opening view', multi: { w1min: 30, w1max: 84 } }
};
