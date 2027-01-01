// U-301 L56 Opera Steps (NORMAL, lesson L4 "break it above, let the weight do the rest"). An opera house on its axis: the foyer with the big curved roof
// and the grand steps in front, two low wings, the stage house behind. The stage house stands on a heavy foot (a stack of three or four on each of two
// piers), but the glazed gallery above that foot is slim: broken there, the 50 m fly tower comes down on the foyer for half the bombs.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 32;
const W1 = [].concat(sel('T:z+', 1, 0, 2), sel('T:z+', 1, 1, 2)), W2 = [].concat(sel('E:x+', 0, 1, 2), sel('E:x+', 0, 2, 2), sel('W:z+', 0, 0, 2), sel('W:z+', 0, 1, 2));
module.exports = {
  name: 'Opera Steps', bp: 'U56', slot: 56, tier: 'N', f: 9, kind: 'scene', hero: 'T,S,F,W,E', heroId: 'U-U56', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.25, shove: 5, shoveAll: 1, pierTnt: 2.2 }, S: { preset: 'stiff-tip', reach: 1.25, shove: 5, shoveAll: 1, pierTnt: 3 }, F: { preset: 'weak', shove: 1.5, pierTnt: 1.3 }, '*': { preset: 'weak', shove: 1.5, pierTnt: 1.9 } }, sf: [],
  pattern: 'ground, concrete and glass, normal: an opera house on its axis, foyer with a big curved roof, two low wings, a tall stage house whose weak belt is above its thick foot',
  parts: [
    { id: 'S', kind: 'g7uStage56', x: 0, z: -7.1, hx: 4.6, hz: 4.2, gh: 11.0, pw: 1.7, bg: 561 },
    { id: 'T', kind: 'g7uFly56', x: 0, z: -7.1, hx: 4.6, hz: 4.2, y0: 11.0, wh: 5.6, pw: 1.25, sh: 7.2, ns: 6, att: [2.6, 3.4], bg: 561 },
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
