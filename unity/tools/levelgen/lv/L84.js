// L84 Four Keys (U-301, HARD): four concrete towers, each with one open side (a glass lobby under a coloured band) that faces the one
// neighbour it can crush: A falls +z on D, B falls +x on C, C looks -x, D looks -z. Lesson L1: aim the fall. The open columns of A and B hold
// 3.2 bombs, so three bombs between two of them are not enough. Sample: A on D, then the two low ones, B last. Spec unity/levels-gd/U84.
'use strict';
const E = (k, d) => +(process.env[k + '84'] || d);
const V = { kA: E('KA', 3.6), kC: E('KC', 2.1), cz: E('CZ', -5.5), chz: E('CHZ', 5), sA: 1.22, sC: 2.4, rC: E('RC', 2.0), hC: E('HC', 11.1), hD: E('HD', 20), hA: 62, hB: 46, pA: 2.15, pB: 2.05, pC: 1.7, pD: 1.8 }, { kA, kC, sA, sC, hC, hD } = V, T = 30;
const sel = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const wA = [].concat(sel('A:z+', 1, 3), sel('A:z+', 2, 3)), wB = [].concat(sel('B:x+', 0, 3), sel('B:x+', 1, 3)), wLow = [].concat(sel('D:z-', 0, 3), sel('D:z-', 1, 3), sel('C:x-', 0, 3), sel('C:x-', 1, 3));
const big = { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: kA }, small = { preset: 'stiff-tip', reach: 1.25, shove: 2, pierTnt: kC };
module.exports = {
  name: 'Four Keys', bp: 'U84', slot: 84, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'A,B,C,D', heroId: 'U-U84', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K84-keys.js'],
  base: { A: big, B: big, C: Object.assign({}, small, { reach: V.rC }), '*': small }, sf: [],
  pattern: 'ground, concrete and steel, hard: four towers, each open on one side and plated with steel on the other three; each open side faces the one neighbour the tower can crush',
  parts: [
    { id: 'P', kind: 'g7uKeyCourt84', x: 0, z: 0, pave: [[6, 6, 15, 15], [-9.3, -0.6, 8, 7]], lines: [[6, -1.2, 15, 0.4, 0xE0644A], [-1.3, 6, 0.4, 15, 0xE8B23A], [6, 6, 15, 0.25], [6, 6, 0.25, 15]], trees: [[2.0, 11.5], [11.5, 11.5], [11.5, 2.4]] },
    { id: 'A', kind: 'g7uKey84', x: -9.2, z: -8.1, hx: 3.8, gh: 8, h: V.hA, ns: 5, pw: V.pA, sk: sA, key: 'z+', kc: 0xE8B23A, seed: 0, bg0: 841 },
    { id: 'B', kind: 'g7uKey84', x: 1.4, z: -7.6, hx: 3.5, gh: 7.5, h: V.hB, ns: 4, pw: V.pB, sk: sA, key: 'x+', kc: 0xE0644A, seed: 2, bg0: 842 },
    { id: 'C', kind: 'g7uKey84', x: 11.0, z: V.cz, hx: 3.1, hz: V.chz, gh: 6.5, h: hC, ns: 1, pw: V.pC, sk: sC, key: 'x-', kc: 0x6AA564, seed: 1, bg0: 843 },
    { id: 'D', kind: 'g7uKey84', x: -9.2, z: 6.4, hx: 3.3, gh: 6.5, h: hD, ns: 2, pw: V.pD, sk: sC, key: 'z-', kc: 0x9A6DB0, seed: 4, bg0: 844 }],
  charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'The open side shows the way!', ftip: 'Drop each tower on its neighbor.',
  sol: wA, solW: [wA, wLow, wB], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], other: true, multi: { w1min: 20, w1max: 80, extra: [].concat(wB, sel('D:z-', 0, 3)) }, occInfo: 'L84: the open side of B shows in the gap or after turning the view' }
};
