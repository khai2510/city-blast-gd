// L63 Quiet School (U-301, NORMAL, lesson L7): four slim brick civic towers in echelon, two and two, and in the gap between the pairs the
// blue school behind them. Every tower turns its near corner to the viewer: three plain brick piers there, solid stone walls on the two far sides. Two
// piers side by side have to go and the tower falls toward the viewer, away from the school, along its own lane, past the others.
// New layout since 02/01: one tower over two annexes fell to 9 bombs; two towers hit the school; three towers between stone buttresses passed every
// structure test but the blind bots ran out of bombs (4 of 18, and 6 and 5 of 18 with 38 and 41 bombs): dear piers, and stone where they aimed.
'use strict';
const V = { pt: 2.9, pw: 1.3, n: 3, th: 2.7, walls: 1, wl: 2.6, wt: 1.2, cb: 1.6, bk: 8, tnt: 35, hs: [25, 29, 29, 25], a: 4.1, b: 9.8, sx: -11.5, sz: -11.5, reach: 1.3, shove: 3 };
const k = Math.ceil(V.pt - 0.4), st = (s, i) => Array.from({ length: k }, () => ['tnt', s, 0, i]), two = f => st(f, 0).concat(st(f, 1)), w1 = two('P:z+').concat(two('Q:z+')), w2 = two('R:x+').concat(two('S:x+'));
const tower = (id, x, z, hs, bg) => ({ id: id, kind: 'g7uCivic63', x: x, z: z, hx: V.th, hz: V.th, gh: 7, hs: hs, ns: 4, n: V.n, pw: V.pw, pt: V.pt, bk: V.bk, walls: V.walls, wl: V.wl, wt: V.wt, cb: V.cb, sk: 12, bg: bg });
module.exports = {
  name: 'Quiet School', bp: 'U63', slot: 63, tier: 'N', f: 9, kind: 'scene', hero: 'P,Q,R,S', heroId: 'U-U63', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js'],
  base: { '*': { preset: 'stiff-tip', reach: V.reach, pierTnt: V.pt, shove: V.shove, shoveAll: 1 } },
  sf: [],
  pattern: 'ground, brick, a blue school behind: four slim brick civic towers in echelon, each on three plain brick piers at its near corner and solid stone walls on its two far sides; each falls along its own lane, past the others and away from the school',
  parts: [tower('P', -V.b, V.b, V.hs[0], 6301), tower('Q', -V.a, V.a, V.hs[1], 6311), tower('R', V.a, -V.a, V.hs[2], 6321), tower('S', V.b, -V.b, V.hs[3], 6331)],
  keepMax: 0.05,
  keeps: [{ kind: 'keep6', x: V.sx, z: V.sz, floors: 3, cx: 2, cz: 3, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Which way will it fall?',
  ftip: 'Make it fall away from blue.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: -1, dz: -1, r: 21 },
  u42: { legs: ['P', 'Q', 'R', 'S'], wrong: ['P'], other: true, occInfo: 'L63 the covered members are the stone walls nobody has to hit; the three brick piers at the near corner are free' }
};
