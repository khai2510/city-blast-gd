// U-301 L54 Twin Banks (NORMAL since 01/01 noon, before that HARD; played at position 48; lesson L6 "stack on the hard spot"). Two 62 m bank
// towers on four stone piers each (five bombs a pier; Unity won in one blast when it was three), mirror images left and right of the opening view, and the squat strong room they share in front between them: granite piers 2.3 m thick, strapped with bronze. The towers fall to spread bombs and the
// player is at about 75 %; the strong room only chips unless two bombs sit on the same pier, on two piers side by side.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 35;
const W1 = [].concat(sel('A:x+', 0, 0, 5), sel('A:x+', 0, 1, 5), sel('B:z+', 0, 0, 5), sel('B:z+', 0, 1, 5)), W2 = [].concat(sel('V:x+', 0, 0, 3), sel('V:x+', 0, 1, 3));
module.exports = {
  name: 'Twin Banks', bp: 'U54', slot: 54, tier: 'N', f: 9, kind: 'scene', hero: 'A,B,V', heroId: 'U-U54', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { '*': { preset: 'stiff-tip', reach: 1.5, shove: 5, shoveAll: 1, pierTnt: 4.6 }, V: { preset: 'stiff', reach: 1.25, shove: 1.5, pierTnt: 2 } }, sf: [],
  pattern: 'ground, stone and concrete, normal: twin bank towers left and right, a low strong room with round vault doors between them in front; the towers are easy, the strong room needs a stack',
  parts: [
    { id: 'A', kind: 'g7uBank54', x: -9.4, z: 6.6, hx: 3.7, hz: 3.7, gh: 7.0, sh: 8.45, ns: 6, pw: 2.4, att: [2.6, 4.4], door: ['x+', 'z+'], bg0: 541 },
    { id: 'B', kind: 'g7uBank54', x: 6.6, z: -9.4, hx: 3.7, hz: 3.7, gh: 7.0, sh: 8.45, ns: 6, pw: 2.4, att: [2.6, 4.4], door: ['x+', 'z+'], bg0: 542 },
    { id: 'V', kind: 'g7uVault54', x: 6.9, z: 6.9, hx: 4.5, hz: 4.5, gh: 5.6, fh: 5.4, up: 3, n: 2, pw: 2.3, door: ['x+', 'z+', 'x-', 'z-'], bg: 543 }
  ],
  kits: ['K54-bank.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Thick stone needs a stack!', ftip: 'Thick piers need stacked bombs.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B', 'V'], other: true, occInfo: 'L54: the sides away from the plaza show after turning the view', multi: { w1min: 20, w1max: 84 } }
};
