/* U-301 L74 "Double Wall" (H, L3 dọn trước mở sau): tháp bê tông mọc trong vỏ gạch còn giữ lại của toà nhà cũ; hai nhà gác cổng gạch nằm ở hai hướng tháp có thể ngã.
 * Vỏ gạch cách chân tháp 3.2 m nên bom đặt ngoài vỏ không chạm được chân: lượt đầu mở vỏ, lượt sau mới cắt chân. */
const T = 30, t = (sel, f, i, n) => Array.from({ length: n }, () => ['tnt', sel, f, i]);
const sol = [[...t('T:z+', 1, 1, 2), ...t('T:z+', 1, 2, 2)], [...t('T:z+', 0, 0, 4), ...t('T:z+', 0, 1, 4)], [...t('G1:x+', 0, 0, 3), ...t('G2:z+', 0, 0, 3)]];
module.exports = {
  name: 'Double Wall', bp: 'U74', slot: 74, tier: 'H', hard: true, f: 10, kind: 'scene', hero: 'T', heroId: 'U-U74', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.3, pierTnt: 3.0, shove: 4 }, '*': { preset: 'weak-tip', pierTnt: 3.0, shove: 1.5 } },
  kits: ['K74-shell.js'], sf: [],
  pattern: 'ground, brick + concrete, hard: a concrete tower inside the kept brick shell of an old hall; open the brick first, then take the legs behind it',
  parts: [
    { id: 'T', kind: 'g7uStrong74', x: -5.0, z: -1.0, hx: 3.6, hz: 3.6, gh: 6.6, pw: 2.2, H: 62, ns: 6, bg: 742, shell: { r: 7.2, fh: 4.2, th: 0.3, cp: 0.8, mp: 0.6, bg: 741 } },
    { id: 'G1', kind: 'g7uGate74', x: 10.6, z: -1.6, hx: 3.1, hz: 3.1, gw: 1.7, ns: 4, open: 1, bg: 743 }, { id: 'G2', kind: 'g7uGate74', x: -5.0, z: 11.6, hx: 3.1, hz: 3.1, gw: 1.7, ns: 4, open: 1, wash: 0xE9D3A4, roof: 0x7A4A3A, bg: 744 },
  ],
  charges: { tnt: T }, tntStart: T, tip: '', dud: 'The legs are behind the brick.', ftip: 'Open the brick, then the legs.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 0, w1max: 40 }, occInfo: 'the legs stand behind the brick shell on purpose: open it first' },
};
