// L87 Vault House (U-301, HARD): a squat vault (steel core in a concrete shell) behind two screening buildings: a 60 m bank tower on its
// left and a 26 m sandstone block in front. Its two street faces (+x, +z) are steel plate, four times as strong; the side behind the tower and the
// back are bare concrete. Lesson L3 + L6: clear a side, then stack on the bare pier. The vault is the last thing left. Spec unity/levels-gd/U87.
'use strict';
const kW = 2, kS = 2.8, kC = 2.8, hC = 18, T = 29, rep = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]);
const w1 = [].concat(rep('S:z+', 1, 3), rep('W:x-', 0, 3), rep('W:x-', 1, 3)), w2 = rep('C:x-', 1, 3);
module.exports = {
  name: 'Vault House', bp: 'U87', slot: 87, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'C,W,S', heroId: 'U-U87', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K87-vault.js'],
  base: { W: { preset: 'stiff-tip', reach: 1.25, shove: 7, shoveAll: 1, pierTnt: kW }, S: { preset: 'weak-tip', shove: 6, shoveAll: 1, pierTnt: kS }, '*': { preset: 'weak-tip', shove: 2, pierTnt: kC } }, sf: [],
  pattern: 'ground, steel and concrete, hard: a squat steel-faced vault behind two screens, a 60 m bank tower on its left and a 26 m sandstone block in front; its steel faces look at the street, its bare concrete is on the tower side and at the back',
  parts: [{ id: 'P', kind: 'g7uForecourt87', x: 0, z: 0, pave: [[12.3, -4, 5.4, 10], [12.3, -4, 5.4, 1.6, 0xA99D86], [-7.4, 6.2, 8.4, 9.4], [-7.4, 6.2, 8.4, 0.5, 0xA99D86]], posts: [[10.9, -7.0], [10.9, -1.0], [12.6, -7.0], [12.6, -1.0]], beds: [[-9.2, 8.6, 3.0, 2.4], [-5.4, 8.6, 3.0, 2.4], [-9.2, 3.8, 3.0, 2.4]] },
    { id: 'W', kind: 'g7uVault87', plain: 1, x: -7.1, z: -4, hx: 4.0, hz: 4.0, nx: 3, nz: 3, gh: 8.5, h: 60, ns: 5, pw: 1.7, mw: 1.4, bg0: 871 },
    { id: 'C', kind: 'g7uVault87', st: ['x+', 'z+'], x: 4.3, z: -4, hx: 5.0, hz: 4.6, gh: 9, h: hC, ns: 2, pw: 1.8, mw: 1.5, hpK: 4, c: 0xAEB0AA, cl: 0xC9CBC4, bg0: 872 },
    { id: 'S', kind: 'g7uGuard87', x: 4.3, z: 6.9, hx: 5.0, hz: 4.0, gh: 7, h: 26, ns: 3, nx: 3, pw: 1.8, c: 0xC9AD82, cl: 0xE9DCC0, bg: 873 }],
  charges: { tnt: T }, tntStart: T,
  tip: '', dud: 'Steel needs a full stack!', ftip: 'Clear a side, hit bare concrete.',
  sol: w1, solW: [w1, w2], pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['W', 'S'], other: true, multi: { w1min: 40, w1max: 84 }, occInfo: 'L87: the slab hides part of the tower foot; the bare faces of the vault are behind the tower and at the back on purpose' }
};
