/* U-301 L77 "Chapel Watch" (H, L7 tránh nhà xanh + L1 ngắm hướng đổ): hai tháp canh đá cao đứng chéo nhau (trái trước, phải sau), nhà xanh ở góc sau giữa hai tháp, nhà cổng đá ở mép phải.
 * Mỗi tháp có một mặt hướng ra nhà xanh: A ngã z−, B ngã x− là thua. B phải ngã ra trước (z+), A ngã ngang sân trước (x+). Mỗi chân tháp bốn quả, chân nhà cổng ba quả. */
const t = (sel, i, n) => Array.from({ length: n }, () => ['tnt'].concat(sel, i));
const sol = [[...t(['B:z+', 0], 0, 4), ...t(['B:z+', 0], 1, 4)], [...t(['A:x+', 0], 0, 4), ...t(['A:x+', 0], 1, 4)], [...t(['C:x+', 0], 0, 3), ...t(['C:x+', 0], 1, 3)]];
const E = (k, d) => +(process.env[k + '77'] || d), AX = E('AX', -9), AZ = E('AZ', 9), CX = E('CX', 11.5), CZ = E('CZ', 2), HA = E('HA', 62), HB = E('HB', 56), KT = E('KT', 3.6), KC = E('KC', 3.4), KX = E('KX', -12), KZ = E('KZ', -10.2);
module.exports = {
  name: 'Chapel Watch', bp: 'U77', slot: 77, tier: 'H', hard: true, f: 11, kind: 'scene', hero: 'A,B', heroId: 'U-U77', teaches: '',
  target: 0.85, keepMax: 0.05, yaw: 0, d: 1,
  base: { A: { preset: 'stiff-tip', reach: 1.5, hold: 6, pierTnt: KT, shove: 4 }, B: { preset: 'stiff-tip', reach: 1.5, hold: 6, pierTnt: KT, shove: 4 }, C: { preset: 'stiff-tip', reach: 1.5, pierTnt: KC, shove: 2 } },
  kits: ['K77-watch.js'], sf: [],
  pattern: 'ground, stone + a protected building, hard: two slender watch towers, a heavy gate lodge, and a blue building in the back corner where neither tower may fall',
  parts: [
    { id: 'A', kind: 'g7uWatch77', x: AX, z: AZ, hx: 3.3, hz: 3.3, pw: 2.0, H: HA, bg: 771 },
    { id: 'B', kind: 'g7uWatch77', x: 9, z: -9, hx: 3.3, hz: 3.3, pw: 2.0, H: HB, roof: 0x4F6B5E, bg: 772 },
    { id: 'C', kind: 'g7uLodge77', x: CX, z: CZ, hx: 3.9, hz: 3.4, gh: 5.6, hs: 8.6, bg: 773 },
  ],
  keeps: [{ kind: 'keep6', x: KX, z: KZ, floors: 3, cx: 2, cz: 3, name: 'the school', role: 'school', type: 'school', fixType: 'school' }],
  keep: { name: 'the school', sides: [], type: 'school', role: 'school', full: 1 },
  charges: { tnt: 30 }, tntStart: 30, tip: '', dud: 'Look at the legs, then aim.', ftip: 'Aim every fall before you blast.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['A', 'B'], other: true, multi: { w1min: 0, w1max: 84 }, occInfo: 'the lodge at the right edge hides two legs of the right tower in the opening view; one camera turn shows them' },
};
