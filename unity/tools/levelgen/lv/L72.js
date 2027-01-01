/* U-301 L72 "Observatory Hall" (N, L4 phá trên gỡ dưới): tháp sảnh vòm đứng trên khối bát giác trụ dày, hai toà phụ vuông ở hai bên.
 * Chỗ yếu nằm trên cao: hành lang kính trụ mảnh giữa khối đế và tháp. Cắt hành lang về phía toà phụ A thì tháp ngã đè A; phần đế dày gỡ sau.
 * Khối đế nặng gần 17 %: hạ tháp và hai toà phụ mà chưa gỡ đế thì dừng quanh 82 %. */
const E = (k, d) => +(process.env[k + '72'] || d), KT = E('KT', 2.6), GW = E('GW', 1.15), KW = E('KW', 2.6), KP = E('KP', 2.2);
const t = (sel, i, n) => Array.from({ length: n }, () => ['tnt'].concat(sel, i));
const sol = [
  [...t(['T:x+', 1], 0, 3), ...t(['T:x+', 1], 1, 3)],
  [...t(['A:z+', 0], 0, 3), ...t(['B:x+', 0], 0, 3), ...t(['P:x+', 0], 0, 2), ...t(['P:x+', 0], 1, 2), ...t(['P:z+', 0], 0, 2), ...t(['P:z+', 0], 1, 2)],
];
module.exports = {
  name: 'Observatory Hall', bp: 'U72', slot: 72, tier: 'N', f: 11, kind: 'scene', hero: 'T,P', heroId: 'U-U72', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.6, pierTnt: KT, shove: 2 }, P: { preset: 'none', pierTnt: KP }, '*': { preset: 'weak-tip', pierTnt: KW, shove: 1.5 } },
  kits: ['K72-obs.js'], sf: [],
  pattern: 'ground, concrete + glass: a tall domed hall on an eight-sided podium of thick posts; the slim glass gallery between them is the weak ring',
  parts: [
    { id: 'P', kind: 'g7uObsBase72', x: -5.5, z: -5.5, r: 5.8, h: 7, cw: E('CW', 1.75), dk: 0.7, bg: 721 },
    { id: 'T', kind: 'g7uObsHall72', x: -5.5, z: -5.5, y0: 7, r: 5.4, gh: 5.0, gw: GW, hs: 5.85, ns: 7, cw: 1.0, bg: 721 },
    { id: 'A', kind: 'g7uObsWing72', x: 10, z: -5.5, hx: 3.2, hz: 3.2, gw: 1.5, fh: 5.6, ns: 3, bg: 722 },
    { id: 'B', kind: 'g7uObsWing72', x: -5.5, z: 10, hx: 3.2, hz: 3.2, gw: 1.5, fh: 5.6, ns: 3, bg: 723 },
  ],
  charges: { tnt: 26 }, tntStart: 26, tip: '', dud: 'Look higher. Find the thin ring.', ftip: 'Break the thin ring first.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['P'], other: true, multi: { w1min: 40, w1max: 84 } },
};
