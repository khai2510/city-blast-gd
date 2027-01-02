// L63 Quiet School (U-301, NORMAL, lesson L7): three brick civic towers side by side along the street and, behind the middle one, the blue school. The
// street side of each tower stands on three thick brick piers, its sides and back on stone buttresses: two of the three have to go, and the tower then
// falls toward the viewer, away from the school. Since 02/01 the level is split over three towers: with one tower over two low annexes Unity won with 9
// bombs in one blast. Buttresses on both sides: with brick there an end tower fell along the street and took the other two (11 bombs, 90 %).
'use strict';
const V = { pt: 3.6, pw: 2.1, n: 3, th: 4.2, bk: 8, tnt: 35, hs: [32, 36, 32], sx: 7.5, sz: -26, dx: 15, reach: 1.4, shove: 3, butt: ['x-', 'x+', 'z-'], free: 'z+' };
const k = Math.ceil(V.pt - 0.4), st = (s, i) => Array.from({ length: k }, () => ['tnt', s, 0, i]), two = id => st(id + ':z+', 0).concat(st(id + ':z+', 1)), w1 = two('T'), w2 = two('E').concat(two('W'));
const tower = (id, x, z, hs, o) => Object.assign({ id: id, kind: 'g7uCivic63', x: x, z: z, hx: V.th, hz: V.th, gh: 7.5, hs: hs, ns: 6, n: V.n, pw: V.pw, pt: V.pt, bk: V.bk, butt: V.butt, free: V.free, back: ['z-'], sk: 12 }, o);
module.exports = {
  name: 'Quiet School', bp: 'U63', slot: 63, tier: 'N', f: 9, kind: 'scene', hero: 'T,E,W', heroId: 'U-U63', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js'],
  base: { '*': { preset: 'stiff-tip', reach: V.reach, pierTnt: V.pt, shove: V.shove, shoveAll: 1 } },
  sf: [],
  pattern: 'ground, brick, a blue school behind the gap between two of them: three brick civic towers side by side along the street, each on three thick brick piers in front and stone buttresses at the sides and back; a tower only goes over toward the street, once two of its front piers are gone',
  parts: [tower('T', 0, 0, V.hs[1], { bg: 6301 }), tower('E', V.dx, 0, V.hs[2], { bg: 6311 }), tower('W', -V.dx, 0, V.hs[0], { bg: 6321 })],
  keepMax: 0.05,
  keeps: [{ kind: 'keep6', x: V.sx, z: V.sz, floors: 3, cx: 2, cz: 3, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Which way will it fall?',
  ftip: 'Make it fall away from blue.',
  sol: w1.concat(w2), solW: [w1, w2],
  pad: { dx: 0, dz: -5, r: 26 },
  u42: { legs: ['T', 'E', 'W'], wrong: ['T'], other: true, occInfo: 'L63 the covered members are the stone buttresses nobody has to hit; the front piers are free' }
};
