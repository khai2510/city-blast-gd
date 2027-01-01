/* U-301 L78 "Copper Quarter" (R): mười một nhà mái đồng trong năm khối liền tường, ba hàng so le 4 – 3 – 4, thấp dần về phía người nhìn.
 * Khối giữa đứng đúng khe của hai hàng kia nên ngã trước hay ngã sau đều trúng hai khối; khối trong một hàng ngã dọc hàng thì trúng khối bên. */
const X = 6.3, Z = 8.6;
const CO = { cop: 0xC9763F, copD: 0x9C5429 }, PA = { cop: 0x63A88F, copD: 0x3F7D69 }, BR = { cop: 0x8A5232, copD: 0x643820 };
const N = (id, x, z, bg, list) => ({ id, kind: 'g7uCopper78', x, z, bg, hx: 1.95, hz: 1.95, list });
const a = { fh: [5.6, 5.2, 5.0] }, a2 = { fh: [5.6, 5.4, 5.2] }, b = { fh: [5.4, 4.8, 4.6] }, b2 = { fh: [5.4, 5.0, 4.8] }, c = { fh: [5.4, 4.6, 4.4] };
const u = (sel, i, n) => Array.from({ length: n || 1 }, () => ['tnt', sel, 0, i]);
const sol = [[...u('A:z+', 1), ...u('B:z+', 1), ...u('M:z+', 2), ...u('D:z+', 1), ...u('E:z+', 1)]];
module.exports = {
  name: 'Copper Quarter', bp: 'U78', slot: 78, tier: 'R', f: 9, kind: 'scene', hero: 'A,B,M,D,E', heroId: 'U-U78', teaches: '',
  target: 0.85, yaw: 0, d: 1, base: { '*': { preset: 'weak-tip', shove: 1.5, pierTnt: 1.3 } },
  kits: ['K78-copper.js'], sf: [],
  pattern: 'ground, brick + concrete, rest: eleven copper-roofed houses in five wall-to-wall blocks, three staggered rows, four, three, four, lower toward the camera',
  parts: [
    N('A', -X, -Z, 781, [{ ...a, rk: 'dome', wash: 0xF2E2BE, ...PA }, { ...a2, rk: 'spire', ...CO }]),
    N('B', X, -Z, 782, [{ ...a, rk: 'bell', mat: 'concrete', wash: 0xDCE3DF, ...BR }, { ...a2, rk: 'dome', ...CO }]),
    N('M', 0, 0, 783, [{ ...b, rk: 'barrel', along: 'z', mat: 'concrete', wash: 0xE7C6A6, ...CO }, { ...b2, rk: 'dome', wash: 0xCFDCC3, ...BR }, { ...b, rk: 'spire', ...PA }]),
    N('D', -X, Z, 784, [{ ...c, rk: 'bell', ...CO }, { ...c, rk: 'barrel', along: 'x', wash: 0xF2E2BE, ...PA }]),
    N('E', X, Z, 785, [{ ...c, rk: 'dome', mat: 'concrete', wash: 0xDCE3DF, ...CO }, { ...c, rk: 'bell', wash: 0xE7C6A6, ...BR }]),
  ],
  charges: { tnt: 32 }, tntStart: 32, tip: '', dud: 'Knock them along the row!', ftip: 'Knock them along the row.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'D'], other: true, occInfo: 'rest level: the front row hides part of the rows behind, turn the camera' },
};
