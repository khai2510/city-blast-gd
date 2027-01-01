/* U-301 L79 "Press Tower" (N, L2 đổ chùm): toà báo cao chân gạch khung thép, hai xưởng in mái răng cưa nằm ngang đường đổ x+, nhà nồi hơi và ống khói đứng riêng phía trước bên trái. */
const u = (sel, i, n) => Array.from({ length: n }, () => ['tnt', sel, 0, i]);
const sol = [[...u('T:x+', 0, 4), ...u('T:x+', 1, 4)], [...u('S:x+', 0, 2), ...u('V:x+', 0, 2)]];
module.exports = {
  name: 'Press Tower', bp: 'U79', slot: 79, tier: 'N', f: 11, kind: 'scene', hero: 'T', heroId: 'U-U79', teaches: '',
  target: 0.85, yaw: 0, d: 1,
  base: { T: { preset: 'stiff-tip', reach: 1.5, hold: 6, pierTnt: 3.2, shove: 4 }, S: 'none', '*': { preset: 'weak-tip', pierTnt: 1.8, shove: 1.5 } },
  kits: ['K79-press.js'], sf: [],
  pattern: 'ground, brick + steel: a newspaper tower on brick legs, two saw-tooth printing halls one behind the other in its fall line, a boiler house and a chimney apart',
  parts: [
    { id: 'T', kind: 'g7uPress79', x: -12.2, z: -3, hx: 3.6, hz: 3.6, pw: 2.3, H: 66, bg: 791 },
    { id: 'H1', kind: 'g7uRotary79', x: 0.6, z: -5.5, hx: 2.9, hz: 5.0, open: 2, pw: 1.2, bg: 792 }, { id: 'H2', kind: 'g7uRotary79', x: 7.0, z: -5.5, hx: 2.9, hz: 5.0, open: 2, pw: 1.2, wash: 0xE8D2A8, bg: 793 },
    { id: 'V', kind: 'g7uBoiler79', x: -6.2, z: 11.2, hx: 2.9, hz: 2.9, bg: 794 }, { id: 'S', kind: 'g7uStack79', x: -1.4, z: 11.8, ch: 36, bg: 795 },
  ],
  charges: { tnt: 26 }, tntStart: 26, tip: '', dud: 'Line the tower up with the halls.', ftip: 'Drop the tower on both halls.',
  sol: [].concat(...sol), solW: sol,
  pad: { dx: 0, dz: 0, r: 19 },
  u42: { legs: ['T'], other: true, multi: { w1min: 0, w1max: 84 }, occInfo: 'the chimney hides one back leg of the tower; the two legs to shoot face the camera' },
};
