// L67 Steel Veil (U-301, HARD, lessons L1 + L6): a glass office tower with its thick core at the back corner, so it can only go over to one of the two
// near sides. Slim columns on the side of a light pavilion, two stone piers on the side of a small block on heavy steel columns. The easy cut drops the
// tower on the pavilion and leaves the steel, which costs ten charges; the dear cut spends the tower on the steel and leaves the cheap pavilion.
'use strict';
const V = { pt: 1.7, tw: 1.15, kz: 3.3, wz: 1.7, mx: 0.6, kb: 5, bw: 0.95, kp: 3.4, pw: 1.25, ck: 6, tnt: 24, hs: 62, tx: -4.5, tz: -4.5, bx: -4, bz: 9, bhx: 4.2, bhz: 3.2, bh: 24, px: 10, pz: -5, ph: 18, rb: 1.5, rp: 1.3, sh: 4, gt: 7.5, gb: 6.5, gp: 6, pp: 'stiff-tip', mono: 4.6, dt: 12 };
const st = (s, i, n) => Array.from({ length: n }, () => ['tnt', s, 0, i]), n = k => Math.ceil(k - 0.4);
const w1 = st('T:z+', 1, n(V.kz)).concat(st('T:z+', 2, n(V.pt)), st('P:x+', 0, n(V.kp)), st('P:x+', 1, n(V.kp)));
module.exports = {
  name: 'Steel Veil', bp: 'U67', slot: 67, tier: 'H', hard: true, f: 9, kind: 'scene', hero: 'T,B,P', heroId: 'U-U67', teaches: '',
  target: 0.85, yaw: 0, d: 1, kits: ['K63-tower.js', 'K67-veil.js'],
  base: { T: { preset: 'stiff-tip', reach: 1.3, pierTnt: V.pt, shove: V.sh }, B: { preset: 'stiff-tip', reach: V.rb, pierTnt: V.kb, shove: 2, force: 1 }, '*': { preset: V.pp, reach: V.rp, pierTnt: V.kp, shove: 2 } },
  sf: [],
  pattern: 'ground, steel and glass: a glass office tower behind a steel lattice, its thick core at the back corner, so it goes over to one of the two near sides; a light pavilion stands on one side, a small block on heavy steel columns on the other; the slim columns of the tower lead it onto the pavilion, the two stone piers lead it onto the steel, where it should be spent',
  parts: [
    { id: 'T', kind: 'g7uVeil67', x: V.tx, z: V.tz, hx: 5, hz: 5, gh: V.gt, hs: V.hs, ns: 6, sw: V.tw, mono: V.mono, dt: V.dt, key: 'concrete', k: V.pt, st: [[4.3, 4.3], [4.3, 0], [4.3, -4.3], [V.mx, 4.1, V.kz, V.wz], [-4.1, 4.1, V.kz, V.wz]], core: [-2.5, -2.5, 3.8, V.ck], bg: 6701 },
    { id: 'B', kind: 'g7uVeil67', x: V.bx, z: V.bz, hx: V.bhx, hz: V.bhz, gh: V.gb, li: 1.3, hs: V.bh, ns: 2, sw: V.bw, key: 'steel', k: V.kb, st: [1, -1].reduce((l, q) => l.concat([1, 0, -1].map(p => [p*(V.bhx - 0.6), q*(V.bhz - 0.6)])), []), bg: 6702, pal: { glass: 0x8C9BA3, glassD: 0x6B7A82, veil: 0x3F4A54, steel: 0x3F4A54, steelL: 0x6B7782 } },
    { id: 'P', kind: 'g7uVeil67', x: V.px, z: V.pz, hx: 3.0, hz: 4.2, gh: V.gp, li: 1.1, hs: V.ph, ns: 2, sw: V.pw, key: 'concrete', k: V.kp, st: [[2.5, 3.7], [2.5, 0], [2.5, -3.7], [-2.5, 3.7], [-2.5, 0], [-2.5, -3.7]], bg: 6703, pal: { glass: 0xE2B66F, glassD: 0xC79A50, veil: 0xFBF3DF } } ],
  charges: { tnt: V.tnt }, tntStart: V.tnt,
  tip: '', dud: 'Where should the tower land?',
  ftip: 'Aim the tower at the steel.',
  sol: w1, solW: [w1],
  pad: { dx: 0, dz: 0, r: 20 },
  u42: { legs: ['T', 'B', 'P'], wrong: ['T'], other: true, occInfo: 'L67 back columns' }
};
