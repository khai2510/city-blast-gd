/* U-301 L76 "Leaning Ledger" (N, L1 ngắm hướng đổ): văn phòng mặt bằng chữ T. Thanh ngang là chồng sổ cao 61 m, cuốn trên nhô ra trước hơn cuốn dưới; thân chữ T là tháp thang máy thép phía sau.
 * Cắt hàng chân phía đang nghiêng thì cả chồng sổ gập xuống hai toà thấp trước mặt; cắt đầu hồi bên phải thì nó ngã ngang, chỉ trúng toà thứ ba. */
const t = (sel, i, n) => Array.from({ length: n }, () => ['tnt'].concat(sel, i));
const sol = [[...t(['T:z+', 0], 1, 2), ...t(['T:z+', 0], 2, 2)], [...t(['U3:x+', 0], 0, 3), ...t(['U1:x+', 0], 0, 2)], [...t(['S:x+', 0], 0, 2), ...t(['U2:x+', 0], 0, 2)]];
module.exports = {
  name: 'Leaning Ledger', bp: 'U76', slot: 76, tier: 'N', f: 11, kind: 'scene', hero: 'T', heroId: 'U-U76', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.5, pierTnt: 1.25, shove: 4 }, U3: { preset: 'weak-tip', pierTnt: 2.6, shove: 1.5 }, '*': { preset: 'weak-tip', pierTnt: 1.25, shove: 1.5 } },
  kits: ['K76-ledger.js'], sf: [],
  pattern: 'ground, concrete + steel: a T-plan office, a wide pile of account books leaning forward over two low blocks, a steel lift tower behind it',
  parts: [
    { id: 'T', kind: 'g7uLedger76', x: -2, z: -6.7, hx: 6, hz: 2.9, gh: 9, pw: 1.8, H: 61, ns: 6, step: 0.3, bg: 761 },
    { id: 'S', kind: 'g7uLift76', x: -2, z: -12.9, hx: 2.2, hz: 2.2, gh: 7, fh: 5.2, ns: 7, pw: 0.62, br: 1.1, bg: 762 },
    { id: 'U1', kind: 'g7uAnnex76', x: -7.6, z: 9.4, acc: 0xC28A35, bg: 763 }, { id: 'U2', kind: 'g7uAnnex76', x: 1.4, z: 9.4, acc: 0x2F6353, bg: 764 },
    { id: 'U3', kind: 'g7uAnnex76', x: 11.0, z: -4.6, ns: 4, gw: 1.5, acc: 0x6B3A30, bg: 765 },
  ],
  charges: { tnt: 24 }, tntStart: 24, tip: '', dud: 'See which way it leans.', ftip: 'Cut the legs it leans on.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 0, w1max: 84 }, occInfo: 'one leg of the back row stands behind the front row; the plan only needs the front row' },
};
