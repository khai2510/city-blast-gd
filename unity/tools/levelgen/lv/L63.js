// L63 Quiet School (U-301, NORMAL, lesson L7): a brick civic tower with two low annexes in front of it; the blue school stands behind it on the
// left. The two far sides of the tower are solid stone walls, the near corner stands on three thick brick piers: two of them side by side have to go,
// and the tower then falls over an annex, away from the school.
'use strict';
const V = { pt: 6.8, pw: 2.5, n: 3, th: 4.7, walls: 1, wl: 3, wt: 1.45, cb: 2, bk: 8, apt: 1.8, tnt: 28, hs: 56, sx: -21, sz: -3.5, ax: 0.2, az: 10.2, ns: 4, reach: 1.25, shove: 2.5, tx: 0, tz: -1.5, pre: 'stiff-tip', butt: ['x-','z-'] };
const k = Math.ceil(V.pt - 0.4), a = Math.ceil(V.apt), st = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]), w1 = st('T:x+', 0, k).concat(st('T:x+', 1, k), st('S:z+', 0, a));
module.exports = {
  name: 'Quiet School', bp: 'U63', slot: 63, tier: 'N', f: 9, kind: 'scene', hero: 'T,E,S', heroId: 'U-U63', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js'],
  base: { T: { preset: V.pre, reach: V.reach, pierTnt: V.pt, shove: V.shove }, '*': { preset: 'weak-tip', pierTnt: V.apt, shove: 1.5 } },
  sf: [],
  pattern: 'ground, brick, a blue school far behind: a brick civic tower with a clock on three thick brick piers, its two far sides solid stone walls, two low annexes in front of it; the tower goes over towards the side that loses two piers, so it must lose them on the side away from the school',
  parts: [
    { id: 'T', kind: 'g7uCivic63', x: V.tx, z: V.tz, hx: V.th, hz: V.th, gh: 7.5, hs: V.hs, ns: 6, n: V.n, pw: V.pw, pt: V.pt, bk: V.bk, butt: V.butt, walls: V.walls, wl: V.wl, wt: V.wt, cb: V.cb, sk: 12, bg: 6301 },
    { id: 'E', kind: 'g7uBrickHouse', x: 12.0, z: -6.4, hx: 2.6, hz: 3.4, fh: 4.2, ns: V.ns, flat: 1, gn: 3, bg: 6302, tw: 0xE2B277, pc: 0xF3E8D0, tp: 0xC07A52, awn: 0x5E8C74, awnX: 1 },
    { id: 'S', kind: 'g7uBrickHouse', x: V.ax, z: V.az, hx: 3.4, hz: 2.6, fh: 4.2, ns: V.ns, flat: 1, gn: 3, bg: 6303, tw: 0xE8C08A, pc: 0xF3E8D0, tp: 0xB9683F, awn: 0x5E8C74 } ],
  keepMax: 0.05,
  keeps: [{ kind: 'keep6', x: V.sx, z: V.sz, floors: 3, cx: 2, cz: 3, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Which way will it fall?',
  ftip: 'Make it fall away from blue.',
  sol: w1, solW: [w1],
  pad: { dx: -3, dz: 0, r: 25 },
  u42: { legs: ['T'], wrong: ['T'], other: true, occInfo: 'L63 the covered members are the stone walls nobody has to hit; the three brick piers at the near corner are free' }
};
