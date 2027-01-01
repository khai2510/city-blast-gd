/* U-301 L77 "Chapel Watch" (H, L7 tránh nhà xanh + L1 ngắm hướng đổ): hai tháp canh đá cao đứng sau, nhà xanh ở trước bên trái, nhà cổng đá ở trước bên phải.
 * Mỗi tháp nhìn thẳng ra một nhà phía trước: tháp phải ngã ra trước là bổ trúng nhà cổng (nên làm), tháp trái ngã ra trước là đè nhà xanh (thua). Tháp trái phải cho ngã ngang, sau khi tháp phải đã xuống. */
const t = (sel, i, n) => Array.from({ length: n }, () => ['tnt'].concat(sel, i));
const sol = [[...t(['B:z+', 0], 0, 3), ...t(['B:z+', 0], 1, 3)], [...t(['A:x+', 0], 0, 3), ...t(['A:x+', 0], 1, 3)], [...t(['C:x+', 0], 0, 3), ...t(['C:x+', 0], 1, 3)]];
module.exports = {
  name: 'Chapel Watch', bp: 'U77', slot: 77, tier: 'H', hard: true, f: 11, kind: 'scene', hero: 'A,B', heroId: 'U-U77', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 1.5, hold: 6, pierTnt: 3.2, shove: 4 }, B: { preset: 'stiff-tip', reach: 1.5, hold: 6, pierTnt: 3.2, shove: 4 }, C: { preset: 'stiff-tip', reach: 1.5, pierTnt: 3.0, shove: 2 } },
  kits: ['K77-watch.js'], sf: [],
  pattern: 'ground, stone + a protected building, hard: two slender watch towers, a heavy gate lodge, and a blue building standing where the left tower must not fall',
  parts: [
    { id: 'A', kind: 'g7uWatch77', x: -9, z: -9, hx: 3.3, hz: 3.3, pw: 2.0, H: 62, bg: 771 },
    { id: 'B', kind: 'g7uWatch77', x: 9, z: -9, hx: 3.3, hz: 3.3, pw: 2.0, H: 56, roof: 0x4F6B5E, bg: 772 },
    { id: 'C', kind: 'g7uLodge77', x: 8.2, z: 9.4, hx: 3.9, hz: 3.4, gh: 5.6, hs: 8.6, bg: 773 },
  ],
  keeps: [{ kind: 'keep6', x: -12.5, z: 8.2, floors: 3, cx: 2, cz: 3, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 30 }, tntStart: 30, tip: '', dud: 'Look at the legs, then aim.', ftip: 'Aim every fall before you blast.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['A', 'B'], other: true, multi: { w1min: 0, w1max: 84 }, occInfo: 'the lodge in front hides the near leg of the left tower in the opening view; one camera turn shows it' },
};
