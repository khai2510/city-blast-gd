// U-301 L60 The Citadel (BOSS, lessons L3 "clear what is in the way first" + L6 "stack on the hard spot"). A 70 m concrete tower on eight piers, held on all four sides
// by a low wing on four thick steel-strapped piers; the forecourt towards the opening view leaves the tower's foot open. The tower comes down early and
// the player stands at about 73 %: the wings are the real work. Each goes with one good stack (three on one pier), and the tower can be laid on one of them.
const sel = (s, f, i, n) => Array.from({ length: n }, () => ['tnt', s, f, i]);
const STK = 30;
const W1 = [].concat(sel('T:x-', 0, 0, 3), sel('T:x-', 0, 1, 3), sel('E:x+', 0, 0, 4)), W2 = [].concat(sel('S:z+', 0, 0, 4), sel('N:z-', 0, 0, 4));
module.exports = {
  name: 'The Citadel', bp: 'U60', slot: 60, tier: 'B', hard: true, boss: true, f: 9, kind: 'scene', hero: 'T,N,E,S,W', heroId: 'U-U60', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 2.6, shove: 5, shoveAll: 1, pierTnt: 3.2 }, '*': { preset: 'weak', shove: 1.5, pierTnt: 3.2 } }, sf: [],
  pattern: 'ground, concrete and steel, boss: a 70 m tower held on all four sides by a low battlemented wing on thick steel-strapped piers; the tower is the easy part, every wing needs a stack',
  parts: [
    { id: 'T', kind: 'g7uKeep60', x: 0, z: 0, hx: 5.2, hz: 5.2, gh: 6.6, sh: 8.35, ns: 7, n: 3, pw: 1.9, att: [3.9, 5.0], bg: 601 },
    { id: 'E', kind: 'g7uWard60', x: 11.0, z: -3.6, hx: 3.2, hz: 4.0, gh: 5.6, fh: 4.9, up: 2, nx: 2, nz: 2, pw: 2.1, split: [1, 1], out: 'x+', bg: 602 },
    { id: 'S', kind: 'g7uWard60', x: -3.6, z: 11.0, hx: 4.0, hz: 3.2, gh: 5.6, fh: 4.9, up: 2, nx: 2, nz: 2, pw: 2.1, split: [1, 1], out: 'z+', bg: 603 },
    { id: 'W', kind: 'g7uWard60', x: -11.0, z: 0, hx: 3.2, hz: 4.0, gh: 5.6, fh: 4.9, up: 2, nx: 2, nz: 2, pw: 2.1, split: [1, 1], out: 'x-', bg: 604 },
    { id: 'N', kind: 'g7uWard60', x: 0, z: -11.0, hx: 4.0, hz: 3.2, gh: 5.6, fh: 4.9, up: 2, nx: 2, nz: 2, pw: 2.1, split: [1, 1], out: 'z-', bg: 605 }
  ],
  kits: ['K60-citadel.js'],
  charges: { tnt: STK }, tntStart: STK,
  tip: '', dud: 'Steel bands need a stack!', ftip: 'One good stack per wing.',
  sol: W1.concat(W2), solW: [W1, W2],
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T', 'E', 'S'], other: true, occInfo: 'L60: two wings stand behind the tower at the opening (turn the view)', multi: { w1min: 30, w1max: 84 } }
};
