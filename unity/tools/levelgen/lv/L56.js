// U-301 L56 Opera Steps (NORMAL, lesson L4 "break it above, let the weight do the rest"). An opera house on its axis: the foyer with the big curved roof
// and the grand steps in front, two low wings, the stage house behind. The stage house stands on a heavy foot (a stack of three or four on each of two
// piers), and so does the glazed gallery above it, on four columns: six bombs on each of two columns bring the 50 m fly tower down on the foyer.
// Not accepted (02/01): the stage house is about three quarters of the score, so it must cost more than a third of the bombs, and then most bots never fell it.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 35;
const W1 = [].concat(sel('T:z+', 1, 0, 6), sel('T:z+', 1, 1, 6)), W2 = [].concat(sel('E:x+', 0, 1, 3), sel('E:x+', 0, 2, 3), sel('W:x-', 0, 1, 3), sel('W:x-', 0, 2, 3));
module.exports = {
  name: 'Opera Steps', bp: 'U56', slot: 56, tier: 'N', f: 9, kind: 'scene', hero: 'T,S,F,W,E', heroId: 'U-U56', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.8, shove: 5, shoveAll: 1, pierTnt: 5.6 }, S: { preset: 'stiff-tip', reach: 1.8, shove: 5, shoveAll: 1, pierTnt: 5.6 }, F: { preset: 'weak', shove: 1.5, pierTnt: 1.3 }, '*': { preset: 'weak', shove: 1.5, pierTnt: 1.6 } }, sf: [],
  pattern: 'ground, concrete and glass, normal: an opera house on its axis, foyer with a big curved roof, two low wings, a tall stage house whose weak belt is above its thick foot',
  parts: [
    { id: 'S', kind: 'g7uStage56', x: 0, z: -7.1, hx: 4.6, hz: 4.2, gh: 11.0, pw: 2.4, bg: 561 },
    { id: 'T', kind: 'g7uFly56', x: 0, z: -7.1, hx: 4.6, hz: 4.2, y0: 11.0, wh: 5.6, nl: 2, pw: 2.5, sh: 7.2, ns: 6, att: [2.6, 3.4], bg: 561 },
    { id: 'F', kind: 'g7uHall56', x: 0, z: 5.0, hx: 6.4, hz: 3.9, gh: 8.4, fh: 6.6, up: 1, nx: 4, nz: 2, pw: 1.1, skin: { def: 'glass', 'z-': 'wall' }, split: [2, 1], roof: 'shell', steps: true, bg: 564 },
    { id: 'W', kind: 'g7uHall56', x: -11.4, z: -1.0, hx: 2.9, hz: 6.0, gh: 5.4, fh: 4.9, up: 2, nx: 2, nz: 4, pw: 1.25, skin: { def: 'glass', 'x+': 'wall' }, split: [1, 2], roof: 'flat', bg: 565 },
    { id: 'E', kind: 'g7uHall56', x: 11.4, z: -1.0, hx: 2.9, hz: 6.0, gh: 5.4, fh: 4.9, up: 2, nx: 2, nz: 4, pw: 1.25, skin: { def: 'glass', 'x-': 'wall' }, split: [1, 2], roof: 'flat', bg: 566 }
  ],
  kits: ['K56-opera.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'The glass belt above is thin!', ftip: 'Thick below? Break it above.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T', 'F', 'W', 'E'], other: true, occInfo: 'L56: the sides that face the next building show after turning the view', multi: { w1min: 30, w1max: 84 } }
};
