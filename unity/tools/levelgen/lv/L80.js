/* U-301 L80 "Iron Parliament" (B, L6 dồn bom chỗ cứng + L2 đổ chùm): mặt bằng chữ E. Khối dài phía sau chia hai nửa, tháp giữa đứng trong sân, hai cánh đá đặt trên chân thép.
 * Tháp ngã sang phải đè cánh phải. Cánh trái chân thép, mỗi chân hai quả, hai chân cạnh nhau là ngã. Hai nửa khối dài trụ dày, dồn ba quả vào một trụ (pierTnt 2.6); nửa trái chỉ ngã ra trước được khi cánh trái đã xuống, hoặc bắn từ sau lưng. */
const E = (k, d) => +(process.env[k + '80'] || d), KW = E('KW', 0), PW = E('PW', 0.8), KT = E('KT', 4), KB = E('KB', 2.6), NW = KW ? Math.ceil(KW - 0.4001) : 2;
const t = (sel, i, n) => Array.from({ length: n }, () => ['tnt'].concat(sel, i));
const sol = [[...t(['T:x+', 0], 0, 4), ...t(['T:x+', 0], 1, 4)], [...t(['W1:z+', 0], 0, NW), ...t(['W1:z+', 0], 1, NW)], [...t(['B1:z-', 0], 1, 4), ...t(['B2:z-', 0], 1, 4), ...t(['W2:z+', 0], 0, NW), ...t(['W2:z+', 0], 1, NW)]];
const wing = Object.assign({ preset: 'stiff-tip', reach: 1.45, force: 1, shove: 1.5 }, KW ? { pierTnt: KW } : {});
module.exports = {
  name: 'Iron Parliament', bp: 'U80', slot: 80, tier: 'B', boss: true, f: 12, kind: 'scene', hero: 'T,W1,W2,B1,B2', heroId: 'U-U80', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.5, pierTnt: KT, shove: 4 }, W1: wing, W2: wing, '*': { preset: 'weak-tip', pierTnt: KB, shove: 1.5 } },
  kits: ['K80-iron.js'], sf: [],
  pattern: 'ground, stone + steel, boss: an E-plan palace: a long block behind, an iron-ribbed tower in the court, two stone wings on steel legs',
  parts: [
    { id: 'T', kind: 'g7uParlTower80', x: 0, z: 3.5, hx: 3.6, hz: 3.6, gh: 7.4, pw: 2.6, H: 66, ns: 6, bg: 801 },
    { id: 'W1', kind: 'g7uParlWing80', x: -11.2, z: 0.8, hx: 3.0, hz: 4.2, pw: PW, bg: 802 }, { id: 'W2', kind: 'g7uParlWing80', x: 11.2, z: 0.8, hx: 3.0, hz: 4.2, pw: PW, bg: 803 },
    { id: 'B1', kind: 'g7uParlBlock80', x: -6.62, z: -6.6, hx: 6.58, hz: 2.6, nb: 2, pw: 2.0, hs: 7.6, bg: 804 }, { id: 'B2', kind: 'g7uParlBlock80', x: 6.62, z: -6.6, hx: 6.58, hz: 2.6, nb: 2, pw: 2.0, hs: 7.6, bg: 805 },
  ],
  charges: { tnt: 36 }, tntStart: 36, tip: '', dud: 'Steel legs need two each.', ftip: 'Two charges for every steel leg.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 0, w1max: 84 } },
};
