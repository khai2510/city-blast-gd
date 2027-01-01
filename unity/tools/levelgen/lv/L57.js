// U-301 L57 Iron Exchange (HARD, lesson L3 "clear the front, then open what is behind"). A 62 m brick trading office stands in front, at the corner towards the
// opening view, and hides the exchange: a low hall on four thick riveted iron columns. The office and the two small corner houses fall to spread bombs,
// which brings the player to about 71 %. Then the hall is in plain sight, and iron only gives to three or four bombs on one column.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 32;
const W1 = [].concat(sel('T:x-', 0, 0, 3), sel('T:x-', 0, 1, 3), sel('R:x+', 0, 0, 2)), W2 = [].concat(sel('H:x+', 0, 0, 4), sel('H:x+', 0, 1, 4));
module.exports = {
  name: 'Iron Exchange', bp: 'U57', slot: 57, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'H,T,L,R', heroId: 'U-U57', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.5, shove: 5, shoveAll: 1, pierTnt: 3.2 }, H: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 3.2, force: 1 }, '*': { preset: 'weak', shove: 1.5, pierTnt: 2.2 } }, sf: [],
  pattern: 'ground, steel and brick, hard: a tall brick office block in front hides a low iron-columned exchange hall behind it, a small corner house on each side; clear the front, then stack on the iron',
  parts: [
    { id: 'T', kind: 'g7uIron57', x: 6.6, z: 6.6, hx: 4.0, hz: 4.0, gh: 9.4, sh: 8.1, ns: 6, n: 3, pw: 1.8, att: [2.8, 4.2], bg: 571 },
    { id: 'H', kind: 'g7uTrade57', x: -4.6, z: -4.6, hx: 5.2, hz: 5.2, gh: 5.8, fh: 4.8, up: 2, nx: 2, nz: 2, pw: 2.0, split: [2, 1], iron: 1, roof: 'truss', col: 0xB5654A, clock: ['x+', 'z+'], bg: 572 },
    { id: 'L', kind: 'g7uTrade57', x: -7.4, z: 8.6, hx: 2.8, hz: 2.8, gh: 5.2, fh: 5.0, up: 2, nx: 2, nz: 2, pw: 1.45, split: [1, 1], roof: 'flat', col: 0xC98263, bg: 573 },
    { id: 'R', kind: 'g7uTrade57', x: 8.6, z: -7.4, hx: 2.8, hz: 2.8, gh: 5.2, fh: 5.0, up: 2, nx: 2, nz: 2, pw: 1.45, split: [1, 1], roof: 'flat', col: 0xC98263, bg: 574 }
  ],
  kits: ['K57-iron.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Iron needs a bigger stack!', ftip: 'Clear the front, then stack.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T', 'L', 'R'], other: true, occInfo: 'L57: the office block hides the hall at the opening by design (the lesson)', multi: { w1min: 30, w1max: 84 } }
};
